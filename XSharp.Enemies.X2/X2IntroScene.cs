using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IStageArrival, IPlayerControlSource, IPlayerPoseEffect, ICameraConstraintRequestObserver
{
    [XSharp.Serialization.NamedSnapshotOnly] private X2IntroControl? ride;
    [XSharp.Serialization.NamedSnapshotOnly] private bool controlling, previousInvincibility, unconstrained;
    internal X2IntroControl? Ride => ride;

    bool IStageArrival.ShowOpeningReady => false;

    bool IStageArrival.TryBeginReady()
    {
        if (introBike == null || Engine.CurrentGame != OriginalGame.X2 || Engine.CurrentStage != 0 ||
            Engine.CurrentLevelPackage?.NativeControllersEnabled == false || Engine.Player.NoClip ||
            Engine.CurrentCheckpoint is not { Point: 0 } start)
            return false;
        introBike = new();
        ride = new(start.CameraPos, start.CharacterPos.X.Floor());
        controlling = false;
        unconstrained = Engine.Camera.NoConstraints;
        Engine.Camera.FocusOn = null;
        Engine.Camera.NoConstraints = true;
        Engine.Player.Origin = start.CharacterPos;
        StartRoad();
        return true;
    }

    void IStageArrival.AdvanceReady(bool release)
    {
        if (ride == null) return;
        ride.AdvanceReady();
        // SpawnPlayer first restores the saved checkpoint and follows
        // the player. $E166 has already advanced the effective bound.
        var camera = Engine.Camera;
        camera.FocusOn = null;
        camera.StopMoving();
        camera.SetOrigin(ride.CameraX + camera.Width / 2, ride.CameraY + camera.Width / 2, false);
        Engine.Player.Origin = (ride.SpawnX, Engine.Player.Origin.Y);
        if (release) AlignLogicClock(0);
    }

    bool IStageArrival.TryBeginPlayer(Player player)
    {
        if (ride is not { State: X2IntroControl.Phase.Arriving }) return false;
        previousInvincibility = player.Invincible;
        player.Invincible = true;
        return controlling = true;
    }

    bool IPlayerControlSource.ControlsPlayer(Player player) =>
        controlling && player == Engine.Player && ride is { State: not X2IntroControl.Phase.Done };

    void ICameraConstraintRequestObserver.OnCameraConstraintsRequested(Box bounds)
    {
        if (ride is { State: X2IntroControl.Phase.Ride }) ride.CameraLock();
    }

    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player)
    {
        var scene = ride!;
        var before = scene.State;
        var frame = scene.Advance(player.Origin, player.Landed, CurrentLogicCounter, Engine.RNG);
        if (scene.RequestBikes)
        {
            X2IntroBike.TrySpawn(this, X2IntroBike.Actor.Rider);
            X2IntroBike.TrySpawn(this, X2IntroBike.Actor.Partner);
        }
        if (scene.RequestFlyby) X2IntroBike.TrySpawn(this, X2IntroBike.Actor.Flyby);
        if (scene.Exhaust is Vector origin)
            X2IntroBike.TrySpawn(this, X2IntroBike.Actor.Exhaust, origin, frame.Velocity);
        if (scene.RequestLanding) X2IntroBike.TrySpawn(this, X2IntroBike.Actor.Landing);
        if (scene.State == X2IntroControl.Phase.Falling && before != scene.State) player.EndArrivalBypass(this);

        // The camera pass owns publication and column scanning. Its
        // previous scroll must still be the preceding update's position.
        Engine.Camera.MoveToLeftTop((scene.CameraX, scene.CameraY), (8, 8));
        if (scene.State == X2IntroControl.Phase.Done)
        {
            var box = Engine.CameraConstraintsBox;
            Engine.CameraConstraintsBox = new Box(scene.CameraX, box.Top, box.Right - scene.CameraX, box.Height);
            Engine.Camera.NoConstraints = unconstrained;
            Engine.Camera.FocusOn = player;
            player.CanGoOutOfCameraBounds = false;
            player.Invincible = previousInvincibility;
            player.ReleaseSceneInput(this);
            controlling = false;
        }
        return frame;
    }

    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player)
    {
        if (!controlling || player != Engine.Player || ride == null) return null;
        // After the jump the introductory sequence uses its own rider images.
        var gear = Engine.PlayerArmorEquipment;
        if (ride.Pose is 104 or 105 or 106 &&
            (gear.Helmet?.Game == OriginalGame.X2 || gear.Arms?.Game == OriginalGame.X2 ||
             gear.Legs?.Game == OriginalGame.X2 || gear.Body?.Game == OriginalGame.X2) &&
            RideChaserPilot.Select(Engine, ride.Pose) is { } mounted)
            return mounted;

        int index = ride.Pose switch { 104 => 0, 106 => 1, 105 => 2, 23 => 3, 24 => 4, 25 => 5, 0 => 6, _ => -1 };
        return index >= 0 ? new(X2IntroBike.RiderSheet, index) : null;
    }

    internal bool PublishBike(Vector origin) => introBike!.Advance(origin);
    internal Vector BikeOrigin => introBike!.Origin;
    internal bool BikeBraking => introBike!.Braking;
    internal bool BikeDetached => introBike!.Detached;
}
