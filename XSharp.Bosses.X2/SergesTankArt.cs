using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public static class SergesTankArt
{
    public const string Equipment = "X2.SergesTank.Equipment";
    public const string Pilot = "X2.SergesTank.Pilot";
    public const string Shots = "X2.SergesTank.Shots";
    public const string Sequence = "Original";
    public static readonly Vector Pivot = (640, 1152);

    public static void Precache(BaseEngine engine)
    {
        const string resource = "Objects/X2/SergesTank.bin";
        if (engine.AssetExistsForPrecache(resource))
            engine.PrecacheObjectBank(resource, [Equipment, Pilot, Shots], 121, 46, 0, 0, 64, 3);
    }

    // $2F:F3CB. Non-looping animations hold their last pose at the signed link.
    public static int Pose(int script, int age) => script switch
    {
        0 => age < 15 ? 0 : 1,
        1 or 2 => age < 3 ? 0 : age < 6 ? 2 : 3,
        3 => age < 15 ? 4 : 5,
        4 => age < 4 ? 4 : 6,
        5 => age < 15 ? 7 : 8,
        6 => age < 16 ? 7 : age < 32 || age >= 57 ? 9 : 10 - (age - 32) / 5 % 2,
        7 => age < 4 ? 9 : 11,
        8 => age < 3 ? 9 : age < 6 ? 12 : 11,
        9 => age < 16 ? 7 : age < 19 ? 8 : 13,
        10 => (age % 42) switch { < 10 => 16, < 20 => 14, < 32 => 15, _ => 14 },
        11 => 17 + age / 3 % 3,
        12 => 20 + age / 4 % 4,
        13 => (age % 9) switch { < 3 => 25, < 6 => 24, _ => 26 },
        14 => (age % 8) switch { < 3 => 27, < 5 => 24, _ => 28 },
        15 => (age % 11) switch { < 3 => 27, < 5 => 24, < 8 => 28, _ => 29 },
        16 => 30,
        18 => 32 + age / 3 % 3,
        19 => 35 + age / 17 % 2,
        20 => 37 + age / 17 % 2,
        26 => 44,
        _ => throw new ArgumentOutOfRangeException(nameof(script))
    };

    // Seven $04:DF5C programs, all BG2. Coordinates are absolute page locations,
    // independent of both the moving hull and the marker used by the door.
    public static void Patch(BaseEngine engine, int selector)
    {
        var layout = engine.World.BackgroundLayout;
        if (layout.Width < 656 || layout.Height < 1232 || layout.GetMapByID(18) == null)
            return;
        switch (selector)
        {
            case 0: Write(576, 1072, 2, [0, 14, 18, 15, 0, 16]); break;
            case 1: Write(576, 1120, 2, [4, 5, 6, 7]); break;
            case 2: Write(576, 1152, 2, [0, 17, 18, 15, 0, 16]); break;
            case 3: Write(576, 1200, 2, [4, 5, 6, 7]); break;
            case 4: Write(576, 1072, 3, new byte[30]); break;
            case 5: Write(624, 1072, 2, [8, 9]); break;
            case 6: Write(624, 1216, 2, [10, 11]); break;
            default: throw new ArgumentOutOfRangeException(nameof(selector));
        }

        void Write(int left, int top, int width, ReadOnlySpan<byte> ids)
        {
            for (int i = 0; i < ids.Length; i++)
                layout.SetMapLocal((left + i % width * 16, top + i / width * 16),
                    engine.ResolveLevelMap("BackgroundTilemap", ids[i], background: true));
        }
    }
}
