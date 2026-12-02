using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal readonly record struct DiskBoyShieldOwner(Vector Origin, Direction Facing, byte AnimationFlags,
    byte ShieldCondition, bool ShowShield, bool Alive);

/// <summary>Independent enemy 4A, $05:8E83..8FFA. Damage reception remains in its engine adapter.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DiskBoyShieldMotion
{
    private static readonly short[] AttachOffsets = [16, 8];
    private short upward;
    private byte gravity;
    private bool lethalHit;
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (0, FixedSingle.FromSubpixels(-upward));
    internal byte State
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Health { get; private set; } = 1;
    internal bool Visible
    {
        get; private set;
    }
    internal bool Finished
    {
        get; private set;
    }
    internal byte? OwnerConditionWrite
    {
        get; private set;
    }
    internal Direction Facing
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal DiskBoyShieldMotion(Vector origin, Direction facing)
    {
        Origin = origin;
        Facing = facing;
        Set(9);
    }
    internal void QueueLethalHit()
    {
        lethalHit = true;
    }

    internal byte Advance(DiskBoyShieldOwner owner)
    {
        OwnerConditionWrite = null;
        Visible = false;
        if (!owner.Alive)
        {
            Finished = true;
            return 0;
        }
        if (!owner.ShowShield)
            return 0;
        Visible = true;
        byte cue = 0;
        if (State == 0)
        {
            Follow(owner);
            if (lethalHit)
            {
                Health = 0;
                State = 2;
                Step = 0;
                OwnerConditionWrite = 0;
                cue = 0x3E;
            }
        }
        else
            switch (Step)
            {
                case 0:
                    Follow(owner);
                    Origin += (12 * Facing.GetHorizontalSignal(), 0);
                    upward = 0x480;
                    gravity = 0x18;
                    Set(6);
                    Step = 2;
                    break;
                case 2:
                    AdvanceAnimation();
                    Move();
                    if (upward < 0)
                        Step = 4;
                    break;
                case 4:
                    AdvanceAnimation();
                    Move();
                    if (OverlapsOwner(owner))
                    {
                        OwnerConditionWrite = 0x80;
                        upward = 0;
                        gravity = 0;
                        Step = 6;
                    }
                    break;
                case 6:
                    Set(9);
                    Health = 1;
                    Step = 8;
                    Attach(owner);
                    break;
                case 8:
                    Attach(owner);
                    break;
            }
        lethalHit = false;
        return cue;
    }

    private void Attach(DiskBoyShieldOwner owner)
    {
        if ((owner.ShieldCondition & 0x80) == 0)
        {
            State = 0;
            Step = 0;
            Follow(owner);
            return;
        }
        // $06:D5F9, indexed by the body's low-seven animation flags * 2.
        int index = owner.AnimationFlags & 127;
        if (index >= AttachOffsets.Length)
            throw new InvalidOperationException("Unknown native shield reattachment pose offset.");
        Vector fraction = Origin - Origin.RoundToFloor();
        Origin = new Vector(owner.Origin.X.Floor(), owner.Origin.Y.Floor() - AttachOffsets[index]) + fraction;
    }
    private void Follow(DiskBoyShieldOwner owner)
    {
        Origin = owner.Origin.RoundToFloor() + (Origin - Origin.RoundToFloor());
        Facing = owner.Facing;
    }
    private void Move()
    {
        upward = unchecked((short) (upward - gravity));
        Origin += Velocity;
    }
    private bool OverlapsOwner(DiskBoyShieldOwner owner)
    {
        int sx = Origin.X.Floor() + (Facing == Direction.RIGHT ? 2 : -2), sy = Origin.Y.Floor();
        int bx = owner.Origin.X.Floor() + (owner.Facing == Direction.RIGHT ? 1 : -1), by = owner.Origin.Y.Floor() + 2;
        return System.Math.Abs(sx - bx) <= 16 && System.Math.Abs(sy - by) <= 24;
    }
    private void Set(int selector)
    {
        var data = DiskBoy08.Data.Art.OriginalAnimation;
        Animation.Set(data.Table, selector, data.Read);
    }
    private void AdvanceAnimation()
    {
        var data = DiskBoy08.Data.Art.OriginalAnimation;
        Animation.Advance(data.Table & 0xFF0000, data.Read);
    }
}
