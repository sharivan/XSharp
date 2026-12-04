using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Small-pool actor06's dry path, $02:AAA4..AB36. Initialization
/// consumes exactly five source RNG draws after successful allocation. The
/// selected image is static; source drawing occurs on odd global frames.</summary>
[Serializable]
public sealed class X2SpeedBurnerTrailControl
{
    private int x, y;
    private short vx, nativeVy;
    private byte acceleration, timer;
    private bool down;
    public bool Alive { get; private set; }
    public bool Draw { get; private set; }
    public byte Image { get; private set; }
    public byte Remaining => timer;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-nativeVy));

    public void Begin(Vector origin, bool facingRight, Func<ushort> nextRandom)
    {
        ArgumentNullException.ThrowIfNull(nextRandom);
        x = Wrap(origin.X.RawValue >> 8);
        y = Wrap(origin.Y.RawValue >> 8);
        vx = (short)((nextRandom() & 255) * (facingRight ? -1 : 1));
        nativeVy = 0;
        acceleration = (byte)((nextRandom() & 7) + 4);
        y = Wrap(y + ((nextRandom() & 31) - 16) * 256);
        down = (nextRandom() & 1) != 0;
        Image = (byte)(4 + (nextRandom() & 1));
        timer = 32;
        Alive = true;
        Draw = false;
    }

    public void Step(long sourceFrame, int cameraX, int cameraY)
    {
        if (!Alive) return;
        if (--timer == 0) { Alive = Draw = false; return; }
        nativeVy = unchecked((short)(nativeVy + (down ? acceleration : -acceleration)));
        x = Wrap(x + vx);
        y = Wrap(y - nativeVy);
        Draw = (sourceFrame & 1) != 0 &&
            unchecked((ushort)((x >> 8) - cameraX + 32)) < 320 &&
            unchecked((ushort)((y >> 8) - cameraY + 16)) < 256;
    }

    private static int Wrap(int value) => (value << 8) >> 8;
}
