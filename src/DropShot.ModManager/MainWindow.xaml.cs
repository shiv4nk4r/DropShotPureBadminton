using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DropShot.Core;
using Microsoft.Win32;

namespace DropShot.ModManager;

public partial class MainWindow : Window
{
    private readonly SettingsStore _settingsStore = new();
    private readonly ProfileStore _profiles = new();
    private readonly ModLibrary _library = new();
    private readonly CatalogService _catalog = new();
    private readonly GameInstaller _installer = new();

    private AppSettings _settings = new();
    private CatalogIndex _catalogIndex = new();
    private ObservableCollection<ProfileRow> _profileRows = new();
    private ObservableCollection<ModRow> _modRows = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        try
        {
            DropShotPaths.EnsureCreated();
            _settings = _settingsStore.Load();
            _profiles.GetAll();
            var active = _profiles.GetActive();
            ActiveProfileText.Text = active.ProfileName;
            StatusText.Text = BuildStatusText();
            FooterText.Text = $"Library: {DropShotPaths.AppDataRoot}";

            _catalogIndex = await _catalog.LoadAsync();
            SeedBundledModsIntoLibraryOnce();
            RebuildProfiles();
            RebuildMods();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private string BuildStatusText()
    {
        var gameOk = _installer.IsGamePathValid(_settings.GamePath);
        var fw = gameOk && _installer.IsFrameworkInstalled(_settings.GamePath);
        var plugin = gameOk && _installer.IsPluginInstalled(_settings.GamePath);
        var pluginVersion = plugin ? _installer.TryGetPluginVersion(_settings.GamePath) : null;
        var bundledDll = FindPluginDll();
        var bundledVersion = bundledDll == null ? null : GameInstaller.TryReadDropShotPluginVersion(bundledDll);
        string pluginLabel;
        if (!plugin)
            pluginLabel = "missing";
        else if (string.IsNullOrWhiteSpace(pluginVersion))
            pluginLabel = "installed";
        else if (!string.IsNullOrWhiteSpace(bundledVersion) &&
                 !string.Equals(pluginVersion, bundledVersion, StringComparison.Ordinal))
            pluginLabel = $"{pluginVersion} (update available: {bundledVersion})";
        else
            pluginLabel = pluginVersion;
        return $"Game: {(gameOk ? _settings.GamePath : "not found")}  |  BepInEx: {(fw ? "installed" : "missing")}  |  Plugin: {pluginLabel}";
    }

    private void SeedBundledModsIntoLibraryOnce()
    {
        // Only auto-install catalog mods on first launch. Uninstall must stick.
        var marker = Path.Combine(DropShotPaths.AppDataRoot, ".catalog-seeded");
        if (File.Exists(marker))
            return;

        foreach (var entry in _catalogIndex.Mods)
        {
            if (string.IsNullOrWhiteSpace(entry.LocalFolder) || !Directory.Exists(entry.LocalFolder))
                continue;
            if (_library.GetInstalled(entry.Id) != null)
                continue;
            try { _library.InstallFromFolder(entry.LocalFolder); }
            catch { /* ignore seed failures */ }
        }

        File.WriteAllText(marker, DateTime.UtcNow.ToString("O"));
    }

    private void RebuildProfiles()
    {
        var active = _profiles.GetActive();
        _profileRows = new ObservableCollection<ProfileRow>(
            _profiles.GetAll().Select(p => new ProfileRow
            {
                Id = p.Id,
                Name = p.Name,
                Subtitle = p.IsDefault
                    ? "Vanilla game — no mods"
                    : $"{p.EnabledModIds.Count} mod(s)" + (p.Id == active.ProfileId ? " · ACTIVE" : ""),
                IsDefault = p.IsDefault
            }));
        ProfilesList.ItemsSource = _profileRows;
        ProfilesList.SelectedItem = _profileRows.FirstOrDefault(p => p.Id == active.ProfileId)
            ?? _profileRows.FirstOrDefault();
    }

    private void RebuildMods()
    {
        var selectedProfile = GetSelectedProfile();
        var isDefaultProfile = selectedProfile == null || selectedProfile.IsDefault;
        var enabled = isDefaultProfile
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(_profiles.Get(selectedProfile!.Id).EnabledModIds, StringComparer.OrdinalIgnoreCase);

        ModsHintText.Text = isDefaultProfile
            ? "Default game cannot enable mods — create or select another profile"
            : $"Showing enable state for profile: {selectedProfile!.Name}";

        var installed = _library.GetInstalled().ToDictionary(m => m.Manifest.Id, StringComparer.OrdinalIgnoreCase);
        var rows = new Dictionary<string, ModRow>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in _catalogIndex.Mods)
        {
            installed.TryGetValue(entry.Id, out var installedMod);
            rows[entry.Id] = CreateModRow(
                entry.Id,
                installedMod?.Manifest.Name ?? entry.Name,
                installedMod?.Manifest.Version ?? entry.Version,
                installedMod?.Manifest.Author ?? entry.Author,
                installedMod?.Manifest.Description ?? entry.Description,
                installedMod != null,
                enabled.Contains(entry.Id),
                isDefaultProfile,
                entry.Version,
                installedMod?.Manifest.Version);
        }

        foreach (var mod in installed.Values)
        {
            if (rows.ContainsKey(mod.Manifest.Id))
                continue;
            rows[mod.Manifest.Id] = CreateModRow(
                mod.Manifest.Id,
                mod.Manifest.Name,
                mod.Manifest.Version,
                mod.Manifest.Author,
                mod.Manifest.Description,
                true,
                enabled.Contains(mod.Manifest.Id),
                isDefaultProfile,
                catalogVersion: null,
                installedVersion: mod.Manifest.Version);
        }

        _modRows = new ObservableCollection<ModRow>(
            rows.Values
                .OrderByDescending(m => m.IsEnabled)
                .ThenByDescending(m => m.IsInstalled)
                .ThenBy(m => m.Name));
        ModsGrid.ItemsSource = _modRows;
    }

