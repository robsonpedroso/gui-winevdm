using System;
using System.Diagnostics;
using GUiWinevdm.Models;

namespace GUiWinevdm.Services;

public class LauncherService
{
    private readonly AppDataService _dataService;
    private readonly AppSettings _settings;

    public LauncherService(AppDataService dataService, AppSettings settings)
    {
        _dataService = dataService;
        _settings = settings;
    }

    public void Launch(AppEntry entry)
    {
        var args = string.IsNullOrWhiteSpace(entry.Arguments)
            ? $"\"{entry.ExePath}\""
            : $"\"{entry.ExePath}\" {entry.Arguments}";

        var psi = new ProcessStartInfo
        {
            UseShellExecute = false
        };

        if (!string.IsNullOrWhiteSpace(_settings.WinevdmPath) && System.IO.File.Exists(_settings.WinevdmPath))
        {
            psi.FileName = _settings.WinevdmPath;
            psi.Arguments = args;
        }
        else
        {
            // winevdm registrado no sistema — executa diretamente e o OS delega
            psi.FileName = entry.ExePath;
            psi.UseShellExecute = true;
        }

        Process.Start(psi);

        entry.LastRun = DateTime.Now;
        var apps = _dataService.LoadApps();
        var idx = apps.FindIndex(a => a.Id == entry.Id);
        if (idx >= 0) apps[idx] = entry;
        _dataService.SaveApps(apps);
    }
}
