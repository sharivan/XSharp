using XSharp.Engine.Collision;
using Body = XSharp.Bosses.X2.FlameStagControl;
using Shot = XSharp.Bosses.X2.FlameStagProjectile;

namespace XSharp.Bosses.X2;

/// <summary>X2 flat foreground probes for the Volcano and rematch rooms. Coordinates
/// in control records are Q8, while material lookup uses integer world pixels.</summary>
public static class FlameStagTerrain
{
    public static Body.Contact Resolve(Body.Probe probe, Func<int, int, CollisionData> materialAt)
    {
        // $06:D044/D04E/D058/D062. All four hurtboxes share the same terrain half.
        var hit = ResolveFlat(probe.X256, probe.Y256, probe.PreviousX256, probe.PreviousY256,
            probe.Upward, 0, 5, 10, 19, 6, materialAt);
        return new(hit.X256, hit.Y256, hit.Wall, hit.Floor);
    }

    // $04:C848..C85E samples the raw material after integration, before fall
    // limiting and body correction. This is separate from the player attachment.
    public static bool SolidBelowGrab(int x, int y, Func<int, int, CollisionData> materialAt) =>
        materialAt(x, y + 40) != CollisionData.NONE;

    public static Shot.Collision ResolveProjectile(Shot.Probe probe, Func<int, int, CollisionData> materialAt)
    {
        // $06:E10E/E118 use identical combat and terrain bounds with a three-pixel inset.
        var box = probe.Box;
        return ResolveFlat(probe.X256, probe.Y256, probe.X256 - probe.Horizontal, probe.Y256 + probe.Upward,
            probe.Upward, box.Center.X.Floor(), box.Center.Y.Floor(), box.Width.Floor() / 2, box.Height.Floor() / 2,
            3, materialAt);
    }

    private static Shot.Collision ResolveFlat(int x256, int y256, int previousX256, int previousY256,
        int upward, int offsetX, int offsetY, int radiusX, int radiusY, int inset, Func<int, int, CollisionData> materialAt)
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
        // adds four pixels to the foot sample for these NPC slots (+$2F clear).
        bool rising = dy < 0 || dy == 0 && upward > 0;
        int edge = centerY + (rising ? -radiusY : radiusY + 4);
        bool vertical = Touches(centerX) || Touches(centerX - radiusX) || Touches(centerX + radiusX);
        if (vertical)
            y256 += ((rising ? 16 : 3) - (edge & 15)) << 8;
        return new(x256, y256, wall, vertical && !rising, vertical && rising);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 0x3F) >= 0x33;
        bool Touches(int px) => rising ? Solid(px, edge) : ((int)materialAt(px, edge) & 0x3F) is 0x13 or >= 0x33;
    }
}
