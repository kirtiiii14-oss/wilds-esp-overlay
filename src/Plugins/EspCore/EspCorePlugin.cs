using WildsOverlay.Contracts;
using WildsOverlay.Contracts.Models;

namespace WildsOverlay.Plugins.EspCore;

/// <summary>
/// Core ESP: draws bounding boxes, health bars and snaplines for every
/// monster in the current quest. Enraged monsters get a red box; wounded
/// ones get a dashed health bar.
/// </summary>
public sealed class EspCorePlugin : IWildsPlugin
{
    public string Id => "esp.core";
    public string DisplayName => "Monster ESP Core";
    public string Version => "0.9.4";

    private IPluginLogger _log = NullLogger.Instance;
    private bool _showSnaplines = true;
    private bool _showHealthBars = true;
    private bool _showNames = true;

    public void Initialize(PluginContext context)
    {
        _log = context.Logger;
        _showSnaplines = context.Config.Get("esp.snaplines", true);
        _showHealthBars = context.Config.Get("esp.healthbars", true);
        _showNames = context.Config.Get("esp.names", true);
        _log.Info($"{DisplayName} v{Version} initialized for game {context.GameVersion}");
    }

    public void OnFrame(OverlayFrame frame, GameSnapshot snapshot)
    {
        foreach (var m in snapshot.Monsters)
        {
            if (!m.IsVisible) continue;

            var boxColor = m.IsEnraged ? 0xFF2222FFu : 0x22FF22FFu;
            frame.DrawBox(m.ScreenPosition.X - 30, m.ScreenPosition.Y - 60, 60, 120, boxColor, 1.5f);

            if (_showHealthBars && m.MaxHealth > 0)
            {
                var pct = Math.Clamp(m.Health / m.MaxHealth, 0f, 1f);
                frame.DrawBox(m.ScreenPosition.X - 30, m.ScreenPosition.Y - 70, 60 * pct, 4,
                    0x00FF00FFu, 1f);
                if (m.IsWounded)
                    frame.DrawText(m.ScreenPosition.X - 30, m.ScreenPosition.Y - 88,
                        "WOUNDED", 0xFFAA00FFu, 12f);
            }

            if (_showNames)
                frame.DrawText(m.ScreenPosition.X - 30, m.ScreenPosition.Y + 62,
                    $"{m.Name} [{m.Distance:F0}m]", 0xFFFFFFFFu, 12f);

            if (_showSnaplines)
                frame.DrawLine(frame.Width / 2f, frame.Height - 1,
                    m.ScreenPosition.X, m.ScreenPosition.Y, boxColor, 1f);
        }
    }

    public void Shutdown() => _log.Info($"{DisplayName} shutdown");
}