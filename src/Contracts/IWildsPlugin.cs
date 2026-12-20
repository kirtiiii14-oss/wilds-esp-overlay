using WildsOverlay.Contracts.Models;

namespace WildsOverlay.Contracts;

/// <summary>
/// Contract every ESP / hack plugin implements. The host discovers, loads
/// and drives plugins purely through this interface.
/// </summary>
public interface IWildsPlugin
{
    string Id { get; }
    string DisplayName { get; }
    string Version { get; }

    /// <summary>Called once after the plugin assembly is loaded.</summary>
    void Initialize(PluginContext context);

    /// <summary>Called per frame from the overlay render loop (device thread).</summary>
    void OnFrame(OverlayFrame frame, GameSnapshot snapshot);

    /// <summary>Called before the plugin is unloaded / overlay shuts down.</summary>
    void Shutdown();
}