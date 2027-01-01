using XSharp.Engine.Players;

namespace XSharp.Objects.X1;

/// <summary>Pose schedules for group $33 and route pairs at $86:C1B3.
/// The build target validates the source before embedding these tables.</summary>
internal static class X1AnglergePrograms
{
    private static readonly byte[][] poses = new byte[13][];
    private static readonly byte[] routes = new byte[252];

    static X1AnglergePrograms()
    {
        using var data = typeof(X1AnglergePrograms).Assembly.GetManifestResourceStream("X1Ocean.Anglerge.bin")
            ?? throw new InvalidDataException("Missing X1 Anglerge programs.");
        for (int selector = 0; selector < poses.Length; selector++)
        {
            int size = data.ReadByte();
            if (size < 1)
                throw new InvalidDataException("Empty Anglerge selector.");
            poses[selector] = new byte[size];
            data.ReadExactly(poses[selector]);
        }
        data.ReadExactly(routes);
        if (data.ReadByte() != -1)
            throw new InvalidDataException("Unexpected data after Anglerge routes.");
    }

    internal static void Prepare() { }
    internal static byte Image(int selector, int elapsed) => poses[selector][elapsed % poses[selector].Length];
    // $82:93AD and $82:938A test $0F == $80 on entry to the last
    // pose, before advancing the script. In both launch selectors and
    // all four turn selectors that image occurs only in the last record.
    internal static bool MissileAtFinalPose(int selector, int elapsed) =>
        Image(selector, elapsed) == poses[selector][^1];

    internal static int Start(byte route, byte variant)
    {
        ReadOnlySpan<byte> offsets = [12, 0, 50, 24, 88, 76, 110, 100, 130, 120, 174, 140, 218, 208, 240, 228];
        return offsets[route * 2 + variant];
    }

    internal static (byte Duration, byte Command) Turn(int index) => (routes[index], routes[index + 1]);

    // $86:EF37 dispatches the first body hit to row seven, the flash
    // period to row five and subsequent hits to row one.
    internal static int Damage(int row, int column) => row switch
    {
        1 => X1EnemyDamageData.Common[column],
        3 => X1EnemyDamageData.Standard[column],
        5 => column == 27 ? 127 : 0,
        7 => column switch
        {
            2 or 3 or 5 or 6 or 16 or 18 or 19 or 20 or 21 or 22 or 23 => 2,
            4 => 32, 8 => 3, 17 => 0, 27 => 127, _ => 1
        },
        _ => throw new ArgumentOutOfRangeException(nameof(row))
    };
}
