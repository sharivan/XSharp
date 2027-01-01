using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Disk Boy body $05:8C79..8E52. Shield and projectile own separate native controllers.
/// The two raw context bytes remain explicit inputs until their host adapters are verified.</summary>
[XSharp.Serialization.Serializable]
internal sealed class DiskBoyMotion
{
    internal Vector Origin
    {
        get; private set;
    }
    private short upward;
    internal Vector Velocity => (0, FixedSingle.FromSubpixels(-upward));
    internal byte State
    {
        get; private set;
    }
    internal byte Step
    {
        get; private set;
    }
    internal byte Timer
    {
        get; private set;
    }
    internal byte ProximityBand
    {
        get; private set;
    }
    internal byte ShieldCondition { get; set; } = 1;
    internal bool ShieldVisible { get; private set; } = true;
    internal bool DiskOutstanding
    {
        get; set;
    }
    internal bool RequestsDisk
    {
        get; private set;
    }
    internal Direction Facing
    {
        get;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal DiskBoyMotion(Vector origin, int playerX, byte retainedBand = 0)
    {
        Origin = origin;
        ProximityBand = retainedBand;
        Facing = playerX >= origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
        Set(0);
    }

    internal void HoldCrystalPose()
    {
        // $01:8E4C clears +02 while selecting mode 06. +03 is retained.
        State = 0;
        Set(4);
    }

    internal byte Advance(int playerX, byte context1F1E, byte contextA07, Func<ushort> random,
        Func<Vector, CollisionData> collisionAt, Func<bool>? allocateDisk = null)
    {
        RequestsDisk = false;
        byte cue = 0;
        // $05:8C88 immediately dispatches the new state again while step is zero.
        for (int dispatch = 0; dispatch < 16; dispatch++)
        {
            switch (State)
            {
                case 0:
                    ProximityBand = 0;
                    if (System.Math.Abs(playerX - Origin.X.Floor()) < 128)
                        ProximityBand = context1F1E != 0 ? (byte) 1 : contextA07 != 0 ? (byte) 2 : (byte) 3;
                    State = Choose(ProximityBand, random);
                    Step = 0;
                    break;
                case 2:
                    WaitForShield();
                    break;
                case 4:
                    if (Step == 0)
                    {
                        Set(1);
                        ShieldVisible = false;
                        Step = 2;
                    }
                    else
                    {
                        AdvanceAnimation();
                        if ((Animation.Flags & 128) != 0)
                        {
                            State = 2;
                            Step = 0;
                        }
                        else if (Animation.Flags != 0)
                        {
                            cue = 0x3B;
                            RequestsDisk = true;
                            // The cue precedes the allocation, including an exhausted pool.
                            if (allocateDisk?.Invoke() != false)
                                DiskOutstanding = true;
                        }
                    }
                    break;
                case 6:
                    if (Step == 0)
                    {
                        upward = 0x507;
                        ShieldVisible = false;
                        Set(3);
                        Step = 2;
                    }
                    else if (Step == 2)
                    {
                        Move();
                        if (upward < 0)
                            Step = 4;
                    }
                    else if (Step == 4)
                    {
                        Move();
                        if (ResolveFloor(collisionAt))
                        {
                            cue = 9;
                            Set(2);
                            Step = 6;
                        }
                    }
                    else
                    {
                        AdvanceAnimation();
                        if ((Animation.Flags & 128) != 0)
                        {
                            State = 2;
                            Step = 0;
                        }
                    }
                    break;
                default:
                    throw new InvalidOperationException("Invalid Disk Boy body state.");
            }
            if (Step != 0)
                return cue;
        }
        throw new InvalidOperationException("Disk Boy state dispatch did not yield.");
    }

    internal static byte Choose(byte band, Func<ushort> random)
    {
        if (band == 0)
            return 2;
        int roll = random() & 15;
        return band switch
        {
            1 => roll < 10 ? (byte) 2 : roll < 12 ? (byte) 4 : (byte) 6,
            2 => roll < 2 ? (byte) 2 : roll < 6 ? (byte) 4 : (byte) 6,
            3 => roll < 12 ? (byte) 4 : (byte) 6,
            _ => throw new ArgumentOutOfRangeException(nameof(band))
        };
    }

    private void WaitForShield()
    {
        if (Step == 0)
        {
            ShieldCondition = 1;
            ShieldVisible = true;
            Set(8);
            Timer = 60;
            Step = 2;
        }
        switch (Step)
        {
            case 2:
                if (ShieldCondition != 0)
                {
                    Timer = unchecked((byte) (Timer - 1));
                    if (Timer == 0)
                    {
                        State = 0;
                        Step = 0;
                    }
                }
                else
                {
                    Set(4);
                    Step = 4;
                }
                break;
            case 4:
                AdvanceAnimation();
                if ((Animation.Flags & 128) != 0)
                {
                    Set(5);
                    Step = 6;
                }
                goto case 6;
            case 6:
                if (ShieldCondition == 0)
                    break;
                Set(7);
                Step = 8;
                goto case 8;
            case 8:
                AdvanceAnimation();
                if ((Animation.Flags & 128) != 0)
                {
                    ShieldCondition = 1;
                    State = 0;
                    Step = 0;
                }
                break;
        }
    }

    private void Move()
    {
        upward = unchecked((short) (upward - 64));
        Origin += Velocity;
    }
    private bool ResolveFloor(Func<Vector, CollisionData> collisionAt)
    {
        // $06:D5D7 terrain center (0,2), half extents (11,16).
        int x = Origin.X.Floor(), foot = Origin.Y.Floor() + 22;
        if (!collisionAt((x - 11, foot)).IsSolidBlock() && !collisionAt((x, foot)).IsSolidBlock() && !collisionAt((x + 11, foot)).IsSolidBlock())
            return false;
        Origin = (Origin.X, ((foot & ~15) - 19) + (Origin.Y - Origin.Y.Floor()));
        return true;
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
