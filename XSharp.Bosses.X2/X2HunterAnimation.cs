using System.Runtime.CompilerServices;
using XSharp.Engine;

namespace XSharp.Bosses.X2;

/// <summary>Animation cursor for groups $3A, $43, $45, $7C, $7F and $94. Selection loads
/// the first record immediately. Countdown is a separate dispatch.</summary>
public sealed class X2HunterAnimation
{
    [XSharp.Serialization.Serializable]
    public readonly record struct Cursor(int Selector, int Cell, byte Remaining, byte Flags, byte Pose)
    {
        public bool Marker => (Flags & 128) != 0;
    }

    private readonly record struct Clip(Cursor[] Cells, byte RepeatFrom);
    private readonly Clip[] clips;

    public X2HunterAnimation(ReadOnlySpan<byte> data, int selectors, int poses)
    {
        if (data.IsEmpty || data[0] != selectors || selectors < 1)
            throw new InvalidDataException("Invalid X2 Hunter animation directory.");
        clips = new Clip[selectors];
        int offset = 1;
        for (int i = 0; i < clips.Length; i++)
        {
            if (offset + 2 > data.Length) throw new InvalidDataException("Truncated X2 Hunter animation.");
            int length = data[offset++];
            byte restart = data[offset++];
            if (restart >= length || offset + 3 * length > data.Length)
                throw new InvalidDataException("Invalid X2 Hunter animation loop.");
            var cells = new Cursor[length];
            for (int j = 0; j < length; j++)
            {
                byte ticks = data[offset++], flags = data[offset++], pose = (byte)(data[offset++] & 127);
                if (pose >= poses) throw new InvalidDataException("Invalid X2 Hunter pose.");
                cells[j] = new(i, j, ticks, flags, pose);
            }
            clips[i] = new(cells, restart);
        }
        if (offset != data.Length) throw new InvalidDataException("Trailing X2 Hunter animation data.");
    }

    public Cursor Select(int selector) => clips[selector].Cells[0];

    public Cursor Advance(Cursor cursor)
    {
        byte next = unchecked((byte)(cursor.Remaining - 1));
        if (next != 0) return cursor with { Remaining = next };
        var clip = clips[cursor.Selector];
        int cell = cursor.Cell + 1;
        return clip.Cells[cell < clip.Cells.Length ? cell : clip.RepeatFrom];
    }
}

internal static class X2HunterArt
{
    internal const string Agile = "X2.Agile";
    internal const string Blade = "X2.Agile.Blade";
    internal const string Serges = "X2.Serges";
    internal const string Zero = "X2.Final.Zero";
    internal const string Debris = "X2.Final.Debris";
    internal const string Sigma = "X2.Final.Sigma";
    internal const string VirusOrb = "X2.Final.Orb";
    internal const string Original = "Original";

    private static readonly ConditionalWeakTable<BaseEngine, Dictionary<string, X2HunterAnimation>> banks = new();

    internal static X2HunterAnimation Get(BaseEngine engine, string sheet) => banks.GetOrCreateValue(engine)[sheet];

    internal static bool Available(BaseEngine engine) =>
        banks.TryGetValue(engine, out var bank) && bank.ContainsKey(Agile) && bank.ContainsKey(Blade) && bank.ContainsKey(Serges);

    internal static void PrecacheFinal(BaseEngine engine)
    {
        var graphics = banks.GetOrCreateValue(engine);
        byte[] zero = engine.PrecacheObjectBank("Objects/X2/X2FinalZero.bin",
            [Zero, Zero + ".Alternate", Zero + ".Shadow"], 128, 54, 293, 0, 64, 3, 67, typeof(X2HunterArt).Assembly);
        if (zero.Length != 0) graphics[Zero] = new(zero, 26, 54);
        byte[] debris = engine.PrecacheObjectBank("Objects/X2/X2FinalDebris.bin",
            [Debris, Debris + ".Alternate"], 14, 9, 46, 0, 16, 2, 16, typeof(X2HunterArt).Assembly);
        if (debris.Length != 0) graphics[Debris] = new(debris, 9, 9);
        byte[] sigma = engine.PrecacheObjectBank("Objects/X2/X2NeoSigma.bin",
            [Sigma, Sigma + ".Alternate"], 208, 36, 259, 0, 112, 2, 88, typeof(X2HunterArt).Assembly);
        if (sigma.Length != 0) graphics[Sigma] = new(sigma, 18, 36);
        byte[] orb = engine.PrecacheObjectBank("Objects/X2/X2VirusOrb.bin",
            [VirusOrb], 6, 3, 12, 0, 16, 1, 16, typeof(X2HunterArt).Assembly);
        if (orb.Length != 0) graphics[VirusOrb] = new(orb, 1, 3);
    }

    public static void Precache(BaseEngine engine)
    {
        var graphics = banks.GetOrCreateValue(engine);
        void Read(string asset, string sheet, int tiles, int poses, int size, int selectors, int height, int width)
        {
            byte[] data = engine.PrecacheObjectBank("Objects/X2/" + asset + ".bin", [sheet, sheet + ".Alternate"],
                tiles, poses, size, 0, height, 2, width, typeof(X2HunterArt).Assembly);
            if (data.Length != 0) graphics[sheet] = new(data, selectors, poses);
        }
        Read("AgileBody", Agile, 224, 18, 122, 8, 116, 92);
        Read("AgileBlade", Blade, 22, 14, 80, 2, 112, 24);
        Read("SergesBody", Serges, 174, 28, 233, 14, 55, 50);
    }
}