    private static ModRow CreateModRow(
        string id,
        string name,
        string version,
        string author,
        string description,
        bool isInstalled,
        bool isEnabled,
        bool isDefaultProfile,
        string? catalogVersion,
        string? installedVersion)
    {
        var updateAvailable = isInstalled
            && !string.IsNullOrWhiteSpace(catalogVersion)
            && !string.IsNullOrWhiteSpace(installedVersion)
            && !string.Equals(catalogVersion, installedVersion, StringComparison.OrdinalIgnoreCase)
            && IsNewerVersion(catalogVersion!, installedVersion!);

        var row = new ModRow
        {
            Id = id,
            Name = name,
            Version = updateAvailable ? $"{installedVersion} → {catalogVersion}" : version,
            Author = author,
            Description = description,
            IsInstalled = isInstalled,
            IsEnabled = isEnabled && !isDefaultProfile,
            CatalogVersion = catalogVersion ?? ""
        };

        if (!isInstalled)
        {
            row.Status = "NOT INSTALLED";
            row.StatusBackground = BrushFrom("#243038");
            row.StatusForeground = BrushFrom("#9BB0BC");
            row.InstallVisibility = Visibility.Visible;
        }
        else if (updateAvailable)
        {
            row.Status = "UPDATE AVAILABLE";
            row.StatusBackground = BrushFrom("#1A3A4A");
            row.StatusForeground = BrushFrom("#7CC8FF");
            row.UpdateVisibility = Visibility.Visible;
            row.UninstallVisibility = Visibility.Visible;
            if (row.IsEnabled)
                row.DisableVisibility = isDefaultProfile ? Visibility.Collapsed : Visibility.Visible;
            else
                row.EnableVisibility = isDefaultProfile ? Visibility.Collapsed : Visibility.Visible;
        }
        else if (row.IsEnabled)
        {
            row.Status = "ENABLED";
            row.StatusBackground = BrushFrom("#1F6B45");
            row.StatusForeground = BrushFrom("#7CFFB2");
            row.DisableVisibility = isDefaultProfile ? Visibility.Collapsed : Visibility.Visible;
            row.UninstallVisibility = Visibility.Visible;
        }
        else
        {
            row.Status = "DISABLED";
            row.StatusBackground = BrushFrom("#3A2A1A");
            row.StatusForeground = BrushFrom("#FFB86B");
            row.EnableVisibility = isDefaultProfile ? Visibility.Collapsed : Visibility.Visible;
            row.UninstallVisibility = Visibility.Visible;
        }

        return row;
    }

