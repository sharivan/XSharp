using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 effect34, $01:87B8..8850. Its RNG call belongs to allocation;
/// the returned random value is unused by this actor's motion.</summary>
[Serializable]
public sealed class X3BusterTrailControl
{
    private X3WeaponAnimation animation = new();
    private int x, y;
    private short vx;
    private sbyte acceleration;
    private bool right;
    public bool Alive
    {
        get; private set;
    }
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), 0);
    public byte Image => animation.Frame;
    public byte Remaining => animation.Remaining;
    public byte Flags => animation.Flags;
    public ushort Script => animation.Address;
    public static bool ShouldEmit(byte counter)
    {
        return (counter & 3) == 0;
    }

    /// <param name="slotOrigin">Copied parent integer coordinates, including any explicitly supplied recycled-slot fractions.</param>
    public void Initialize(byte ordinal, bool compound, bool facingRight, Vector slotOrigin)
    {
        right = facingRight;
        Alive = true;
        int index = compound ? 2 : 0;
        short speed = (short) (X3BusterAnimationData.TrailSpeeds[index] | X3BusterAnimationData.TrailSpeeds[index + 1] << 8);
        vx = right ? (short) -speed : speed;
        acceleration = right ? (sbyte) -40 : (sbyte) 40;
        x = Wrap((slotOrigin.X.RawValue >> 8) + (right ? -16 : 16) * 256);
        y = Wrap((slotOrigin.Y.RawValue >> 8) + (sbyte) X3BusterAnimationData.TrailOffsets[ordinal & 15] * 256);
        animation.Set(158, 4);
    }

    /// <summary>Called in the allocation update too; acceleration precedes movement.</summary>
    public void Step(int parentIntegerX)
    {
        if (!Alive)
            return;
        if (animation.Marker || (right ? parentIntegerX < (x >> 8) : parentIntegerX >= (x >> 8)))
        {
            Alive = false;
            return;
        }
        vx = unchecked((short) (vx + acceleration));
        x = Wrap(x + vx);
        animation.Advance();
    }
    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}
