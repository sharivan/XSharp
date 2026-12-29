using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Pose = XSharp.Bosses.X1.Rt55JAnimation.Pose;

namespace XSharp.Bosses.X1;

internal interface IRt55JScene
{
    Vector Target { get; }
    byte Material(int x, int y);
    byte Roll();
    bool RequestClaw(bool throwing);
    void PlaceCaptive(Vector center);
    void Land();
    void Explode();
    void Retire();
}

/// <summary>Regular $09. Terrain is sampled after integrating a signed 8.8
/// displacement. Landing, attack release and recovery use animation events.</summary>
[XSharp.Serialization.Serializable]
internal sealed class Rt55JControl
{
    internal enum Action : byte { Jump = 2, Fall = 4, Idle = 6, Attack = 8, Defeat = 10 }
    internal enum Reply : byte { Pending, Returned, Captured = 128 }
    private byte below, side, airborne, decrement, gravity;
    internal Action Phase { get; private set; }
    internal byte Step { get; private set; }
    internal Vector Center { get; private set; }
    internal short Horizontal { get; private set; }
    internal short Upward { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    internal bool Right { get; private set; }
    internal bool GuardOpen { get; private set; }
    internal Reply ClawReply { get; private set; }
    internal int Remaining { get; private set; }
    internal Rt55JAnimation PoseClock { get; private set; } = new();

    internal void Initialize(Vector center, byte retainedDecrement)
    {
        Center = center;
        Horizontal = Upward = 0;
        below = side = gravity = 0;
        decrement = retainedDecrement;
        airborne = 0xFF;
        Right = GuardOpen = false;
        Phase = Action.Fall;
        Step = 0;
        Remaining = 0;
        ClawReply = Reply.Pending;
        PoseClock.Set(Pose.Fall);
    }

    internal void Tick(IRt55JScene scene)
    {
        switch (Phase)
        {
            case Action.Jump: Jump(scene); break;
            case Action.Fall: Fall(scene); break;
            case Action.Idle: Idle(scene); break;
            case Action.Attack: Attack(scene); break;
            case Action.Defeat:
                if (Step == 0)
                {
                    Step = 1;
                    Remaining = 120;
                }
                scene.Explode();
                if (--Remaining == 0)
                    scene.Retire();
                break;
        }
    }

    // $81:CCA9. X can cross the body during the startup without
    // retargeting the jump. The launch visit also integrates.
    private void Jump(IRt55JScene scene)
    {
        if (Step == 0)
        {
            int dx = scene.Target.X.Floor() - Center.X.Floor();
            Right = dx >= 0;
            Horizontal = unchecked((short)(dx * 4));
            Upward = 1560;
            gravity = 48;
            PoseClock.Set(Pose.Jump);
            Step = 2;
        }
        if (Step == 2)
        {
            PoseClock.Tick();
            if (PoseClock.Marker < 128)
                return;
            Step = 4;
            Move(scene);
            return;
        }
        Move(scene);
        if (Upward < 0)
        {
            Phase = Action.Fall;
            Step = 0;
        }
    }

    private void Fall(IRt55JScene scene)
    {
        if (Step == 0)
        {
            Step = 2;
            PoseClock.Set(Pose.Fall);
            Upward = 0;
            gravity = 48;
        }
        if (Step == 2)
        {
            byte contact = Move(scene);
            PoseClock.Tick();
            if ((contact & 4) != 0)
            {
                Step = 4;
                PoseClock.Set(Pose.Land);
                scene.Land();
            }
            return;
        }
        PoseClock.Tick();
        if (PoseClock.Marker >= 128)
            Recover(false);
    }

    private byte Move(IRt55JScene scene)
    {
        Horizontal = unchecked((short)(Horizontal - decrement));
        Upward = unchecked((short)(Upward - gravity));
        var result = X1EnemyTerrain.Resolve(Center + Velocity,
            (ushort)Center.X.Floor(), (ushort)Center.Y.Floor(), Upward, gravity, airborne, Right,
            new(0, 2, 25, 30, 16), p => scene.Material(p.X, p.Y), below, side);
        Center = result.Origin;
        below = result.Below;
        side = result.Side;
        airborne = result.Airborne;
        gravity = result.Gravity;
        return result.Contact;
    }

    private void Idle(IRt55JScene scene)
    {
        if (Step == 0)
        {
            Step = 1;
            PoseClock.Set(Pose.Idle);
        }
        Right = scene.Target.X.Floor() >= Center.X.Floor();
        if (--Remaining == 0)
        {
            Step = 0;
            Phase = ChooseAttack(Center, Right, scene) ? Action.Attack : Action.Jump;
        }
        PoseClock.Tick();
    }

    // $81:CEF9 checks the three raw materials before distance or RNG.
    // Only a player above the body is subject to the vertical cutoff.
    internal static bool ChooseAttack(Vector center, bool right, IRt55JScene scene)
    {
        int x = center.X.Floor(), y = center.Y.Floor();
        for (int dx = 22; dx <= 54; dx += 16)
            if (scene.Material(x + (right ? dx : -dx), y + 12) >= 0x34)
                return false;
        return System.Math.Abs(scene.Target.X.Floor() - x) < 128 &&
            y - scene.Target.Y.Floor() < 128 && (scene.Roll() & 31) < 22;
    }

    private void Attack(IRt55JScene scene)
    {
        if (Step == 0)
        {
            Step = 2;
            Right = scene.Target.X.Floor() >= Center.X.Floor();
            PoseClock.Set(Pose.Cast);
            return;
        }
        PoseClock.Tick();
        switch (Step)
        {
            case 2 when PoseClock.Marker == 0:
            case 6 when PoseClock.Marker == 0:
                bool throwing = Step == 6;
                Step += 2;
                ClawReply = Reply.Pending;
                GuardOpen = scene.RequestClaw(throwing);
                if (!GuardOpen)
                    ClawReply = Reply.Returned;
                break;
            case 4 when ClawReply == Reply.Captured:
                Step = 6;
                GuardOpen = false;
                PoseClock.Set(Pose.Throw);
                Hold(scene);
                break;
            case 6:
                Hold(scene);
                break;
            case 4 when ClawReply == Reply.Returned:
            case 8 when ClawReply != Reply.Pending:
                Recover(true);
                break;
        }
    }

    private void Hold(IRt55JScene scene)
    {
        var (dx, dy) = PoseClock.Marker switch
        {
            2 or 4 => (26, -45),
            3 => (32, -51),
            5 => (17, 9),
            _ => throw new System.InvalidOperationException("Unexpected RT-55J grip marker.")
        };
        scene.PlaceCaptive(Center.RoundToFloor() + (Right ? -dx : dx, dy));
    }

    internal void ReturnClaw(bool captured) => ClawReply = captured ? Reply.Captured : Reply.Returned;
    internal void Pull(int pixels) => Center += (pixels, 0);

    private void Recover(bool resetPose)
    {
        Phase = Action.Idle;
        Step = 0;
        GuardOpen = false;
        Remaining = 60;
        if (resetPose)
            PoseClock.Set(Pose.Idle);
    }

    internal void Defeat()
    {
        Phase = Action.Defeat;
        Step = 0;
    }
}
