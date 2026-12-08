using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using NexoraInstaller.Models;

namespace NexoraInstaller.Services;

public sealed class GitHubReleaseService
{
    private const string ApiUrl =
        "https://api.github.com/repos/SkyParkDE/NexoraInstaller/releases/latest";

    private static readonly HttpClient Client = new()
    {
        DefaultRequestHeaders =
        {
            { "User-Agent", "NEXORA-Launcher" }
        }
    };

    public async Task<ReleaseInfo> GetLatestReleaseAsync()
    {
        using HttpResponseMessage response =
            await Client.GetAsync(ApiUrl);

        response.EnsureSuccessStatusCode();

        await using var stream =
            await response.Content.ReadAsStreamAsync();

        using JsonDocument document =
            await JsonDocument.ParseAsync(stream);

        JsonElement root = document.RootElement;

        string version = root.GetProperty("tag_name").GetString() ?? "";

        string notes =
            root.TryGetProperty("body", out var body)
                ? body.GetString() ?? ""
                : "";

        JsonElement assets = root.GetProperty("assets");

        string downloadUrl = "";
        string checksumUrl = "";

        foreach (JsonElement asset in assets.EnumerateArray())
        {
            string name =
                asset.GetProperty("name").GetString() ?? "";

            string url =
                asset.GetProperty("browser_download_url").GetString() ?? "";

            if (name.Equals("NEXORA.zip",
                StringComparison.OrdinalIgnoreCase))
            {
                downloadUrl = url;
            }

            if (name.Equals("NEXORA.zip.sha256",
                StringComparison.OrdinalIgnoreCase))
            {
                checksumUrl = url;
            }
        }

        if (string.IsNullOrWhiteSpace(downloadUrl) ||
            string.IsNullOrWhiteSpace(checksumUrl))
        {
            throw new InvalidOperationException(
                "Das Release benötigt NEXORA.zip und NEXORA.zip.sha256.");
        }

        return new ReleaseInfo
        {
            Version = version.TrimStart('v', 'V'),
            DownloadUrl = downloadUrl,
            ChecksumUrl = checksumUrl,
            ReleaseNotes = notes
        };
    }
}