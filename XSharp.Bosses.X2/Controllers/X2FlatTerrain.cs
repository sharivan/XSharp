using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>X2 $08:CD5E on flat foreground tiles. Positions and velocities are
/// measured in 1/256 pixels. Contact correction retains the fractional bytes.</summary>
internal static class X2FlatTerrain
{
    internal readonly record struct Contact(int X256, int Y256, bool Wall, bool Floor, bool Ceiling);

    internal static Contact Resolve(int x256, int y256, int previousX256, int previousY256,
        int upward, int offsetX, int offsetY, int radiusX, int radiusY, int inset,
        Func<int, int, CollisionData> materialAt, bool flight = false)
    {
        int x = x256 >> 8, y = y256 >> 8;
        int centerX = x + offsetX, centerY = y + offsetY;
        int dx = x - (previousX256 >> 8), dy = y - (previousY256 >> 8);
        bool wall = false;

        // $08:CE4C and CF7D. Select the leading side by integer displacement.
        if (dx != 0)
        {
            int side = centerX + (dx < 0 ? -radiusX : radiusX);
            int spread = radiusY - inset;
            if (Solid(side, centerY) || Solid(side, centerY - spread) || Solid(side, centerY + spread))
            {
                int correction = (dx < 0 ? 16 : -1) - (side & 15);
                centerX += correction;
                x256 += correction << 8;
                wall = true;
            }
        }

        // $08:CD8D uses speed only when integer Y is unchanged. $08:CDE2
        // adds four pixels to the NPC foot sample unless +$2F is set.
        bool rising = dy < 0 || dy == 0 && upward > 0;
        int lookahead = flight ? 0 : 4;
        int edge = centerY + (rising ? -radiusY : radiusY + lookahead);
        bool vertical = Touches(centerX) || Touches(centerX - radiusX) || Touches(centerX + radiusX);
        if (vertical)
            y256 += ((rising ? 16 : lookahead - 1) - (edge & 15)) << 8;
        return new(x256, y256, wall, vertical && !rising, vertical && rising);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 0x3F) >= 0x33;
        bool Touches(int px) => rising ? Solid(px, edge) : ((int)materialAt(px, edge) & 0x3F) is 0x13 or >= 0x33;
    }
}
