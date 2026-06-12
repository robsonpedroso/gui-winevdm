using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GUiWinevdm.Models;
using GUiWinevdm.Services;
using GUiWinevdm.ViewModels;
using GUiWinevdm.Views;

namespace GUiWinevdm;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly LauncherService _launcher;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;
        _launcher = new LauncherService(new AppDataService(), _vm.Settings);
        ApplyViewMode();
    }

    private void ApplyViewMode()
    {
        if (_vm.IsGridMode)
        {
            GridScrollViewer.Visibility = Visibility.Visible;
            ListViewPanel.Visibility = Visibility.Collapsed;
        }
        else
        {
            GridScrollViewer.Visibility = Visibility.Collapsed;
            ListViewPanel.Visibility = Visibility.Visible;
        }
    }

    private void GridViewButton_Click(object sender, RoutedEventArgs e)
    {
        _vm.ViewMode = "Grid";
        _vm.SaveSettings();
        ApplyViewMode();
    }

    private void ListViewButton_Click(object sender, RoutedEventArgs e)
    {
        _vm.ViewMode = "List";
        _vm.SaveSettings();
        ApplyViewMode();
    }

    private void AddApp_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddAppDialog { Owner = this };
        if (dialog.ShowDialog() == true && dialog.Result is { } entry)
        {
            _vm.AddApp(entry);
            SetStatus($"'{entry.Name}' adicionado.");
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var win = new SettingsWindow(_vm.Settings) { Owner = this };
        if (win.ShowDialog() == true)
        {
            _vm.SaveSettings();
            SetStatus("Configurações salvas.");
        }
    }

    private void AppCard_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is Button btn && btn.Tag is AppEntry entry)
            LaunchEntry(entry);
    }

    private void AppListItem_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ListViewPanel.SelectedItem is AppEntry entry)
            LaunchEntry(entry);
    }

    private void LaunchEntry(AppEntry entry)
    {
        try
        {
            _launcher.Launch(entry);
            SetStatus($"Executando '{entry.Name}'...");
        }
        catch (System.Exception ex)
        {
            MessageBox.Show($"Erro ao executar:\n{ex.Message}", "Erro",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private AppEntry? GetContextMenuEntry(object sender)
    {
        if (sender is MenuItem mi)
        {
            if (mi.Tag is AppEntry e) return e;
            if (mi.DataContext is AppEntry de) return de;
            // From ListView context menu
            if (ListViewPanel.SelectedItem is AppEntry le) return le;
        }
        return null;
    }

    private void ContextMenu_Run(object sender, RoutedEventArgs e)
    {
        var entry = GetContextMenuEntry(sender);
        if (entry != null) LaunchEntry(entry);
    }

    private void ContextMenu_Properties(object sender, RoutedEventArgs e)
    {
        var entry = GetContextMenuEntry(sender);
        if (entry == null) return;
        var dialog = new AddAppDialog(entry) { Owner = this };
        if (dialog.ShowDialog() == true && dialog.Result is { } updated)
        {
            var apps = new AppDataService().LoadApps();
            var idx = apps.FindIndex(a => a.Id == updated.Id);
            if (idx >= 0) apps[idx] = updated;
            new AppDataService().SaveApps(apps);
            _vm.Reload();
            SetStatus($"'{updated.Name}' atualizado.");
        }
    }

    private void ContextMenu_Remove(object sender, RoutedEventArgs e)
    {
        var entry = GetContextMenuEntry(sender);
        if (entry == null) return;
        var r = MessageBox.Show($"Remover '{entry.Name}'?", "Confirmar",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (r == MessageBoxResult.Yes)
        {
            _vm.RemoveApp(entry);
            SetStatus($"'{entry.Name}' removido.");
        }
    }

    private void SetStatus(string text) => StatusText.Text = text;
}
