using System;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Integer probes for X2's frozen weapon rectangle at $06:B69C.</summary>
public static class X2CrystalHunterCollision
{
    private const int RadiusX = 16, RadiusY = 21;

    // $01:8E98 calls $08:CD5E even when no motion has been requested.
    // Formation and the vertical bounce keep X fixed. Probe the center first,
    // then the two edges. Only the center follows a slope.
    public static X2CrystalContact Terrain(Vector origin, bool rising, Func<int, int, CollisionData> materialAt)
    {
        int x = origin.X.Floor(), y = origin.Y.Floor();
        int probe = rising ? y - RadiusY : y + RadiusY + 4;
        for (int index = 0; index < 3; index++)
        {
            int sample = index switch { 1 => x - RadiusX, 2 => x + RadiusX, _ => x };
            var material = materialAt(sample, probe);
            int type = (int)material & 63;
            if (rising)
            {
                if (type >= 0x33)
                    return new(origin + new Vector(0, 16 - (probe & 15)), 8);
                continue;
            }

            int surface = probe & ~15;
            if (type < 0x33 && type != 0x13)
            {
                if (index != 0 || !SnesSlopeSurface.TryGetHeight(material, x & 15, out int height))
                    continue;
                surface += height;
                if (probe < surface)
                    continue;
            }
            // $08:D242 writes only the integer word. The last solid-facing
            // pixel of the crystal is one pixel above the first floor pixel.
            return new(origin + new Vector(0, surface - RadiusY - 1 - y), 4);
        }
        return new(origin, 0);
    }

    // $08:D865 uses inclusive radii. $08:CC7F chooses a shallow vertical
    // contact before a horizontal push. Player centers are at -1 or +5.
    public static (Direction Side, int X, int Y) PlayerContact(int dx, int dy, bool dash)
    {
        int gapX = RadiusX + 6 - System.Math.Abs(dx);
        int gapY = RadiusY + (dash ? 8 : 14) - System.Math.Abs(dy + (dash ? 5 : -1));
        if (gapX < 0 || gapY < 0) return default;
        if (gapY >= 7)
        {
            int push = System.Math.Min(gapX, 6);
            return dx < 0 ? (Direction.RIGHT, -push, 0) : (Direction.LEFT, push, 0);
        }
        return dy < 0 ? (Direction.DOWN, 0, -System.Math.Min(gapY, 2))
                      : (Direction.UP, 0, System.Math.Min(gapY + 1, 3));
    }
}
