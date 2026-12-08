using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace NexoraInstaller.Services;

public sealed class UninstallerService
{
    private const string UninstallKey =
        @"HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\NEXORA";

    public void Uninstall(string installFolder)
    {
        string folder = Path.GetFullPath(installFolder);
        string root = Path.GetPathRoot(folder)!;

        if (folder.Equals(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "Dieser Ordner darf nicht deinstalliert werden.");

        string desktop = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.DesktopDirectory),
            "NEXORA.lnk");

        string startMenu = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.StartMenu),
            "Programs",
            "NEXORA.lnk");

        string helperFolder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NEXORA", "Uninstaller");

        Directory.CreateDirectory(helperFolder);

        string scriptPath = Path.Combine(
            helperFolder, "uninstall.ps1");

        string script = """
param(
    [string]$Install,
    [string]$Desktop,
    [string]$StartMenu,
    [int]$ParentPid
)

$ErrorActionPreference = 'SilentlyContinue'

Wait-Process -Id $ParentPid

if ($Desktop) {
    Remove-Item -LiteralPath $Desktop -Force
}

if ($StartMenu) {
    Remove-Item -LiteralPath $StartMenu -Force
}

Remove-Item -LiteralPath 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\NEXORA' -Recurse -Force

Remove-Item -LiteralPath $Install -Recurse -Force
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
                " -Install " + Quote(folder) +
                " -Desktop " + Quote(desktop) +
                " -StartMenu " + Quote(startMenu) +
                " -ParentPid " + Process.GetCurrentProcess().Id,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        Process.Start(startInfo);
        Application.Current.Shutdown();
    }
}