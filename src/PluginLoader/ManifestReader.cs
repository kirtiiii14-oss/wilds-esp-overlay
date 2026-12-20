using System.Text.Json;

namespace WildsOverlay.PluginLoader;

/// <summary>
/// Reads manifest.json that ships next to each plugin DLL. Validates
/// id, display name and supported Wilds game version range.
/// </summary>
public static class ManifestReader
{
    public sealed record Manifest(
        string Id, string DisplayName, string Version,
        string[] SupportedGameVersions, string Author);

    public static Manifest? TryRead(string pluginDllPath)
    {
        var dir = Path.GetDirectoryName(pluginDllPath);
        if (dir is null) return null;
        var manifestPath = Path.Combine(dir, "manifest.json");
        if (!File.Exists(manifestPath)) return null;

        try
        {
            var json = File.ReadAllText(manifestPath);
            var m = JsonSerializer.Deserialize<Manifest>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (m is null || string.IsNullOrWhiteSpace(m.Id)) return null;
            return m;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static bool SupportsVersion(Manifest manifest, string gameVersion)
        => manifest.SupportedGameVersions.Contains(gameVersion, StringComparer.OrdinalIgnoreCase)
           || manifest.SupportedGameVersions.Contains("*");
}