using Newtonsoft.Json;

namespace DropShot.Core;

public sealed class SettingsStore
{
    public AppSettings Load()
    {
        DropShotPaths.EnsureCreated();
        if (!File.Exists(DropShotPaths.SettingsFile))
        {
            var created = new AppSettings();
            Save(created);
            return created;
        }

        var json = File.ReadAllText(DropShotPaths.SettingsFile);
        return JsonConvert.DeserializeObject<AppSettings>(json, JsonDefaults.Settings) ?? new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        DropShotPaths.EnsureCreated();
        File.WriteAllText(DropShotPaths.SettingsFile, JsonConvert.SerializeObject(settings, JsonDefaults.Settings));
    }
}