    private static bool IsNewerVersion(string candidate, string current)
    {
        if (Version.TryParse(NormalizeVersion(candidate), out var a) &&
            Version.TryParse(NormalizeVersion(current), out var b))
            return a > b;
        return !string.Equals(candidate, current, StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeVersion(string value)
    {
        var parts = value.Trim().Split('.', StringSplitOptions.RemoveEmptyEntries).ToList();
        while (parts.Count < 3)
            parts.Add("0");
        return string.Join(".", parts.Take(4));
    }

    private static SolidColorBrush BrushFrom(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFrom(hex)!;
        brush.Freeze();
        return brush;
    }

    private ProfileRow? GetSelectedProfile() => ProfilesList.SelectedItem as ProfileRow;

    private async void Refresh_Click(object sender, RoutedEventArgs e) => await RefreshAsync();

    private void ProfilesList_SelectionChanged(object sender, SelectionChangedEventArgs e) => RebuildMods();

    private void NewProfile_Click(object sender, RoutedEventArgs e)
    {
        var name = Prompt("New profile name", "Profile 1");
        if (name == null)
            return;
        var profile = _profiles.Create(name);
        _profiles.Activate(profile.Id);
        _ = RefreshAsync();
    }

    private void ActivateProfile_Click(object sender, RoutedEventArgs e)
    {
        var row = GetSelectedProfile();
        if (row == null)
            return;
        _profiles.Activate(row.Id);
        MessageBox.Show(this,
            $"Activated '{row.Name}'. Restart Pure Badminton if it is already running.",
            "DropShot", MessageBoxButton.OK, MessageBoxImage.Information);
        _ = RefreshAsync();
    }

    private void DeleteProfile_Click(object sender, RoutedEventArgs e)
    {
        var row = GetSelectedProfile();
        if (row == null)
            return;
        if (row.IsDefault)
        {
            MessageBox.Show(this, "The default game profile cannot be deleted.", "DropShot");
            return;
        }

        if (MessageBox.Show(this, $"Delete profile '{row.Name}'?", "DropShot", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

        _profiles.Delete(row.Id);
        _ = RefreshAsync();
    }

    private void InstallMod_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ModRow row })
            return;

        try
        {
            InstallOrUpdateMod(row.Id, enableIfPossible: true);
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UpdateMod_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ModRow row })
            return;

        try
        {
            InstallOrUpdateMod(row.Id, enableIfPossible: false);
            MessageBox.Show(
                this,
                $"'{row.Name}' updated to {_library.GetInstalled(row.Id)?.Manifest.Version ?? row.CatalogVersion}.",
                "DropShot");
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void InstallOrUpdateMod(string modId, bool enableIfPossible)
    {
        var entry = _catalogIndex.Mods.FirstOrDefault(m => m.Id == modId);
        if (entry != null)
            _catalog.InstallCatalogEntry(entry, _library);
        else if (_library.GetInstalled(modId) == null)
            throw new InvalidOperationException("This mod is not in the catalog and is not installed.");

        if (!enableIfPossible)
            return;

        var profile = GetSelectedProfile();
        if (profile != null && !profile.IsDefault)
            _profiles.EnableMod(profile.Id, modId);
    }

    private void EnableMod_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ModRow row })
            return;
        var profile = GetSelectedProfile();
        if (profile == null)
            return;
        if (profile.IsDefault)
        {
            MessageBox.Show(this, "Create or select a non-default profile before enabling mods.", "DropShot");
            return;
        }

        if (_library.GetInstalled(row.Id) == null)
        {
            MessageBox.Show(this, "Install the mod first.", "DropShot");
            return;
        }

