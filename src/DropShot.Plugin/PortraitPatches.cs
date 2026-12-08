using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace DropShot.Plugin;

[HarmonyPatch]
internal static class PortraitPatches
{
    [HarmonyPatch(typeof(Resources), nameof(Resources.Load), new[] { typeof(string), typeof(Type) })]
    [HarmonyPostfix]
    private static void ResourcesLoadPostfix(string path, Type systemTypeInstance, ref UnityEngine.Object __result)
    {
        PortraitReplace.TryReplace(path, systemTypeInstance, ref __result);
    }
}

[HarmonyPatch]
internal static class ResourcesApiPortraitPatch
{
    private static MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("UnityEngine.ResourcesAPI")
                   ?? typeof(Resources).Assembly.GetType("UnityEngine.ResourcesAPI");
        return AccessTools.Method(type, "Load", new[] { typeof(string), typeof(Type) })
               ?? throw new MissingMethodException("UnityEngine.ResourcesAPI.Load");
    }

    [HarmonyPostfix]
    private static void Postfix(string path, Type systemTypeInstance, ref UnityEngine.Object __result)
    {
        PortraitReplace.TryReplace(path, systemTypeInstance, ref __result);
    }
}

internal static class PortraitReplace
{
    public static void TryReplace(string path, Type systemTypeInstance, ref UnityEngine.Object __result)
    {
        try
        {
            if (path == null || systemTypeInstance == null)
                return;
            if (!typeof(Sprite).IsAssignableFrom(systemTypeInstance))
                return;
            if (!path.StartsWith("Images/Characters/", StringComparison.Ordinal))
                return;

            var id = path.Substring("Images/Characters/".Length);
            var isModded = IsModdedId(id);

            // Stock assets: only fill when missing. Modded ids: always prefer DropShot portraits.
            if (__result != null && !isModded)
                return;

            var replacement = PortraitService.Resolve(id);
            if (replacement != null)
                __result = replacement;
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("Portrait Resources patch failed: " + ex.Message);
        }
    }

    internal static bool IsModdedId(string id) =>
        id.StartsWith("bwf_", StringComparison.OrdinalIgnoreCase) ||
        id.StartsWith("ds_", StringComparison.OrdinalIgnoreCase);
}

[HarmonyPatch]
internal static class CharacterGridPortraitFix
{
    private static MethodBase TargetMethod() =>
        AccessTools.Method(AccessTools.TypeByName("CharacterMenuManager"), "Initialize")
        ?? throw new MissingMethodException("CharacterMenuManager.Initialize");

    [HarmonyPostfix]
    private static void Postfix(object __instance)
    {
        try
        {
            ApplyToGrid(__instance);
            if (__instance is MonoBehaviour mb)
                mb.StartCoroutine(SetupScrollAndPortraits(mb, __instance));
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogError("Character grid portrait fix failed: " + ex);
        }
    }

    private static IEnumerator SetupScrollAndPortraits(MonoBehaviour host, object instance)
    {
        // Wait until RectTransforms have real sizes — wrapping at width=0 hides the grid.
        yield return CharacterGridScroll.EnsureScrollableWhenReady(instance);
        try
        {
            ApplyToGrid(instance);
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogError("Character grid portrait fix (delayed) failed: " + ex);
        }
    }

    private static void ApplyToGrid(object instance)
    {
        var gridObj = AccessTools.Field(instance.GetType(), "CharactersGrid")?.GetValue(instance);
        if (gridObj is not Component grid)
        {
            DropShotPlugin.Log.LogWarning("Character grid not found for portrait fix.");
            return;
        }

        var imageType = AccessTools.TypeByName("UnityEngine.UI.Image");
        var spriteProp = imageType == null ? null : AccessTools.Property(imageType, "sprite");
        var fixedCount = 0;
        var missing = 0;

        foreach (Transform child in grid.transform)
        {
            if (!child.name.StartsWith("Character ", StringComparison.Ordinal))
                continue;

            var id = child.name.Substring("Character ".Length);
            var imageTransform = child.Find("Image");
            if (imageTransform == null || imageType == null || spriteProp == null)
                continue;

            var image = imageTransform.GetComponent(imageType);
            if (image == null)
                continue;

            var current = spriteProp.GetValue(image, null) as Sprite;
            if (current != null && !PortraitReplace.IsModdedId(id))
                continue;

            // Always refresh modded tiles — they may currently hold a white/null sprite.
            if (PortraitReplace.IsModdedId(id) || current == null)
            {
                var replacement = PortraitService.Resolve(id);
                if (replacement == null)
                {
                    if (PortraitReplace.IsModdedId(id))
                    {
                        missing++;
                        DropShotPlugin.Log.LogWarning($"No portrait available for {id}");
                    }
                    continue;
                }

                spriteProp.SetValue(image, replacement, null);
                fixedCount++;
            }
        }

        DropShotPlugin.Log.LogInfo($"Character grid portraits fixed={fixedCount}, stillMissing={missing}");
    }
}
