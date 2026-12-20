namespace WildsOverlay.Contracts.Models;

/// <summary>
/// Snapshot of decoded game state for a single frame. Built by the
/// Infrastructure memory reader from the current pattern offsets.
/// </summary>
public sealed class GameSnapshot
{
    public long FrameStamp { get; init; }
    public int QuestId { get; init; }
    public string QuestName { get; init; } = string.Empty;
    public Vec3 PlayerPosition { get; init; }
    public float PlayerHealth { get; init; }
    public float PlayerMaxHealth { get; init; }
    public IReadOnlyList<MonsterEntity> Monsters { get; init; } = Array.Empty<MonsterEntity>();
    public IReadOnlyList<EndemicEntity> Endemics { get; init; } = Array.Empty<EndemicEntity>();
}

public readonly record struct Vec3(float X, float Y, float Z);

public sealed record MonsterEntity(
    int Index,
    string Name,
    Vec3 WorldPosition,
    Vec3 ScreenPosition,
    float Health,
    float MaxHealth,
    float Distance,
    bool IsWounded,
    bool IsEnraged,
    bool IsVisible);

public sealed record EndemicEntity(
    int Index,
    string Species,
    Vec3 ScreenPosition,
    float Distance,
    bool IsVisible);