using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>Native large actor31, $01:F177..F1BA. Shared by underwater
/// Speed Burner emissions and early Bubble Splash impacts.
/// Movement and drawing begin after initialization.
/// Retirement checks the old script marker, not the new frame's duration.</summary>
[Serializable]
public sealed class X2WaterVaporControl
{
    private NativeAnimation animation = new();
    private int x, y;
    private short nativeVy;
    private byte acceleration;
    public bool Alive { get; private set; }
    public bool Draw { get; private set; }
    public byte Image => animation.Frame;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(0, FixedSingle.FromSubpixels(-nativeVy));

    public void Begin(Vector origin, bool compact = false)
    {
        x = Wrap(origin.X.RawValue >> 8); y = Wrap(origin.Y.RawValue >> 8);
        nativeVy = 0; acceleration = compact ? (byte)8 : (byte)16;
        animation.Set(0x17, compact ? (byte)1 : (byte)0);
        Alive = true; Draw = false;
    }

    public void Step(int cameraX, int cameraY)
    {
        if (!Alive) return;
        if (animation.Marker) { Alive = Draw = false; return; }
        animation.Advance();
        nativeVy = unchecked((short)(nativeVy + acceleration));
        y = Wrap(y - nativeVy);
        Draw = unchecked((ushort)((x >> 8) - cameraX + 32)) < 320 &&
            unchecked((ushort)((y >> 8) - cameraY + 16)) < 256;
    }

    private static int Wrap(int value) => (value << 8) >> 8;
}
