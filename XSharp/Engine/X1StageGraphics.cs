using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Timing;

namespace XSharp.Engine;

/// <summary>Optional X1 enemies can account for their own work during a graphics load.</summary>
public interface IX1StageGraphicsController
{
    void Measure(ref X1StageGraphicsWork work);
}

public abstract partial class BaseEngine
{
    private void FinishX1StageGraphics()
    {
        var main = new X1JammingerMainWork();
        var work = new X1StageGraphicsWork();
        var (parts, tiles) = Player.X1StageGraphicsPose();
        int left = Camera.Left.Floor();
        foreach (var entity in aliveEntities)
        {
            if (entity.MarkedToRemove || !entity.Alive)
                continue;
            int x = entity.Origin.X.Floor() - left;
            switch (entity)
            {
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
        var load = work.Measure(lastCameraLeftTop.X.Floor(), lastCameraLeftTop.Y.Floor(),
            left, Camera.Top.Floor(), parts, Player.X1BusterChargeState.Phase >= 4, Player.Falling, tiles);
        PendingX1MainTask = main.Overruns(load.Columns, parts, priorHighwayTiles);
        priorHighwayTiles = tiles;
        if (!PendingX1MainTask && highwayGraphics.Active)
            AdvanceHighwayDecoder(load);
    }
}
