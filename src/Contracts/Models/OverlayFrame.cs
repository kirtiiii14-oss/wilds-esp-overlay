namespace WildsOverlay.Contracts.Models;

/// <summary>
/// Per-frame drawing surface handed to plugins. Plugins draw ESP boxes,
/// health bars, snaplines etc. through this wrapper — never directly to D3D.
/// </summary>
public sealed class OverlayFrame
{
    public int Width { get; init; }
    public int Height { get; init; }
    public double DeltaSeconds { get; init; }
    public long FrameIndex { get; init; }

    private readonly List<DrawCommand> _commands = new();
    public IReadOnlyList<DrawCommand> Commands => _commands;

    public void DrawBox(float x, float y, float w, float h, uint rgba, float thickness = 1.5f)
        => _commands.Add(DrawCommand.Box(x, y, w, h, rgba, thickness));

    public void DrawLine(float x1, float y1, float x2, float y2, uint rgba, float thickness = 1f)
        => _commands.Add(DrawCommand.Line(x1, y1, x2, y2, rgba, thickness));

    public void DrawText(float x, float y, string text, uint rgba, float size = 14f)
        => _commands.Add(DrawCommand.Text(x, y, text, rgba, size));

    public void Clear() => _commands.Clear();
}

public readonly record struct DrawCommand(
    DrawKind Kind, float X1, float Y1, float X2, float Y2,
    float W, float H, uint Color, float Thickness, string? Text, float Size)
{
    public static DrawCommand Box(float x, float y, float w, float h, uint c, float t)
        => new(DrawKind.Box, x, y, 0, 0, w, h, c, t, null, 0);
    public static DrawCommand Line(float x1, float y1, float x2, float y2, uint c, float t)
        => new(DrawKind.Line, x1, y1, x2, y2, 0, 0, c, t, null, 0);
    public static DrawCommand Text(float x, float y, string text, uint c, float size)
        => new(DrawKind.Text, x, y, 0, 0, 0, 0, c, 0, text, size);
}

public enum DrawKind { Box, Line, Text }