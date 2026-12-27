using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.Tombot;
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
    private void FinishX1StageGraphics()
    {
        var main = new X1JammingerMainWork();
        var vehicle = new X1VehicleMainWork();
        var work = new X1StageGraphicsWork();
        var (parts, tiles) = Player.X1StageGraphicsPose();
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
                case IX1StageGraphicsController controller:
                    controller.Measure(ref work);
                    break;
                case Jamminger jam:
                    main.Jamminger(jam.OriginalControl.Phase, jam.OriginalControl.Animation.Frame, x, jam.Visible);
                    break;
                case Flammingle bird:
                    main.Flammingle(bird.OriginalControl.Animation.Frame, x, bird.Visible);
                    work.StationaryController();
                    break;
                case Igloo:
                    vehicle.Igloo(x, entity.Origin.X.Floor() - oldLeft, entity.Origin.Y.Floor() - oldTop);
                    work.StationaryController();
                    break;
                case BusterLemon lemon:
                    main.Shot(1, x, lemon.Visible);
                    work.Shot(1, x);
                    break;
                case BusterSemiCharged shot:
                    int shotParts = shot.Hitting || shot.Exploding ? 6 : 8;
                    main.Shot(shotParts, x, shot.Visible);
                    work.Shot(shotParts, x);
                    break;
                case X1FullCharge charged:
                    tiles += charged.X1TransferTiles;
                    main.Shot(charged.X1TransferParts, x, charged.Visible);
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
        if (vehicle.HasVacantArmor && PlayerArmorEquipment.Legs?.Game == OriginalGame.X1 && Player.X1AirPresentation is { } air)
            vehicle.AirLegs(air.Image, Player.Origin.X.Floor() - left);
        var load = work.Measure(oldLeft, oldTop, left, top, parts, Player.X1BusterChargeState.Phase >= 4, Player.Falling, tiles);
        PendingX1MainTask = main.Overruns(load.Columns, parts, priorHighwayTiles) ||
            vehicle.Overruns(main, load.Columns, parts, priorHighwayTiles);
        priorHighwayTiles = tiles;
        if (!PendingX1MainTask && highwayGraphics.Active)
            AdvanceHighwayDecoder(load);
    }
}
