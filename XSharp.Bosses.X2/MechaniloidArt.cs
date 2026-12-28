using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Graphics;

namespace XSharp.Bosses.X2;

/// <summary>Family zero of $08:85DD. Layouts reposition existing links, while
/// programs give each piece its own duration, velocity, pose and OBJ flags.</summary>
internal static class MechaniloidArt
{
    public const string Metal = "X2.Mechaniloid.Metal", Joint = "X2.Mechaniloid.Joint", Head = "X2.Mechaniloid.Head";
    private static readonly string[] LinkPalettes = [Metal, Joint, "X2.Mechaniloid.FarMetal", "X2.Mechaniloid.FarJoint"];
    public const string Sequence = "Original";
    public static string PartPalette(int attribute) => LinkPalettes[(attribute >> 1) & 3];
    private const string Resource = "Objects/X2/Mechaniloid.bin";
    private const int Programs = 332, Damage = Programs + 3657, Shell = Damage + 38, Size = Shell + 32;

    private static readonly Lazy<byte[]> data = new(() =>
    {
        using var stream = typeof(MechaniloidArt).Assembly.GetManifestResourceStream(Resource)
            ?? throw new InvalidDataException("Missing CF-0 motion data.");
        stream.Seek(-Size, SeekOrigin.End);
        byte[] bytes = new byte[Size];
        stream.ReadExactly(bytes);
        return bytes;
    });

    public static void Precache(BaseEngine engine)
    {
        var assembly = typeof(MechaniloidArt).Assembly;
        engine.PrecacheObjectBank(Resource, LinkPalettes, 208, 22, Size, 0, 96, LinkPalettes.Length, 96, assembly);
        engine.PrecacheObjectBank("Objects/X2/MechaniloidHead.bin", [Head], 0, 11, 0, 128, 96, 1, 96, assembly);
    }

    internal static void ApplyShellColors(BaseEngine engine)
    {
        // $00:B1A8 updates only row 5, preserving the live arena rows.
        Span<Color> row = stackalloc Color[16];
        row[0] = Color.Transparent;
        for (int i = 1; i < row.Length; i++)
        {
            int color = Word(Shell + i * 2);
            row[i] = new((byte)((color & 31) << 3), (byte)((color >> 5 & 31) << 3),
                (byte)((color >> 10 & 31) << 3), (byte)255);
        }
        if (engine.BackgroundPalette is { Capacity: >= 96 } back) back.SetColors(80, row);
        if (engine.ForegroundPalette is { Capacity: >= 96 } front && front != engine.BackgroundPalette)
            front.SetColors(80, row);
    }

    public static byte Read(int offset) => data.Value[offset];
    public static short Word(int offset) => BinaryPrimitives.ReadInt16LittleEndian(data.Value.AsSpan(offset));
    public static int Layout(int index) => Word(Word(0) + 2 * index);
    public static int Program(int index) => Programs + Word(Programs + 2 * index);
    public static byte Response(int column) => (uint)column < 38 ? Read(Damage + column) : (byte)0;

    // Command numbers are even offsets, independent of the linked script number.
    // A negative layout keeps the live link positions ($07:9B5B, $07:9B17 etc).
    public static (int Layout, int Program) Command(int role, int offset) => (role, offset) switch
    {
        (0, 2) => (0, 0), (0, 4) => (0, 2), (0, 6) => (-1, 4), (0, 8) => (0, 10),
        (0, 10) => (1, 6), (0, 12) => (5, 24), (0, 14) => (-1, 12),
        (1, 2) => (1, 1), (1, 4) => (1, 3), (1, 6) => (-1, 5), (1, 8) => (1, 9),
        (1, 10) => (0, 7), (1, 12) => (1, 23), (1, 14) => (-1, 11),
        (2, 4) => (2, 13), (2, 8) => (2, 36), (2, 10) => (6, 15), (2, 12) => (7, 20),
        (2, 14) => (-1, 37), (2, 16) => (7, 25), (2, 18) => (2, 27),
        (2, 20) => (2, 28), (2, 22) => (2, 30),
        (3, 4) => (3, 14), (3, 8) => (3, 34), (3, 10) => (7, 18), (3, 12) => (6, 21),
        (3, 14) => (-1, 35), (3, 16) => (6, 26), (3, 20) => (3, 29), (3, 22) => (3, 31),
        (4, 4) => (4, 19), (4, 12) => (-1, 22), (4, 20) => (4, 32), (4, 22) => (4, 33),
        _ => throw new ArgumentOutOfRangeException(nameof(offset))
    };
}
