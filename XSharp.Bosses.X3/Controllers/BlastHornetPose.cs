namespace XSharp.Bosses.X3;

/// <summary>Assembly $52 image indices for the body and its optional effect $1D.</summary>
public static class BlastHornetPose
{
    /// <summary>Pass Animation and AnimationAge directly after the body update.</summary>
    public static int BodyFrame(int animation, int age)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(age);
        // $3F:B041. Ages count updates from selection. Only the final pose of 6 loops.
        return animation switch
        {
            0 => SelectorZero(age % 209),
            1 => Introduction(age % 224),
            4 => (age % 4) switch { 0 => 4, 2 => 6, _ => 5 },
            5 => Volley(age % 50),
            6 => Dive(age),
            7 => (age % 23) switch
            {
                < 6 => 17, < 11 => 16, < 15 => 14, < 18 => 13, < 21 => 12, _ => 4
            },
            8 => Interrupted(age % 66),
            9 => age % 51 < 21 ? Dive(age % 51) : 14,
            10 => age % 27 is >= 4 and < 7 ? 27 : 14,
            11 => (age % 12) switch { < 4 => 14, < 7 => 13, < 10 => 12, _ => 5 },
            _ => throw new ArgumentOutOfRangeException(nameof(animation))
        };
    }

    /// <summary>Age counts effect updates since initialization. The first drawn update has age one.</summary>
    public static int WingFrame(int age, bool defeated = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(age);
        // $02:E78A switches from selector 2 to 3 when the owner enters defeat.
        return defeated ? 3 : age % 3;
    }

    private static int SelectorZero(int age) => age switch
    {
        < 16 => 4, < 20 => 12, < 24 => 13, < 28 => 14, < 32 => 15,
        < 36 => 14, < 40 => 13, < 44 => 12, < 89 => Volley(age - 40), _ => 4
    };

    private static int Introduction(int age) => age switch
    {
        < 16 => 4, < 20 => 7, < 26 => 8, < 50 => 9, < 56 => 8,
        < 60 => 7, < 64 => 6, < 104 => Dive(age - 61), _ => 17
    };

    private static int Volley(int age) => age switch
    {
        < 4 => 4, < 10 => 7, < 15 => 8, < 23 => 9, < 26 => 10,
        < 28 => 11, < 44 => 9, < 47 => 8, < 49 => 7, _ => 4
    };

    private static int Interrupted(int age) => age switch
    {
        < 40 => 25 + ((age / 2) & 1),
        < 56 => 25, < 58 => 15, < 60 => 14, < 62 => 13, < 64 => 12, _ => 4
    };

    private static int Dive(int age) => age switch
    {
        < 3 => 4, < 9 => 12, < 14 => 13, < 18 => 14, < 21 => 15,
        < 33 => 14, < 36 => 16, < 39 => 17, < 43 => 18, < 55 => 17,
        < 57 => 19, < 59 => 21, < 61 => 19, < 63 => 22, < 65 => 19,
        < 67 => 20, < 69 => 23, < 71 => 24, _ => 17
    };
}
