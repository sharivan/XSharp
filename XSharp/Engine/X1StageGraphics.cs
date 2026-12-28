using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Timing;

namespace XSharp.Engine;

/// <summary>Optional X1 enemies can account for their own work during a graphics load.</summary>
public interface IX1StageGraphicsController
{
    void Measure(ref X1StageGraphicsWork work);
}

/// <summary>The optional X1 object module supplies vehicle state to the main-task estimate.</summary>
public interface IX1VehicleTiming
{
    void Measure(ref X1VehicleMainWork work, int x, int y);
}

public abstract partial class BaseEngine
{
    // Rev 1 $80:D28A selects a restricted type-2 pass during the crossing.
    // The streamed $15 line has activity $01, so its side stays latched.
    internal bool X1PenguinDoorHoldsGraphics =>
        TimeX1Transfers && CurrentLevel == 8 && Boss is ChillPenguin &&
        FreezingSprites && Player is { CrossingBossDoor: true };

    private void ResumePenguinDoorGraphics()
    {
        // The $2E call interrupted the enemy pass ahead of type 2.
        // Complete the waiting side test with the player's current origin.
        var prior = highwayGraphics;
        foreach (var entity in CameraParticipants())
            if (entity is ChangeDynamicPropertyTrigger line)
                line.ObserveX1DoorRelease();
        if (highwayGraphics.Active && highwayGraphics != prior)
            AdvanceHighwayDecoder(X1StageGraphicsWork.DoorMusicReturn);
    }

    private static void MeasureSnowWeapon(ref X1SnowMainWork snow, BusterWeapon shot)
    {
        if (shot.X1ShotPool is { Pool.UsesNativeSlots: true } shots &&
            shots.Pool.TryGetOwnedSlot(shot.Index, out var slot))
        {
            int? freshSlot = shot is BusterLemon { InitialX1GunPose: not null, FrameCounter: 1 }
                ? (slot.Address - 0x1228) / 64 : null;
            snow.Weapon(shots.Pool.ReadRetainedByte(shot.Index, 0x30) != 0, freshSlot);
        }
        else
            snow.Weapon(shot is BusterSemiCharged { Hitting: true });
    }

