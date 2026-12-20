namespace XSharp.Bosses.X2;

/// <summary>Selector clocks for Flame Stag. Age counts advances since selection.
/// Poses index the native assemblies. Anchor and event bits come from the flags.</summary>
public static class FlameStagAnimation
{
    private readonly record struct Step(int Duration, int Pose, byte Flags);

    // Every backward branch in these two assemblies either restarts the
    // sequence or repeats its one-update terminal step.
    private sealed class Sequence(Step[] steps, bool holdLast = false)
    {
        private readonly int duration = steps.Sum(s => s.Duration);

        private int Normalize(int age) => age < duration ? age : holdLast ? duration - 1 : age % duration;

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

    // $2F:C17D, group $58. Low six flag bits select the head flame anchor
    // even when two adjacent steps show the same pose.
    private static readonly Sequence[] Body =
    [
        new([new(14, 0, 0x00), new(9, 1, 0x81)]),
        new([new(1, 2, 0x00), new(1, 3, 0x00), new(1, 4, 0x00), new(1, 5, 0x80)]),
        new([new(3, 6, 0x02), new(3, 7, 0x83)]),
        new([new(1, 8, 0x00), new(2, 9, 0x00), new(1, 10, 0x00), new(2, 11, 0x80)]),
        new([new(16, 12, 0x84)]),
        new([new(1, 13, 0x00), new(1, 14, 0x00), new(1, 15, 0x00), new(1, 16, 0x80)]),
        new([new(3, 19, 0x06), new(6, 18, 0x05), new(4, 19, 0x06), new(5, 20, 0x07), new(2, 21, 0x08),
             new(1, 22, 0x09), new(1, 23, 0x0A), new(2, 24, 0x0B), new(1, 24, 0x8B)], holdLast: true),
        new([new(2, 25, 0x0C), new(2, 26, 0x1F), new(2, 27, 0x20), new(1, 28, 0x21), new(1, 28, 0x61),
             new(1, 29, 0x22), new(1, 30, 0x23), new(2, 31, 0x24), new(1, 17, 0x25), new(6, 31, 0x24),
             new(1, 31, 0xA4)], holdLast: true),
        new([new(16, 0, 0x00), new(5, 1, 0x01), new(8, 19, 0x06), new(6, 20, 0x07), new(8, 21, 0x08),
             new(2, 22, 0x09), new(2, 23, 0x0A), new(5, 24, 0x0B), new(4, 23, 0x0A), new(5, 22, 0x09),
             new(6, 21, 0x08), new(8, 19, 0x06), new(32, 20, 0x07), new(1, 20, 0x87)]),
        new([new(1, 32, 0x80)]),
        new([new(1, 33, 0x80)]),
        new([new(7, 34, 0x0D), new(1, 34, 0x8D)], holdLast: true),
        new([new(16, 35, 0x8E)]),
        new([new(3, 36, 0x0F), new(4, 37, 0x10), new(4, 38, 0x11), new(2, 39, 0x12), new(2, 40, 0x13),
             new(1, 40, 0x93)], holdLast: true),
        new([new(3, 36, 0x0F), new(3, 37, 0x10), new(4, 38, 0x11), new(3, 41, 0x14), new(2, 42, 0x15),
             new(1, 42, 0x95)], holdLast: true),
        new([new(16, 43, 0x96)]),
        new([new(2, 36, 0x0F), new(2, 44, 0x17), new(6, 45, 0x18), new(3, 46, 0x19), new(18, 45, 0x18),
             new(1, 45, 0x98)], holdLast: true),
        new([new(4, 41, 0x14), new(6, 49, 0x1B), new(1, 47, 0x1A), new(1, 47, 0x9A)], holdLast: true),
        new([new(4, 50, 0x1C), new(4, 44, 0x17), new(2, 45, 0x18), new(1, 46, 0x19), new(1, 45, 0x18),
             new(1, 45, 0x98)], holdLast: true),
        new([new(1, 48, 0x80)]),
        new([new(6, 51, 0x1D), new(14, 52, 0x1E), new(1, 52, 0x9E)], holdLast: true),
        new([new(3, 54, 0x00), new(2, 55, 0x00), new(3, 56, 0x00), new(2, 57, 0x80)]),
        new([new(2, 45, 0x18), new(2, 44, 0x17), new(18, 36, 0x0F), new(1, 36, 0x8F)], holdLast: true),
        new([new(4, 58, 0x00), new(4, 59, 0x00), new(4, 60, 0x00), new(4, 61, 0x80)]),
        new([new(5, 62, 0x00), new(5, 63, 0x00), new(4, 64, 0x00), new(4, 65, 0x80)]),
        new([new(2, 66, 0x00), new(2, 67, 0x00), new(2, 68, 0x00), new(2, 69, 0x80)]),
        new([new(2, 70, 0x00), new(2, 71, 0x00), new(2, 72, 0x00), new(2, 73, 0x80)])
    ];

    // $2F:C33C, group $59. Trail script 6 uses the low flag nibble to
    // select a collision descriptor before advancing the animation.
    private static readonly Sequence[] Projectiles =
    [
        new([new(2, 0, 0x00), new(4, 1, 0x00), new(4, 2, 0x00), new(4, 3, 0x00), new(2, 4, 0x00),
             new(1, 5, 0x00), new(1, 6, 0x00), new(1, 7, 0x00), new(1, 8, 0x00), new(1, 9, 0x00),
             new(1, 9, 0x80)], holdLast: true),
        new([new(3, 10, 0x00), new(4, 11, 0x00), new(3, 12, 0x00), new(4, 13, 0x80)]),
        new([new(2, 14, 0x00), new(2, 15, 0x00), new(1, 16, 0x00), new(1, 17, 0x00), new(1, 17, 0x80)], holdLast: true),
        new([new(2, 18, 0x00), new(1, 18, 0x80)], holdLast: true),
        new([new(4, 19, 0x00), new(4, 20, 0x00), new(4, 21, 0x00), new(4, 22, 0x80)]),
        new([new(4, 23, 0x00), new(4, 24, 0x00), new(4, 25, 0x00), new(4, 26, 0x80)]),
        new([new(6, 27, 0x00), new(6, 29, 0x04), new(6, 28, 0x04), new(6, 29, 0x04), new(6, 31, 0x08),
             new(6, 30, 0x04), new(6, 31, 0x08), new(6, 33, 0x08), new(6, 32, 0x08), new(5, 33, 0x88)]),
        new([new(7, 34, 0x00), new(6, 35, 0x00), new(7, 36, 0x00), new(6, 37, 0x00), new(7, 38, 0x00),
             new(6, 39, 0x00), new(7, 40, 0x00), new(6, 41, 0x00), new(7, 42, 0x80)])
    ];

    public static int Pose(FlameStagControl.Pose script, int age) => Pose((int)script, age);
    public static int Pose(int script, int age) => Body[script].Current(age).Pose;
    public static byte Flags(int script, int age) => Body[script].Current(age).Flags;
    public static bool Terminal(int script, int age) => (Flags(script, age) & 0x80) != 0;
    public static int Advance(int script, int age) => Body[script].Advance(age);

    public static int ProjectilePose(int script, int age) => Projectiles[script].Current(age).Pose;
    public static byte ProjectileFlags(int script, int age) => Projectiles[script].Current(age).Flags;
    public static bool ProjectileTerminal(int script, int age) => (ProjectileFlags(script, age) & 0x80) != 0;
    public static int AdvanceProjectile(int script, int age) => Projectiles[script].Advance(age);
}
