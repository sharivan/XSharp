using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>USA small actor00 ($01:832A..844A). Original allocation and
/// dispatcher admission belong to the host; one Step is one actor update.</summary>
[Serializable]
public sealed class X2GigaAmbientControl
{
    private NativeAnimation animation = new();
    private int x, y;
    private short upwardSpeed;
    private byte subtype, routine, state, timer, attributes;
    private bool alive, visible;
    public bool Alive => alive;
    public bool Visible => visible;
    public byte Subtype => subtype;
    public byte Routine => routine;
    public byte State => state;
    public byte Timer => timer;
    public byte Attributes => attributes;
    public byte Image => animation.Frame;
    public byte Flags => animation.Flags;
    public byte Remaining => animation.Remaining;
    public ushort Script => animation.Address;
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(0, FixedSingle.FromSubpixels(-upwardSpeed));
    public static byte RandomSubtype(ushort random) => X2GigaCrushData.AmbientSubtypes[random & 3];

    public void Initialize(byte type, Vector retainedOrigin, Vector player, int cameraX, int cameraY, Func<ushort> draw)
    {
        if (type is not (0 or 1 or 2 or 3 or 0x80 or 0x81 or 0x82)) throw new ArgumentOutOfRangeException(nameof(type));
        if (type >= 0x80) ArgumentNullException.ThrowIfNull(draw);
        subtype = type; routine = 2; state = 0; alive = true; visible = false; upwardSpeed = 0;
        x = Wrap(retainedOrigin.X.RawValue >> 8); y = Wrap(retainedOrigin.Y.RawValue >> 8);
        if (type < 4)
        {
            timer = 0x34; attributes = (byte)(0x36 | X2GigaCrushData.FlareAttributes[type]);
            Follow(player); animation.Set(0x83, 0);
        }
        else
        {
            timer = 0; attributes = 0x36; upwardSpeed = X2GigaCrushData.StarSpeeds[type & 0x7F];
            x = Wrap(((cameraX + (draw() & 255)) << 8) | (x & 255));
            y = Wrap(((cameraY + (draw() & 255)) << 8) | (y & 255));
            animation.Set(0x83, (byte)((type & 0x7F) + 2)); visible = InView(cameraX, cameraY, false);
        }
    }

    public void Step(Vector player, int cameraX, int cameraY, byte counter)
    {
        if (!alive) return;
        if (routine == 4) { alive = visible = false; return; }
        if (subtype < 4)
        {
            switch (state)
            {
                case 0: if (--timer == 0) state = 2; break;
                case 2: if (animation.Marker) { state = 4; animation.Set(0x83, 1); } break;
                case 4: if (animation.Marker) routine = 4; break;
            }
            animation.Advance(); Follow(player);
            visible = (counter & 1) != 0 && InView(cameraX, cameraY, true);
        }
        else
        {
            // +0E is the previous update's draw result. Retirement is requested
            // before this update's acceleration/motion/draw, then cleaned next time.
            if (!visible) routine = 4;
            upwardSpeed = unchecked((short)(upwardSpeed + 0x20)); y = Wrap(y - upwardSpeed);
            visible = InView(cameraX, cameraY, false);
        }
    }

    private void Follow(Vector player)
    {
        x = Wrap(((player.X.Floor() + unchecked((sbyte)X2GigaCrushData.FlareOffsets[subtype * 2])) << 8) | (x & 255));
        y = Wrap(((player.Y.Floor() + unchecked((sbyte)X2GigaCrushData.FlareOffsets[subtype * 2 + 1])) << 8) | (y & 255));
    }
    private bool InView(int cameraX, int cameraY, bool wide) =>
        unchecked((ushort)((x >> 8) - cameraX + (wide ? 96 : 32))) < (wide ? 448 : 320) &&
        unchecked((ushort)((y >> 8) - cameraY + (wide ? 80 : 16))) < (wide ? 384 : 256);
    private static int Wrap(int value) => (value << 8) >> 8;
}
