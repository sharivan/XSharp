using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

/// <summary>Wheel Gator's event $45 and the wall table used by the $3C drill.</summary>
public static class WheelGatorArenaTerrain
{
    // $06:D3EC, indexed by row then side. Rematch data follows the eleven pairs.
    private static ReadOnlySpan<ushort> WallMaps =>
    [
        0x31, 0x30, 0x31, 0x30, 0x31, 0x30, 0x32, 0x30, 0x34, 0x30,
        0x35, 0x30, 0x36, 0x30, 0x33, 0x30, 0x31, 0x30, 0x31, 0x30, 0x31, 0x30,
        0x105, 0xFD, 0x100, 0x103, 0xFE, 0xFF, 0x102, 0x107, 0xFC, 0x108,
        0x102, 0x10B, 0x101, 0x10C, 0x106, 0x104, 0x109, 0x108, 0x10A, 0x10B, 0x105, 0x108
    ];

    public static int WallReplacement(int stage, int localX, int localY, bool right, CollisionData material)
    {
        if (stage is not (8 or 12) || material is not (CollisionData.SOLID or CollisionData.DOOR) ||
            localX >> 4 != (right ? 15 : 0) || localY is < 16 or >= 192)
            return -1;

        return WallMaps[(stage == 12 ? 22 : 0) + ((localY >> 4) - 1) * 2 + (right ? 1 : 0)];
    }

    // $05:87AF compares unsigned low bytes and treats equality as clear.
    public static int Surface(int sample) => (sample + 208) & 255;
    public static bool Supports(int sample, int y) => Surface(sample) < ((y + 20) & 255);
}
