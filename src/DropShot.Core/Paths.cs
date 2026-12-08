namespace DropShot.Core;

public static class DropShotPaths
{
    public static string AppDataRoot =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DropShotPureBadminton");

    public static string LibraryRoot => Path.Combine(AppDataRoot, "library");
    public static string ProfilesRoot => Path.Combine(AppDataRoot, "profiles");
    public static string ActiveProfileFile => Path.Combine(AppDataRoot, "active-profile.json");
    public static string SettingsFile => Path.Combine(AppDataRoot, "settings.json");
    public static string CatalogCacheFile => Path.Combine(AppDataRoot, "catalog-cache.json");
    public static string DumpsRoot => Path.Combine(AppDataRoot, "dumps");

    public const string DefaultProfileId = "default";
    public const string DefaultProfileName = "Default game";

    public static string DefaultGamePath =>
        @"D:\SteamLibrary\steamapps\common\Pure Badminton";

    public static void EnsureCreated()
    {
        Directory.CreateDirectory(AppDataRoot);
        Directory.CreateDirectory(LibraryRoot);
        Directory.CreateDirectory(ProfilesRoot);
        Directory.CreateDirectory(DumpsRoot);
    }
}
