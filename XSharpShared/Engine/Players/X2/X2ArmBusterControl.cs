using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2ArmBusterState(byte Variant, byte Routine, byte State, byte RenderClass,
    byte PatternIndex, byte PatternTimer, byte TrailIndex, byte DamageFlags,
    byte AnimationRemaining, byte AnimationFlags, byte AnimationFrame, ushort AnimationScript);

/// <summary>X2 USA $2A:C1E2 upgraded purple id1D core and two satellites.
/// Run the core before its satellites, as in the original weapon-slot dispatcher.
/// Simulation is independent of the engine host, rendering, audio and ROM access.</summary>
[Serializable]
public sealed class X2ArmBusterControl
{
    private byte variant, routine, state, renderClass, patternIndex, patternTimer, trailIndex, damageFlags;
    private short vx, vy;
    private int x, y, previousIntegerX;
    private bool right, visible;
    [XSharp.Serialization.NamedSnapshotOnly] private bool depleted;
    private NativeAnimation animation = new();
    public bool Alive
    {
        get; private set;
    }
    public bool Visible => visible && Alive;
    // $08:D7AC checks occupancy and +30, even for an offscreen trail.
    // $2A:C402 retains satellite slots for 30 updates without setting +30.
    public bool CanDamage => Alive && damageFlags == 0 &&
        (routine == 2 || routine == 6 && depleted || routine == 10 && variant != 0);
    public Vector Origin => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
    public X2ArmBusterState OriginalState => routine == 0 ? default : new(variant, routine, state, renderClass, patternIndex, patternTimer,
        trailIndex, damageFlags, animation.Remaining, animation.Flags, animation.Frame, animation.Address);

    /// <summary>$01892B reads dx as unsigned, dy as signed; only the native
    /// integer coordinates are written, so the allocated slot keeps its fractions.</summary>
    public static Vector GunOrigin(Vector player, byte pose, bool facingRight, Vector retainedSlot = default)
    {
        if ((pose & 1) != 0 || pose + 1 >= X2ArmBusterData.GunOffsets.Length)
            throw new ArgumentOutOfRangeException(nameof(pose));
        int dx = X2ArmBusterData.GunOffsets[pose], dy = (sbyte) X2ArmBusterData.GunOffsets[pose + 1];
        return new(FixedSingle.FromSubpixels(((player.X.Floor() + (facingRight ? dx : -dx)) << 8) | ((retainedSlot.X.RawValue >> 8) & 255)),
            FixedSingle.FromSubpixels(((player.Y.Floor() + dy) << 8) | ((retainedSlot.Y.RawValue >> 8) & 255)));
    }

    public Box Hitbox
    {
        get
        {
            int i = variant == 0 ? 0 : 4;
            var data = X2ArmBusterData.Hitboxes;
            int dx = (sbyte) data[i], dy = (sbyte) data[i + 1], hx = data[i + 2], hy = data[i + 3];
            return new Box((right ? -dx : dx, dy), (-hx, -hy), (hx, hy));
        }
    }

    public void InitializeCore(bool facingRight, Vector position, int cameraX, int cameraY)
    {
        Reset(0, facingRight, position);
        vx = (short) (right ? 512 : -512);
        renderClass = 4;
        animation.Set(84, 2);
        visible = InBounds(cameraX, cameraY);
    }

    /// <param name="position">The core's integer position with the child's retained fractions.</param>
    public void InitializeSatellite(byte child, bool facingRight, Vector position, int cameraX, int cameraY)
    {
        if (child is not (1 or 2))
            throw new ArgumentOutOfRangeException(nameof(child));
        Reset(child, facingRight, position);
        // Both offsets and the pattern velocities are unmirrored in C337..C35B/C432.
        int i = (child - 1) * 2;
        x = Wrap(x + ((sbyte) X2ArmBusterData.Offsets[i] << 8));
        y = Wrap(y + ((sbyte) X2ArmBusterData.Offsets[i + 1] << 8));
        patternIndex = X2ArmBusterData.Seeds[child];
        patternTimer = 1;
        AdvancePattern();
        animation.Set(84, 1);
        visible = InBounds(cameraX, cameraY);
    }

    private void Reset(byte child, bool facingRight, Vector position)
    {
        variant = child;
        right = facingRight;
        Alive = true;
        depleted = false;
        routine = 2;
        state = renderClass = patternIndex = patternTimer = trailIndex = damageFlags = 0;
        vx = vy = 0;
        x = position.X.RawValue >> 8;
        y = position.Y.RawValue >> 8;
        previousIntegerX = x >> 8;
    }

