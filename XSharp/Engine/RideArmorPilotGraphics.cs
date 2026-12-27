using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<(PilotCell, ArmorParts, OriginalGame), SpriteSheet.Frame> rideArmorPilotFrames = new();

    private void BuildRideArmorPilotGraphics(SpriteSheet armor)
    {
        // The six upper-body cells occupy rows 306..323 of X.png. Retain
        // row 305 for the taller helmets. Their X3 equipment column begins
        // 946 pixels after the blue cell, one pixel before the panel offset
        // used by the general pose cropper. The boots row is empty here.
        foreach (var (cell, x, width, pivot) in new[]
        {
            (PilotCell.Narrow, 306, 18, 7),
            (PilotCell.Middle, 330, 20, 8),
            (PilotCell.Wide, 355, 22, 9),
            (PilotCell.Windup, 383, 17, 8),
            (PilotCell.StrikeX2, 405, 20, 8),
            (PilotCell.StrikeX3, 438, 22, 10)
        })
        {
            Add(ArmorParts.None, default, 0, 0);
            foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            {
                int column = game switch { OriginalGame.X1 => 0, OriginalGame.X2 => 473, _ => 946 };
                Add(ArmorParts.Helmet, game, column, 369);
                Add(ArmorParts.Arms, game, column, 738);
                Add(ArmorParts.Body, game, column, 1476);
            }

            void Add(ArmorParts part, OriginalGame game, int column, int row)
            {
                var crop = new Box(x + pivot + column, 306 + row, x + column, 305 + row, width, 19);
                var frame = armor.AddFrame(crop, Box.EMPTY_BOX);
                frame.SourceBox = crop;
                rideArmorPilotFrames[(cell, part, game)] = frame;
            }
        }
    }

    internal bool TryGetRideArmorPilotLayers(PilotCell cell, ArmorLoadout equipment, out ArmorRenderLayers result)
    {
        result = default;
        if (!rideArmorPilotFrames.TryGetValue((cell, ArmorParts.None, default), out var blue))
            return false;
        SpriteSheet.Frame Layer(ArmorParts slot) =>
            equipment.Get(slot) is { } part ? rideArmorPilotFrames[(cell, slot, part.Game)] : null;
        result = new(Layer(ArmorParts.Helmet) ?? blue, Layer(ArmorParts.Arms), null, Layer(ArmorParts.Body));
        return true;
    }
}
