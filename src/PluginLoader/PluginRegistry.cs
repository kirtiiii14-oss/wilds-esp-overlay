using System.Reflection;
using System.Runtime.Loader;
using WildsOverlay.Contracts;

namespace WildsOverlay.PluginLoader;

/// <summary>
/// Discovers plugin assemblies in the plugins folder, reads their
/// manifest.json, and keeps a live registry of loaded IWildsPlugin instances.
/// </summary>
public sealed class PluginRegistry
{
    private readonly Dictionary<string, LoadedPlugin> _plugins = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _pluginsDir;

    public sealed record LoadedPlugin(
        string Id, string DisplayName, string Version,
        IWildsPlugin Instance, Assembly Assembly, string Path);

    public IReadOnlyCollection<LoadedPlugin> All => _plugins.Values;

    public PluginRegistry(string pluginsDir) => _pluginsDir = pluginsDir;

    public int LoadAll(PluginContext context)
    {
        if (!Directory.Exists(_pluginsDir)) return 0;
        var count = 0;
        foreach (var dll in Directory.EnumerateFiles(_pluginsDir, "Plugin.*.dll"))
        {
            if (TryLoad(dll, context)) count++;
        }
        return count;
    }

    private bool TryLoad(string dllPath, PluginContext context)
    {
        try
        {
            var alc = new AssemblyLoadContext(Path.GetFileNameWithoutExtension(dllPath), isCollectible: true);
            var asm = alc.LoadFromAssemblyPath(Path.GetFullPath(dllPath));
            var pluginType = asm.GetTypes()
                .FirstOrDefault(t => typeof(IWildsPlugin).IsAssignableFrom(t) && !t.IsInterface);
            if (pluginType is null) return false;

            var instance = (IWildsPlugin)Activator.CreateInstance(pluginType)!;
            instance.Initialize(context);
            _plugins[instance.Id] = new LoadedPlugin(
                instance.Id, instance.DisplayName, instance.Version, instance, asm, dllPath);
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[loader] failed to load {dllPath}: {ex.Message}");
            return false;
        }
    }

    public void UnloadAll()
    {
        foreach (var p in _plugins.Values)
            p.Instance.Shutdown();
        _plugins.Clear();
    }
}