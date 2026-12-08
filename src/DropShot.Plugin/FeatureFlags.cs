using DropShot.Core;

namespace DropShot.Plugin;

internal static class FeatureFlags
{
    public const string AiSpectator = "ai-spectator";
    public const string AiSpectatorModId = "dropshot-ai-spectator";

    public static bool IsEnabled(string feature)
    {
        try
        {
            var profiles = new ProfileStore();
            var active = profiles.GetActive();
            if (active.ProfileId == DropShotPaths.DefaultProfileId)
                return false;

            var profile = profiles.Get(active.ProfileId);
            var library = new ModLibrary();
            foreach (var modId in profile.EnabledModIds)
            {
                if (string.Equals(modId, AiSpectatorModId, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(feature, AiSpectator, StringComparison.OrdinalIgnoreCase))
                    return true;

                var mod = library.GetInstalled(modId);
                if (mod?.Manifest.Features == null)
                    continue;
                if (mod.Manifest.Features.Any(f => string.Equals(f, feature, StringComparison.OrdinalIgnoreCase)))
                    return true;
            }
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("FeatureFlags check failed: " + ex.Message);
        }

        return false;
    }

    public static bool AiSpectatorEnabled => IsEnabled(AiSpectator);
}
