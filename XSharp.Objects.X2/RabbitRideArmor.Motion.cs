using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Objects.X2;

public sealed partial class RabbitRideArmor : IPlayerUpdateObserver
{
    [NotSerializable] private bool advancedBeforePlayer;

    protected override bool OnPreThink()
    {
        advancedBeforePlayer = false;
        return base.OnPreThink();
    }

    void IPlayerUpdateObserver.BeforePlayerUpdate(Player player)
    {
        if (!Engine.UpdatePlayerPhysicsBeforeActors || Engine.Paused || Engine.FreezingSprites ||
            !Alive || MarkedToRemove || advancedBeforePlayer || RetireOutsideWindow())
            return;

        // $00:CE92 dispatches the singleton before $00:CEA4 consumes
        // the pending player command. Use the same input sample in both
        // controllers, including the held keys on the exit visit.
        // $03:8002 copies both words unconditionally. $03:8C98 can
        // spend the charge countdown while the vehicle is still empty.
        held = player.Keys;
        pressed = held & ~player.LastKeys;
        AdvanceControl(beforePlayer: true);
        if (Alive && !MarkedToRemove)
        {
            DoPhysics();
            CompleteVehicleMotion(beforePlayer: true);
        }
        advancedBeforePlayer = true;
    }

    void IPlayerUpdateObserver.AfterPlayerMotion(Player player) { }

    private void CompleteVehicleMotion(bool beforePlayer)
    {
        SynchronizeRider();
        if (PunchActive && fistPool?.Target?.Pool is { } record)
        {
            // $01:A920 copies the post-terrain integer coordinates only.
            // The weapon's recycled +4 and +7 are independent of the hull.
            record.WriteRetainedWord(Index, 5, unchecked((ushort) Origin.X.Floor()));
            record.WriteRetainedWord(Index, 8, unchecked((ushort) Origin.Y.Floor()));
        }
        // $03:80EE mirrors the completed move before $03:89B3 can eject
        // an occupied vehicle. Ordinary exit already ran inside $03:84F7.
        if (Control.EjectThisFrame && Control.OccupiedAtBreakup && Rider != null)
            LaunchRider(beforePlayer);
    }

    private void LaunchRider(bool beforePlayer)
    {
        // $03:87E0..87FE clears X velocity and sets a separate steering limit.
        Vector velocity = (0, -FixedSingle.FromSubpixels(RabbitRideArmorControl.JumpSpeed));
        var speed = FixedSingle.FromSubpixels(Control.ExitHorizontalSpeed);
        if (beforePlayer)
            Rider.DismountVehicleBeforeUpdate(velocity, speed);
        else
            Rider.DismountVehicle(velocity, speed);
    }

    // $08:CE12/CE2F/CE46 stop at the first contact. The active shape
    // supplies the horizontal radius, including its positive endpoint.
    protected override bool UseInclusiveWorldFloorProbes => true;
    protected override bool UseThreePointWorldFloorProbes => true;

    // $08:D509..D5B4. The hull can stand two pixels inside the spike
    // tile. This does not shorten the hull against ordinary terrain.
    protected override int LethalSpikeFloorInset => 2;

    // $08:CD75 resolves sides before $08:CE12 tests the new center.
    // A geometric sweep on a slope would change both subpixel bytes.
    protected override bool ResolveFloorAfterHorizontalSweep => Control.MoveThisFrame && Control.MovementY == 0;

    protected override CollisionFlags GetHorizontalCollisionIgnoreFlags(SpriteCollider collider) =>
        collider == worldCollider ? CollisionFlags.SLOPE : base.GetHorizontalCollisionIgnoreFlags(collider);

    protected override bool TryGetSlopeMotion(SpriteCollider collider, FixedSingle dx, out Vector motion)
    {
        motion = (dx, 0);
        if (collider != worldCollider || !ResolveFloorAfterHorizontalSweep)
            return false;

        int reach = collider.Underwater ? 6 : 4;
        bool ramp = TrySampleSlope(collider, dx, out var material, out var correction, reach);
        if (material == CollisionData.LETHAL_SPIKE) correction += LethalSpikeFloorInset;
        if (!ramp && (!material.IsSolidBlock() || correction.Abs > reach))
            return false;

        motion = (dx, correction);
        return true;
    }

    public override bool Landed => Velocity.Y >= 0 && LiftContact == Direction.DOWN ||
        base.Landed && (Phase != RabbitRideArmorState.Falling || WasLanded ||
            !CheckCollisionWithWorld || !WorldCollider.LandedOnBlock ||
            CheckCollisionWithSolidSprites && SpriteCollider.Landed);

    protected override void OnVerticalCollision(SpriteCollider collider, Vector requestedOrigin, Direction direction)
    {
        base.OnVerticalCollision(collider, requestedOrigin, direction);
        // With +2F set, $08:CDEF removes the lookahead. Touching the
        // adjacent pixel is one visit early for a falling flat-floor hit.
        if (direction == Direction.DOWN && collider == worldCollider && collider.LandedOnBlock &&
            requestedOrigin.Y.Floor() > collider.Box.Origin.Y.Floor())
            WasLanded = true;
    }

    // $08:CE4C skips side probes when integer X did not change. $08:CD5E
    // similarly reports a ceiling only on a correcting upward sweep.
    // Moving platforms still supply contact independently of world tiles.
    public override bool BlockedLeft => LiftContact == Direction.LEFT || base.BlockedLeft &&
        (CheckCollisionWithSolidSprites && SpriteCollider.BlockedLeft ||
         Control.MoveThisFrame && RequestedPhysicsOrigin.X.Floor() < Origin.X.Floor());

    public override bool BlockedRight => LiftContact == Direction.RIGHT || base.BlockedRight &&
        (CheckCollisionWithSolidSprites && SpriteCollider.BlockedRight ||
         Control.MoveThisFrame && RequestedPhysicsOrigin.X.Floor() > Origin.X.Floor());

    public override bool BlockedUp => LiftContact == Direction.UP || base.BlockedUp &&
        (CheckCollisionWithSolidSprites && SpriteCollider.BlockedUp ||
         Control.MoveThisFrame && RequestedPhysicsOrigin.Y.Floor() < Origin.Y.Floor());
}
