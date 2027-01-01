using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public readonly record struct X3ArmOrbState(byte Variant, byte Routine, byte State, byte Substate,
    byte RenderClass, byte PatternIndex, byte PatternTimer, byte AccelerationTimer, byte DamageFlags,
    byte Sheet, byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>X3 USA $01:C0E8..C4CF upgraded-arm core/orbiters (weapon1D).
/// Call the core before its orbiters, as in the native weapon-slot dispatcher.</summary>
[Serializable]
public sealed class X3ArmOrbControl
{
    private byte variant, routine, state, substate, renderClass, patternIndex, patternTimer, accelerationTimer,
        damageFlags, sheet, accelerationX;
    private sbyte detachedAccelerationX, detachedAccelerationY;
    private short vx, vy;
    private int x, y, lastIntegerX;
    private bool right, visible, hasAnimation;
    private X3WeaponAnimation animation = new();
    public bool Alive
    {
        get; private set;
    }
    internal bool InDisplayWindow => visible;
    public bool CanDamage => Alive && damageFlags == 0;
    internal X3ArmOrbWrite PendingHistoryWrite => X3ArmOrbHistory.Classify(routine, state, visible);
    public bool EmittedCrossParts
    {
        get; private set;
    }
    public bool ConsumedFullShot
    {
        get; private set;
    }
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public X3ArmOrbState OriginalState => new(variant, routine, state, substate, renderClass, patternIndex, patternTimer,
        accelerationTimer, damageFlags, sheet, hasAnimation ? animation.Remaining : (byte) 0,
        hasAnimation ? animation.Flags : (byte) 0, hasAnimation ? animation.Frame : (byte) 0, hasAnimation ? animation.Address : (ushort) 0);

    public Box Hitbox
    {
        get
        {
            int i = variant == 0 ? 0 : 4;
            var data = X3BusterAnimationData.ArmOrbHitboxes;
            int dx = (sbyte) data[i], dy = (sbyte) data[i + 1], hx = data[i + 2], hy = data[i + 3];
            return new Box((right ? -dx : dx, dy), (-hx, -hy), (hx, hy));
        }
    }

    public void InitializeCore(bool facingRight, Vector gun, int cameraX, int cameraY)
    {
        Reset(0, facingRight, gun);
        vx = (short) (right ? 128 : -128);
        accelerationX = 8;
        accelerationTimer = 16;
        renderClass = 12;
        visible = InBounds(cameraX, cameraY);
    }

    /// <param name="slotOrigin">Copied core integer coordinates with the child slot's retained fractions.</param>
    public void InitializeOrbiter(byte orbiter, bool facingRight, Vector slotOrigin, int cameraX, int cameraY) =>
        InitializeOrbiter(orbiter, facingRight, slotOrigin, cameraX, cameraY, 0);

    internal void InitializeOrbiter(byte orbiter, bool facingRight, Vector slotOrigin, int cameraX, int cameraY,
        byte retainedContact)
    {
        if (orbiter is < 1 or > 3)
            throw new ArgumentOutOfRangeException(nameof(orbiter));
        Reset(orbiter, facingRight, slotOrigin);
        // $01:C271 increments the physical slot's old byte. $02:D933
        // leaves it in place through both release and reallocation.
        damageFlags = unchecked((byte)(retainedContact + 1));
        // $C293 applies these offsets without a direction mirror, even for left-facing shots.
        int i = (orbiter - 1) * 2;
        x = Wrap(x + ((sbyte) X3BusterAnimationData.ArmOrbOffsets[i] << 8));
        y = Wrap(y + ((sbyte) X3BusterAnimationData.ArmOrbOffsets[i + 1] << 8));
        patternIndex = X3BusterAnimationData.ArmOrbSeeds[orbiter];
        patternTimer = 1;
        AdvancePattern();
        SetAnimation(58, 3);
        visible = InBounds(cameraX, cameraY);
    }

    private void Reset(byte part, bool facingRight, Vector position)
    {
        variant = part;
        right = facingRight;
        Alive = true;
        routine = 2;
        state = substate = 0;
        x = position.X.RawValue >> 8;
        y = position.Y.RawValue >> 8;
        lastIntegerX = x >> 8;
        vx = vy = 0;
        renderClass = patternIndex = patternTimer = accelerationTimer = damageFlags = accelerationX = 0;
        detachedAccelerationX = detachedAccelerationY = 0;
        sheet = 58;
        hasAnimation = false;
        EmittedCrossParts = ConsumedFullShot = false;
    }

    /// <summary>$C42F only fuses with a flying full basic shot (id03, routine02/06, state02).</summary>
    public bool CanFuse(X3BusterState full, Vector fullOrigin, Box fullHitbox)
    {
        return Alive && variant == 0 && state == 0 &&
        routine is 2 or 6 && full.Id == 3 && full.Routine is 2 or 6 && full.State == 2 &&
        X3BusterControl.Intersects(Hitbox + Origin, fullHitbox + fullOrigin);
    }

    public void Hit(bool lethal)
    {
        if (!CanDamage)
            return;
        routine = lethal ? (byte) 6 : (byte) 8;
        if (!lethal)
        {
            damageFlags = 1;
            state = substate = 0;
        }
    }
    public void Reflect()
    {
        if (!CanDamage)
            return;
        routine = 4;
        state = substate = 0;
        damageFlags = 1;
    }

    public void Step(int cameraX, int cameraY, X3ArmOrbControl parent = null,
        X3BusterState? full = null, Vector fullOrigin = default, Box fullHitbox = default)
    {
        EmittedCrossParts = ConsumedFullShot = false;
        if (!Alive)
            return;
        lastIntegerX = x >> 8;
        if (variant == 0)
            StepCore(cameraX, cameraY, full, fullOrigin, fullHitbox);
        else
            StepOrbiter(cameraX, cameraY, parent);
    }

    private void StepCore(int cameraX, int cameraY, X3BusterState? full, Vector fullOrigin, Box fullHitbox)
    {
        if (routine == 10)
        {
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
                state = 1;
                renderClass = 2;
                SetAnimation(sheet, 2);
            }
            if (animation.Marker)
                routine = 10;
            animation.Advance();
            visible = InBounds(cameraX, cameraY);
            return;
        }
        if (state == 0)
        {
            if (full is { } candidate && CanFuse(candidate, fullOrigin, fullHitbox))
            {
                x = (fullOrigin.X.Floor() << 8) | (x & 255);
                y = (fullOrigin.Y.Floor() << 8) | (y & 255);
                state = 1;
                renderClass = 2;
                damageFlags = 1;
                SetAnimation(84, 0);
                ConsumedFullShot = true;
                visible = InBounds(cameraX, cameraY);
                return;
            }
            if (!visible)
            {
                routine = 10;
                return;
            }
            if (accelerationTimer != 0 && --accelerationTimer == 0)
                accelerationX = 64;
            short displacement = unchecked((short) (vx + (right ? accelerationX : -accelerationX)));
            x = Wrap(x + displacement);
            vx = (short) System.Math.Clamp((int) displacement, -1280, 1280);
        }
        else
        {
            if (!visible || animation.Marker)
                routine = 10;
            else
            {
                if (animation.Flags != 0 && substate == 0)
                {
                    substate = 1;
                    EmittedCrossParts = true;
                }
                animation.Advance();
            }
        }
        visible = InBounds(cameraX, cameraY);
    }

    private void StepOrbiter(int cameraX, int cameraY, X3ArmOrbControl parent)
    {
        if (routine == 10)
        {
            if (state == 0)
            {
                state = 1;
                patternTimer = 30;
            }
            else if (--patternTimer == 0)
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
                state = 1;
                SetAnimation(58, 5);
            }
            if (animation.Marker)
            {
                routine = 10;
                state = 0;
            }
            animation.Advance();
            visible = InBounds(cameraX, cameraY);
            return;
        }
        if (!visible)
        {
            routine = 10;
            state = 0;
            return;
        }
        if (state == 0)
        {
            bool valid = parent is { Alive: true };
            bool struck = valid && parent.routine is 4 or 8;
            bool attached = valid && !struck && parent.state == 0;
            if (attached)
            {
                AdvancePattern();
                x = Wrap(x + vx);
                y = Wrap(y - vy);
                // $C3EA adds only the core's integer X displacement, preserving each slot's fraction.
                x = Wrap(x + (((parent.x >> 8) - parent.lastIntegerX) << 8));
            }
            else if (struck && variant != 1)
            {
                state = 2;
                damageFlags = 0;
                detachedAccelerationX = (sbyte) (right ? -32 : 32);
                detachedAccelerationY = (sbyte) X3BusterAnimationData.ArmOrbDetach[variant - 2];
                x = (parent.x & ~255) | (x & 255);
                y = (parent.y & ~255) | (y & 255);
                vx = (short) (right ? -512 : 512);
                vy = 0;
            }
            else
            {
                routine = 10;
                state = 0;
            }
        }
        else
        {
            vx = unchecked((short) (vx - detachedAccelerationX));
            vy = unchecked((short) (vy - detachedAccelerationY));
            x = Wrap(x + vx);
            y = Wrap(y - vy);
        }
        visible = InBounds(cameraX, cameraY);
    }

    private void AdvancePattern()
    {
        if (--patternTimer != 0)
            return;
        var data = X3BusterAnimationData.ArmOrbPattern;
        if (data[patternIndex] == 0)
            patternIndex = 0;
        patternTimer = data[patternIndex];
        renderClass = data[patternIndex + 1];
        vx = unchecked((short) (data[patternIndex + 2] | data[patternIndex + 3] << 8));
        vy = unchecked((short) (data[patternIndex + 4] | data[patternIndex + 5] << 8));
        patternIndex += 6;
    }
    private void SetAnimation(byte sourceSheet, byte selector)
    {
        sheet = sourceSheet;
        animation.Set(sheet, selector);
        hasAnimation = true;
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
