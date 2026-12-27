using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Timing;

namespace XSharp.Engine;

/// <summary>Optional stage 07 actors contribute to the graphics worker's
/// remaining time using the camera origin from their own dispatch.</summary>
public interface IX1KuwangerGraphicsController
{
    void Measure(ref X1KuwangerGraphicsWork work, int screenX, int screenY);
}

public abstract partial class BaseEngine
{
    private void FinishX1KuwangerGraphics()
    {
        var (parts, tiles) = Player.X1StageGraphicsPose();
        priorHighwayTiles = tiles;
        if (!highwayGraphics.Active)
            return;

        int oldLeft = lastCameraLeftTop.X.Floor(), oldTop = lastCameraLeftTop.Y.Floor();
        int left = Camera.Left.Floor(), top = Camera.Top.Floor();
        var work = new X1KuwangerGraphicsWork();
        foreach (var entity in aliveEntities)
        {
            if (!entity.Alive || entity.MarkedToRemove)
                continue;
            switch (entity)
            {
                case IX1KuwangerGraphicsController controller:
                    controller.Measure(ref work, entity.Origin.X.Floor() - oldLeft, entity.Origin.Y.Floor() - oldTop);
                    break;
                case X1DashDust dust:
                    work.DashDust(dust.Image, dust.Origin.X.Floor() - left, dust.Visible);
                    break;
                case X1MovementFlash { WallKick: false }:
                    work.DashFlash();
                    break;
            }
        }
        AdvanceHighwayDecoder(work.Measure(oldLeft, oldTop, left, top, parts,
            Player.X1BusterChargeState.Phase >= 4, Player.Falling, tiles));
    }
}
