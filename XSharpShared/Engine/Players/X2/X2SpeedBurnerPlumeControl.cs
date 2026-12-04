using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Small06 submerged paths $02:AB37..AC07. Two opposite orbit
/// starts follow their weapon's integer X displacement, retain fractions,
/// never advance the launch image, and emit independent large31 vapor.</summary>
[Serializable]
public sealed class X2SpeedBurnerPlumeControl
{
    private int x, y;
    private short vx, nativeVy;
    private byte ticks, phase;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool BubbleRequested { get; private set; }
    public byte DrawQueue { get; private set; }
    public byte Image => 6;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-nativeVy));

    public void Begin(Vector origin, bool lowerOrbit)
    {
        x = Wrap(origin.X.RawValue >> 8);
        y = Wrap((origin.Y.RawValue >> 8) + (lowerOrbit ? 3 : -3) * 256);
        phase = X2SpeedBurnerData.WaterVaporStarts[lowerOrbit ? 0 : 1];
        ticks = 1; vx = nativeVy = 0; DrawQueue = 0;
        Alive = Visible = true; BubbleRequested = false;
    }

    public void Step(bool ownerAlive, int ownerIntegerDeltaX, long sourceFrame, int cameraX, int cameraY)
    {
        BubbleRequested = false;
        if (!Alive) return;
        if (!ownerAlive || !Visible) { Alive = Visible = false; return; }
        if (--ticks == 0)
        {
            var row = X2SpeedBurnerData.WaterVaporOrbit[phase];
            ticks = row.Duration; DrawQueue = row.Priority; vx = row.Vx; nativeVy = row.NativeVy;
            phase = (byte)((phase + 1) % X2SpeedBurnerData.WaterVaporOrbit.Length);
        }
        x = Wrap(x + vx + unchecked((short)ownerIntegerDeltaX) * 256);
        y = Wrap(y - nativeVy);
        BubbleRequested = (sourceFrame & 3) == 0;
        Visible = unchecked((ushort)((x >> 8) - cameraX + 32)) < 320 &&
            unchecked((ushort)((y >> 8) - cameraY + 16)) < 256;
    }

    private static int Wrap(int value) => (value << 8) >> 8;
}
