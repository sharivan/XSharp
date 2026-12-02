using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal readonly record struct X2ActorMotionResult(Vector Origin, short VelocityX, short VelocityY, byte Contacts);

/// <summary>
/// Native X2 integer-point collision for ordinary actors ($00:D98D, $08:CD5E).
/// Tile correction preserves the fractional byte, and contacts do not erase stored velocity.
/// The caller supplies collision bytes, without a renderer, audio device, or ROM dependency.
/// </summary>
internal static class X2ActorMotion
{
    internal static X2ActorMotionResult Step(Vector origin, short velocityX, short velocityY, bool facingRight,
        bool followFloor, Func<int, int, byte> tile)
    {
        int previousX = origin.X.Floor(), previousY = origin.Y.Floor();
        short vy = unchecked((short) (velocityY - 64));
        int x = ((origin.X.RawValue >> 8) + velocityX) & 0xFFFFFF;
        int y = ((origin.Y.RawValue >> 8) - vy) & 0xFFFFFF;
        byte contacts = 0;
        int centerX = facingRight ? -2 : 2;
        if ((x >> 8) != previousX)
        {
            int offsetX = centerX + (unchecked((short) ((x >> 8) - previousX)) < 0 ? -9 : 9);
            foreach (int offsetY in new[] { 0, -6, 6 })
            {
                int px = ((x >> 8) + offsetX) & 0xFFFF, py = ((y >> 8) + offsetY) & 0xFFFF;
                int type = tile(px, py) & 63;
                if (type < 51)
                    continue;
                int correction = offsetX < 0 ? 16 - (px & 15) : -((px & 15) + 1);
                x = (x + (correction << 8)) & 0xFFFFFF;
                contacts |= (byte) (offsetX < 0 ? 2 : 1);
                break;
            }
        }
        int deltaY = unchecked((short) ((y >> 8) - previousY));
        bool upward = deltaY < 0 || deltaY == 0 && vy >= 0;
        if (upward)
        {
            foreach (int offsetX in new[] { centerX, centerX - 9, centerX + 9 })
            {
                int px = ((x >> 8) + offsetX) & 0xFFFF, py = ((y >> 8) - 12) & 0xFFFF;
                if ((tile(px, py) & 63) < 51)
                    continue;
                y = (y + ((16 - (py & 15)) << 8)) & 0xFFFFFF;
                contacts |= 8;
                break;
            }
        }
        else
        {
            int lookAhead = followFloor ? 4 : 0;
            bool center = true;
            foreach (int offsetX in new[] { centerX, centerX - 9, centerX + 9 })
            {
                int px = ((x >> 8) + offsetX) & 0xFFFF, py = ((y >> 8) + 12 + lookAhead) & 0xFFFF;
                int type = tile(px, py) & 63;
                int? corrected = null;
                if (type == 19 || type >= 51)
                    corrected = (y >> 8) + lookAhead - ((py & 15) + 1);
                else if (center && type is >= 1 and <= 12)
                {
                    int localX = (px & 15) + 1, localY = (py & 15) + 1;
                    int height = type switch
                    {
                        1 => 16 - localX / 2,
                        2 => 8 - localX / 2,
                        3 => localX / 2 + 8,
                        4 => localX / 2,
                        >= 5 and <= 8 => 16 - (type - 5) * 4 - localX / 4,
                        _ => (12 - type) * 4 + localX / 4
                    };
                    if (localY > height)
                        corrected = (py & 0xFFF0) + height - 12 - 1;
                }
                if (corrected.HasValue)
                {
                    y = (((corrected.Value & 0xFFFF) << 8) | (y & 255));
                    contacts |= 4;
                    break;
                }
                center = false;
            }
        }
        return new(new Vector(FixedSingle.FromSubpixels(x << 8 >> 8), FixedSingle.FromSubpixels(y << 8 >> 8)), velocityX, vy, contacts);
    }
}
