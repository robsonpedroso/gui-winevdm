using System.Windows;
using Microsoft.Win32;
using GUiWinevdm.Models;

namespace GUiWinevdm.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _settings;

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        _settings = settings;
        WinevdmPathBox.Text = settings.WinevdmPath;
        if (settings.ViewMode == "List")
            ListRadio.IsChecked = true;
        else
            GridRadio.IsChecked = true;
    }

    private void BrowseWinevdm_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Localizar winevdm.exe",
            Filter = "winevdm.exe|winevdm.exe|otvdm.exe|otvdmw.exe|Executáveis (*.exe)|*.exe"
        };
        if (dlg.ShowDialog() == true)
            WinevdmPathBox.Text = dlg.FileName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _settings.WinevdmPath = WinevdmPathBox.Text;
        _settings.ViewMode = ListRadio.IsChecked == true ? "List" : "Grid";
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
