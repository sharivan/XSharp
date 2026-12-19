using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X1;

public readonly record struct X1MissileMapWrite(Vector Position, int Map);

/// <summary>Event46 at87:BC8B. An invisible map receiver; the host owns damage,
/// prepared map references, sound/visual allocation and the presentation tremor.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1MissileControl
{
    private Vector firstStrip;
    private int strips;
    private bool blank, requested;
    private byte delay;
    private int[] evenColumn, oddColumn, blankColumn;
    public Vector Origin { get; private set; }
    public bool Alive { get; private set; }
    public byte Phase { get; private set; }
    public int RemovedStrips { get; private set; }

    public void Initialize(Vector origin, Vector stripOffset, int stripCount, bool blankPattern,
        int[] evenMaps = null, int[] oddMaps = null, int[] blankMaps = null)
    {
        if (stripCount is < 1 or > 255) throw new ArgumentOutOfRangeException(nameof(stripCount));
        Origin = origin; firstStrip = origin + stripOffset;
        strips = stripCount; blank = blankPattern;
        evenColumn = CopyColumn(evenMaps ?? X1MissileData.EvenColumn);
        oddColumn = CopyColumn(oddMaps ?? X1MissileData.OddColumn);
        blankColumn = CopyColumn(blankMaps ?? X1MissileData.BlankColumn);
        requested = false; Alive = true; Phase = delay = 0; RemovedStrips = 0;
    }

    public void RequestDestruction() { if (Alive && Phase == 0) { Phase = 2; requested = true; } }

    public void Advance(Func<ushort> random, Action<Vector> explosion, Action<X1MissileMapWrite[]> patch, Action shake)
    {
        if (!Alive) return;
        if (requested)
        {
            requested = false; Phase = 4; delay = 6; RemovedStrips = 0;
            return; // Native subphase2 prepares; it does not explode yet.
        }
        if (Phase == 0 || --delay != 0) return;
        delay = 6;
        shake();
        int x = unchecked((ushort)(firstStrip.X.Floor() + RemovedStrips * 16));
        int y = unchecked((ushort)firstStrip.Y.Floor());
        for (int i = 0; i < 2; i++)
        {
            // Both RNG calls precede the visual allocator, including on failure.
            Origin = new((ushort)(x + (random() & 15)), (ushort)(y + (random() & 63)));
            explosion(Origin);
        }
        var column = blank ? blankColumn : (RemovedStrips & 1) == 0 ? evenColumn : oddColumn;
        var writes = new X1MissileMapWrite[column.Length];
        for (int i = 0; i < writes.Length; i++)
            writes[i] = new(new(x, (ushort)(y + i * 16)), column[i]);
        patch(writes);
        if (++RemovedStrips == strips) Alive = false;
    }
    private static int[] CopyColumn(int[] maps)
    {
        if (maps.Length is < 1 or > 64 || Array.Exists(maps, map=>map<0))
            throw new ArgumentException("Expected one to 64 nonnegative replacement map IDs.", nameof(maps));
        return (int[])maps.Clone();
    }
}

/// <summary>X1 camera80:E169, horizontal half of the native periodic tremor.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1HorizontalShakeControl
{
    private byte remaining, interval, countdown, amplitude;
    private bool alternate;
    public bool Active => remaining != 0;
    public int Offset => Active && !alternate ? amplitude : 0;
    public void Begin(byte duration, byte strength, byte period)
    {
        Restore(duration, strength, period, period, false);
    }
    public void Restore(byte duration, byte strength, byte period, byte ticksUntilFlip, bool alternatePhase)
    {
        if (period == 0) throw new ArgumentOutOfRangeException(nameof(period));
        if (ticksUntilFlip == 0 || ticksUntilFlip > period) throw new ArgumentOutOfRangeException(nameof(ticksUntilFlip));
        remaining = duration;
        amplitude = strength;
        interval = period;
        countdown = ticksUntilFlip;
        alternate = alternatePhase;
    }
    public void Advance()
    {
        if (!Active || --remaining == 0) return;
        if (--countdown == 0) { alternate = !alternate; countdown = interval; }
    }
}
