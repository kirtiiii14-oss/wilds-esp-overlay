using System.Buffers.Binary;

namespace WildsOverlay.Infrastructure.Patterns;

/// <summary>
/// AOB scanner used to locate entity lists and health pointers after
/// a game patch. Patterns are loaded from patterns/*.pat files.
/// </summary>
public sealed class SignatureScanner
{
    public sealed record Pattern(string Name, byte[] Bytes, byte[] Mask);

    private readonly byte[] _moduleData;
    private readonly IntPtr _moduleBase;

    public SignatureScanner(byte[] moduleData, IntPtr moduleBase)
    {
        _moduleData = moduleData;
        _moduleBase = moduleBase;
    }

    public static Pattern Parse(string name, string sig)
    {
        var parts = sig.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var bytes = new byte[parts.Length];
        var mask = new byte[parts.Length];
        for (var i = 0; i < parts.Length; i++)
        {
            if (parts[i] == "??") { bytes[i] = 0; mask[i] = 0; }
            else { bytes[i] = Convert.ToByte(parts[i], 16); mask[i] = 1; }
        }
        return new Pattern(name, bytes, mask);
    }

    public IntPtr Find(Pattern pattern, int startOffset = 0)
    {
        var sig = pattern.Bytes;
        var mask = pattern.Mask;
        var limit = _moduleData.Length - sig.Length;
        for (var i = startOffset; i < limit; i++)
        {
            if (!Matches(i, sig, mask)) continue;
            return _moduleBase + i;
        }
        return IntPtr.Zero;
    }

    private bool Matches(int offset, byte[] sig, byte[] mask)
    {
        for (var j = 0; j < sig.Length; j++)
            if (mask[j] == 1 && _moduleData[offset + j] != sig[j])
                return false;
        return true;
    }
}