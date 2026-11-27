using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

/// <summary>Source rectangles in the existing trilogy atlas. The atlas explicitly
/// specifies base/helmet, arms, boots, then body as its bottom-to-top layer order.</summary>
public static class ArmorSpriteAtlas
{
    public static bool TrySource(Box source, ArmorParts slot, OriginalGame game, out Box result)
    {
        int family = (int)game;
        int layer = slot switch { ArmorParts.Helmet => 0, ArmorParts.Arms => 1, ArmorParts.Legs => 2, ArmorParts.Body => 3, _ => -1 };
        if (family is < 0 or > 2) throw new ArgumentOutOfRangeException(nameof(game));
        if (layer < 0) throw new ArgumentOutOfRangeException(nameof(slot));
        if(source.Width<=0 || source.Height<=0) { result=default; return false; }
        int x = source.Left.Floor(), y = source.Top.Floor();
        int column = family switch { 0 => 0, 1 => 473, _ => 947 };
        Vector offset;
        if (x >= 0 && x < 473 && y >= 0 && source.Bottom < 369)
            offset = (column, (layer + 1) * 369);
        else
        {
            // Specific poses have a shared local layout inside their family panels.
            int sourceColumn, sourceTop;
            if (x >= 473 && x < 947 && y < 141) { sourceColumn = 473; sourceTop = 0; }
            else if (x >= 473 && x < 947 && y >= 141 && source.Bottom < 342) { sourceColumn = 473; sourceTop = 141; }
            else if (x >= 947 && x < 1420 && y >= 0 && source.Bottom < 362) { sourceColumn = 947; sourceTop = 0; }
            else { result = default; return false; }
            int panelHeight = family switch { 0 => 141, 1 => 201, _ => 362 };
            if (y - sourceTop + source.Height >= panelHeight) { result = default; return false; }
            offset = (column - sourceColumn, 1845 + layer * panelHeight - sourceTop);
        }
        // Armor can protrude beyond the original blue sprite's tight crop. The
        // neighboring atlas cells leave room for this transparent margin.
        result = new Box(source.Origin + offset, source.Mins - (4,4), source.Maxs + (4,4));
        return true;
    }
}
