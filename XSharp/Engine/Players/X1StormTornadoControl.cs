using System;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 $83:9563 and $83:9FC2. Both actors submit their sprites on
/// even logic ticks. The active hit region follows the script every tick.</summary>
[Serializable]
internal struct X1StormTornadoControl
{
    private NativeWeaponAnimation animation;
    private bool charged;
    private bool lower;
    private bool entered;
    public bool Alive { get; private set; }
    public bool Visible { get; private set; }
    public bool CanDamage => Alive && animation.Remaining != 0;
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public byte Phase { get; private set; }
    public byte Timer { get; private set; }
    public byte Image => animation.Image;
    public int Shape => animation.Flags & 15;

    // $86:BF14 and $86:BFD4. Keep the unmirrored horizontal offset.
    private static ReadOnlySpan<sbyte> Offsets => [-5, -9, -17, -25, -33, -41, -50, -56];
    private static ReadOnlySpan<byte> Widths => [22, 27, 33, 42, 50, 58, 67, 72];
    private static ReadOnlySpan<sbyte> Centers => [0, 14, 27, 43, 59, -16, -32, -44, -60, -76, -91];
    private static ReadOnlySpan<byte> Heights => [83, 66, 54, 38, 22, 100, 83, 70, 53, 36, 21];

    public Box Hitbox => charged
        ? new((0, Centers[Shape]), (-40, -Heights[Shape]), (40, Heights[Shape]))
        : new((Offsets[Shape], 0), (-Widths[Shape], -18), (Widths[Shape], 18));

    public static Vector Launch(Vector player, bool right, bool isCharged) =>
        player.RoundToFloor() + (isCharged ? 0 : right ? 16 : -16, isCharged ? -96 : 0);

    public void Begin(Vector origin, bool right, bool isCharged, bool second)
    {
        this = new()
        {
            Alive = true, Origin = origin, charged = isCharged, lower = second,
            Velocity = new(isCharged ? 0 : right ? 8 : -8, 0)
        };
    }

    public void Step(NativeSpecialWeaponArt art, X1ShotgunIceControl.View view, byte clock)
    {
        Visible = false;
        if (!Alive || Phase == (charged ? 6 : 4))
        {
            Alive = false;
            return;
        }
        byte sheet = charged ? (byte)0x41 : (byte)0x87;
        if (!entered)
        {
            entered = true;
            byte selector = (charged, Phase) switch
            {
                (true, 0) => lower ? (byte)4 : (byte)1,
                (true, 2) => 2,
                (true, 4) => lower ? (byte)0 : (byte)3,
                (false, 2) => 1,
                _ => 0
            };
            animation.Set(art, sheet, selector);
            if (charged && Phase == 2) Timer = 30;
        }
        if (Phase == 2)
        {
            if (!charged) Origin += Velocity;
            else if (--Timer == 0) Next();
        }
        else if ((animation.Flags & 0x80) != 0) Next();
        animation.Advance(art);
        Visible = (clock & 1) == 0;
        if (!charged)
        {
            int dx = Origin.X.Floor() - view.X, dy = Origin.Y.Floor() - view.Y;
            if (dx < -32 || dx >= view.Width + 32 || dy < -128 || dy >= view.Height + 128)
                Phase = 4;
        }
    }

    private void Next()
    {
        Phase += 2;
        entered = false;
    }
}
