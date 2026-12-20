using XSharp.Enemies.Common.Native;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal enum RangdaAttack { Rest, Single, Chase, Split, Volley }

internal static class RangdaPattern
{
    // X1 $86:D4F4..D525. The random pair and the eye are separate draws.
    private static ReadOnlySpan<byte> Counts => [1,2,3,1,2,3,1,2,2,3,2,3,2,2,3,2];
    private static ReadOnlySpan<byte> Pairs =>
        [4,2,2,4,6,4,4,2,4,8,2,4,4,2,2,4,8,4,4,2,2,4,4,2,2,4,4,6,2,4,2,2];
    private static ReadOnlySpan<sbyte> Spread =>
        [0,2,-2,0, 0,-2,2,0, 2,-2,0,0, 2,0,-2,0, -2,0,2,0, -2,2,0,0, 2,-2,0,0, -2,2,0,0];

    internal static int Rounds(int random) => Counts[random & 15];
    internal static RangdaAttack Attack(int random, bool right, bool solo) => solo
        ? ((random & 1) == 0 ? RangdaAttack.Split : RangdaAttack.Volley)
        : (RangdaAttack)(Pairs[(random & 30) + (right ? 1 : 0)] >> 1);

    internal static int Offset(int random, int index) => Spread[(random & 28) + index];

    internal static Vector Aim(Vector start, Vector target, int offset)
    {
        byte angle = (byte)((NativeAim32.SelectX1((ushort)start.X.Floor(), (ushort)start.Y.Floor(),
            (ushort)target.X.Floor(), (ushort)target.Y.Floor()) + offset) & 31);
        return new(FixedSingle.FromSubpixels(X1FlammingleData.Horizontal(angle)),
            FixedSingle.FromSubpixels(-X1FlammingleData.Upward(angle)));
    }

    // $82:8011 with indices B8, BA, BC and BE writes foreground bank 3.
    internal static ReadOnlySpan<ushort> Colors =>
    [
        0x460D, 0x1C6D, 0x0020, 0x0040, 0x0022, 0x0044, 0x0065, 0x0001,
        0x0003, 0x0421, 0x0421, 0x0842, 0x0C63, 0x14A4, 0x18C5, 0x1CE7,
        0x460D, 0x3CCC, 0x0060, 0x00A0, 0x0065, 0x00A8, 0x00EA, 0x0003,
        0x0006, 0x0842, 0x0C63, 0x14A5, 0x1CE7, 0x2949, 0x318B, 0x3DEE,
        0x460D, 0x5D2A, 0x0080, 0x00E0, 0x0088, 0x00EC, 0x014F, 0x0004,
        0x0009, 0x0C63, 0x14A4, 0x2107, 0x2D6A, 0x3DEE, 0x4A51, 0x5AD5,
        0x460D, 0x7D89, 0x00C0, 0x0140, 0x00CB, 0x0150, 0x01D5, 0x0006,
        0x000D, 0x0C63, 0x1CE6, 0x2D6A, 0x3DEE, 0x5293, 0x6737, 0x7BDC,
    ];

    // $88:B35C tests the integer words against a half-open 16x16 box.
    internal static bool NearSocket(Vector delta) => delta.X >= -8 && delta.X < 8 && delta.Y >= -8 && delta.Y < 8;
}
