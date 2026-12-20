namespace XSharp.Bosses.X2;

/// <summary>Group $3E selector clocks for Wire Sponge and its linked actors.
/// Age counts completed animation advances. Multiple updates can share an age.</summary>
public static class WireSpongeAnimation
{
    private readonly record struct Step(int Duration, int Pose, byte Flags);

    // $08:C673 follows a signed displacement after the terminal step.
    // Every selector in this group restarts or repeats its last step.
    private sealed class Sequence(Step[] steps, bool repeatLast = false)
    {
        private readonly int duration = steps.Sum(s => s.Duration);

        private int Normalize(int age)
        {
            if (age < duration)
                return age;
            int period = repeatLast ? steps[^1].Duration : duration;
            return duration - period + (age - duration) % period;
        }

        public int Advance(int age) => Normalize(Normalize(age) + 1);

        public Step Current(int age)
        {
            age = Normalize(age);
            foreach (var step in steps)
                if ((age -= step.Duration) < 0)
                    return step;
            return steps[^1];
        }
    }

    // $2F:E932 in selector order. Repeated poses can change marker flags.
    private static readonly Sequence[] Scripts =
    [
        new([new(1, 0, 0x80)]),
        new([new(8, 0, 0x00), new(8, 1, 0x00), new(3, 0, 0x00), new(1, 0, 0x80)], repeatLast: true),
        new([new(9, 2, 0x80)]),
        new([new(6, 3, 0x00), new(7, 4, 0x00), new(1, 4, 0x80)], repeatLast: true),
        new([new(4, 0, 0x00), new(8, 1, 0x00), new(19, 0, 0x00), new(1, 0, 0x80)], repeatLast: true),
        new([new(3, 5, 0x00), new(3, 6, 0x00), new(3, 5, 0x00), new(3, 7, 0x80)]),
        new([new(1, 0, 0x00), new(4, 1, 0x00), new(6, 8, 0x00), new(10, 25, 0x00), new(2, 9, 0x00),
             new(1, 9, 0x40), new(1, 9, 0x00), new(2, 10, 0x00), new(3, 11, 0x00), new(1, 10, 0x00),
             new(1, 10, 0x80)], repeatLast: true),
        new([new(7, 10, 0x00), new(7, 12, 0x40), new(7, 13, 0x00), new(7, 14, 0x80)], repeatLast: true),
        new([new(4, 15, 0x00), new(8, 16, 0x00), new(11, 15, 0x80)]),
        new([new(7, 14, 0x00), new(7, 13, 0x00), new(7, 3, 0x00), new(1, 4, 0x00), new(1, 4, 0x80)], repeatLast: true),
        new([new(17, 2, 0x00), new(6, 17, 0x00), new(10, 26, 0x00), new(3, 18, 0x00), new(1, 18, 0x40),
             new(2, 19, 0x00), new(3, 20, 0x00), new(1, 19, 0x00), new(16, 19, 0x80)], repeatLast: true),
        new([new(16, 0, 0x00), new(9, 21, 0x00), new(4, 22, 0x00), new(1, 23, 0x40), new(2, 23, 0x00),
             new(2, 24, 0x00), new(1, 24, 0x00), new(1, 23, 0x80)], repeatLast: true),
        new([new(16, 27, 0x80)]),
        new([new(8, 27, 0x00), new(9, 23, 0x00), new(15, 24, 0x40), new(6, 23, 0x00), new(8, 27, 0x00),
             new(1, 27, 0x80)], repeatLast: true),
        new([new(1, 27, 0x00), new(13, 28, 0x00), new(7, 27, 0x00), new(1, 27, 0x80)], repeatLast: true),
        new([new(10, 31, 0x00), new(6, 30, 0x00), new(6, 29, 0x00), new(10, 27, 0x80)]),
        new([new(4, 34, 0x00), new(4, 35, 0x80)]),
        new([new(8, 34, 0x00), new(9, 36, 0x00), new(2, 36, 0x40), new(4, 37, 0x00), new(3, 37, 0x00),
             new(4, 38, 0x00), new(4, 38, 0x00), new(3, 39, 0x00), new(3, 39, 0x00), new(3, 39, 0x00),
             new(2, 39, 0x80)], repeatLast: true),
        new([new(10, 40, 0x00), new(9, 41, 0x00), new(1, 41, 0x80)], repeatLast: true),
        new([new(10, 42, 0x80)]),
        new([new(10, 43, 0x80)]),
        new([new(16, 44, 0x80)]),
        new([new(16, 45, 0x80)]),
        new([new(16, 46, 0x80)]),
        new([new(2, 47, 0x00), new(2, 48, 0x00), new(1, 49, 0x00), new(1, 49, 0x80)], repeatLast: true),
        new([new(16, 50, 0x80)]),
        new([new(18, 51, 0x80)]),
        new([new(10, 52, 0x00), new(9, 53, 0x00), new(1, 53, 0x80)], repeatLast: true),
        new([new(10, 50, 0x00), new(9, 54, 0x00), new(1, 54, 0x80)], repeatLast: true),
        new([new(16, 55, 0x80)]),
        new([new(16, 56, 0x80)]),
        new([new(7, 39, 0x00), new(7, 38, 0x00), new(13, 57, 0x00), new(7, 58, 0x00), new(7, 59, 0x00),
             new(7, 60, 0x00), new(7, 61, 0x80)]),
        new([new(16, 62, 0x80)]),
        new([new(16, 63, 0x80)]),
        new([new(16, 64, 0x80)]),
        new([new(1, 65, 0x00), new(1, 66, 0x00), new(1, 67, 0x00), new(1, 68, 0x00), new(1, 69, 0x00),
             new(1, 70, 0x00), new(1, 71, 0x00), new(1, 72, 0x80)]),
        new([new(1, 76, 0x00), new(1, 77, 0x04), new(1, 78, 0x08), new(1, 79, 0x0C), new(1, 80, 0x10),
             new(1, 81, 0x14), new(1, 82, 0x18), new(1, 83, 0x1C), new(1, 84, 0x20), new(1, 85, 0x24),
             new(1, 85, 0x80)], repeatLast: true),
        new([new(4, 86, 0x00), new(3, 87, 0x00), new(4, 88, 0x00), new(4, 89, 0x00), new(3, 90, 0x00),
             new(3, 91, 0x00), new(3, 92, 0x00), new(2, 93, 0x00), new(2, 93, 0x80)], repeatLast: true),
        new([new(16, 94, 0x80)]),
        new([new(16, 95, 0x80)]),
        new([new(3, 96, 0x00), new(3, 97, 0x00), new(3, 98, 0x00), new(3, 99, 0x80)]),
        new([new(3, 100, 0x00), new(3, 101, 0x00), new(3, 102, 0x80)]),
        new([new(1, 103, 0x80)]),
        new([new(1, 104, 0x80)]),
        new([new(1, 105, 0x80)]),
        new([new(1, 106, 0x80)]),
        new([new(1, 107, 0x80)]),
        new([new(1, 108, 0x80)]),
        new([new(1, 109, 0x80)]),
        new([new(1, 110, 0x80)]),
        new([new(1, 111, 0x80)]),
        new([new(1, 112, 0x80)]),
        new([new(12, 39, 0x00), new(12, 73, 0x00), new(12, 39, 0x00), new(12, 74, 0x00),
             new(12, 39, 0x00), new(12, 73, 0x00), new(12, 39, 0x00), new(12, 74, 0x00),
             new(12, 39, 0x00), new(15, 75, 0x00), new(16, 64, 0x80)]),
        new([new(8, 27, 0x00), new(8, 29, 0x00), new(8, 30, 0x00), new(10, 31, 0x00), new(13, 32, 0x00),
             new(1, 33, 0x40), new(5, 33, 0x00), new(10, 31, 0x00), new(6, 30, 0x00), new(6, 29, 0x00),
             new(10, 27, 0x80)])
    ];

    public static int Pose(int script, int age) => Scripts[script].Current(age).Pose;
    public static byte Flags(int script, int age) => Scripts[script].Current(age).Flags;
    public static bool Marker(int script, int age) => (Flags(script, age) & 0x40) != 0;
    public static bool Terminal(int script, int age) => (Flags(script, age) & 0x80) != 0;
    public static int Advance(int script, int age) => Scripts[script].Advance(age);
}
