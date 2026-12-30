using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IStageArrival, IPlayerControlSource, IPlayerPoseEffect, IX2PilotPresentation, ICameraConstraintRequestObserver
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
            // $08:A89D ends with the same near limit in $1E66 and
            // $1E6E. Replace the request queued while follow was off.
            Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
                new CameraConstraintRequest(scene.CameraX, box.Right, box.Top, box.Bottom, CameraConstraintEdges.Left));
            Engine.Camera.NoConstraints = unconstrained;
            Engine.Camera.FocusOn = player;
            player.CanGoOutOfCameraBounds = false;
            player.Invincible = previousInvincibility;
            player.ReleaseSceneInput(this);
            controlling = false;
        }
        return frame;
    }

    (byte Image, byte Ticks, bool Rebind)? IX2PilotPresentation.GetPilotPose(Player player) =>
        controlling && player == Engine.Player && ride is { Pose: 104 or 105 or 106 or 23 or 24 or 25 or 0 }
            ? ((byte)ride.Pose, (byte)ride.AnimationTicks, false) : null;

    PlayerPoseOverlay? IPlayerPoseEffect.GetPlayerPose(Player player)
    {
        if (!controlling || player != Engine.Player || ride == null) return null;
        // $08:B3A4 keeps the fixed armor slots through the jump and READY.
        var gear = Engine.PlayerArmorEquipment;
        if (ride.Pose is 104 or 105 or 106 &&
            (gear.Helmet?.Game == OriginalGame.X2 || gear.Arms?.Game == OriginalGame.X2 ||
             gear.Legs?.Game == OriginalGame.X2 || gear.Body?.Game == OriginalGame.X2) &&
            RideChaserPilot.Select(Engine, ride.Pose) is { } mounted)
            return mounted;

        int index = ride.Pose switch { 104 => 0, 106 => 1, 105 => 2, 23 => 3, 24 => 4, 25 => 5, 0 => 6, _ => -1 };
        if (index < 0) return null;
        if (index < 3 || gear.Parts == 0) return new(X2IntroBike.RiderSheet, index);

        const string armor = X2IntroBike.ArmorSheet;
        if (Engine.GetSpriteSheetByName(armor)?.FrameCount == 16 &&
            gear.Helmet is null or { Game: OriginalGame.X2 } && gear.Arms is null or { Game: OriginalGame.X2 } &&
            gear.Legs is null or { Game: OriginalGame.X2 } && gear.Body is null or { Game: OriginalGame.X2 })
        {
            int pose = index - 3;
            return new(gear.Helmet == null ? X2IntroBike.RiderSheet : armor, gear.Helmet == null ? index : pose,
                gear.Arms == null ? null : 4 + pose, gear.Legs == null ? null : 8 + pose,
                gear.Body == null ? null : 12 + pose)
            {
                ArmsSheet = armor, LegsSheet = armor, BodySheet = armor
            };
        }

        // Mixed loadouts and older banks can use the ordinary X frames.
        var (sequence, frame) = ride.Pose switch
        {
            23 => ("Jumping", 0), 24 => ("Jumping", 3), 25 => ("GoingUp", 0), _ => ("Stand", 0)
        };
        var row = player.SpriteSheet?.GetFrameSequence(sequence);
        return row != null && row.Count > frame
            ? new(player.SpriteSheetName, row[frame].Index) { UseEquipment = true }
            : new(X2IntroBike.RiderSheet, index);
    }

    internal bool PublishBike(Vector origin) => introBike!.Advance(origin);
    internal Vector BikeOrigin => introBike!.Origin;
    internal bool BikeBraking => introBike!.Braking;
    internal bool BikeDetached => introBike!.Detached;
}
