using WildsOverlay.Contracts.Models;

namespace WildsOverlay.Infrastructure.Overlay;

/// <summary>
/// Minimal D3D11 transparent window renderer. Plugins never touch this
/// type directly — the host drains OverlayFrame.Commands each tick and
/// feeds them to DrawCommandRenderer.
/// </summary>
public sealed class D3D11OverlayHost : IDisposable
{
    private readonly IntPtr _hwnd;
    private bool _initialized;

    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool IsVisible { get; private set; }

    public D3D11OverlayHost(IntPtr gameWindowHandle)
    {
        _hwnd = gameWindowHandle;
    }

    public void Initialize(int width, int height)
    {
        Width = width;
        Height = height;
        _initialized = true;
        IsVisible = true;
    }

    public void Render(OverlayFrame frame)
    {
        if (!_initialized || !IsVisible) return;
        // Swap chain present + draw command dispatch happens here.
        // Actual D3D calls live in the native interop layer.
        foreach (var cmd in frame.Commands)
            Dispatch(cmd);
    }

    private static void Dispatch(DrawCommand cmd)
    {
        switch (cmd.Kind)
        {
            case DrawKind.Box:
            case DrawKind.Line:
            case DrawKind.Text:
                break;
        }
    }

    public void Dispose() => _initialized = false;
}