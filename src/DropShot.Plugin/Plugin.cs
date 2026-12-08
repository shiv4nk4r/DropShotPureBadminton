using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DropShot.Core;
using HarmonyLib;

namespace DropShot.Plugin;

[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
public sealed class DropShotPlugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;
    internal static Harmony? Harmony { get; private set; }

    private float _bootstrapTimer;
    private bool _bootstrapped;

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo("DropShot plugin starting...");
        try
        {
            DropShotPaths.EnsureCreated();
            Harmony = new Harmony(PluginInfo.Guid);
            TryPatch(typeof(CharacterPatches), "character");
            TryPatch(typeof(TournamentPatches), "tournament");
            TryPatch(typeof(PortraitPatches), "portrait");
            TryPatch(typeof(ResourcesApiPortraitPatch), "resources-api");
            TryPatch(typeof(CharacterGridPortraitFix), "character-grid");
            TryPatch(typeof(CharacterGridLayoutScrollPatch), "character-grid-layout-scroll");
            TryPatch(typeof(CharacterGridScrollNavPatch), "character-grid-scroll");
            TryPatch(typeof(CharacterMenuPlayableFilter), "character-playable-filter");
            TryPatch(typeof(CharacterInfosRankPatch), "character-rank-ui");
            TryPatch(typeof(TeamsSelectionCanProceedPatch), "ai-spectator-teams-gate");
            TryPatch(typeof(TeamsSelectionInitializePatch), "ai-spectator-teams-init");
            TryPatch(typeof(TeamsSelectionSavePatch), "ai-spectator-teams-save");
            TryPatch(typeof(MainMenuNextSpectatorPatch), "ai-spectator-next");
            TryPatch(typeof(CharacterMenuSpectatorPickerPatch), "ai-spectator-character-picker");
            Log.LogInfo("DropShot initialization finished (v" + PluginInfo.Version + ").");
            if (FeatureFlags.AiSpectatorEnabled)
                Log.LogInfo("Feature enabled: AI vs AI Spectator.");
        }
        catch (Exception ex)
        {
            Log.LogError("DropShot failed to initialize: " + ex);
        }
    }

    private void Update()
    {
        if (_bootstrapped)
            return;

        _bootstrapTimer += UnityEngine.Time.unscaledDeltaTime;
        if (_bootstrapTimer < 3f)
            return;

        _bootstrapped = true;
        try
        {
            Log.LogInfo("Forcing character and tournament data load...");
            AccessTools.Method(typeof(oo), "fsy")?.Invoke(null, null);
            AccessTools.Method(typeof(tg), "grh")?.Invoke(null, null);
            Log.LogInfo("Forced data load complete.");
        }
        catch (Exception ex)
        {
            Log.LogError("Forced data load failed: " + ex);
        }
    }

    private static void TryPatch(Type patchClass, string label)
    {
        try
        {
            Harmony!.PatchAll(patchClass);
            Log.LogInfo($"Patched {label} hooks.");
        }
        catch (Exception ex)
        {
            Log.LogError($"Failed to patch {label} hooks: " + ex);
        }
    }
}

internal static class PluginInfo
{
    public const string Guid = "com.dropshot.purebadminton";
    public const string Name = "DropShot";
    public const string Version = "0.2.2";
}

internal static class ModRuntime
{
    private static bool _charactersApplied;
    private static bool _tournamentsApplied;

    public static void ApplyCharacters(ref CharacterInfo[] roster)
    {
        if (_charactersApplied)
            return;

        try
        {
            var profiles = new ProfileStore();
            var active = profiles.GetActive();
            DropShotPlugin.Log.LogInfo($"Active profile: {active.ProfileName} ({active.ProfileId})");
            if (active.ProfileId == DropShotPaths.DefaultProfileId)
            {
                _charactersApplied = true;
                return;
            }

            var library = new ModLibrary();
            PortraitService.Reset();
            PlayerRankingService.Reset();
            RegisterPortraitFolders(profiles, library);
            DropShotPlugin.Log.LogInfo($"Portrait folders registered: {PortraitService.FolderCount}");
            var (players, _, hideDefaultPlayers) = library.LoadActiveModContent(profiles);
            DropShotPlugin.Log.LogInfo(
                $"Loaded {players.Count} player patch(es) from active profile. hideDefaultPlayers={hideDefaultPlayers}");
            DumpCharacters(roster);
            roster = CharacterApplicator.Apply(
                roster,
                players,
                hideDefaultPlayers,
                msg => DropShotPlugin.Log.LogInfo(msg));
            _charactersApplied = true;
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogError("Failed applying character mods: " + ex);
            _charactersApplied = true;
        }
    }

