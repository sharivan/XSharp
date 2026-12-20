namespace XSharp.Bosses.X2;

/// <summary>Group and selector are the native $16 and animation index.
/// Age counts completed $08:C673 advances since selection.</summary>
public static class MorphMothAnimation
{
    private readonly record struct Step(int Duration, int Pose);

    // All steps in these four groups carry zero flags except for the last,
    // which has $80. Its first tick can trigger a branch before the loop.
    private sealed class Sequence(Step[] steps, bool repeatLast = false)
    {
        private readonly int duration = steps.Sum(step => step.Duration);

        private int Normalize(int age)
        {
            if (age < duration)
                return age;
            int period = repeatLast ? steps[^1].Duration : duration;
            return duration - period + (age - duration) % period;
        }

        public int Advance(int age) => Normalize(Normalize(age) + 1);

        public bool Terminal(int age) => Normalize(age) >= duration - steps[^1].Duration;

        public int Pose(int age)
        {
            age = Normalize(age);
            foreach (var step in steps)
                if ((age -= step.Duration) < 0)
                    return step.Pose;
            return steps[^1].Pose;
        }
    }

    // Group $4E at $2F:F0C9.
    private static readonly Sequence[] Cocoon =
    [
        new([new(16, 0)]),
        new([new(1, 1), new(1, 3), new(1, 4), new(1, 1), new(1, 3), new(1, 4),
             new(1, 1), new(1, 3), new(1, 4), new(1, 1), new(1, 3), new(1, 4),
             new(8, 2), new(1, 0)], repeatLast: true),
        new([new(1, 5), new(1, 6), new(1, 7), new(1, 8), new(1, 5), new(1, 6),
             new(1, 7), new(1, 8), new(1, 5), new(1, 6), new(1, 7), new(1, 8),
             new(16, 0)], repeatLast: true),
        new([new(1, 5), new(1, 6), new(1, 7), new(1, 8)]),
        new([new(16, 9)]),
        new([new(2, 0), new(2, 1)]),
        new([new(8, 0), new(8, 1)])
    ];

    // Group $4F at $2F:F154.
    private static readonly Sequence[] ThreadAndScrap =
        Enumerable.Range(0, 16).Select(pose => new Sequence([new(16, pose)])).ToArray();

    // Group $50 at $2F:F1C4.
    private static readonly Sequence[] Moth =
    [
        new([new(8, 1), new(8, 0), new(8, 2), new(8, 0)]),
        new([new(8, 4), new(8, 15), new(8, 5), new(8, 3), new(8, 4), new(8, 3),
             new(8, 5), new(8, 3), new(8, 4), new(8, 3), new(8, 5), new(8, 3)]),
        new([new(6, 6), new(4, 6)], repeatLast: true),
        new([new(4, 2)]),
        new([new(16, 7), new(16, 8)]),
        new([new(16, 8)]),
        new([new(16, 1)]),
        new([new(4, 9), new(4, 10), new(4, 9), new(4, 10), new(4, 9), new(4, 10),
             new(4, 9), new(4, 10), new(4, 9), new(4, 10), new(4, 9), new(4, 10),
             new(2, 11), new(2, 12), new(16, 11)]),
        new([new(16, 11)]),
        new([new(3, 13), new(6, 14), new(16, 13)]),
        new([new(8, 17), new(8, 16), new(8, 18), new(8, 16)]),
        new([new(4, 19), new(4, 20), new(4, 19), new(4, 20), new(4, 19), new(4, 20),
             new(4, 19), new(4, 20), new(4, 19), new(4, 20), new(2, 21), new(2, 22),
             new(16, 21)])
    ];

    // Group $69 at $2F:F2A5.
    private static readonly Sequence[] Dust =
    [
        new([new(16, 0)]),
        new([new(4, 1), new(4, 2), new(4, 3), new(4, 4)])
    ];

    private static Sequence Get(int group, int script) => group switch
    {
        0x4E => Cocoon[script],
        0x4F => ThreadAndScrap[script],
        0x50 => Moth[script],
        0x69 => Dust[script],
        _ => throw new ArgumentOutOfRangeException(nameof(group))
    };

    public static int Pose(int group, int script, int age) => Get(group, script).Pose(age);
    public static int Advance(int group, int script, int age) => Get(group, script).Advance(age);
    public static bool Terminal(int group, int script, int age) => Get(group, script).Terminal(age);
    public static byte Flags(int group, int script, int age) => Terminal(group, script, age) ? (byte)0x80 : (byte)0;
    public static bool Marker(int group, int script, int age) => (Flags(group, script, age) & 0x40) != 0;
}
