using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WildsOverlay.Infrastructure.Memory;

/// <summary>
/// Thin wrapper around ReadProcessMemory for the Monster Hunter Wilds
/// process. Handles module base lookup and pointer chain resolution.
/// </summary>
public sealed class ProcessMemoryReader : IDisposable
{
    private const uint PROCESS_VM_READ = 0x0010;
    private const uint PROCESS_QUERY_INFORMATION = 0x0400;

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr hProc, IntPtr addr,
        [Out] byte[] buffer, IntPtr size, out IntPtr read);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr h);

    private IntPtr _handle;
    public int ProcessId { get; }
    public IntPtr ModuleBase { get; }

    public ProcessMemoryReader(string processName = "MonsterHunterWilds")
    {
        var proc = Process.GetProcessesByName(processName).FirstOrDefault()
            ?? throw new InvalidOperationException($"Process '{processName}' not running.");
        ProcessId = proc.Id;
        _handle = OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, false, ProcessId);
        if (_handle == IntPtr.Zero)
            throw new InvalidOperationException("OpenProcess failed (run as admin).");
        ModuleBase = proc.MainModule!.BaseAddress;
    }

    public T Read<T>(IntPtr address) where T : unmanaged
    {
        var size = Marshal.SizeOf<T>();
        var buf = new byte[size];
        if (!ReadProcessMemory(_handle, address, buf, (IntPtr)size, out _))
            return default;
        return MemoryMarshal.Read<T>(buf);
    }

    public IntPtr ResolvePointerChain(IntPtr baseAddr, params int[] offsets)
    {
        var addr = baseAddr;
        for (var i = 0; i < offsets.Length - 1; i++)
        {
            var next = Read<IntPtr>(addr + offsets[i]);
            if (next == IntPtr.Zero) return IntPtr.Zero;
            addr = next;
        }
        return addr + offsets[^1];
    }

    public void Dispose()
    {
        if (_handle != IntPtr.Zero)
        {
            CloseHandle(_handle);
            _handle = IntPtr.Zero;
        }
    }
}