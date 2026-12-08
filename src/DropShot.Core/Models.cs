using Newtonsoft.Json;

namespace DropShot.Core;

public sealed class AppSettings
{
    public string GamePath { get; set; } = DropShotPaths.DefaultGamePath;
    public string? CatalogUrl { get; set; }
    public string ActiveProfileId { get; set; } = DropShotPaths.DefaultProfileId;
}

public sealed class ActiveProfileState
{
    public string ProfileId { get; set; } = DropShotPaths.DefaultProfileId;
    public string ProfileName { get; set; } = DropShotPaths.DefaultProfileName;
    public DateTimeOffset ActivatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ProfileDefinition
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "Profile";
    public bool IsDefault { get; set; }
    public List<string> EnabledModIds { get; set; } = new();
}

public sealed class ModManifest
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Version { get; set; } = "1.0.0";
    public string Author { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Tags { get; set; } = new();
    /// <summary>Plugin feature flags, e.g. "ai-spectator".</summary>
    public List<string> Features { get; set; } = new();
    public string? DownloadUrl { get; set; }
}

public sealed class CatalogIndex
{
    public string Name { get; set; } = "DropShot Catalog";
    public string Version { get; set; } = "1.0.0";
    public List<CatalogEntry> Mods { get; set; } = new();
}

public sealed class CatalogEntry
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Version { get; set; } = "1.0.0";
    public string Author { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Tags { get; set; } = new();
    public List<string> Features { get; set; } = new();
    public string? LocalFolder { get; set; }
    public string? DownloadUrl { get; set; }
}

public sealed class PlayerModFile
{
    /// <summary>
    /// When true, stock/original playable characters are set to isPlayable=false
    /// so only this mod's players appear in Player selection.
    /// </summary>
    public bool HideDefaultPlayers { get; set; }

    public List<PlayerPatch> Players { get; set; } = new();
}

public sealed class PlayerPatch
{
    public string Id { get; set; } = "";
    public bool CreateIfMissing { get; set; }
    public string? CloneFromId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool? LastNameFirst { get; set; }
    public string? Country { get; set; }
    public string? Gender { get; set; }
    public int? Height { get; set; }
    public bool? LeftHanded { get; set; }
    public int? SkinTintId { get; set; }
    public string? Haircut { get; set; }
    public string? BeardType { get; set; }
    public string? EyesColor { get; set; }
    public int? EyebrowsId { get; set; }
    public int? SinglePoints { get; set; }
    public int? ServeReceiveId { get; set; }
    public bool? IsPlayable { get; set; }
    /// <summary>BWF world ranking position (1 = #1).</summary>
    public int? Ranking { get; set; }
    public PlayerStatsPatch? Stats { get; set; }
}

public sealed class PlayerStatsPatch
{
    public float? Defense { get; set; }
    public float? Power { get; set; }
    public float? Precision { get; set; }
    public float? Speed { get; set; }
    public float? Stamina { get; set; }
}

public sealed class TournamentModFile
{
    public List<TournamentPatch> Tournaments { get; set; } = new();
}

public sealed class TournamentPatch
{
    public string Id { get; set; } = "";
    public string? Series { get; set; }
    public string? Stadium { get; set; }
    public string? CountryCode { get; set; }
    public int? Week { get; set; }
    public int[]? WinPoints { get; set; }
}

public sealed class InstalledModInfo
{
    public ModManifest Manifest { get; set; } = new();
    public string InstallPath { get; set; } = "";
    public bool HasPlayers { get; set; }
    public bool HasTournaments { get; set; }
}

public static class JsonDefaults
{
    public static readonly JsonSerializerSettings Settings = new()
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore,
        MissingMemberHandling = MissingMemberHandling.Ignore,
        ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
    };
}
