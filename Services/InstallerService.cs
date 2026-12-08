using System;
using System.IO;
using Microsoft.Win32;

namespace NexoraInstaller.Services;

public sealed class InstallerService
{
    private const string UninstallKey =
        @"Software\Microsoft\Windows\CurrentVersion\Uninstall\NEXORA";

    public void Install(
        string targetFolder,
        bool desktopShortcut,
        bool startMenuShortcut)
    {
        string source = Path.GetFullPath(AppContext.BaseDirectory);
        string target = Path.GetFullPath(targetFolder);

        if (Overlaps(source, target))
            throw new InvalidOperationException(
                "Der Installationsordner darf nicht innerhalb des Programmordners liegen oder ihn enthalten.");

        if (!Directory.Exists(source))
            throw new DirectoryNotFoundException(
                "Der Programmordner wurde nicht gefunden.");

        Directory.CreateDirectory(target);

        foreach (string file in Directory.GetFiles(
            source, "*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(source, file);
            string destination = Path.Combine(target, relative);

            Directory.CreateDirectory(
                Path.GetDirectoryName(destination)!);

            File.Copy(file, destination, true);
        }

        string exe = Path.Combine(target, "NexoraInstaller.exe");

        if (!File.Exists(exe))
            throw new FileNotFoundException(
                "NexoraInstaller.exe fehlt. Bitte zuerst veröffentlichen.");

        string desktop = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.DesktopDirectory),
            "NEXORA.lnk");

        string startMenu = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.StartMenu),
            "Programs",
            "NEXORA.lnk");

        if (desktopShortcut)
            CreateShortcut(desktop, exe);

        if (startMenuShortcut)
            CreateShortcut(startMenu, exe);

        RegisterInWindows(target, exe);
    }

    private static bool Overlaps(string a, string b)
    {
        a = Path.TrimEndingDirectorySeparator(a);
        b = Path.TrimEndingDirectorySeparator(b);

        return IsInside(a, b) || IsInside(b, a);
    }

    private static bool IsInside(string parent, string child)
    {
        return child.Equals(parent,
                   StringComparison.OrdinalIgnoreCase)
            || child.StartsWith(
                   parent + Path.DirectorySeparatorChar,
                   StringComparison.OrdinalIgnoreCase);
    }

    private static void RegisterInWindows(
        string folder, string exe)
    {
        using RegistryKey key =
            Registry.CurrentUser.CreateSubKey(UninstallKey)
            ?? throw new InvalidOperationException(
                "Windows-Deinstallationseintrag konnte nicht erstellt werden.");

        string version =
            typeof(InstallerService).Assembly
                .GetName().Version?.ToString() ?? "1.0.0";

        key.SetValue("DisplayName", "NEXORA");
        key.SetValue("Publisher", "NEXORA");
        key.SetValue("DisplayVersion", version);
        key.SetValue("InstallLocation", folder);
        key.SetValue("DisplayIcon", exe);
        key.SetValue("UninstallString", $"\"{exe}\" --uninstall");
        key.SetValue("NoModify", 1, RegistryValueKind.DWord);
        key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
    }

    private static void CreateShortcut(
        string shortcutPath, string target)
    {
        Directory.CreateDirectory(
            Path.GetDirectoryName(shortcutPath)!);

        Type shellType =
            Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InvalidOperationException(
                "Windows-Verknüpfungen sind nicht verfügbar.");

        dynamic shell = Activator.CreateInstance(shellType)!;
        dynamic shortcut = shell.CreateShortcut(shortcutPath);

        shortcut.TargetPath = target;
        shortcut.WorkingDirectory =
            Path.GetDirectoryName(target);
        shortcut.Description = "NEXORA Launcher";
        shortcut.Save();
    }
}