    public static void ApplyTournaments(ref sv[] tournaments)
    {
        if (_tournamentsApplied)
            return;

        try
        {
            var profiles = new ProfileStore();
            var active = profiles.GetActive();
            DropShotPlugin.Log.LogInfo($"Tournament pass for profile: {active.ProfileName}");
            if (active.ProfileId == DropShotPaths.DefaultProfileId)
            {
                _tournamentsApplied = true;
                return;
            }

            var library = new ModLibrary();
            var (_, tournamentPatches, _) = library.LoadActiveModContent(profiles);
            DropShotPlugin.Log.LogInfo($"Loaded {tournamentPatches.Count} tournament patch(es) from active profile.");
            DumpTournaments(tournaments);
            tournaments = TournamentApplicator.Apply(tournaments, tournamentPatches, msg => DropShotPlugin.Log.LogInfo(msg));
            _tournamentsApplied = true;
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogError("Failed applying tournament mods: " + ex);
            _tournamentsApplied = true;
        }
    }

    private static void RegisterPortraitFolders(ProfileStore profiles, ModLibrary library)
    {
        var active = profiles.GetActive();
        if (active.ProfileId == DropShotPaths.DefaultProfileId)
            return;

        var profile = profiles.Get(active.ProfileId);
        foreach (var modId in profile.EnabledModIds)
        {
            var mod = library.GetInstalled(modId);
            if (mod == null)
                continue;
            PortraitService.AddPortraitFolder(Path.Combine(mod.InstallPath, "portraits"));
        }

        PortraitService.AddPortraitFolder(Path.Combine(DropShotPaths.AppDataRoot, "portraits"));
    }

    private static void DumpCharacters(CharacterInfo[] roster)
    {
        try
        {
            DropShotPaths.EnsureCreated();
            var path = Path.Combine(DropShotPaths.DumpsRoot, "characters-sample.json");
            if (File.Exists(path))
                return;
            var sample = roster.Take(3).Select(c => new
            {
                c.id,
                c.firstName,
                c.lastName,
                c.country,
                c.gender,
                c.height,
                c.leftHanded,
                c.isPlayable,
                c.singlePoints,
                stats = c.stats == null ? null : new
                {
                    c.stats.defense,
                    c.stats.power,
                    c.stats.precision,
                    c.stats.speed,
                    c.stats.stamina
                }
            });
            File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(sample, Newtonsoft.Json.Formatting.Indented));
        }
        catch
        {
            // ignore dump failures
        }
    }

    private static void DumpTournaments(sv[] tournaments)
    {
        try
        {
            DropShotPaths.EnsureCreated();
            var path = Path.Combine(DropShotPaths.DumpsRoot, "tournaments-sample.json");
            if (File.Exists(path))
                return;
            var sample = tournaments.Take(8).Select(t => new
            {
                t.Id,
                Series = t.Series.ToString(),
                t.Stadium,
                t.CountryCode,
                t.Week,
                t.WinPoints
            });
            File.WriteAllText(path, Newtonsoft.Json.JsonConvert.SerializeObject(sample, Newtonsoft.Json.Formatting.Indented));
        }
        catch
        {
            // ignore dump failures
        }
    }
}

[HarmonyPatch]
internal static class CharacterPatches
{
    private static readonly FieldInfo RosterField =
        AccessTools.Field(typeof(oo), "mqs")
        ?? throw new MissingFieldException(nameof(oo), "mqs");

    // Runtime IL name for the native mods/characters.json loader.
    [HarmonyPatch(typeof(oo), "ftf")]
    [HarmonyPostfix]
    private static void AfterNativeCharacterMods()
    {
        try
        {
            var roster = RosterField.GetValue(null) as CharacterInfo[];
            if (roster == null)
                return;
            ModRuntime.ApplyCharacters(ref roster);
            RosterField.SetValue(null, roster);
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogError("Character patch failed: " + ex);
        }
    }
}

[HarmonyPatch]
internal static class TournamentPatches
{
    private static readonly FieldInfo TournamentField =
        AccessTools.Field(typeof(tg), "nel")
        ?? throw new MissingFieldException(nameof(tg), "nel");

    // Runtime IL name for the Tournaments TextAsset loader (decompiler shows this as property psh).
    [HarmonyPatch(typeof(tg), "grh")]
    [HarmonyPostfix]
    private static void AfterTournamentLoad()
    {
        try
        {
            var tournaments = TournamentField.GetValue(null) as sv[];
            if (tournaments == null)
                return;
            ModRuntime.ApplyTournaments(ref tournaments);
            TournamentField.SetValue(null, tournaments);
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogError("Tournament patch failed: " + ex);
        }
    }
}
