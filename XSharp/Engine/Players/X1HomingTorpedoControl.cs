using System;
using System.IO;
using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

internal sealed class X1HomingTorpedoProgram
{
    private readonly (short X, short Y, byte Turning, byte Spread)[] directions = new (short, short, byte, byte)[32];
    public NativeSpecialWeaponArt Art { get; }
    public NativeObjectArt.Group Exhaust { get; }

    public X1HomingTorpedoProgram(Stream stream)
    {
        Art = new(stream, OriginalGame.X1, 2);
        using var reader = new BinaryReader(new MemoryStream(Art.Parameters, writable: false));
        for (int i = 0; i < directions.Length; i++)
        {
            directions[i] = (reader.ReadInt16(), reader.ReadInt16(), reader.ReadByte(), reader.ReadByte());
            if (directions[i].Turning >= 16 || directions[i].Spread >= 16)
                throw new InvalidDataException("Invalid torpedo heading.");
        }
        Exhaust = NativeObjectArt.ReadGroup(reader, "Exhaust", 4, reader.ReadBytes(128));
    }

    public (short X, short Y, byte Turning, byte Spread) this[int angle] => directions[angle & 31];
}

/// <summary>X1 $83:8E9D and $83:995D. Both missiles move at birth.
/// The desired vector sets the acceleration magnitude while the heading
/// sets its signs and the speed bounds applied after movement.</summary>
[Serializable]
internal struct X1HomingTorpedoControl
{
    private NativeWeaponAnimation animation;
    private bool charged;
    private int vx, vy;
    private byte steering, trail;
    public Vector Origin { get; private set; }
    public Vector Velocity => (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
    public bool Alive { get; private set; }
    public bool Steering => steering == 1;
    public bool Trail { get; private set; }
    public Vector TrailOrigin { get; private set; }
    public byte Heading { get; private set; }
    public byte Thrust { get; private set; }
    public byte Selector => animation.Selector;
    public byte Image => animation.Image;
    public static ReadOnlySpan<sbyte> Spread => [2, -2, 1, -1];

    public void Begin(X1HomingTorpedoProgram program, Vector origin, bool right, bool isCharged, int spread)
    {
        int facing = right ? 8 : 24;
        this = new()
        {
            Origin = origin, charged = isCharged, Alive = true,
            Heading = (byte)(facing + spread), Thrust = (byte)(facing + 4 * spread),
            steering = (byte)(isCharged ? 16 : 8),
            trail = (byte)(isCharged ? 5 + spread : 3),
            vx = right ? 256 : -256
        };
        if (spread != 0)
        {
            var direction = program[Thrust];
            vx = direction.X;
            vy = direction.Y;
        }
        animation.Set(program.Art, isCharged ? (byte)0x93 : (byte)0x10, program[Heading].Spread);
    }

    public void Step(X1HomingTorpedoProgram program, X1ShotgunIceControl.View view, bool locked, Vector? target)
    {
        if (!Alive) return;
        Trail = false;
        if (--trail == 0)
        {
            trail = 3;
            Trail = true;
            // $83:9133 uses the old *image selector* before the turn.
            var smoke = program[2 * Selector];
            TrailOrigin = Origin.RoundToFloor() + (smoke.X >> 7, -smoke.Y >> 7);
        }
        if (--steering == 0)
        {
            steering = 1;
            if (!locked)
            {
                if (target == null) Thrust = Heading;
            }
            else
            {
                if (target is { } position)
                {
                    Thrust = NativeAim32.SelectX1(unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()),
                        unchecked((ushort)position.X.Floor()), unchecked((ushort)position.Y.Floor()));
                    int delta = (Thrust - Heading) & 31;
                    if (delta != 0)
                    {
                        Heading = (byte)((Heading + (delta < 16 ? 1 : -1)) & 31);
                        animation.Set(program.Art, charged ? (byte)0x93 : (byte)0x10, program[Heading].Turning);
                    }
                }
                // $83:9A7C follows the current heading even on target loss.
                if (charged) Thrust = Heading;
            }
        }
        Move(program, view);
    }

    private void Move(X1HomingTorpedoProgram program, X1ShotgunIceControl.View view)
    {
        int shift = charged ? 3 : 4;
        var thrust = program[Thrust];
        int ax = System.Math.Abs((int)thrust.X) >> shift;
        int ay = System.Math.Abs((int)thrust.Y) >> shift;
        bool left = Heading >= 16, up = Heading is < 8 or >= 24;
        vx += left ? -ax : ax;
        vy += up ? -ay : ay;
        Origin += Velocity;
        var limit = program[Heading];
        vx = left ? System.Math.Max(vx, 3 * limit.X) : System.Math.Min(vx, 3 * limit.X);
        vy = up ? System.Math.Max(vy, 3 * limit.Y) : System.Math.Min(vy, 3 * limit.Y);
        Alive = view.Contains(Origin);
    }
}
