namespace NexoraInstaller.Models;

public sealed class ReleaseInfo
{
    public string Version { get; set; } = "";
    public string DownloadUrl { get; set; } = "";
    public string ChecksumUrl { get; set; } = "";
    public string ReleaseNotes { get; set; } = "";
}