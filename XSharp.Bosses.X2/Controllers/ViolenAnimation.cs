namespace XSharp.Bosses.X2;

/// <summary>Violen's body and attached weapon each have their own cursor in group $72.
/// A negative frame flag is observable from the beginning of the last cell.</summary>
public static class ViolenAnimation
{
    private readonly record struct Cell(int Pose, int Duration);
    private sealed record Sequence(int RepeatFrom, params Cell[] Cells)
    {
        internal int End { get; } = Cells.Sum(c => c.Duration);
        internal int Restart { get; } = Cells.Take(RepeatFrom).Sum(c => c.Duration);
    }

    // $08:C690 selects a sequence, $08:C673 advances an existing cursor.
    // The final marker is tested before the advance, even on held cells.
    private static readonly Sequence[] Body =
    [
        new(0, new Cell(0, 16)),
        new(6, new(1, 2), new(2, 9), new(1, 2), new(3, 2), new(4, 2), new(3, 2), new(3, 48)),
        new(4, new(1, 2), new(2, 9), new(1, 2), new(0, 5), new(0, 5)),
        new(0, new Cell(5, 16)),
        new(0, new Cell(11, 16)),
        new(0, new(11, 2), new(12, 4), new(11, 16)),
        new(0, new(16, 4), new(15, 4), new(16, 16)),
        new(3, new(8, 10), new(7, 10), new(6, 16), new(6, 16)),
        new(3, new(6, 10), new(7, 10), new(8, 16), new(8, 16)),
        new(4, new(10, 10), new(8, 10), new(9, 10), new(6, 10), new(6, 10)),
        new(4, new(6, 10), new(9, 10), new(8, 10), new(10, 10), new(10, 10)),
        new(0, new(1, 2), new(2, 9), new(1, 2), new(0, 5))
    ];

    public static bool Marker(int selector, int age) =>
        age >= Body[selector].End - Body[selector].Cells[^1].Duration;

    public static int Advance(int selector, int age) =>
        age + 1 >= Body[selector].End ? Body[selector].Restart : age + 1;

    public static int Pose(int selector, int age)
    {
        foreach (var cell in Body[selector].Cells)
            if ((age -= cell.Duration) < 0)
                return cell.Pose;
        throw new ArgumentOutOfRangeException(nameof(age));
    }

    public static int AttachedPose(int selector, int age) => selector switch
    {
        1 => age switch { < 2 => 18, < 11 => 19, < 13 => 18, < 15 => 17, < 17 => 20, _ => 17 },
        2 or 11 => age switch { < 2 => 18, < 11 => 19, < 13 => 18, _ => 17 },
        4 => 21,
        5 => age is >= 2 and < 6 ? 22 : 21,
        6 => age is >= 4 and < 8 ? 21 : 22,
        _ => 17
    };
}
