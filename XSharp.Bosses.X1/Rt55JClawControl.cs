using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Pose = XSharp.Bosses.X1.Rt55JAnimation.Pose;

namespace XSharp.Bosses.X1;

internal interface IRt55JClawScene
{
    byte Material(int x, int y);
    byte Roll();
    bool PlayerLocked { get; }
    int Clock { get; }
    void PlaceCaptive(Vector position);
    void Return(bool captured);
    void Pull(int pixels);
    void DragDust();
    void StrikeWall(bool carrying);
}

/// <summary>Hostile $07, $81:AE15. Movement runs before the body and
/// its reply is consumed by the body on the same regular pass.</summary>
[XSharp.Serialization.Serializable]
internal sealed class Rt55JClawControl
{
    internal enum Action : byte
    {
        Extend = 2, Wait = 4, Wall = 6, Return = 8, Carry = 10,
        Pull = 12, Throw = 14, Detached = 16
    }

    private byte below, side, airborne;
    internal Action Phase { get; private set; }
    internal int Step { get; private set; }
    internal bool Right { get; private set; }
    internal Vector Center { get; private set; }
    internal int Anchor { get; private set; }
    internal int Remaining { get; private set; }
    internal bool PausedLinks { get; private set; }
    internal bool CanGrab { get; private set; }
    internal short Horizontal { get; private set; }
    internal short Upward { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    internal Rt55JAnimation PoseClock { get; private set; } = new();
    private int Sign => Right ? 1 : -1;

    internal void Initialize(Vector start, bool right, bool grab, bool throwing)
    {
        Right = right;
        Step = Remaining = 0;
        below = side = airborne = 0;
        Center = start + (Sign * 36, 0);
        Anchor = Center.X.Floor();
        Horizontal = (short)(Sign * (throwing ? 2048 : 1536));
        Upward = 0;
        CanGrab = grab && !throwing;
        PausedLinks = false;
        PoseClock.Set(throwing ? Pose.Ball : Pose.Claw);
        Phase = throwing ? Action.Throw : Action.Extend;
    }

    internal void Capture()
    {
        Phase = Action.Carry;
        Horizontal = 0;
        PoseClock.Set(Pose.Ball);
    }

    internal void Detach()
    {
        Phase = Action.Detached;
        Step = 0;
        CanGrab = false;
    }

    internal void Tick(IRt55JClawScene scene)
    {
        switch (Phase)
        {
            case Action.Extend:
                RetractSpeed();
                Center += Velocity;
                if ((Resolve(scene) & 3) != 0)
                {
                    CanGrab = false;
                    PausedLinks = true;
                    Wall(scene, false);
                    return;
                }
                if (Horizontal == 0)
                {
                    Remaining = 30;
                    CanGrab = false;
                    Phase = Action.Wait;
                }
                PoseClock.Tick();
                return;
            case Action.Wait:
                if (--Remaining == 0)
                    Phase = Action.Return;
                PoseClock.Tick();
                return;
            case Action.Wall:
                if (--Remaining != 0)
                    return;
                Horizontal = 0;
                PausedLinks = false;
                if (scene.PlayerLocked || (scene.Roll() & 1) != 0)
                    Phase = Action.Return;
                else
                {
                    Phase = Action.Pull;
                    Remaining = 20;
                }
                return;
            case Action.Return:
            case Action.Carry:
                if (Phase == Action.Return)
                    PoseClock.Tick();
                RetractSpeed();
                Center += Velocity;
                if (Phase == Action.Carry)
                    scene.PlaceCaptive(Center.RoundToFloor());
                if (Sign * (Center.X.Floor() - Anchor) <= 0)
                    scene.Return(Phase == Action.Carry);
                return;
            case Action.Pull:
                if (Remaining > 0 && --Remaining != 0)
                    return;
                int amount = (scene.Clock & 3) switch { 0 => 5, 2 => 3, _ => 0 };
                Anchor += Sign * amount;
                scene.Pull(Sign * amount);
                // $81:B056 compares the free end against the moving
                // anchor using carry. Equality releases only on the left.
                if ((Center.X.Floor() >= Anchor) != Right)
                    scene.Return(false);
                if ((scene.Clock & 3) == 0)
                    scene.DragDust();
                return;
            case Action.Throw:
                Center += Velocity;
                if ((Resolve(scene) & 3) != 0)
                    Wall(scene, true);
                else
                    scene.PlaceCaptive(Center.RoundToFloor());
                return;
            case Action.Detached:
                if (Step == 0)
                {
                    Step = 2;
                    Upward = 1024;
                }
                if (Step == 2 && (Resolve(scene) & 4) != 0)
                {
                    Step = 4;
                    Upward = 768;
                }
                Upward = unchecked((short)(Upward - 64));
                Center += Velocity;
                return;
        }
    }

    private void RetractSpeed() => Horizontal = unchecked((short)(Horizontal - Sign * 48));

    private void Wall(IRt55JClawScene scene, bool carrying)
    {
        scene.StrikeWall(carrying);
        PoseClock.Set(Pose.Claw);
        Phase = Action.Wall;
        Remaining = carrying ? 30 : 60;
    }

    private byte Resolve(IRt55JClawScene scene)
    {
        Vector previous = Phase == Action.Detached ? Center : Center - Velocity;
        var result = X1EnemyTerrain.Resolve(Center, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            Upward, Phase == Action.Detached ? (byte)64 : (byte)0, airborne, Right,
            new(0, 0, 8, 12, 5), p => scene.Material(p.X, p.Y), below, side);
        Center = result.Origin;
        below = result.Below;
        side = result.Side;
        airborne = result.Airborne;
        return result.Contact;
    }

    // $81:F223. Use the integer distance and unsigned 16-bit product
    // before division. All ten links share the anchor correction.
    internal int LinkX(int ordinal)
    {
        int distance = System.Math.Abs(Anchor - Center.X.Floor());
        return Anchor + Sign * (unchecked((ushort)(ordinal * distance)) / 10 - 10);
    }
}
