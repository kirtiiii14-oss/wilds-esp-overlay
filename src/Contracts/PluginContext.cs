namespace WildsOverlay.Contracts;

/// <summary>
/// Services the host exposes to a loaded plugin. Deliberately narrow —
/// plugins cannot reach the memory reader or other plugins directly.
/// </summary>
public sealed class PluginContext
{
    public string PluginsDirectory { get; init; } = string.Empty;
    public string GameVersion { get; init; } = "unknown";
    public IPluginLogger Logger { get; init; } = NullLogger.Instance;
    public IPluginConfig Config { get; init; } = NullConfig.Instance;
    public IPluginEvents Events { get; init; } = NullEvents.Instance;
}

public interface IPluginLogger
{
    void Info(string message);
    void Warn(string message);
    void Error(string message, Exception? ex = null);
}

public interface IPluginConfig
{
    T Get<T>(string key, T fallback);
    void Set<T>(string key, T value);
}

public interface IPluginEvents
{
    event Action<int>? MonsterKilled;
    event Action<int>? QuestStarted;
    event Action? PlayerDamaged;
}

internal sealed class NullLogger : IPluginLogger
{
    public static readonly NullLogger Instance = new();
    public void Info(string m) { }
    public void Warn(string m) { }
    public void Error(string m, Exception? e = null) { }
}

internal sealed class NullConfig : IPluginConfig
{
    public static readonly NullConfig Instance = new();
    public T Get<T>(string k, T f) => f;
    public void Set<T>(string k, T v) { }
}

internal sealed class NullEvents : IPluginEvents
{
    public static readonly NullEvents Instance = new();
    public event Action<int>? MonsterKilled { add { } remove { } }
    public event Action<int>? QuestStarted { add { } remove { } }
    public event Action? PlayerDamaged { add { } remove { } }
}