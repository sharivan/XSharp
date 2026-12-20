namespace XSharp.Bosses.X2;

// Exclusive age boundaries decoded from $2F:BFD8 and $2F:C14A.
// The final signed links can target the middle of a sequence.
public static class WheelGatorAnimation
{
    private readonly record struct Step(int End, int Pose, byte Flags = 0);

    private sealed class Script(Step[] steps, int loopStart = 0)
    {
        internal Step At(int age)
        {
            if (age >= steps[^1].End)
                age = loopStart + (age - loopStart) % (steps[^1].End - loopStart);

            foreach (var step in steps)
                if (age < step.End) return step;
            return steps[^1];
        }
    }

    private static readonly Script[] Body =
    [
        new([
            new(5, 0), new(37, 31), new(85, 24), new(86, 25), new(87, 26),
            new(88, 24), new(89, 25), new(90, 26), new(91, 24), new(92, 25),
            new(93, 26), new(94, 27), new(95, 28), new(96, 29), new(97, 27),
            new(98, 28), new(99, 29), new(100, 27), new(101, 28), new(118, 29),
            new(122, 1), new(126, 3), new(127, 2, 0x40), new(130, 2), new(162, 3),
            new(166, 1), new(170, 3), new(171, 30, 0x40), new(172, 30), new(209, 3, 0x80)
        ], 85),
        new([new(37, 0), new(42, 4), new(47, 5), new(49, 6), new(52, 7), new(53, 6), new(54, 6, 0x80)], 53),
        new([new(2, 6), new(4, 5), new(35, 8), new(36, 8, 0x80)], 35),
        new([new(8, 8), new(16, 9), new(24, 8), new(32, 9), new(40, 8), new(48, 9), new(79, 8), new(80, 8, 0x80)], 79),
        new([new(6, 10), new(12, 11), new(16, 12), new(18, 13), new(22, 12), new(23, 12, 0x80)], 22),
        new([new(5, 17), new(21, 18), new(26, 17), new(42, 19, 0x80)]),
        new([new(1, 17), new(3, 14), new(5, 15), new(8, 16), new(9, 16, 0x80)], 8),
        new([new(4, 17), new(8, 16), new(9, 16, 0x80)], 8),
        new([new(2, 20), new(5, 21), new(7, 22), new(8, 23), new(9, 23, 0x80)], 8),
        new([
            new(32, 0), new(37, 4), new(42, 5), new(44, 6), new(47, 7),
            new(84, 6), new(86, 5), new(91, 8), new(92, 0), new(93, 0, 0x80)
        ], 92),
        new([new(2, 33), new(4, 34), new(40, 33), new(296, 33, 0x80)], 40),
        new([new(16, 35, 0x80)]),
        new([new(16, 36, 0x80)]),
        new([new(16, 37, 0x80)]),
        new([new(16, 38, 0x80)]),
        new([new(16, 39, 0x80)]),
        new([new(1, 23, 0x80)]),
        new([new(1, 23), new(9, 22), new(14, 21), new(15, 20), new(16, 20, 0x80)], 15),
        new([new(16, 40, 0x80)]),
    ];

    private static readonly Script[] Drill =
    [
        new([new(1, 41), new(2, 42), new(3, 43), new(4, 44, 0x80)]),
        new([new(1, 45), new(2, 46), new(3, 47, 0x80)]),
        new([new(6, 48), new(12, 49), new(15, 50), new(18, 51), new(21, 52), new(23, 53, 0x80)]),
    ];

    private static Script Select(int group, int selector) => group switch
    {
        0x61 => Body[selector],
        0x62 => Drill[selector],
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };

    public static int Pose(int group, int selector, int age) => Select(group, selector).At(age).Pose;
    public static byte Flags(int group, int selector, int age) => Select(group, selector).At(age).Flags;
}
