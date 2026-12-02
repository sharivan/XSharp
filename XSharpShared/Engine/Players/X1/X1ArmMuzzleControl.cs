using System;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

/// <summary>Original weapon1D at $83:A59B. Unlike a wave component this remains
/// attached to X and can hit a receiver on consecutive updates.</summary>
[Serializable]
public sealed class X1ArmMuzzleControl
{
    public readonly record struct State(bool Alive, bool Initialized, bool Right, byte Entry, byte Remaining, Vector Origin);
    private bool initialized, right;
    private byte entry, remaining;

    public State Snapshot => new(Alive, initialized, right, entry, remaining, Origin);
    public bool Alive
    {
        get; private set;
    }
    public byte Image => X1ArmBusterData.MuzzleEntries[entry].Frame;
    public byte Flags => X1ArmBusterData.MuzzleEntries[entry].Flags;
    public ushort NativeCollider => (ushort) (0xC04E + (Flags & 127));
    public Vector Origin { get; private set;
    }
    public Box Hitbox
    {
        get
        {
            if (!Alive)
                return Box.EMPTY_BOX;
            int index = Flags & 127;
            var table = X1ArmBusterData.MuzzleHitboxes;
            int dx = (sbyte) table[index], dy = (sbyte) table[index + 1];
            return new Box(new Vector(right ? -dx : dx, dy), (-table[index + 2], -table[index + 3]), (table[index + 2], table[index + 3]));
        }
    }
    public void Initialize(Vector player, bool facingRight)
    {
        Alive = true;
        initialized = false;
        right = facingRight;
        entry = remaining = 0;
        Origin = player.RoundToFloor();
    }
    public void Follow(Vector player)
    {
        Origin = player.RoundToFloor();
    }

    public void Step(Vector player)
    {
        if (!Alive)
            return;
        Origin = player.RoundToFloor();
        if (!initialized)
        {
            initialized = true;
            entry = 0;
            remaining = X1ArmBusterData.MuzzleEntries[0].Duration;
        }
        if (--remaining == 0)
        {
            entry = (byte) System.Math.Min(entry + 1, X1ArmBusterData.MuzzleEntries.Length - 1);
            remaining = X1ArmBusterData.MuzzleEntries[entry].Duration;
        }
        if ((Flags & 128) != 0)
            Alive = false;
    }
    public void Restore(State state)
    {
        if (state.Entry >= X1ArmBusterData.MuzzleEntries.Length ||
            state.Initialized && (state.Remaining == 0 || state.Remaining > X1ArmBusterData.MuzzleEntries[state.Entry].Duration) ||
            !state.Initialized && (state.Entry != 0 || state.Remaining != 0) ||
            state.Alive && state.Entry == X1ArmBusterData.MuzzleEntries.Length - 1)
            throw new ArgumentException("Invalid X1 arm muzzle state.");
        Alive = state.Alive;
        initialized = state.Initialized;
        right = state.Right;
        entry = state.Entry;
        remaining = state.Remaining;
        Origin = state.Origin;
    }
}
