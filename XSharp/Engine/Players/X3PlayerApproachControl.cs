using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $04:D24B requests action $66 on foot or action $26 on the mounted chassis.</summary>
[Serializable]
public sealed class X3PlayerApproachControl
{
    private enum Step { Inactive, Initial, Falling, ChooseDirection, Walk, Stationary, Release, Mounted }
    private Step step;
    private int destination;
    private EntityReference<Player> pilot;
    private EntityReference<ChimeraRideArmor> vehicle;

    public void Begin(BaseEngine engine, Entity owner, int targetX)
    {
        if (engine.Player is not { Alive: true, Dying: false, IsCaptured: false, CrossingBossDoor: false } player)
            return;

        // MountVehicle already owns the pilot's input lock. Control the
        // chassis alone, so the rider stays mounted on release or cancellation.
        if (player.MountedVehicle is ChimeraRideArmor { StationHeld: false } armor)
        {
            vehicle = engine.Entities.GetReferenceTo(armor);
            armor.BeginSceneApproach(targetX);
            step = Step.Mounted;
            return;
        }
        if (player.MountedVehicle != null || !player.TryLockSceneInput(owner)) return;
        pilot = engine.Entities.GetReferenceTo(player);
        destination = targetX;
        step = Step.Initial;
    }

    public bool Stationary => step == Step.Stationary;

    public bool Controls(Player player) => step is not (Step.Inactive or Step.Mounted) &&
        pilot?.Target == player && player is { Alive: true, Dying: false, CrossingBossDoor: false, IsCaptured: false };

    public void End(Entity owner, bool cancelled = false)
    {
        pilot?.Target?.ReleaseSceneInput(owner);
        if (step == Step.Mounted)
            vehicle?.Target?.EndSceneApproach();
        vehicle = null;
        if (cancelled || step is Step.Inactive or Step.Mounted)
        {
            step = Step.Inactive;
            pilot = null;
        }
        else step = Step.Release;
    }

    public PlayerControlFrame Advance(Player player)
    {
        if (step == Step.Release)
        {
            step = Step.Inactive;
            pilot = null;
            player.PrimeX3ApproachCharge();
            player.RestartIdleAfterX3Wait();
            return new(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, ResetMovement: true);
        }
        // $04:A1C9 selects the unarmed idle/fall pose before $04:A1EF
        // requests the walk. The regular firing clock is suspended here.
        if (step == Step.Initial) player.EndFiringPose();
        var result = Tick(player.Origin.X.Floor(), player.HasFloorContact, player.Velocity, player.Direction);
        player.Direction = result.Direction;
        player.AdvanceX3ApproachPose(result.Frame);
        return result.Frame;
    }

    // $04:A1BA..A243. Keep stored velocity separate from requested motion.
    // In particular, support is tested before moving and a turn takes one visit.
    internal (PlayerControlFrame Frame, Direction Direction) Tick(int x, bool floor, Vector velocity, Direction facing)
    {
        var zero = Vector.NULL_VECTOR;
        switch (step)
        {
            case Step.Initial:
                step = floor ? Step.ChooseDirection : Step.Falling;
                return (new(floor ? velocity : zero, zero, floor ? PlayerState.STAND : PlayerState.FALL, true), facing);
            case Step.Falling:
                if (floor)
                {
                    step = Step.ChooseDirection;
                    return (new(velocity, zero, PlayerState.FALL, AnimationStart: -1), facing);
                }
                velocity += (0, FixedSingle.FromSubpixels(0x40));
                return (new(velocity, velocity, PlayerState.FALL, AnimationStart: -1), facing);
            case Step.ChooseDirection:
                step = Step.Walk;
                int speed = x < destination ? 0x178 : -0x178;
                return (new((FixedSingle.FromSubpixels(speed), velocity.Y), zero, PlayerState.WALK),
                    speed < 0 ? Direction.LEFT : Direction.RIGHT);
            case Step.Walk:
                if (System.Math.Abs(x - destination) < 2)
                {
                    step = Step.Stationary;
                    return (new(velocity, zero, PlayerState.STAND), Direction.RIGHT);
                }
                if (!floor) step = Step.Initial;
                return (new(velocity, floor ? (velocity.X, 0) : zero, PlayerState.WALK, AnimationStart: -1), facing);
            case Step.Stationary:
                return (new(velocity, zero, PlayerState.STAND, AnimationStart: -1), Direction.RIGHT);
            default:
                throw new System.InvalidOperationException("The player has no active approach.");
        }
    }
}
