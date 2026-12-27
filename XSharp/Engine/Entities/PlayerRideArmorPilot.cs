using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>Draws the pilot through X's palette before the vehicle masks the cockpit.
    /// The vehicle supplies its own anchor and facing, independent of the hidden
    /// on-foot animation and the player's retained subpixels.</summary>
    public void RenderRideArmorPilot(IRenderTarget target, OriginalGame game, int image, Vector origin, Direction direction)
    {
        if (CurrentAnimation is not { } animation ||
            !RideArmorPilotPose.TryGet(game, image, out var pose) ||
            !Engine.TryGetRideArmorPilotLayers(pose.Cell, Engine.PlayerArmorEquipment, out var layers))
            return;

        Vector pivot = pose.Pivot(origin, direction);
        animation.Render(target, layers.Base, pivot, direction);
        if (layers.Arms != null)
            animation.Render(target, layers.Arms, pivot, direction);
        if (layers.Body != null)
            animation.Render(target, layers.Body, pivot, direction);
    }
}
