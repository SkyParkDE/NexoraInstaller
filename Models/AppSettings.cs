using System;
using System.IO;
using System.Text.Json;

namespace NexoraInstaller.Models;

public sealed class AppSettings
{
    public string InstallFolder { get; set; } = "";
    public string SelectedVersion { get; set; } = "latest";
    public bool CheckUpdatesOnStartup { get; set; } = true;

    private static string SettingsPath =>
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NEXORA",
            "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            string json = File.ReadAllText(SettingsPath);

            return JsonSerializer.Deserialize<AppSettings>(json)
                ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(
            Path.GetDirectoryName(SettingsPath)!);

        string json = JsonSerializer.Serialize(
            this,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(SettingsPath, json);
    }
}