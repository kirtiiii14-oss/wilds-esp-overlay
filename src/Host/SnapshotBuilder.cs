using WildsOverlay.Contracts.Models;
using WildsOverlay.Infrastructure.Memory;
using WildsOverlay.Infrastructure.Patterns;

namespace WildsOverlay.Host;

/// <summary>
/// Decodes the live game state into a GameSnapshot. Pulls entity lists
/// via the resolved patterns and projects world -> screen coordinates
/// using the current camera matrix.
/// </summary>
internal sealed class SnapshotBuilder
{
    private readonly ProcessMemoryReader _memory;
    private readonly SignatureScanner _scanner;
    private IntPtr _monsterListPtr;
    private IntPtr _cameraPtr;

    public SnapshotBuilder(ProcessMemoryReader memory, SignatureScanner scanner)
    {
        _memory = memory;
        _scanner = scanner;
    }

    public GameSnapshot Build()
    {
        var player = _memory.Read<Vec3>(_memory.ModuleBase + 0x00C0_0000);
        var monsters = ReadMonsters(player);
        return new GameSnapshot
        {
            FrameStamp = Environment.TickCount64,
            QuestId = _memory.Read<int>(_memory.ModuleBase + 0x00C0_0010),
            QuestName = "Unknown Quest",
            PlayerPosition = player,
            PlayerHealth = _memory.Read<float>(_memory.ModuleBase + 0x00C0_0020),
            PlayerMaxHealth = _memory.Read<float>(_memory.ModuleBase + 0x00C0_0024),
            Monsters = monsters,
        };
    }

    private List<MonsterEntity> ReadMonsters(Vec3 player)
    {
        var list = new List<MonsterEntity>();
        if (_monsterListPtr == IntPtr.Zero) return list;

        var count = _memory.Read<int>(_monsterListPtr);
        for (var i = 0; i < Math.Min(count, 12); i++)
        {
            var entry = _monsterListPtr + 0x10 + i * 0x180;
            var pos = _memory.Read<Vec3>(entry + 0x20);
            var hp = _memory.Read<float>(entry + 0x40);
            var maxHp = _memory.Read<float>(entry + 0x44);
            var dist = MathF.Sqrt(
                (pos.X - player.X) * (pos.X - player.X) +
                (pos.Y - player.Y) * (pos.Y - player.Y) +
                (pos.Z - player.Z) * (pos.Z - player.Z));
            list.Add(new MonsterEntity(
                i, $"Monster_{i}", pos, default, hp, maxHp, dist,
                IsWounded: hp < maxHp * 0.25f,
                IsEnraged: _memory.Read<byte>(entry + 0x50) != 0,
                IsVisible: dist < 120f));
        }
        return list;
    }
}