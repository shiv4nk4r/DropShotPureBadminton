using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace DropShot.Plugin;

/// <summary>
/// Player selection builds from CharacterMenuManager.qby, which normally returns the full roster.
/// Filter to isPlayable so hiding stock characters actually removes them from the grid.
/// </summary>
[HarmonyPatch]
internal static class CharacterMenuPlayableFilter
{
    private static MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("CharacterMenuManager")
                   ?? throw new MissingMethodException("CharacterMenuManager");
        return AccessTools.PropertyGetter(type, "qby")
               ?? throw new MissingMethodException("CharacterMenuManager.qby");
    }

    [HarmonyPostfix]
    private static void Postfix(ref object __result)
    {
        try
        {
            if (__result is not System.Collections.IEnumerable enumerable)
                return;

            var filtered = new List<CharacterInfo>();
            foreach (var item in enumerable)
            {
                if (item is CharacterInfo info && info.isPlayable)
                    filtered.Add(info);
            }

            __result = filtered;
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("Playable filter failed: " + ex.Message);
        }
    }
}