    public void Hit(bool lethal)
    {
        if (!CanDamage)
            return;
        routine = lethal ? (byte) 6 : (byte) 8;
        depleted = false;
        // $08:DB19 increments +30 only for a surviving target.
        if (!lethal)
        {
            damageFlags = 1;
            state = 0;
        }
    }

    // The host notifies the projectile before subtracting HP. As with the
    // first stock, wait for confirmation before another receiver can claim it.
    public bool ConfirmDepletion()
    {
        if (!Alive || routine != 6 || depleted)
            return false;
        depleted = true;
        return true;
    }

    public void Reflect()
    {
        if (!CanDamage)
            return;
        routine = 4;
        state = 0;
        damageFlags = 1;
    }

    public void Step(int cameraX, int cameraY, X2ArmBusterControl parent = null) =>
        Step(cameraX, cameraY, parent, null);

    public void Step(int cameraX, int cameraY, X2ArmBusterControl parent, X2ArmTrailHistory history)
    {
        if (!Alive)
            return;
        previousIntegerX = x >> 8;
        if (variant == 0)
            StepCore(cameraX, cameraY);
        else
            StepSatellite(cameraX, cameraY, parent, history);
    }

    private void StepCore(int cameraX, int cameraY)
    {
        if (routine == 10)
        {
            Alive = false;
            return;
        }
        if (routine == 8)
        {
            routine = 10;
            return;
        }
        if (routine == 6)
        {
            routine = 2;
            damageFlags = 0;
        }
        if (routine == 4)
        {
            if (state == 0)
            {
                state = 1;
                animation.Set(84, 3);
            }
            if (animation.Marker)
                routine = 10;
            animation.Advance();
            visible = InBounds(cameraX, cameraY);
            return;
        }
        if (!visible)
        {
            routine = 10;
            return;
        }
        short movement = unchecked((short) (vx + (right ? 64 : -64)));
        x = Wrap(x + movement);
        // Acceleration/motion happens before the stored speed is capped.
        vx = (short) System.Math.Clamp((int) movement, -2048, 2048);
        animation.Advance();
        visible = InBounds(cameraX, cameraY);
    }

    private void StepSatellite(int cameraX, int cameraY, X2ArmBusterControl parent, X2ArmTrailHistory history)
    {
        if (routine == 10)
        {
            if (state == 0)
            {
                state = 1;
                patternTimer = 30;
                // $2A:C417 marks the *next* cell. The cursor advances
                // on later visits, even though the satellite no longer moves.
                history?.End(trailIndex);
            }
            else
            {
                trailIndex = unchecked((byte) (trailIndex + 8));
                if (--patternTimer == 0)
                    Alive = false;
            }
            return;
        }
        if (routine == 8)
        {
            routine = 10;
            return;
        }
        if (routine == 6)
        {
            routine = 2;
            damageFlags = 0;
        }
        if (routine == 4)
        {
            if (state == 0)
                state = 1;
            if (animation.Marker)
            {
                routine = 10;
                state = 0;
            }
            animation.Advance();
            PublishHistory(history);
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
            if (parent is { Alive: true })
            {
                AdvancePattern();
                x = Wrap(x + vx);
                y = Wrap(y - vy);
                x = Wrap(x + (((parent.x >> 8) - parent.previousIntegerX) << 8));
            }
            else
            {
                state = 2;
                vx = (short) (right ? 2048 : -2048);
            }
        }
        else
            x = Wrap(x + vx); // C3DE calls D9E3: horizontal only; VY is retained, not integrated.
        PublishHistory(history);
        visible = InBounds(cameraX, cameraY);
    }

    // $2A:C489 stores integer coordinates and the draw selector together.
    private void PublishHistory(X2ArmTrailHistory history)
    {
        history?.Store(trailIndex, new((ushort)(x >> 8), (ushort)(y >> 8), renderClass));
        trailIndex = unchecked((byte)(trailIndex + 8));
    }

    private void AdvancePattern()
    {
        if (--patternTimer != 0)
            return;
        var data = X2ArmBusterData.Pattern;
        if (data[patternIndex] == 0)
            patternIndex = 0;
        patternTimer = data[patternIndex];
        renderClass = data[patternIndex + 1];
        vx = unchecked((short) (data[patternIndex + 2] | data[patternIndex + 3] << 8));
        vy = unchecked((short) (data[patternIndex + 4] | data[patternIndex + 5] << 8));
        patternIndex += 6;
    }
    private bool InBounds(int cameraX, int cameraY)
    {
        return unchecked((ushort) ((x >> 8) - cameraX + 32)) < 320 &&
        unchecked((ushort) ((y >> 8) - cameraY + 16)) < 256;
    }

    private static int Wrap(int value)
    {
        return (value << 8) >> 8;
    }
}
