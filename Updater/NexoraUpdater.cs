using System;
using System.Diagnostics;
using System.IO;

namespace NexoraInstaller.Services;

public sealed class NexoraUpdater
{
    public void StartUpdate(
        string zipPath,
        string installFolder,
        string exeName)
    {
        string updaterFolder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NEXORA",
            "Updater");

        Directory.CreateDirectory(updaterFolder);

        string scriptPath = Path.Combine(
            updaterFolder, "update.ps1");

        string script = """
param(
    [string]$Zip,
    [string]$Install,
    [string]$Exe,
    [int]$ParentPid
)

$ErrorActionPreference = 'Stop'

try {
    Wait-Process -Id $ParentPid -ErrorAction SilentlyContinue

    $Stage = Join-Path $env:TEMP ('NEXORA-' + [guid]::NewGuid())
    New-Item -ItemType Directory -Path $Stage | Out-Null

    Expand-Archive -LiteralPath $Zip -DestinationPath $Stage -Force

    Get-ChildItem -LiteralPath $Stage -Force |
        Copy-Item -Destination $Install -Recurse -Force

    Remove-Item -LiteralPath $Stage -Recurse -Force
    Remove-Item -LiteralPath $Zip -Force

    Start-Process -FilePath (Join-Path $Install $Exe)
}
catch {
    Add-Content -Path (Join-Path $env:TEMP 'NEXORA-update-error.txt') -Value $_
}
""";

        File.WriteAllText(scriptPath, script);

        string Quote(string value) =>
            "\"" + value.Replace("\"", "\\\"") + "\"";

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments =
                "-NoProfile -ExecutionPolicy Bypass -File " +
                Quote(scriptPath) +
                " -Zip " + Quote(zipPath) +
                " -Install " + Quote(installFolder) +
                " -Exe " + Quote(exeName) +
                " -ParentPid " + Process.GetCurrentProcess().Id,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process.Start(startInfo);

        System.Windows.Application.Current.Shutdown();
    }
}