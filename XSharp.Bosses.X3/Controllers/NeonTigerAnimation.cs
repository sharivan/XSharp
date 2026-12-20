namespace XSharp.Bosses.X3;

/// <summary>Assembly $79 (body) and $7A (projectile) clocks. An age counts
/// completed animation updates since selection or the latest loop.</summary>
public static class NeonTigerAnimation
{
    private readonly record struct Step(int Duration, int Pose, bool Attack = false);

    // $04:B967 loads the first step at age zero. $04:B94A decrements its
    // duration and follows the signed displacement after the last step.
    private sealed class Sequence(Step[] steps, bool holdLast = false)
    {
        private readonly int duration = steps.Sum(s => s.Duration);

        public int Advance(int age)
        {
            if (++age < duration) return age;
            return holdLast ? duration - steps[^1].Duration : 0;
        }

        public Step Current(int age)
        {
            foreach (var step in steps)
                if ((age -= step.Duration) < 0)
                    return step;
            return steps[^1];
        }

        public bool Terminal(int age) => age >= duration - steps[^1].Duration;
    }

    // $3F:BC68. The terminal bit belongs to the whole last step, including
    // selectors where its pose is the same as the preceding one.
    private static readonly Sequence[] Body =
    [
        new([new(255, 0)]),
        new([new(60, 0), new(6, 37), new(5, 38), new(5, 39), new(16, 40), new(4, 18), new(120, 0)]),
        new([new(16, 0), new(6, 1), new(2, 2), new(2, 3), new(2, 2), new(2, 3), new(2, 2),
             new(2, 3), new(2, 2), new(2, 3), new(2, 2), new(2, 3), new(8, 4), new(255, 5)]),
        new([new(6, 6), new(6, 6)]),
        new([new(4, 7), new(4, 8)]),
        new([new(4, 9), new(4, 10)]),
        new([new(4, 11), new(4, 12)]),
        new([new(6, 13), new(6, 14), new(6, 14)]),
        new([new(8, 15)]),
        new([new(4, 13)]),
        new([new(8, 13)]),
        new([new(4, 16), new(4, 17)]),
        new([new(4, 13), new(6, 18), new(255, 0)]),
        new([new(6, 19), new(2, 21), new(2, 22), new(2, 23), new(2, 21), new(2, 24, true), new(2, 25),
             new(2, 26), new(2, 27), new(4, 20)]),
        new([new(6, 28), new(2, 30), new(2, 31), new(2, 32), new(2, 30), new(2, 33, true), new(2, 34),
             new(2, 35), new(2, 36), new(4, 29)]),
        new([new(6, 37), new(5, 38, true), new(5, 39, true), new(16, 40), new(4, 18), new(255, 0)]),
        new([new(3, 41), new(6, 42, true), new(6, 43, true), new(255, 44)], holdLast: true),
        new([new(8, 0), new(6, 1), new(255, 2)], holdLast: true),
        new([new(255, 45)]),
        new([new(2, 2), new(2, 3)])
    ];

    // $3F:BD9F. $08:AB00 selects script 1 for rays. Claws read their
    // owner's attack marker and never select a projectile pose.
    private static readonly Sequence[] Projectiles =
    [
        new([new(2, 0)]),
        new([new(2, 0), new(2, 1), new(2, 2)]),
        new([new(10, 3), new(10, 4), new(10, 5)])
    ];

    public static int Pose(int script, int age) => Body[script].Current(age).Pose;
    public static bool AttackMarker(int script, int age) => Body[script].Current(age).Attack;
    public static bool Terminal(int script, int age) => Body[script].Terminal(age);
    public static int Advance(int script, int age) => Body[script].Advance(age);

    public static int ProjectilePose(int script, int age) => Projectiles[script].Current(age).Pose;
    public static int AdvanceProjectile(int script, int age) => Projectiles[script].Advance(age);
}
