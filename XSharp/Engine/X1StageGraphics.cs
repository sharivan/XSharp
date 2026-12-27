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
        var work = new X1StageGraphicsWork();
        var (parts, tiles) = Player.X1StageGraphicsPose();
        int left = Camera.Left.Floor();
        foreach (var entity in aliveEntities)
        {
            if (entity.MarkedToRemove || !entity.Alive)
                continue;
            switch (entity)
            {
                case IX1StageGraphicsController controller:
                    controller.Measure(ref work);
                    break;
                case Flammingle or Igloo:
                    work.StationaryController();
                    break;
                case BusterLemon:
                    work.Shot(1, entity.Origin.X.Floor() - left);
                    break;
                case BusterSemiCharged shot:
                    work.Shot(shot.Hitting || shot.Exploding ? 6 : 8, entity.Origin.X.Floor() - left);
                    break;
                case X1FullCharge charged:
                    tiles += charged.X1TransferTiles;
                    work.Shot(8, entity.Origin.X.Floor() - left);
                    break;
            }
        }
        AdvanceHighwayDecoder(work.Measure(lastCameraLeftTop.X.Floor(), lastCameraLeftTop.Y.Floor(),
            left, Camera.Top.Floor(), parts, Player.X1BusterChargeState.Phase >= 4, Player.Falling, tiles));
    }
}
