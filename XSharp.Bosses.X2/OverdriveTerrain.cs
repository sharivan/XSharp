using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Bosses.X2;

/// <summary>Integer terrain probes for X2 Overdrive Ostrich. The caller supplies native map coordinates.</summary>
public static class OverdriveTerrain
{
    // $06:CF06, CF10, CF1A, bytes 5..9. The combat boxes use different radii.
    public static Body.Terrain Resolve(Vector proposed, Vector velocity, Body.Posture posture,
        bool right, bool hopInFlight, Func<int, int, CollisionData> materialAt)
    {
        var (offsetX, offsetY, radiusX, radiusY, inset) = posture switch
        {
            Body.Posture.Standing => (right ? -3 : 3, 4, 15, 30, 8),
            Body.Posture.Running => (0, 13, 22, 21, 16),
            Body.Posture.Airborne => (0, -4, 27, 29, 24),
            _ => throw new ArgumentOutOfRangeException(nameof(posture))
        };

        // $08:CD5E compares integer positions after integration and retains both fractions.
        Vector previous = proposed - velocity;
        int x = proposed.X.Floor(), y = proposed.Y.Floor();
        int dx = x - previous.X.Floor(), dy = y - previous.Y.Floor();
        int centerX = x + offsetX, centerY = y + offsetY;
        int correctionX = 0, correctionY = 0;
        bool grounded = false;

        // $08:CE4C, CF7D. Adjust the leading edge before testing vertical contacts.
        if (dx != 0)
        {
            int side = centerX + (dx < 0 ? -radiusX : radiusX);
            if (Solid(side, centerY) || Solid(side, centerY - radiusY + inset) || Solid(side, centerY + radiusY - inset))
            {
                correctionX = (dx < 0 ? 16 : -1) - (side & 15);
                centerX += correctionX;
            }
        }

        if (dy < 0 || dy == 0 && velocity.Y < 0)
        {
            int head = centerY - radiusY;
            if (Solid(centerX, head) || Solid(centerX - radiusX, head) || Solid(centerX + radiusX, head))
                correctionY = 16 - (head & 15);
        }
        else
        {
            // $08:CDE2..CE4B clears only the slope bit after the center probe.
            // $2F disables lookahead until the hopping charge lands.
            int foot = centerY + radiusY;
            int probe = foot + (hopInFlight ? 0 : 4);
            if (Floor(centerX, probe, true, out int surface) ||
                Floor(centerX - radiusX, probe, false, out surface) ||
                Floor(centerX + radiusX, probe, false, out surface))
            {
                grounded = true;
                correctionY = surface - 1 - foot;
            }
        }
        return new(proposed + (correctionX, correctionY), grounded, correctionX != 0);

        bool Solid(int px, int py) => ((int)materialAt(px, py) & 63) >= 0x33;

        bool Floor(int px, int py, bool center, out int surface)
        {
            int material = (int)materialAt(px, py) & 63;
            surface = py & ~15;
            // $08:D432 reads the slope directly above a base tile for the center only.
            if (center && material is 0x39 or 0x3A)
            {
                surface -= 16;
                material = (int)materialAt(px, py - 16) & 63;
            }

            if (material is 0x13 or >= 0x33) return true;
            if (!center || !SnesSlopeSurface.TryGetHeight((CollisionData)material, px & 15, out int height))
                return false;

            // $08:D26A..D42E. Height is measured down from the top of the map cell.
            surface += height;
            return py >= surface;
        }
    }
}
