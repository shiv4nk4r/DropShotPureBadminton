using System.IO.Compression;
using Newtonsoft.Json;

namespace DropShot.Core;

public sealed class ModLibrary
{
    public IReadOnlyList<InstalledModInfo> GetInstalled()
    {
        DropShotPaths.EnsureCreated();
        return Directory.EnumerateDirectories(DropShotPaths.LibraryRoot)
            .Select(TryReadInstalled)
            .Where(m => m != null)
            .Cast<InstalledModInfo>()
            .OrderBy(m => m.Manifest.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public InstalledModInfo? GetInstalled(string modId) =>
        GetInstalled().FirstOrDefault(m => string.Equals(m.Manifest.Id, modId, StringComparison.OrdinalIgnoreCase));

    public InstalledModInfo InstallFromFolder(string sourceFolder, bool overwrite = true)
    {
        var manifestPath = Path.Combine(sourceFolder, "mod.json");
        if (!File.Exists(manifestPath))
            throw new FileNotFoundException("mod.json was not found in the selected folder.", manifestPath);

        var manifest = JsonConvert.DeserializeObject<ModManifest>(File.ReadAllText(manifestPath), JsonDefaults.Settings)
            ?? throw new InvalidDataException("mod.json is invalid.");
        if (string.IsNullOrWhiteSpace(manifest.Id))
            throw new InvalidDataException("mod.json is missing an id.");

        var target = Path.Combine(DropShotPaths.LibraryRoot, Sanitize(manifest.Id));
        if (Directory.Exists(target))
        {
            if (!overwrite)
                throw new InvalidOperationException($"Mod '{manifest.Id}' is already installed.");
            Directory.Delete(target, true);
        }

        CopyDirectory(sourceFolder, target);
        return TryReadInstalled(target) ?? throw new InvalidOperationException("Installed mod could not be read back.");
    }

    public InstalledModInfo InstallFromArchive(string archivePath, bool overwrite = true)
    {
        DropShotPaths.EnsureCreated();
        var temp = Path.Combine(Path.GetTempPath(), "dropshot-mod-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            ZipFile.ExtractToDirectory(archivePath, temp);
            var root = FindModRoot(temp);
            return InstallFromFolder(root, overwrite);
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, true);
        }
    }

    public void Uninstall(string modId, ProfileStore profiles)
    {
        foreach (var profile in profiles.GetAll())
        {
            if (profile.IsDefault)
                continue;
            profiles.DisableMod(profile.Id, modId);
        }

        var installed = GetInstalled(modId);
        if (installed != null && Directory.Exists(installed.InstallPath))
            Directory.Delete(installed.InstallPath, true);
    }

    public void ExportArchive(string modFolder, string destinationDsmod)
    {
        if (File.Exists(destinationDsmod))
            File.Delete(destinationDsmod);
        ZipFile.CreateFromDirectory(modFolder, destinationDsmod, CompressionLevel.Optimal, includeBaseDirectory: false);
    }

    public IReadOnlyList<PlayerPatch> LoadPlayers(InstalledModInfo mod) =>
        LoadPlayerModFile(mod).Players;

    public PlayerModFile LoadPlayerModFile(InstalledModInfo mod)
    {
        var path = Path.Combine(mod.InstallPath, "players.json");
        if (!File.Exists(path))
            return new PlayerModFile();
        return JsonConvert.DeserializeObject<PlayerModFile>(File.ReadAllText(path), JsonDefaults.Settings)
               ?? new PlayerModFile();
    }

    public IReadOnlyList<TournamentPatch> LoadTournaments(InstalledModInfo mod)
    {
        var path = Path.Combine(mod.InstallPath, "tournaments.json");
        if (!File.Exists(path))
            return Array.Empty<TournamentPatch>();
        var file = JsonConvert.DeserializeObject<TournamentModFile>(File.ReadAllText(path), JsonDefaults.Settings);
        return file?.Tournaments ?? new List<TournamentPatch>();
    }

    public (IReadOnlyList<PlayerPatch> Players, IReadOnlyList<TournamentPatch> Tournaments, bool HideDefaultPlayers)
        LoadActiveModContent(ProfileStore profiles)
    {
        var active = profiles.GetActive();
        if (active.ProfileId == DropShotPaths.DefaultProfileId)
            return (Array.Empty<PlayerPatch>(), Array.Empty<TournamentPatch>(), false);

        var profile = profiles.Get(active.ProfileId);
        var players = new List<PlayerPatch>();
        var tournaments = new List<TournamentPatch>();
        var hideDefaultPlayers = false;
        foreach (var modId in profile.EnabledModIds)
        {
            var mod = GetInstalled(modId);
            if (mod == null)
                continue;
            var playerFile = LoadPlayerModFile(mod);
            if (playerFile.HideDefaultPlayers)
                hideDefaultPlayers = true;
            players.AddRange(playerFile.Players);
            tournaments.AddRange(LoadTournaments(mod));
        }

        return (players, tournaments, hideDefaultPlayers);
    }

    private static InstalledModInfo? TryReadInstalled(string folder)
    {
        var manifestPath = Path.Combine(folder, "mod.json");
        if (!File.Exists(manifestPath))
            return null;

        try
        {
            var manifest = JsonConvert.DeserializeObject<ModManifest>(File.ReadAllText(manifestPath), JsonDefaults.Settings);
            if (manifest == null || string.IsNullOrWhiteSpace(manifest.Id))
                return null;

            return new InstalledModInfo
            {
                Manifest = manifest,
                InstallPath = folder,
                HasPlayers = File.Exists(Path.Combine(folder, "players.json")),
                HasTournaments = File.Exists(Path.Combine(folder, "tournaments.json"))
            };
        }
        catch
        {
            return null;
        }
    }

    private static string FindModRoot(string extractedRoot)
    {
        if (File.Exists(Path.Combine(extractedRoot, "mod.json")))
            return extractedRoot;

        foreach (var dir in Directory.EnumerateDirectories(extractedRoot))
        {
            if (File.Exists(Path.Combine(dir, "mod.json")))
                return dir;
        }

        throw new InvalidDataException("Archive does not contain a mod.json file.");
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var relative = file.Substring(source.TrimEnd(Path.DirectorySeparatorChar).Length)
                .TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var target = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, true);
        }
    }

    private static string Sanitize(string id)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
            id = id.Replace(c, '_');
        return id;
    }
}
