using System.IO;
using System.Windows;
using Microsoft.Win32;
using GUiWinevdm.Models;
using GUiWinevdm.Services;

namespace GUiWinevdm.Views;

public partial class AddAppDialog : Window
{
    private readonly bool _isEdit;
    private readonly string _originalId;
    public AppEntry? Result { get; private set; }

    public AddAppDialog()
    {
        InitializeComponent();
        _isEdit = false;
        _originalId = string.Empty;
        OkButton.Content = "Adicionar";
    }

    public AddAppDialog(AppEntry existing) : this()
    {
        _isEdit = true;
        _originalId = existing.Id;
        ExePathBox.Text = existing.ExePath;
        NameBox.Text = existing.Name;
        ArgsBox.Text = existing.Arguments;
        OkButton.Content = "Salvar";
        Title = "Propriedades";
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "Selecionar programa",
            Filter = "Programas (*.exe;*.com)|*.exe;*.com|Todos (*.*)|*.*"
        };
        if (dlg.ShowDialog() != true) return;

        ExePathBox.Text = dlg.FileName;
        if (string.IsNullOrWhiteSpace(NameBox.Text))
            NameBox.Text = Path.GetFileNameWithoutExtension(dlg.FileName);
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ExePathBox.Text))
        {
            MessageBox.Show("Selecione o arquivo executável.", "Atenção",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            MessageBox.Show("Informe o nome do programa.", "Atenção",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var id = _isEdit ? _originalId : System.Guid.NewGuid().ToString();
        var extractor = new IconExtractorService();
        var iconPath = extractor.Extract(ExePathBox.Text, id) ?? string.Empty;

        Result = new AppEntry
        {
            Id = id,
            Name = NameBox.Text.Trim(),
            ExePath = ExePathBox.Text,
            IconPath = iconPath,
            Arguments = ArgsBox.Text.Trim()
        };

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
