using System;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using NexoraInstaller.Models;

namespace NexoraInstaller.Services;

public sealed class UpdateService
{
    private readonly GitHubReleaseService _github = new();
    private readonly NexoraUpdater _updater = new();

    private static readonly HttpClient Client = new();

    public async Task<bool> CheckAndInstallUpdateAsync(
        string currentVersion,
        string installFolder,
        string exeName)
    {
        ReleaseInfo release =
            await _github.GetLatestReleaseAsync();

        if (!Version.TryParse(currentVersion, out Version? current) ||
            !Version.TryParse(release.Version, out Version? latest))
        {
            throw new InvalidOperationException(
                "Die Versionsnummer ist ungültig.");
        }

        if (latest <= current)
            return false;

        string updateFolder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NEXORA", "Updates");

        Directory.CreateDirectory(updateFolder);

        string zipPath = Path.Combine(
            updateFolder, "NEXORA.zip");

        byte[] zipBytes =
            await Client.GetByteArrayAsync(release.DownloadUrl);

        await File.WriteAllBytesAsync(zipPath, zipBytes);

        string checksum =
            await Client.GetStringAsync(release.ChecksumUrl);

        string expectedHash =
            checksum.Trim().Split(
                new[] { ' ', '\t', '\r', '\n', '*' },
                StringSplitOptions.RemoveEmptyEntries)[0];

        string actualHash =
            Convert.ToHexString(
                await SHA256.HashDataAsync(
                    File.OpenRead(zipPath)));

        if (!actualHash.Equals(
            expectedHash,
            StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(zipPath);

            throw new InvalidOperationException(
                "Die Update-Prüfsumme stimmt nicht überein. Das Update wurde abgebrochen.");
        }

        _updater.StartUpdate(
            zipPath,
            installFolder,
            exeName);

        return true;
    }
}