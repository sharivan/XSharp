using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal readonly record struct CannonDriverIntroTerrainResult(Vector Origin, byte Contact);

/// <summary>
/// The empty/flat-solid paths of $08:CD5E for the introductory C2B0 movement
/// descriptor. Other terrain handlers must be reviewed before using them here.
/// </summary>
internal static class CannonDriverIntroTerrain
{
    internal static CannonDriverIntroTerrainResult Resolve(Vector previous, Vector moved, short upward,
        bool facingRight, bool airborne, Func<Vector, byte> terrain)
    {
        int x = moved.X.Floor(), y = moved.Y.Floor();
        int center = facingRight ? 12 : -12;
        byte contact = 0;
        // CE4C runs horizontal probes first. The direction test is the low byte
        // of integer displacement, whereas BEQ immediately after SEP uses the
        // zero flag from the preceding 16-bit subtraction.
        int delta = unchecked((ushort) (x - previous.X.Floor()));
        if (delta != 0)
        {
            int edge = center + (unchecked((sbyte) delta) < 0 ? -16 : 16);
            ReadOnlySpan<int> heights = [-16, -32, 0];
            foreach (int height in heights)
            {
                int sampleX = unchecked((ushort) (x + edge));
                if (!Solid(sampleX, y + height))
                    continue;
                // CF7D resolves against tile-local X+1, preserving byte04.
                x = unchecked((ushort) (x + (edge < 0 ? 16 - (sampleX & 15) : -(sampleX & 15) - 1)));
                contact |= (byte) (edge < 0 ? 2 : 1);
                break;
            }
        }
        Vector adjusted = new Vector(x, y) + (moved - moved.RoundToFloor());
        int deltaY = unchecked((short) (y - previous.Y.Floor()));
        if (deltaY < 0 || deltaY == 0 && upward > 0)
        {
            ReadOnlySpan<int> widths = [0, -16, 16];
            foreach (int width in widths)
            {
                int sampleY = unchecked((ushort) (y - 32));
                if (!Solid(x + center + width, sampleY))
                    continue;
                // D0DC moves below the ceiling and leaves upward velocity to
                // the caller. The intro controller only reacts to floor bit4.
                y = unchecked((ushort) (y + 16 - (sampleY & 15)));
                adjusted = (adjusted.X, (FixedSingle) y + (moved.Y - moved.Y.Floor()));
                contact |= 8;
                break;
            }
        }
        else
        {
            var floor = CannonDriverIntroFloor.Resolve(previous, adjusted, upward, facingRight, airborne, terrain);
            if (floor.HasValue)
            {
                adjusted = (adjusted.X, floor.Value);
                contact |= 4;
            }
        }
        return new(adjusted, contact);

        bool Solid(int px, int py)
        {
            byte tile = (byte) (terrain((unchecked((ushort) px), unchecked((ushort) py))) & 63);
            return tile switch
            {
                0 => false,
                0x3B => true,
                _ => throw new NotSupportedException($"Cannon Driver intro flat-terrain path does not cover native terrain {tile:X2}.")
            };
        }
    }
}
