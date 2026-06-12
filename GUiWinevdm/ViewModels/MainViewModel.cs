using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using GUiWinevdm.Models;
using GUiWinevdm.Services;

namespace GUiWinevdm.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly AppDataService _dataService;
    private List<AppEntry> _allApps = [];
    private string _searchText = string.Empty;
    private string _viewMode;

    public ObservableCollection<AppEntry> Apps { get; } = [];

    public AppSettings Settings { get; private set; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            ApplyFilter();
        }
    }

    public string ViewMode
    {
        get => _viewMode;
        set
        {
            _viewMode = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsGridMode));
        }
    }

    public bool IsGridMode => ViewMode == "Grid";

    public MainViewModel()
    {
        _dataService = new AppDataService();
        Settings = _dataService.LoadSettings();
        _viewMode = Settings.ViewMode;
        Reload();
    }

    public void Reload()
    {
        _allApps = _dataService.LoadApps();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        Apps.Clear();
        var filtered = string.IsNullOrWhiteSpace(_searchText)
            ? _allApps
            : _allApps.Where(a => a.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase));

        foreach (var app in filtered.OrderBy(a => a.Name))
            Apps.Add(app);
    }

    public void AddApp(AppEntry entry)
    {
        _allApps.Add(entry);
        _dataService.SaveApps(_allApps);
        ApplyFilter();
    }

    public void RemoveApp(AppEntry entry)
    {
        _allApps.RemoveAll(a => a.Id == entry.Id);
        _dataService.SaveApps(_allApps);
        ApplyFilter();

        // Remove icon file if exists
        if (!string.IsNullOrEmpty(entry.IconPath) && System.IO.File.Exists(entry.IconPath))
            try { System.IO.File.Delete(entry.IconPath); } catch { }
    }

    public void SaveSettings()
    {
        Settings.ViewMode = _viewMode;
        _dataService.SaveSettings(Settings);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
