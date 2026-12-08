using System.Windows;
using DropShot.Core;
using Microsoft.Win32;

namespace DropShot.ModManager;

public partial class SettingsWindow : Window
{
    public AppSettings Settings { get; private set; }

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        Settings = new AppSettings
        {
            GamePath = settings.GamePath,
            CatalogUrl = settings.CatalogUrl,
            ActiveProfileId = settings.ActiveProfileId
        };
        GamePathBox.Text = Settings.GamePath;
        CatalogUrlBox.Text = Settings.CatalogUrl ?? "";
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select Pure Badminton install folder" };
        if (dialog.ShowDialog(this) == true)
            GamePathBox.Text = dialog.FolderName;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Settings.GamePath = GamePathBox.Text.Trim();
        Settings.CatalogUrl = string.IsNullOrWhiteSpace(CatalogUrlBox.Text) ? null : CatalogUrlBox.Text.Trim();
        DialogResult = true;
    }
}
