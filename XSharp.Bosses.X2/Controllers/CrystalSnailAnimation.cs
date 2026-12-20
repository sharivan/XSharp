using XSharp.Math.Fixed;

namespace XSharp.Bosses.X2;

/// <summary>Groups $2E, $2F and $30 from the X2 USA animation bank.</summary>
public static class CrystalSnailAnimation
{
    private readonly record struct Step(byte End, byte Frame, byte Flags = 0);
    private sealed class Script(Step[] steps, bool loop = false)
    {
        public Step At(int age)
        {
            age = loop ? age % steps[^1].End : System.Math.Min(age, steps[^1].End - 1);
            foreach (var step in steps)
                if (age < step.End)
                    return step;
            throw new InvalidOperationException();
        }
    }

    // $2F:C978. Step ends are exclusive.
    private static readonly Script[] Body =
    [
        new([new(32, 0, 0x80)]),
        new([new(3, 1), new(8, 2), new(10, 1), new(12, 0, 0x10), new(44, 0, 0x80)]),
        new([new(32, 0), new(38, 11), new(44, 0), new(50, 11), new(54, 1),
             new(58, 2), new(59, 26, 0x40), new(60, 26), new(62, 27), new(64, 26),
             new(66, 27), new(68, 26), new(70, 27), new(73, 12), new(85, 13),
             new(88, 12), new(90, 25), new(92, 28), new(93, 25), new(141, 25, 0x80)]),
        new([new(16, 3, 0x80)]),
        new([new(2, 4), new(4, 5), new(6, 4), new(8, 5), new(10, 4),
             new(12, 5), new(14, 4), new(17, 4), new(21, 6), new(23, 7),
             new(25, 3), new(57, 3, 0x80)]),
        new([new(4, 8), new(8, 9), new(16, 10, 0x40), new(20, 9), new(22, 0),
             new(58, 0, 0x80)]),
        new([new(8, 0), new(16, 11), new(24, 0), new(32, 11), new(36, 12),
             new(56, 13), new(60, 12), new(61, 15, 0x40), new(64, 15), new(66, 14),
             new(68, 15), new(100, 14), new(106, 14, 0x80)]),
        new([new(2, 16), new(4, 17), new(6, 18), new(8, 19), new(13, 19, 0x80)]),
        new([new(5, 19), new(10, 18), new(15, 17), new(20, 16), new(22, 0),
             new(25, 20), new(27, 0), new(59, 0, 0x80)]),
        new([new(7, 21), new(12, 22), new(16, 23), new(20, 24), new(24, 24, 0x80)]),
        new([new(2, 29), new(4, 30), new(6, 29), new(9, 29), new(12, 30),
             new(15, 31, 0x80)], loop: true),
        new([new(8, 17), new(14, 16), new(20, 0), new(26, 1), new(32, 2),
             new(40, 11), new(42, 20), new(74, 20, 0x80)]),
        new([new(16, 32, 0x80)]),
        new([new(3, 33), new(8, 34), new(10, 33), new(12, 32), new(44, 32, 0x80)]),
        new([new(4, 33), new(8, 34), new(12, 34, 0x80)]),
        new([new(16, 35, 0x80)]),
        new([new(4, 36), new(8, 37), new(16, 38), new(20, 37), new(24, 32),
             new(60, 32, 0x80)]),
        new([new(4, 39), new(12, 40), new(16, 39), new(20, 39, 0x80)]),
        new([new(16, 41, 0x80)]),
        new([new(2, 42), new(4, 43), new(6, 46), new(8, 47), new(10, 47, 0x80)]),
        new([new(16, 44, 0x80)]),
        new([new(16, 45, 0x80)]),
        new([new(4, 12), new(5, 15, 0x40), new(8, 15), new(10, 14), new(12, 15),
             new(44, 14), new(50, 14, 0x80)]),
        new([new(8, 38), new(12, 37), new(16, 32), new(52, 32, 0x80)]),
        new([new(8, 10, 0x40), new(12, 9), new(14, 0), new(50, 0, 0x80)])
    ];

    // $2F:CB38. Step ends are exclusive.
    private static readonly Script[] Shell =
    [
        new([new(2, 0), new(4, 1), new(20, 0), new(36, 0, 0x80)]),
        new([new(2, 2), new(4, 3), new(6, 2, 0x80)], loop: true),
        new([new(16, 2, 0x80)])
    ];

    // $2F:CB5C. Step ends are exclusive.
    private static readonly Script[] Crystal =
    [
        new([new(9, 0), new(18, 1), new(27, 2), new(36, 3), new(45, 4),
             new(54, 6), new(63, 5, 0x80)], loop: true),
        new([new(1, 7), new(3, 8), new(5, 9), new(7, 10), new(9, 11),
             new(41, 11, 0x80)]),
        new([new(3, 15), new(8, 14), new(24, 16), new(40, 16, 0x80)]),
        new([new(3, 17), new(8, 18), new(24, 19), new(40, 19, 0x80)]),
        new([new(16, 12, 0x80)]),
        new([new(16, 13, 0x80)])
    ];

    public static int Pose(bool shell, int script, int age) =>
        shell ? 48 + Shell[script].At(age).Frame : Body[script].At(age).Frame;

    public static int Shot(int script, int age) => Crystal[script].At(age).Frame;
    public static byte Flags(bool shell, int script, int age) => (shell ? Shell : Body)[script].At(age).Flags;
    public static FixedSingle Rotation(int angle) => (FixedSingle)(-(angle & 511) * System.Math.PI / 256);
}
