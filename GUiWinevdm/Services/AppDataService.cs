using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GUiWinevdm.Models;

namespace GUiWinevdm.Services;

public class AppDataService
{
    private static readonly string DataDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "GUiWinevdm");

    private static readonly string AppsFile = Path.Combine(DataDir, "apps.json");
    private static readonly string SettingsFile = Path.Combine(DataDir, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static string IconsDir => Path.Combine(DataDir, "icons");

    public AppDataService()
    {
        Directory.CreateDirectory(DataDir);
        Directory.CreateDirectory(IconsDir);
    }

    public List<AppEntry> LoadApps()
    {
        if (!File.Exists(AppsFile)) return [];
        var json = File.ReadAllText(AppsFile);
        return JsonSerializer.Deserialize<List<AppEntry>>(json) ?? [];
    }

    public void SaveApps(List<AppEntry> apps)
    {
        File.WriteAllText(AppsFile, JsonSerializer.Serialize(apps, JsonOptions));
    }

    public AppSettings LoadSettings()
    {
        if (!File.Exists(SettingsFile)) return new AppSettings();
        var json = File.ReadAllText(SettingsFile);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        File.WriteAllText(SettingsFile, JsonSerializer.Serialize(settings, JsonOptions));
    }
}