        _profiles.EnableMod(profile.Id, row.Id);
        _ = RefreshAsync();
    }

    private void DisableMod_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ModRow row })
            return;
        var profile = GetSelectedProfile();
        if (profile == null || profile.IsDefault)
            return;
        _profiles.DisableMod(profile.Id, row.Id);
        _ = RefreshAsync();
    }

    private void UninstallMod_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ModRow row })
            return;

        if (_library.GetInstalled(row.Id) == null)
            return;

        var confirm = MessageBox.Show(
            this,
            $"Uninstall '{row.Name}' from the library?\n\nIt will also be disabled on every profile.",
            "DropShot",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirm != MessageBoxResult.Yes)
            return;

        try
        {
            _library.Uninstall(row.Id, _profiles);
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ImportMod_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "DropShot mod (*.dsmod;*.zip)|*.dsmod;*.zip|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            var installed = _library.InstallFromArchive(dialog.FileName);
            var profile = GetSelectedProfile();
            if (profile != null && !profile.IsDefault)
                _profiles.EnableMod(profile.Id, installed.Manifest.Id);
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ImportFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Select mod folder containing mod.json" };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            var installed = _library.InstallFromFolder(dialog.FolderName);
            var profile = GetSelectedProfile();
            if (profile != null && !profile.IsDefault)
                _profiles.EnableMod(profile.Id, installed.Manifest.Id);
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void InstallFramework_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            EnsureFrameworkAndPlugin();
            var version = _installer.TryGetPluginVersion(_settings.GamePath) ?? "unknown";
            MessageBox.Show(this, $"BepInEx and DropShot plugin are installed.\nPlugin version: {version}", "DropShot");
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UpdatePlugin_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!_installer.IsGamePathValid(_settings.GamePath))
                throw new InvalidOperationException("Set a valid Pure Badminton path in Settings.");

            if (!_installer.IsFrameworkInstalled(_settings.GamePath))
            {
                EnsureFrameworkAndPlugin();
            }
            else
            {
                UpdatePluginOnly();
            }

            var version = _installer.TryGetPluginVersion(_settings.GamePath) ?? "unknown";
            MessageBox.Show(
                this,
                $"DropShot plugin updated to {version}.\nRestart Pure Badminton if it is already running.",
                "DropShot");
            _ = RefreshAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Play_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            EnsureFrameworkAndPlugin();
            var profile = GetSelectedProfile();
            if (profile != null)
                _profiles.Activate(profile.Id);
            _installer.LaunchGame(_settings.GamePath);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "DropShot", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var window = new SettingsWindow(_settings);
        if (window.ShowDialog() == true)
        {
            _settings = window.Settings;
            _settingsStore.Save(_settings);
            _ = RefreshAsync();
        }
    }

    private void EnsureFrameworkAndPlugin()
    {
        if (!_installer.IsGamePathValid(_settings.GamePath))
            throw new InvalidOperationException("Set a valid Pure Badminton path in Settings.");

        var frameworkRoot = FindFrameworkRoot();
        if (!_installer.IsFrameworkInstalled(_settings.GamePath))
        {
            if (frameworkRoot == null)
                throw new InvalidOperationException("Bundled BepInEx package was not found. Rebuild DropShot or place BepInEx under tools/BepInEx.");
            _installer.InstallFramework(_settings.GamePath, frameworkRoot);
        }

        UpdatePluginOnly();
    }

    private void UpdatePluginOnly()
    {
        var pluginDll = FindPluginDll();
        var coreDll = FindCoreDll();
        if (pluginDll == null)
            throw new InvalidOperationException("DropShot.Plugin.dll was not found. Build the plugin project first.");

        var bundledVersion = GameInstaller.TryReadDropShotPluginVersion(pluginDll);
        _installer.InstallPlugin(_settings.GamePath, pluginDll, coreDll);

        var installedVersion = _installer.TryGetPluginVersion(_settings.GamePath);
        if (!string.IsNullOrWhiteSpace(bundledVersion) &&
            !string.Equals(bundledVersion, installedVersion, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Plugin copy failed. Bundled {bundledVersion}, installed {installedVersion ?? "missing"}.");
        }
    }

    private static string? FindFrameworkRoot()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "framework"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "tools", "BepInEx")),
            Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "tools", "BepInEx"))
        };
        return candidates.FirstOrDefault(p => File.Exists(Path.Combine(p, "winhttp.dll")));
    }

    private static string? FindPluginDll()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "plugins", "DropShot.Plugin.dll"),
            Path.Combine(AppContext.BaseDirectory, "DropShot.Plugin.dll"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "DropShot.Plugin", "bin", "Release", "net472", "DropShot.Plugin.dll")),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "DropShot.Plugin", "bin", "Debug", "net472", "DropShot.Plugin.dll")),
            Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "src", "DropShot.Plugin", "bin", "Release", "net472", "DropShot.Plugin.dll")),
            Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "src", "DropShot.Plugin", "bin", "Debug", "net472", "DropShot.Plugin.dll"))
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    private static string? FindCoreDll()
    {
        var plugin = FindPluginDll();
        if (plugin != null)
        {
            var besidePlugin = Path.Combine(Path.GetDirectoryName(plugin)!, "DropShot.Core.dll");
            if (File.Exists(besidePlugin))
                return besidePlugin;
        }

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "plugins", "DropShot.Core.dll"),
            Path.Combine(AppContext.BaseDirectory, "DropShot.Core.dll"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "DropShot.Core", "bin", "Release", "net472", "DropShot.Core.dll")),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "DropShot.Core", "bin", "Debug", "net472", "DropShot.Core.dll")),
            Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "src", "DropShot.Core", "bin", "Release", "net472", "DropShot.Core.dll")),
            Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "src", "DropShot.Core", "bin", "Debug", "net472", "DropShot.Core.dll"))
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    private string? Prompt(string title, string defaultValue)
    {
        var dialog = new PromptWindow(title, defaultValue) { Owner = this };
        return dialog.ShowDialog() == true ? dialog.Value : null;
    }
}

public sealed class ProfileRow
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public bool IsDefault { get; set; }
}

public sealed class ModRow
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Version { get; set; } = "";
    public string Author { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public Brush StatusBackground { get; set; } = Brushes.Transparent;
    public Brush StatusForeground { get; set; } = Brushes.White;
    public bool IsInstalled { get; set; }
    public bool IsEnabled { get; set; }
    public string CatalogVersion { get; set; } = "";
    public Visibility InstallVisibility { get; set; } = Visibility.Collapsed;
    public Visibility UpdateVisibility { get; set; } = Visibility.Collapsed;
    public Visibility EnableVisibility { get; set; } = Visibility.Collapsed;
    public Visibility DisableVisibility { get; set; } = Visibility.Collapsed;
    public Visibility UninstallVisibility { get; set; } = Visibility.Collapsed;
}
