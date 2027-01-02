using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>Draws the pilot through X's palette. The vehicle selects the cockpit depth.
    /// The vehicle supplies its own anchor and facing, independent of the hidden
    /// on-foot animation and the player's retained subpixels.</summary>
    public void RenderRideArmorPilot(IRenderTarget target, OriginalGame game, int image, Vector origin, Direction direction) =>
        TryRenderRideArmorPilot(target, game, image, origin, direction);

    public bool TryRenderRideArmorPilot(IRenderTarget target, OriginalGame game, int image, Vector origin, Direction direction)
    {
        if (CurrentAnimation is not { } animation || !RideArmorPilotPose.TryGet(game, image, out var pose))
            return false;
        var equipment = Engine.PlayerArmorEquipment;
        if (!Engine.TryGetRideArmorPilotLayers(pose.Cell, equipment, out var layers, pose.ShiftShoulders,
            game == OriginalGame.X2 ? image : -1))
            return false;

        Vector pivot = pose.Pivot(origin, direction);
        Draw(layers.Base, equipment.Helmet);
        Draw(layers.Arms, equipment.Arms);
        Draw(layers.Body, equipment.Body);
        return true;

        void Draw(SpriteSheet.Frame? frame, ArmorPartEquipment? part)
        {
            if (frame == null) return;
            var palette = Engine.RideArmorPilotColors(this, game, part?.Game);
            animation.Render(target, frame, pivot, direction, palette);
        }
    }
}
