using System.Reflection;
using HarmonyLib;

namespace DropShot.Plugin;

/// <summary>
/// Shows BWF ranking in the player stats panel (CharacterInfos).
/// </summary>
[HarmonyPatch]
internal static class CharacterInfosRankPatch
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("CharacterInfos"), "hbr")
        ?? throw new MissingMethodException("CharacterInfos.hbr");

    [HarmonyPostfix]
    private static void Postfix(object __instance, CharacterInfo a)
    {
        try
        {
            if (a == null || string.IsNullOrEmpty(a.id))
                return;

            var rankLabel = PlayerRankingService.Format(a.id);
            if (rankLabel == null)
                return;

            var type = __instance.GetType();

            // Prefer a line under handedness; fall back to last name / height.
            if (TryAppendRank(AccessTools.Field(type, "HandednessText")?.GetValue(__instance), rankLabel, replaceSuffix: true))
                return;

            if (TrySetText(AccessTools.Field(type, "LastNameText")?.GetValue(__instance), $"{a.lastName}  ·  {rankLabel}"))
                return;

            var heightObj = AccessTools.Field(type, "HeightText")?.GetValue(__instance);
            var current = GetText(heightObj);
            if (!string.IsNullOrEmpty(current))
                TrySetText(heightObj, $"{current}  ·  {rankLabel}");
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("Ranking UI patch failed: " + ex.Message);
        }
    }

    private static bool TryAppendRank(object? textComponent, string rankLabel, bool replaceSuffix)
    {
        var current = GetText(textComponent);
        if (current == null || textComponent == null)
            return false;

        var baseText = current;
        if (replaceSuffix)
        {
            var newline = baseText.IndexOf('\n');
            if (newline >= 0)
                baseText = baseText.Substring(0, newline);
        }

        return TrySetText(textComponent, baseText + "\n" + rankLabel);
    }

    private static string? GetText(object? textComponent)
    {
        if (textComponent == null)
            return null;
        return AccessTools.Property(textComponent.GetType(), "text")?.GetValue(textComponent) as string;
    }

    private static bool TrySetText(object? textComponent, string value)
    {
        if (textComponent == null)
            return false;
        var prop = AccessTools.Property(textComponent.GetType(), "text");
        if (prop == null || !prop.CanWrite)
            return false;
        prop.SetValue(textComponent, value);
        return true;
    }
}