    private void FinishX1StageGraphics()
    {
        var main = new X1JammingerMainWork();
        var vehicle = new X1VehicleMainWork();
        var snow = new X1SnowMainWork();
        var work = new X1StageGraphicsWork();
        var (parts, tiles) = Player.X1StageGraphicsPose();
        // $81:8B79 reloads the idle cell on the first full wait dispatch,
        // even when the previous door cell used the same image.
        if (highwayGraphics is { Stage: 8, Group: 6 } && Boss is ChillPenguin &&
            BossIntroducing && DelayedAction == Boss.Spawn && DelayedActionFrameCounter == 1 && Player.Standing)
            (parts, tiles) = (8, 32);
        int left = Camera.Left.Floor(), top = Camera.Top.Floor();
        int oldLeft = lastCameraLeftTop.X.Floor(), oldTop = lastCameraLeftTop.Y.Floor();
        foreach (var entity in aliveEntities)
        {
            if (entity.MarkedToRemove || !entity.Alive)
                continue;
            int x = entity.Origin.X.Floor() - left;
            switch (entity)
            {
                case IX1VehicleTiming armor:
                    armor.Measure(ref vehicle, x, entity.Origin.Y.Floor() - top);
                    break;
                case Tombot tombot:
                    vehicle.Tombot(tombot.OriginalControl.Phase, tombot.OriginalControl.Animation.Frame, x, tombot.Visible);
                    break;
                case TombotTakeoffDust smoke:
                    vehicle.TakeoffDust(smoke.OriginalControl.Animation.Frame, x, smoke.Visible);
                    break;
                case TombotLoad cargo:
                    vehicle.TombotLoad(cargo.OriginalControl.Animation.Frame, x, cargo.Visible);
                    break;
                case SnowShooter shooter when shooter.OriginalControl.Alive:
                    snow.Shooter(shooter.OriginalControl.Phase, shooter.OriginalControl.Animation.Frame, x, shooter.Visible);
                    break;
                case SnowShooterShot projectile when projectile.OriginalControl.Alive:
                    snow.Projectile(x, projectile.Visible);
                    break;
                case Snowball ball when ball.OriginalControl.Snapshot.Alive:
                    var state = ball.OriginalControl.Snapshot;
                    snow.Ball(state.Image, x, ball.Visible, ball.Origin.X.Floor() != ball.LastOrigin.X.Floor(),
                        (state.Contact & 4) != 0, state.Phase == 2);
                    break;
                case SnowballDustEffect trail:
                    snow.Dust(x, trail.Visible);
                    break;
                case SnowballDebrisEffect debris when debris.OriginalControl.Alive:
                    snow.Debris(debris.OriginalControl.Image, x, debris.Visible);
                    break;
                case SmallAmmoRecover { UseX1RecoveryMotion: true, DurationFrameCounter: 0 } ammo
                    when ammo.Velocity.Y > 0:
                    snow.FallingAmmo(ammo.Collected);
                    break;
                case CameraLockTrigger { X1RegionIndex: not null } region:
                    snow.CameraRegion(region.IsTouching(Player));
                    break;
                case BossDoor { Orientation: BossDoorOrientation.VERTICAL, State: BossDoorState.READY } door
                    when x is >= 0 and < 256 && door.Origin.Y.Floor() - top is >= 0 and < 224:
                    snow.ClosedDoor();
                    break;
                case ChargingEffect charge when charge.NativeParticleStage > 0 && charge.Visible:
                    snow.Charge(charge.NativeParticleImage, x);
                    break;
                case IX1StageGraphicsController controller:
                    controller.Measure(ref work);
                    break;
                case Jamminger jam:
                    main.Jamminger(jam.OriginalControl.Phase, jam.OriginalControl.Animation.Frame, x, jam.Visible);
                    break;
                case Flammingle bird:
                    main.Flammingle(bird.OriginalControl.Animation.Frame, x, bird.Visible);
                    snow.Flammingle(bird.Visible, bird.OriginalControl is { Phase: 0, Counter: 0 });
                    work.StationaryController();
                    break;
                case Igloo igloo:
                    int oldX = entity.Origin.X.Floor() - oldLeft, oldY = entity.Origin.Y.Floor() - oldTop;
                    vehicle.Igloo(x, oldX, oldY);
                    snow.Igloo(igloo.OriginalSpawner.Phase, oldX, oldY);
                    work.StationaryController();
                    break;
                case BusterLemon lemon:
                    main.Shot(1, x, lemon.Visible);
                    MeasureSnowWeapon(ref snow, lemon);
                    work.Shot(1, x);
                    break;
                case BusterSemiCharged shot:
                    int shotParts = shot.Hitting || shot.Exploding ? 6 : 8;
                    if (shot.Hitting && shot.InitialX1GunPose.HasValue && shot.X1ImpactTicks > 0)
                    {
                        var impact = X1StageGraphicsWork.SemiChargeImpactPose(shot.X1ImpactTicks);
                        shotParts = impact.Parts;
                        tiles += impact.Tiles;
                    }
                    main.Shot(shotParts, x, shot.Visible);
                    MeasureSnowWeapon(ref snow, shot);
                    work.Shot(shotParts, x);
                    break;
                case X1FullCharge charged:
                    tiles += charged.X1TransferTiles;
                    main.Shot(charged.X1TransferParts, x, charged.Visible);
                    MeasureSnowWeapon(ref snow, charged);
                    work.Shot(8, x);
                    break;
                case X1DashDust dust:
                    main.DashDust(dust.Image, x, dust.Visible);
                    break;
                case X1SmallExplosionEffect burst:
                    main.SmallExplosion(burst.FrameCounter, x, burst.Visible);
                    break;
            }
        }
        if (snow.HasBody)
        {
            snow.Player(parts, tiles, Player.Falling, Player.GoingUp || Player.Jumping);
            snow.Camera(oldLeft, oldTop, left, top);
            foreach (var entity in spawnedEntities)
                if (entity is CheckpointTriggerOnce { Activation: not CheckpointActivation.Touch, MarkedToRemove: false })
                    snow.AdmitCheckpoint();
        }
        if ((vehicle.HasVacantArmor || snow.HasBody) && PlayerArmorEquipment.Legs?.Game == OriginalGame.X1 &&
            Player.X1AirPresentation is { } air)
            vehicle.AirLegs(air.Image, Player.Origin.X.Floor() - left);
        var load = work.Measure(oldLeft, oldTop, left, top, parts, Player.X1BusterChargeState.Phase >= 4, Player.Falling, tiles);
        PendingX1MainTask = main.Overruns(load.Columns, parts, priorHighwayTiles) ||
            vehicle.Overruns(main, load.Columns, parts, priorHighwayTiles) ||
            snow.Overruns(main, vehicle, priorHighwayTiles);
        // $80:80B9 has resumed the scheduler after the main task yielded.
        // One pending event is cleared before it can start another visit.
        bool missed = !PendingX1MainTask && snow.MissesDispatch(main, vehicle, priorHighwayTiles);
        priorHighwayTiles = tiles;
        if (!PendingX1MainTask && highwayGraphics.Active)
            AdvanceHighwayDecoder(load);
        if (missed && !PendingX1MainTask)
            missedDispatches = 1;
    }
}
