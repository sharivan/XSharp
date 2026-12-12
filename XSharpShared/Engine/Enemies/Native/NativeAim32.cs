using System;
namespace XSharp.Enemies.Common.Native;

/// <summary>Integer 32-direction selector from X1 USA $84:A09A..A107.
/// Coordinates, scaled ratios and accumulation wrap as native 16-bit words.
/// The caller supplies the game's octant lookup table; no floating point,
/// ROM access or engine/render/audio state is required.</summary>
public static class NativeAim32
{
    /// <summary>Shared X1 $86:BB5A octants already retained by the source extractor.</summary>
    public static byte SelectX1(ushort sourceX, ushort sourceY, ushort targetX, ushort targetY) =>
        Select(sourceX, sourceY, targetX, targetY, XSharp.Gameplay.X1.X1SnowShooterData.Octant);

    public static byte Select(ushort sourceX, ushort sourceY, ushort targetX, ushort targetY,
        Func<int, byte> readOctantCode)
    {
        ArgumentNullException.ThrowIfNull(readOctantCode);
        short signedX = unchecked((short) (targetX - sourceX));
        short signedY = unchecked((short) (sourceY - targetY));
        ushort minor = unchecked((ushort) (signedX < 0 ? -signedX : signedX));
        ushort major = unchecked((ushort) (signedY < 0 ? -signedY : signedY));
        int index = (signedX < 0 ? 32 : 0) + (signedY < 0 ? 16 : 0);
        if (major < minor)
        {
            (minor, major) = (major, minor);
            index += 8;
        }
        minor = unchecked((ushort) (minor << 3));
        ushort increment = unchecked((ushort) (major << 1));
        for (int remaining = 4; remaining != 0 && major < minor; remaining--)
        {
            major = unchecked((ushort) (major + increment));
            index++;
        }
        return readOctantCode(index);
    }
}
