namespace XSharp.Bosses.X2;

/// <summary>Group $33 selector steps shared by the body and its children.
/// The barrier itself uses scanline effects instead of a pose selector.</summary>
public static class BubbleCrabAnimation
{
    // Each step ends at the indicated age, exclusive. Bit $80 is set for
    // the whole final step. Other bits can change before the final step.
    private readonly record struct Step(byte End, byte Pose, byte Flags = 0);

    private sealed class Sequence(Step[] steps, bool repeatLast = false)
    {
        private int Normalize(int age) =>
            age < steps[^1].End ? age : repeatLast ? steps[^1].End - 1 : age % steps[^1].End;

        public int Advance(int age) => Normalize(Normalize(age) + 1);

        public int Index(int age)
        {
            age = Normalize(age);
            int i = 0;
            while (age >= steps[i].End)
                i++;
            return i;
        }

        public byte Remaining(int age) => (byte)(steps[Index(age)].End - Normalize(age));
        public Step Current(int age) => steps[Index(age)];
    }

    // $2F:A099 points to $2F:E045. All nonzero backward targets in
    // this group repeat a single-tick final step.
    private static readonly Sequence[] Scripts =
    [
        new([new(16, 0, 0x80)]),
        new([new(4, 1), new(8, 2), new(12, 3), new(16, 4, 0x80)]),
        new([new(2, 10), new(4, 11), new(6, 12, 0x80)]),
        new([new(2, 0), new(4, 10), new(6, 11), new(8, 12), new(10, 10),
             new(12, 11), new(14, 12), new(16, 10), new(18, 11), new(20, 12),
             new(30, 10), new(36, 0), new(48, 8), new(54, 9), new(66, 7),
             new(71, 0), new(75, 5), new(80, 6), new(116, 5), new(117, 5, 0x80)], repeatLast: true),
        new([new(16, 0), new(22, 10), new(23, 10, 0x80)], repeatLast: true),
        new([new(16, 13, 0x80)]),
        new([new(16, 14, 0x80)]),
        new([new(3, 10), new(7, 5), new(10, 6), new(25, 5), new(26, 5, 0x80)], repeatLast: true),
        new([new(2, 13), new(4, 15), new(6, 16, 0x80)]),
        new([new(2, 17), new(4, 18), new(6, 14, 0x80)]),
        new([new(16, 0), new(24, 8), new(28, 9), new(33, 7), new(37, 21),
             new(40, 7), new(45, 19), new(76, 20, 0x01), new(77, 20, 0x80)], repeatLast: true),
        new([new(7, 20), new(14, 22, 0x80)]),
        new([new(9, 20), new(18, 19), new(29, 7), new(32, 9), new(47, 0),
             new(48, 0, 0x80)], repeatLast: true),
        new([new(16, 0), new(26, 8), new(41, 10), new(42, 10, 0x80)], repeatLast: true),
        new([new(8, 10), new(15, 23), new(46, 24, 0x40), new(47, 24, 0x80)], repeatLast: true),
        new([new(16, 0), new(21, 9), new(29, 23), new(38, 24), new(52, 6),
             new(60, 5), new(73, 6), new(74, 6, 0x80)], repeatLast: true),
        new([new(7, 27), new(12, 28), new(17, 29), new(22, 30), new(25, 31),
             new(26, 31, 0x80)], repeatLast: true),
        new([new(8, 25), new(17, 26), new(18, 26, 0x80)], repeatLast: true),
        new([new(9, 5), new(14, 6, 0x80)]),
        new([new(10, 32), new(20, 33), new(30, 32), new(40, 34, 0x80)]),
        new([new(7, 35), new(14, 37), new(21, 36), new(28, 38, 0x80)]),
        new([new(9, 39), new(19, 40), new(29, 41), new(38, 42), new(39, 42, 0x80)], repeatLast: true),
        new([new(4, 43), new(8, 44), new(13, 45, 0x80)]),
        new([new(6, 46), new(12, 47), new(18, 48), new(24, 49), new(30, 50),
             new(36, 51), new(37, 51, 0x80)], repeatLast: true),
        new([new(4, 52), new(8, 53), new(12, 54), new(17, 58), new(22, 59),
             new(26, 60), new(27, 60, 0x80)], repeatLast: true),
        new([new(1, 55), new(2, 56), new(3, 57, 0x80)]),
        new([new(6, 61), new(14, 62), new(15, 62, 0x80)], repeatLast: true)
    ];

    private static Sequence Get(int group, int script) =>
        group == 0x33 ? Scripts[script] : throw new ArgumentOutOfRangeException(nameof(group));

    public static byte Pose(int group, int script, int age) => Get(group, script).Current(age).Pose;
    public static byte Flags(int group, int script, int age) => Get(group, script).Current(age).Flags;
    public static bool Terminal(int group, int script, int age) => (Flags(group, script, age) & 0x80) != 0;
    public static bool Marker(int group, int script, int age) => (Flags(group, script, age) & 0x40) != 0;
    public static int Advance(int group, int script, int age) => Get(group, script).Advance(age);
    public static byte Remaining(int group, int script, int age) => Get(group, script).Remaining(age);
    public static int StepIndex(int group, int script, int age) => Get(group, script).Index(age);
}
