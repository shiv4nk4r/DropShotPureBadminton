using Newtonsoft.Json;

namespace DropShot.Core;

public sealed class ProfileStore
{
    public IReadOnlyList<ProfileDefinition> GetAll()
    {
        DropShotPaths.EnsureCreated();
        EnsureDefaultProfile();

        var profiles = Directory.EnumerateFiles(DropShotPaths.ProfilesRoot, "*.json")
            .Select(LoadFile)
            .Where(p => p != null)
            .Cast<ProfileDefinition>()
            .OrderByDescending(p => p.IsDefault)
            .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return profiles;
    }

    public ProfileDefinition Get(string id)
    {
        EnsureDefaultProfile();
        var path = ProfilePath(id);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Profile '{id}' was not found.", path);
        return LoadFile(path) ?? throw new InvalidDataException($"Profile '{id}' is invalid.");
    }

    public ProfileDefinition Create(string name)
    {
        var profile = new ProfileDefinition
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 12),
            Name = string.IsNullOrWhiteSpace(name) ? "Profile" : name.Trim(),
            IsDefault = false
        };
        Save(profile);
        return profile;
    }

    public void Save(ProfileDefinition profile)
    {
        DropShotPaths.EnsureCreated();
        File.WriteAllText(ProfilePath(profile.Id), JsonConvert.SerializeObject(profile, JsonDefaults.Settings));
    }

    public void Delete(string id)
    {
        if (id == DropShotPaths.DefaultProfileId)
            throw new InvalidOperationException("The default game profile cannot be deleted.");

        var path = ProfilePath(id);
        if (File.Exists(path))
            File.Delete(path);

        var active = GetActive();
        if (active.ProfileId == id)
            Activate(DropShotPaths.DefaultProfileId);
    }

    public ActiveProfileState GetActive()
    {
        DropShotPaths.EnsureCreated();
        EnsureDefaultProfile();
        if (!File.Exists(DropShotPaths.ActiveProfileFile))
        {
            var state = new ActiveProfileState();
            File.WriteAllText(DropShotPaths.ActiveProfileFile, JsonConvert.SerializeObject(state, JsonDefaults.Settings));
            return state;
        }

        var json = File.ReadAllText(DropShotPaths.ActiveProfileFile);
        return JsonConvert.DeserializeObject<ActiveProfileState>(json, JsonDefaults.Settings) ?? new ActiveProfileState();
    }

    public ActiveProfileState Activate(string profileId)
    {
        var profile = Get(profileId);
        var state = new ActiveProfileState
        {
            ProfileId = profile.Id,
            ProfileName = profile.Name,
            ActivatedAt = DateTimeOffset.UtcNow
        };
        File.WriteAllText(DropShotPaths.ActiveProfileFile, JsonConvert.SerializeObject(state, JsonDefaults.Settings));

        var settings = new SettingsStore().Load();
        settings.ActiveProfileId = profile.Id;
        new SettingsStore().Save(settings);
        return state;
    }

    public void EnableMod(string profileId, string modId)
    {
        if (profileId == DropShotPaths.DefaultProfileId)
            throw new InvalidOperationException("Mods cannot be enabled on the default game profile. Create or select another profile first.");

        var profile = Get(profileId);
        if (!profile.EnabledModIds.Contains(modId, StringComparer.OrdinalIgnoreCase))
        {
            profile.EnabledModIds.Add(modId);
            Save(profile);
        }
    }

    public void DisableMod(string profileId, string modId)
    {
        if (profileId == DropShotPaths.DefaultProfileId)
            return;

        var profile = Get(profileId);
        profile.EnabledModIds.RemoveAll(id => string.Equals(id, modId, StringComparison.OrdinalIgnoreCase));
        Save(profile);
    }

    private void EnsureDefaultProfile()
    {
        var path = ProfilePath(DropShotPaths.DefaultProfileId);
        if (File.Exists(path))
            return;

        Save(new ProfileDefinition
        {
            Id = DropShotPaths.DefaultProfileId,
            Name = DropShotPaths.DefaultProfileName,
            IsDefault = true,
            EnabledModIds = new List<string>()
        });
    }

    private static string ProfilePath(string id) => Path.Combine(DropShotPaths.ProfilesRoot, id + ".json");

    private static ProfileDefinition? LoadFile(string path)
    {
        try
        {
            return JsonConvert.DeserializeObject<ProfileDefinition>(File.ReadAllText(path), JsonDefaults.Settings);
        }
        catch
        {
            return null;
        }
    }
}
