using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>
/// The flat-ground path of $08:CD8D..CE46 / D14E..D269 for the introductory
/// C2B0 movement box. This is not a replacement for the complete terrain service.
/// </summary>
internal static class CannonDriverIntroFloor
{
    internal static FixedSingle? Resolve(Vector previous, Vector moved, short upward,
        bool facingRight, bool airborne, Func<Vector, byte> terrain)
    {
        // CD8D uses integer displacement first. Only equal integer Y falls back
        // to the signed vertical velocity; an ascending actor tests its ceiling.
        int y = moved.Y.Floor();
        int delta = unchecked((short) (y - previous.Y.Floor()));
        if (delta < 0 || delta == 0 && upward > 0)
            return null;

        // The second five-byte C2B0 descriptor is F4 F0 10 10 00, just like
        // the damage box. Floor probes use center Y + half-height (=0), then
        // add the four-pixel tolerance when native field2F is clear.
        int center = unchecked((ushort) (moved.X.Floor() + (facingRight ? 12 : -12)));
        int tolerance = airborne ? 0 : 4;
        int sampleY = unchecked((ushort) (y + tolerance));
        ReadOnlySpan<int> offsets = [0, -16, 16];
        foreach (int offset in offsets)
        {
            byte tile = (byte) (terrain((unchecked((ushort) (center + offset)), sampleY)) & 63);
            if (tile == 0)
                continue;
            if (tile != 0x3B)
                throw new NotSupportedException($"Cannon Driver intro flat-floor path does not cover native terrain {tile:X2}.");
            // D242 subtracts the queried tile's local Y+1, keeping byte07
            // (the subpixel fraction). It does not round the origin to a pixel.
            int resolvedY = unchecked((ushort) (y + tolerance - (sampleY & 15) - 1));
            return (FixedSingle) resolvedY + (moved.Y - moved.Y.Floor());
        }
        return null;
    }
}
