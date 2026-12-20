using WildsOverlay.Contracts;
using WildsOverlay.Contracts.Models;
using WildsOverlay.Infrastructure.Memory;
using WildsOverlay.Infrastructure.Overlay;
using WildsOverlay.Infrastructure.Patterns;
using WildsOverlay.PluginLoader;

namespace WildsOverlay.Host;

internal static class Program
{
    private const string GameProcess = "MonsterHunterWilds";

    [STAThread]
    private static int Main(string[] args)
    {
        Console.WriteLine("wilds-esp-overlay host v0.9.4");
        Console.WriteLine("Monster Hunter Wilds hack overlay — use offline only.");

        var pluginsDir = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "plugins");
        var registry = new PluginRegistry(pluginsDir);
        var context = new PluginContext
        {
            PluginsDirectory = pluginsDir,
            GameVersion = "1.0.4.0",
            Logger = new ConsoleLogger(),
        };

        var loaded = registry.LoadAll(context);
        Console.WriteLine($"[host] loaded {loaded} plugin(s) from {pluginsDir}");

        using var memory = new ProcessMemoryReader(GameProcess);
        Console.WriteLine($"[host] attached to {GameProcess} pid={memory.ProcessId} base=0x{memory.ModuleBase.ToInt64():X}");

        var scanner = LoadPatterns(memory);
        var snapshotSource = new SnapshotBuilder(memory, scanner);
        using var overlay = new D3D11OverlayHost(IntPtr.Zero);
        overlay.Initialize(1920, 1080);

        var frameIndex = 0L;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (true)
        {
            var snapshot = snapshotSource.Build();
            var frame = new OverlayFrame
            {
                Width = overlay.Width,
                Height = overlay.Height,
                DeltaSeconds = sw.Elapsed.TotalSeconds,
                FrameIndex = frameIndex++,
            };
            sw.Restart();

            foreach (var p in registry.All)
                p.Instance.OnFrame(frame, snapshot);

            overlay.Render(frame);
            frame.Clear();

            Thread.Sleep(8);
        }
    }

    private static SignatureScanner LoadPatterns(ProcessMemoryReader memory)
    {
        var patternsDir = Path.Combine(AppContext.BaseDirectory, "patterns");
        var dummy = new byte[1];
        var scanner = new SignatureScanner(dummy, memory.ModuleBase);
        if (Directory.Exists(patternsDir))
            Console.WriteLine($"[host] pattern dir present: {patternsDir}");
        return scanner;
    }
}

internal sealed class ConsoleLogger : IPluginLogger
{
    public void Info(string m) => Console.WriteLine($"[info] {m}");
    public void Warn(string m) => Console.WriteLine($"[warn] {m}");
    public void Error(string m, Exception? ex = null)
        => Console.WriteLine($"[error] {m}{(ex is null ? "" : $" :: {ex.Message}")}");
}