using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace DropShot.Plugin;

[HarmonyPatch]
internal static class TeamsSelectionCanProceedPatch
{
    // Patch every plausible "can proceed" getter name across obfuscation builds.
    private static IEnumerable<MethodBase> TargetMethods()
    {
        var type = AccessTools.TypeByName("TeamsSelection");
        if (type == null)
            yield break;

        foreach (var name in new[] { "hnp", "pxf", "CanProceed", "canProceed" })
        {
            var getter = AccessTools.PropertyGetter(type, name);
            if (getter != null)
                yield return getter;
        }
    }

    [HarmonyPrefix]
    private static bool Prefix(ref bool __result)
    {
        if (!FeatureFlags.AiSpectatorEnabled)
            return true;

        __result = true;
        return false;
    }
}

[HarmonyPatch]
internal static class TeamsSelectionInitializePatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("TeamsSelection"), "Initialize")
        ?? throw new MissingMethodException("TeamsSelection.Initialize");

    [HarmonyPostfix]
    private static void Postfix(object __instance)
    {
        if (!FeatureFlags.AiSpectatorEnabled)
            return;

        try
        {
            var devices = AccessTools.Field(__instance.GetType(), "Devices")?.GetValue(__instance) as IEnumerable;
            if (devices == null)
                return;

            foreach (var device in devices)
            {
                AccessTools.Field(device.GetType(), "npu")?.SetValue(device, null);
            }

            AccessTools.Method(__instance.GetType(), "hnv")?.Invoke(__instance, null);
            DropShotPlugin.Log.LogInfo("AI spectator: cleared court device placements.");
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("AI spectator TeamsSelection init failed: " + ex.Message);
        }
    }
}

[HarmonyPatch]
internal static class TeamsSelectionSavePatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("TeamsSelection"), "Save")
        ?? throw new MissingMethodException("TeamsSelection.Save");

    [HarmonyPostfix]
    private static void Postfix()
    {
        if (!FeatureFlags.AiSpectatorEnabled)
            return;

        try
        {
            ForceAllSlotsAi();
            DropShotPlugin.Log.LogInfo("AI spectator: all court slots set to AI (no human devices).");
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("AI spectator Save patch failed: " + ex.Message);
        }
    }

    internal static void ForceAllSlotsAi()
    {
        var matchSettingsType = AccessTools.TypeByName("MatchSettings");
        var current = AccessTools.Property(matchSettingsType, "Current")?.GetValue(null)
                      ?? AccessTools.Field(matchSettingsType, "Current")?.GetValue(null);
        if (current == null)
            return;

        var ppk = AccessTools.Field(current.GetType(), "ppk")?.GetValue(current) as IEnumerable
                  ?? AccessTools.Property(current.GetType(), "ppk")?.GetValue(current) as IEnumerable;
        if (ppk == null)
            return;

        foreach (var slot in ppk)
        {
            AccessTools.Property(slot.GetType(), "PlayerId")?.SetValue(slot, null);
            AccessTools.Property(slot.GetType(), "DeviceId")?.SetValue(slot, null);
            AccessTools.Field(slot.GetType(), "PlayerId")?.SetValue(slot, null);
            AccessTools.Field(slot.GetType(), "DeviceId")?.SetValue(slot, null);
        }
    }
}

