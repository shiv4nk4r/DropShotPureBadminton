using System.Net.Http;
using Newtonsoft.Json;

namespace DropShot.Core;

public sealed class CatalogService
{
    private readonly SettingsStore _settings = new();

    public CatalogIndex LoadBundled(string? bundledCatalogPath = null)
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(bundledCatalogPath))
            candidates.Add(bundledCatalogPath!);

        candidates.Add(Path.Combine(AppContext.BaseDirectory, "catalog", "index.json"));
        candidates.Add(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "catalog", "index.json")));
        candidates.Add(Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, "catalog", "index.json")));

        foreach (var path in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(path))
                continue;
            var index = JsonConvert.DeserializeObject<CatalogIndex>(File.ReadAllText(path), JsonDefaults.Settings);
            if (index != null)
            {
                ResolveLocalFolders(index, Path.GetDirectoryName(path)!);
                return index;
            }
        }

        return new CatalogIndex();
    }

    public async Task<CatalogIndex> LoadAsync(string? bundledCatalogPath = null, CancellationToken cancellationToken = default)
    {
        var bundled = LoadBundled(bundledCatalogPath);
        var settings = _settings.Load();
        if (string.IsNullOrWhiteSpace(settings.CatalogUrl))
            return bundled;

        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            using var response = await http.GetAsync(settings.CatalogUrl, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var remote = JsonConvert.DeserializeObject<CatalogIndex>(json, JsonDefaults.Settings);
            if (remote == null)
                return bundled;

            DropShotPaths.EnsureCreated();
            File.WriteAllText(DropShotPaths.CatalogCacheFile, json);
            return Merge(bundled, remote);
        }
        catch
        {
            if (File.Exists(DropShotPaths.CatalogCacheFile))
            {
                var cached = JsonConvert.DeserializeObject<CatalogIndex>(
                    File.ReadAllText(DropShotPaths.CatalogCacheFile), JsonDefaults.Settings);
                if (cached != null)
                    return Merge(bundled, cached);
            }

            return bundled;
        }
    }

    public InstalledModInfo InstallCatalogEntry(CatalogEntry entry, ModLibrary library)
    {
        if (!string.IsNullOrWhiteSpace(entry.LocalFolder) && Directory.Exists(entry.LocalFolder))
            return library.InstallFromFolder(entry.LocalFolder!);

        if (!string.IsNullOrWhiteSpace(entry.DownloadUrl))
        {
            var temp = Path.Combine(Path.GetTempPath(), entry.Id + "-" + Guid.NewGuid().ToString("N") + ".dsmod");
            using (var http = new HttpClient())
            using (var stream = http.GetStreamAsync(entry.DownloadUrl).GetAwaiter().GetResult())
            using (var file = File.Create(temp))
                stream.CopyTo(file);

            try
            {
                return library.InstallFromArchive(temp);
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
        }

        throw new InvalidOperationException($"Catalog entry '{entry.Id}' has no local folder or download URL.");
    }

    private static void ResolveLocalFolders(CatalogIndex index, string catalogDir)
    {
        foreach (var entry in index.Mods)
        {
            if (string.IsNullOrWhiteSpace(entry.LocalFolder))
                continue;
            if (!Path.IsPathRooted(entry.LocalFolder))
                entry.LocalFolder = Path.GetFullPath(Path.Combine(catalogDir, entry.LocalFolder));
        }
    }

    private static CatalogIndex Merge(CatalogIndex local, CatalogIndex remote)
    {
        var map = new Dictionary<string, CatalogEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in local.Mods)
            map[entry.Id] = entry;
        foreach (var entry in remote.Mods)
            map[entry.Id] = entry;

        return new CatalogIndex
        {
            Name = remote.Name ?? local.Name,
            Version = remote.Version ?? local.Version,
            Mods = map.Values.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToList()
        };
    }
}
