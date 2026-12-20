namespace XSharp.Bosses.X2;

// $2F:DD30 and $2F:E037. Durations below are accumulated into exclusive ends.
// The signed final links either hold the last pose or loop the whole script.
public static class MagnaCentipedeAnimation
{
    private readonly record struct Step(int End, int Pose, byte Flags = 0);

    private sealed class Script(Step[] steps, bool loop = false)
    {
        internal Step At(int age)
        {
            if (loop) age %= steps[^1].End;
            foreach (var step in steps)
                if (age < step.End) return step;
            return steps[^1];
        }
    }

    private static readonly Script[] Body =
    [
        new([new(1, 0, 0x80)]),
        new([new(17, 0), new(22, 1), new(28, 2), new(34, 2, 0x80)]),
        new([new(16, 3), new(32, 4), new(48, 4, 0x80)]),
        new([new(12, 4), new(21, 5), new(30, 5, 0x80)]),
        new([new(4, 0), new(12, 6), new(28, 0), new(44, 0, 0x80)]),
        new([new(16, 4), new(22, 7), new(28, 8), new(34, 8, 0x80)]),
        new([new(16, 0), new(22, 13), new(25, 0), new(30, 12), new(38, 0),
             new(46, 9), new(47, 10, 0x40), new(50, 10), new(53, 11), new(54, 17),
             new(70, 11), new(86, 11, 0x80)]),
        new([new(16, 0), new(21, 14), new(29, 15), new(37, 15, 0x80)]),
        new([new(16, 0), new(25, 16), new(32, 18), new(48, 19), new(64, 19, 0x80)]),
        new([new(6, 19), new(12, 20, 0x80)], loop: true),
        new([new(16, 0), new(24, 21), new(33, 22), new(37, 23), new(53, 22),
             new(69, 22, 0x80)]),
        new([new(8, 24), new(15, 27), new(23, 28), new(28, 27), new(44, 25),
             new(60, 25, 0x80)]),
        new([new(6, 25), new(12, 26, 0x80)], loop: true),
        new([new(16, 25), new(24, 29), new(56, 0), new(88, 0, 0x80)]),
        new([new(16, 0), new(23, 30), new(55, 31), new(87, 31, 0x80)]),
        new([new(16, 31), new(24, 29), new(56, 0), new(88, 0, 0x80)]),
        new([new(7, 33), new(14, 34, 0x82)], loop: true),
        new([new(16, 33), new(32, 34, 0x82)], loop: true),
        new([new(24, 35), new(40, 35, 0x80)], loop: true),
        new([new(16, 31), new(32, 33), new(48, 33, 0x80)]),
        new([new(16, 34, 0x02), new(24, 32, 0x04), new(25, 31, 0x46), new(40, 31, 0x10), new(56, 31, 0x90)]),
        new([new(5, 36), new(10, 37), new(15, 38), new(20, 39), new(25, 40),
             new(30, 41), new(35, 42), new(40, 43), new(44, 44), new(48, 45),
             new(52, 46), new(56, 46, 0x80)]),
        new([new(5, 47), new(10, 48), new(42, 49), new(74, 49, 0x80)]),
        new([new(2, 50), new(4, 51), new(6, 52, 0x80)], loop: true),
        new([new(4, 53), new(8, 54), new(12, 55), new(16, 56), new(20, 57),
             new(24, 60), new(28, 58), new(32, 59, 0x80)], loop: true),
        new([new(16, 61, 0x80)]),
        new([new(16, 62, 0x80)]),
        new([new(16, 63, 0x80)]),
        new([new(16, 64, 0x80)]),
        new([new(17, 64), new(22, 65), new(28, 66), new(34, 66, 0x80)]),
        new([new(16, 67), new(32, 68), new(48, 68, 0x80)]),
        new([new(12, 68), new(21, 69), new(30, 69, 0x80)]),
        new([new(4, 64), new(12, 70), new(28, 64), new(44, 64, 0x80)]),
        new([new(16, 68), new(22, 71), new(28, 72), new(34, 72, 0x80)]),
        new([new(16, 64), new(22, 77), new(25, 64), new(30, 76), new(38, 64),
             new(46, 73), new(50, 74), new(53, 75), new(54, 81), new(70, 75),
             new(86, 75, 0x80)]),
        new([new(16, 64), new(21, 78), new(29, 79), new(37, 79, 0x80)]),
        new([new(16, 64), new(25, 80), new(32, 82), new(48, 83), new(64, 83),
             new(80, 83, 0x80)]),
        new([new(6, 83), new(12, 84, 0x80)], loop: true),
        new([new(16, 64), new(24, 85), new(33, 86), new(37, 87), new(53, 86),
             new(69, 86, 0x80)]),
        new([new(6, 88), new(12, 89), new(18, 89, 0x80)]),
        new([new(16, 88), new(24, 90), new(56, 64), new(88, 64, 0x80)]),
        new([new(16, 88), new(24, 90), new(56, 64), new(88, 64, 0x80)]),
        new([new(16, 64), new(23, 91), new(55, 92), new(87, 92, 0x80)]),
        new([new(16, 92), new(24, 90), new(56, 64), new(88, 64, 0x80)]),
        new([new(7, 92), new(14, 93, 0x80)], loop: true),
        new([new(16, 92), new(32, 93, 0x80)], loop: true),
        new([new(4, 94, 0x80)]),
        new([new(4, 92, 0x80)]),
        new([new(16, 93), new(24, 62), new(40, 63), new(56, 63, 0x80)]),
        new([new(16, 95, 0x80)]),
        new([new(16, 95), new(24, 96), new(33, 97), new(37, 98), new(53, 97, 0x80)], loop: true),
    ];

    private static readonly Script[] Teleport =
    [
        new([new(1, 99, 0x80)]),
        new([new(1, 100, 0x80)]),
    ];

    private static Script Select(int group, int script) => group switch
    {
        0x3F => Body[script],
        0x42 => Teleport[script],
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };

    public static int Pose(int group, int script, int age) => Select(group, script).At(age).Pose;

    public static byte Flags(int group, int script, int age) => Select(group, script).At(age).Flags;
}
