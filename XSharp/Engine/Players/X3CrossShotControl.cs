using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public readonly record struct X3CrossShotState(byte Id, byte Variant, byte Routine, byte State, byte DamageFlags,
    byte Timer, byte Sheet, byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>X3 USA $01:C54D..C762 fused shot: one center (1F/0) and four rays (20/1..4).</summary>
[Serializable]
public sealed class X3CrossShotControl
{
    private byte id, variant, routine, state, damageFlags, timer, sheet;
    private int x, y;
    private short vx, vy;
    private sbyte ax, ay;
    private bool right, initialized;
    private Vector impact;
    private X3WeaponAnimation animation = new();
    public bool Alive
    {
        get; private set;
    }
    public bool CanDamage => Alive && damageFlags == 0;
    public bool TrailRequested
    {
        get; private set;
    }
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public X3CrossShotState OriginalState => !initialized ? default : new(id, variant, routine, state, damageFlags, timer, sheet,
        animation.Remaining, animation.Flags, animation.Frame, animation.Address);
    public Box Hitbox
    {
        get
        {
            var data = X3BusterAnimationData.ArmCrossHitboxes;
            int i = id == 31 ? 0 : 4;
            return new Box(((sbyte) data[i], (sbyte) data[i + 1]), (-data[i + 2], -data[i + 3]), (data[i + 2], data[i + 3]));
        }
    }

    public void Initialize(byte part, bool facingRight, Vector position)
    {
        if (part > 4)
            throw new ArgumentOutOfRangeException(nameof(part));
        variant = part;
        id = part == 0 ? (byte) 31 : (byte) 32;
        right = facingRight;
        Alive = initialized = true;
        routine = 2;
        state = part == 0 ? (byte) 0 : (byte) 2;
        timer = damageFlags = 0;
        TrailRequested = false;
        x = position.X.RawValue >> 8;
        y = position.Y.RawValue >> 8;
        var data = X3BusterAnimationData.ArmCrossMotion;
        int i = part * 8;
        ay = (sbyte) (right ? -(sbyte) data[i] : (sbyte) data[i]);
        ax = (sbyte) (right ? -(sbyte) data[i + 1] : (sbyte) data[i + 1]);
        short initial = unchecked((short) (data[i + 2] | data[i + 3] << 8));
        vx = right ? unchecked((short) -initial) : initial;
        vy = unchecked((short) (data[i + 4] | data[i + 5] << 8));
        SetAnimation(false);
    }

    public void Hit(bool lethal, Vector contact)
    {
        if (!CanDamage)
            return;
        routine = lethal ? (byte) 6 : (byte) 8;
        impact = contact;
        if (!lethal)
        {
            damageFlags = 1;
            state = 0;
        }
    }
    public void Reflect()
    {
        if (!CanDamage)
            return;
        routine = 4;
        state = 0;
        damageFlags = 1;
        impact = Origin;
    }
    public void Step(int cameraX, int cameraY, byte nativeCounter)
    {
        TrailRequested = false;
        if (!Alive)
            return;
        if (routine == 10)
        {
            if (state == 0)
            {
                timer = 10;
                state = 2;
            }
            else if (--timer == 0)
                Alive = false;
            return;
        }
        if (routine == 6)
        {
            routine = 2;
            damageFlags = 0;
        }
        if (routine is 4 or 8)
        {
            if (state == 0)
            {
                x = (impact.X.Floor() << 8) | (x & 255);
                y = (impact.Y.Floor() << 8) | (y & 255);
                // $01:C67B increments the byte already raised by the receiver.
                damageFlags = unchecked((byte)(damageFlags + 1));
                state = 2;
                SetAnimation(true);
            }
            else
            {
                if (animation.Marker)
                {
                    routine = 10;
                    state = 0;
                }
                animation.Advance();
            }
            return;
        }
        // $C610 limits the old speed before signed acceleration and displacement.
        vx = (short) System.Math.Clamp((int) vx, right ? -32768 : -2048, right ? 2048 : 32767);
        vx = unchecked((short) (vx - ax));
        vy = unchecked((short) (vy - ay));
        x = Wrap(x + vx);
        y = Wrap(y - vy);
        animation.Advance();
        if (state == 0 && (nativeCounter & 3) == 0)
        {
            timer++;
            TrailRequested = true;
        }
        if (!InBounds(cameraX, cameraY))
        {
            routine = 10;
            state = 0;
            damageFlags = 10;
        }
    }
    private void SetAnimation(bool hit)
    {
        var data = hit ? X3BusterAnimationData.ArmCrossImpact : X3BusterAnimationData.ArmCrossStart;
        int i = id == 31 ? 0 : 4;
        sheet = data[i];
        animation.Set(sheet, data[i + 1]);
    }
    private bool InBounds(int cameraX, int cameraY)
    {
        return unchecked((ushort) ((x >> 8) - cameraX + 32)) < 320 &&
        unchecked((ushort) ((y >> 8) - cameraY + 32)) < 288;
    }

    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}
