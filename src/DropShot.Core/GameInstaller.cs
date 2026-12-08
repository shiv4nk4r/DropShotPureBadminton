using System.Diagnostics;

namespace DropShot.Core;

public sealed class GameInstaller
{
    public bool IsGamePathValid(string gamePath)
    {
        return File.Exists(Path.Combine(gamePath, "Pure Badminton.exe"));
    }

    public bool IsFrameworkInstalled(string gamePath)
    {
        return File.Exists(Path.Combine(gamePath, "winhttp.dll"))
            && File.Exists(Path.Combine(gamePath, "BepInEx", "core", "BepInEx.dll"));
    }

    public bool IsPluginInstalled(string gamePath)
    {
        return File.Exists(Path.Combine(gamePath, "BepInEx", "plugins", "DropShot.Plugin.dll"));
    }

    public string? TryGetPluginVersion(string gamePath)
    {
        var dll = Path.Combine(gamePath, "BepInEx", "plugins", "DropShot.Plugin.dll");
        return TryReadDropShotPluginVersion(dll);
    }

    public static string? TryReadDropShotPluginVersion(string dllPath)
    {
        if (string.IsNullOrWhiteSpace(dllPath) || !File.Exists(dllPath))
            return null;

        try
        {
            // Prefer the runtime log string we control: "... finished (v0.1.3)."
            var text = System.Text.Encoding.Unicode.GetString(File.ReadAllBytes(dllPath));
            var match = System.Text.RegularExpressions.Regex.Match(
                text,
                @"DropShot initialization finished \(v(\d+\.\d+\.\d+)\)");
            if (match.Success)
                return match.Groups[1].Value;

            // BepInPlugin("...", "...", "0.1.3") — take the last 0.x.y near the plugin guid.
            var guidIndex = text.IndexOf("com.dropshot.purebadminton", StringComparison.Ordinal);
            if (guidIndex >= 0)
            {
                var window = text.Substring(guidIndex, Math.Min(200, text.Length - guidIndex));
                match = System.Text.RegularExpressions.Regex.Match(window, @"\b(0\.\d+\.\d+)\b");
                if (match.Success)
                    return match.Groups[1].Value;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    public void InstallFramework(string gamePath, string bepinexPackageRoot)
    {
        if (!IsGamePathValid(gamePath))
            throw new InvalidOperationException("Pure Badminton.exe was not found at the selected game path.");

        CopyDirectory(bepinexPackageRoot, gamePath);
        Directory.CreateDirectory(Path.Combine(gamePath, "BepInEx", "plugins"));
        Directory.CreateDirectory(Path.Combine(gamePath, "BepInEx", "config"));
    }

    public void InstallPlugin(string gamePath, string pluginDllPath, string? coreDllPath = null)
    {
        if (!IsFrameworkInstalled(gamePath))
            throw new InvalidOperationException("Install BepInEx before installing the DropShot plugin.");

        var plugins = Path.Combine(gamePath, "BepInEx", "plugins");
        Directory.CreateDirectory(plugins);
        File.Copy(pluginDllPath, Path.Combine(plugins, "DropShot.Plugin.dll"), true);
        if (!string.IsNullOrWhiteSpace(coreDllPath) && File.Exists(coreDllPath))
            File.Copy(coreDllPath, Path.Combine(plugins, "DropShot.Core.dll"), true);

        var pluginDir = Path.GetDirectoryName(pluginDllPath)!;
        foreach (var dep in new[] { "Newtonsoft.Json.dll", "System.Net.Http.dll" })
        {
            var source = Path.Combine(pluginDir, dep);
            if (File.Exists(source))
                File.Copy(source, Path.Combine(plugins, dep), true);
        }
    }

    public void LaunchGame(string gamePath)
    {
        var exe = Path.Combine(gamePath, "Pure Badminton.exe");
        if (!File.Exists(exe))
            throw new FileNotFoundException("Pure Badminton.exe was not found.", exe);

        Process.Start(new ProcessStartInfo
        {
            FileName = exe,
            WorkingDirectory = gamePath,
            UseShellExecute = true
        });
    }

    private static void CopyDirectory(string source, string destination)
    {
        var root = source.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        foreach (var dir in Directory.EnumerateDirectories(source, "*", SearchOption.AllDirectories))
        {
            var relative = dir.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            Directory.CreateDirectory(Path.Combine(destination, relative));
        }

        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var relative = file.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            var target = Path.Combine(destination, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, true);
        }
    }
}