/// <summary>
/// Belt-and-suspenders: Next (jic) silently no-ops when can-proceed is false.
/// Force the team-menu → character-menu transition when spectator mode is on.
/// </summary>
[HarmonyPatch]
internal static class MainMenuNextSpectatorPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("MainMenuManager"), "jic")
        ?? throw new MissingMethodException("MainMenuManager.jic");

    [HarmonyPrefix]
    private static bool Prefix(object __instance)
    {
        if (!FeatureFlags.AiSpectatorEnabled)
            return true;

        try
        {
            var gvq = AccessTools.Method(__instance.GetType(), "gvq")?.Invoke(__instance, null) as bool?;
            if (gvq == false)
                return true;

            if (IsPanelActive(__instance, "startMenu") || IsPanelActive(__instance, "characterMenu"))
                return true;

            if (!IsPanelActive(__instance, "teamMenu"))
                return true;

            var teamMenu = AccessTools.Field(__instance.GetType(), "teamMenu")?.GetValue(__instance);
            var characterMenu = AccessTools.Field(__instance.GetType(), "characterMenu")?.GetValue(__instance);
            if (teamMenu == null || characterMenu == null)
                return true;

            var teamsSelection = AccessTools.Field(teamMenu.GetType(), "TeamsSelection")?.GetValue(teamMenu);
            AccessTools.Method(teamsSelection?.GetType(), "Save")?.Invoke(teamsSelection, null);
            TeamsSelectionSavePatch.ForceAllSlotsAi();

            AccessTools.Method(AccessTools.TypeByName("AudioManager"), "fjj")?.Invoke(null, null);
            InvokeSlide(teamMenu, "SlideLeftFadeOut");
            InvokeSlide(characterMenu, "SlideRightFadeIn");

            DropShotPlugin.Log.LogInfo("AI spectator: forced Next from controller screen → character select.");
            return false;
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("AI spectator Next bypass failed: " + ex.Message);
            return true;
        }
    }

    private static bool IsPanelActive(object menuManager, string fieldName)
    {
        var panel = AccessTools.Field(menuManager.GetType(), fieldName)?.GetValue(menuManager);
        if (panel == null)
            return false;

        var ptr = AccessTools.Property(panel.GetType(), "ptr")?.GetValue(panel)
                  ?? AccessTools.Property(panel.GetType().BaseType, "ptr")?.GetValue(panel);
        return ptr is true;
    }

    private static void InvokeSlide(object panel, string methodName)
    {
        var type = panel.GetType();
        while (type != null)
        {
            var method = AccessTools.Method(type, methodName);
            if (method != null)
            {
                method.Invoke(panel, null);
                return;
            }

            type = type.BaseType;
        }
    }
}

[HarmonyPatch]
internal static class CharacterMenuSpectatorPickerPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("CharacterMenuManager"), "Initialize")
        ?? throw new MissingMethodException("CharacterMenuManager.Initialize");

    [HarmonyPostfix]
    private static void Postfix(object __instance)
    {
        if (!FeatureFlags.AiSpectatorEnabled)
            return;

        try
        {
            var players = AccessTools.Field(__instance.GetType(), "Players")?.GetValue(__instance) as IList;
            if (players == null || players.Count == 0)
                return;

            foreach (var player in players)
            {
                var oki = AccessTools.Property(player!.GetType(), "oki")?.GetValue(player);
                if (oki != null)
                    return;
            }

            var pickerDeviceId = FindPickerDeviceId();
            if (pickerDeviceId == null)
            {
                DropShotPlugin.Log.LogWarning("AI spectator: no keyboard/gamepad to drive character picks.");
                return;
            }

            object? target = null;
            foreach (var player in players)
            {
                var pos = AccessTools.Property(player!.GetType(), "oke")?.GetValue(player)?.ToString();
                if (string.Equals(pos, "SideARight", StringComparison.OrdinalIgnoreCase))
                {
                    target = player;
                    break;
                }
            }

            target ??= players[0];
            AccessTools.Property(target!.GetType(), "oki")?.SetValue(target, pickerDeviceId);
            AccessTools.Method(__instance.GetType(), "jgo")?.Invoke(__instance, null);
            DropShotPlugin.Log.LogInfo($"AI spectator: character picker device={pickerDeviceId} (all slots remain AI).");
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("AI spectator character picker failed: " + ex.Message);
        }
    }

    private static int? FindPickerDeviceId()
    {
        try
        {
            var inputSystem = AccessTools.TypeByName("UnityEngine.InputSystem.InputSystem");
            var devices = AccessTools.Property(inputSystem, "devices")?.GetValue(null) as IEnumerable;
            if (devices == null)
                return null;

            int? gamepadId = null;
            foreach (var device in devices)
            {
                var typeName = device?.GetType().Name ?? "";
                var id = AccessTools.Property(device!.GetType(), "deviceId")?.GetValue(device) as int?;
                if (id == null)
                    continue;
                if (typeName.IndexOf("Keyboard", StringComparison.OrdinalIgnoreCase) >= 0)
                    return id;
                if (gamepadId == null && typeName.IndexOf("Gamepad", StringComparison.OrdinalIgnoreCase) >= 0)
                    gamepadId = id;
            }

            return gamepadId;
        }
        catch
        {
            return null;
        }
    }
}
