using System.Collections.Concurrent;
using System.Reflection;
using UnityEngine;

namespace DropShot.Plugin;

internal static class PortraitService
{
    private static readonly ConcurrentDictionary<string, string> AppearanceDonors = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, Sprite> Cache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly List<string> PortraitFolders = new();
    private static MethodInfo? _loadImage;

    public static void Reset()
    {
        AppearanceDonors.Clear();
        foreach (var sprite in Cache.Values)
        {
            if (sprite == null)
                continue;
            if (sprite.texture != null)
                UnityEngine.Object.Destroy(sprite.texture);
            UnityEngine.Object.Destroy(sprite);
        }
        Cache.Clear();
        PortraitFolders.Clear();
    }

    public static void RegisterDonor(string characterId, string donorCharacterId)
    {
        if (string.IsNullOrWhiteSpace(characterId) || string.IsNullOrWhiteSpace(donorCharacterId))
            return;
        AppearanceDonors[characterId] = donorCharacterId;
    }

    public static int FolderCount => PortraitFolders.Count;

    public static void AddPortraitFolder(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            DropShotPlugin.Log.LogWarning($"Portrait folder missing: {folder}");
            return;
        }

        if (!PortraitFolders.Contains(folder, StringComparer.OrdinalIgnoreCase))
        {
            PortraitFolders.Add(folder);
            DropShotPlugin.Log.LogInfo($"Portrait folder added: {folder}");
        }
    }

    public static Sprite? Resolve(string characterId)
    {
        if (string.IsNullOrWhiteSpace(characterId))
            return null;

        if (Cache.TryGetValue(characterId, out var cached) && cached != null)
            return cached;

        var custom = TryLoadCustomPortrait(characterId);
        if (custom != null)
        {
            Cache[characterId] = custom;
            return custom;
        }

        if (AppearanceDonors.TryGetValue(characterId, out var donorId))
        {
            var donorSprite = Resources.Load<Sprite>("Images/Characters/" + donorId);
            if (donorSprite != null)
            {
                Cache[characterId] = donorSprite;
                return donorSprite;
            }
        }

        return null;
    }

    private static Sprite? TryLoadCustomPortrait(string characterId)
    {
        foreach (var folder in PortraitFolders)
        {
            foreach (var ext in new[] { ".png", ".jpg", ".jpeg" })
            {
                var path = Path.Combine(folder, characterId + ext);
                if (!File.Exists(path))
                    continue;
                try
                {
                    var bytes = File.ReadAllBytes(path);
                    var tex = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false);
                    if (!TryLoadImage(tex, bytes))
                    {
                        UnityEngine.Object.Destroy(tex);
                        continue;
                    }
                    tex.name = "DropShotPortrait_" + characterId;
                    var sprite = Sprite.Create(
                        tex,
                        new Rect(0, 0, tex.width, tex.height),
                        new Vector2(0.5f, 0.5f),
                        100f);
                    sprite.name = characterId;
                    DropShotPlugin.Log.LogInfo($"Loaded custom portrait for {characterId} from {path}");
                    return sprite;
                }
                catch (Exception ex)
                {
                    DropShotPlugin.Log.LogWarning($"Failed loading portrait {path}: {ex.Message}");
                }
            }
        }

        return null;
    }

    private static bool TryLoadImage(Texture2D texture, byte[] bytes)
    {
        try
        {
            _loadImage ??= AccessToolsLoadImage();
            if (_loadImage == null)
            {
                DropShotPlugin.Log.LogError("UnityEngine.ImageConversion.LoadImage not found — cannot decode portrait PNGs.");
                return false;
            }

            var result = _loadImage.Invoke(null, new object[] { texture, bytes, false });
            return result is true;
        }
        catch (Exception ex)
        {
            DropShotPlugin.Log.LogWarning("LoadImage failed: " + ex.Message);
            return false;
        }
    }

    private static MethodInfo? AccessToolsLoadImage()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type? type = null;
            try
            {
                type = asm.GetType("UnityEngine.ImageConversion")
                       ?? asm.GetTypes().FirstOrDefault(t => t.Name == "ImageConversion");
            }
            catch
            {
                // ReflectionTypeLoadException on some assemblies — ignore.
            }

            var method = type?.GetMethod(
                "LoadImage",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(Texture2D), typeof(byte[]), typeof(bool) },
                null);
            if (method != null)
                return method;
        }

        return Type.GetType("UnityEngine.ImageConversion, UnityEngine.ImageConversionModule")
            ?.GetMethod(
                "LoadImage",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(Texture2D), typeof(byte[]), typeof(bool) },
                null);
    }
}
