using XSharp.Engine.Parity;

namespace XSharp.Tests;

/// <summary>
/// Reference for X2 USA, stage 03, type 1/$36. The large Hunter event that
/// takes over the camera after this sequence has no gameplay owner yet.
/// </summary>
internal sealed class X2HunterWaterControl
{
    private const int InitialY = 0x2B0;
    private ushort line;
    internal static readonly X2CameraLimits Room = new(0xC00, 0xC00, 0x200, 0x200);
    internal bool Started { get; private set; }
    internal bool Finished { get; private set; }
    internal int? SurfaceY => line == 0 ? null : line;

    // $04:BE69 returns the first matching $1FD6..D8 slot. $29:D332
    // rejects its defeat bit without continuing the search.
    internal static bool Assigned(ReadOnlySpan<byte> slots)
    {
        foreach (byte value in slots)
            if ((value & 15) == 3) return (value & 0x80) == 0;
        return false;
    }

    // $29:D319 calls $00:D813 in the waiting phase only. The player flag
    // at $0A7D & $10 is set at $08:B451 and cleared at $08:B4FB.
    internal bool TryBegin(int dx, int dy, int playerY, bool shoryuken, bool seaCleared, bool assigned)
    {
        if (Started || unchecked((ushort)(dx + 64)) >= 384 || unchecked((ushort)(dy + 64)) >= 352 ||
            !seaCleared || !assigned || unchecked((ushort)playerY) >= InitialY || shoryuken)
            return false;

        Started = true;
        line = InitialY;
        return true;
    }

    // $29:D372 follows the setup update. Only the two maxima matter.
    // A late camera allows overshoot. $29:D3AA writes $1F41 alone.
    internal bool Advance(X2CameraLimits requested, X2CameraLimits effective)
    {
        if (!Started || Finished) return false;
        line = unchecked((ushort)(line + 1));
        if (line < 0x2E0 || requested.MaxX != effective.MaxX || requested.MaxY != effective.MaxY)
            return false;

        line = (ushort)(0x1000 | (line & 0xFF));
        Finished = true;
        return true;
    }
}
