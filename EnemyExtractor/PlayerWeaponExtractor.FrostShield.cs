using System.Text.Json;
using System.Text;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string FrostShieldId = "x3-frost-shield";

    /// <summary>Source-only packet. Resident graphics and runtime adaptation are separate.</summary>
    public static void ExportFrostShieldSource(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x3" || rom.Sha1 != RomImage.Profiles[2].Sha1)
            throw new InvalidDataException("Frost Shield requires the supported X3 USA ROM.");
        foreach (var (actor, stub, entry) in new[] { (0x0D, 0x80F835, 0x01A672), (0x16, 0x80F862, 0x01BAC8) })
            if (rom.Number(0x80F7A8 + 2 * actor, 2) != (stub & 65535) ||
                rom.Number(stub) != 0x22 || rom.Number(stub + 1, 3) != entry ||
                rom.Number(stub + 4) != 0x60)
                throw new InvalidDataException("Unreviewed Frost Shield player weapon dispatch.");
        if (rom.Number(0x06B38B + 7) != 0x0D || rom.Number(0x06B396 + 7) != 0x16)
            throw new InvalidDataException("Unreviewed Frost Shield selected-weapon mapping.");
        var sources = new[]
        {
            Span(0x80F7A8, 0x80F86C, "Player weapon directory and wrapper calls."),
            Span(0x01A672, 0x01A9F6, "Ordinary controller, child allocation and contact helpers."),
            Span(0x01BAC8, 0x01BE58, "Charged controller and cleanup, bounded by the next weapon."),
            Span(0x06B336, 0x06B3A1, "Admission, ordinary/charged mapping and energy tables."),
            Span(0x06B9EA, 0x06BA32, "Collision and motion records preceding Tornado Fang."),
            Span(0x06BA60, 0x06BAEE, "Charged collision and attachment data."),
            Span(0x018B99, 0x018CC2, "Gun placement and signed facing helpers."),
            Span(0x02D636, 0x02D67A, "Drawing window and visibility flag."),
            Span(0x02D6F8, 0x02D832, "Movement and acceleration services."),
            Span(0x02DF16, 0x02DF64, "Stage-specific water threshold and enable flag."),
            Span(0x399000, 0x3990A0, "Arm image lookup and signed attachment offsets."),
            Span(0x04CC0E, 0x04CD65, "Held shield projectile scan and inclusive overlap."),
            Span(0x04D757, 0x04D781, "Reflection child allocation at the saved contact coordinates."),
            Span(0x04A4CA, 0x04A5D9, "Player weapon admission and ordinary/charged energy."),
            Span(0x04B94A, 0x04BCB0, "Animation services. Return processor modes require review."),
        };
        var animations = NativeAnimationExtractor.Extract(rom, 0x10, 20);
        if (animations.Table != 0x3F8B07 || rom.Number(animations.Table, 2) != 40 ||
            SpriteExtractor.Frames(rom, 0x10).Frames.Count != 63)
            throw new InvalidDataException("Unreviewed Frost Shield animation/frame extent.");
        var tables = new[] { (0x01A677, 6), (0x01A720, 7), (0x01BACD, 6), (0x01BB60, 7) }
            .Select(t => new { Address = t.Item1, Targets = Enumerable.Range(0, t.Item2)
                .Select(i => 0x010000 | rom.Number(t.Item1 + 2 * i, 2)).ToArray() }).ToArray();
        Directory.CreateDirectory(output);
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(output, "source.json"), JsonSerializer.Serialize(new
        {
            Weapon = FrostShieldId, RomSha1 = rom.Sha1, OrdinaryActor = 0x0D, ChargedActor = 0x16,
            Selection = 0x0E, SpriteAssembly = 0x10, Sources = sources, DispatchTables = tables,
            Status = "Source-only. Gameplay, graphics composition, audio and movie parity are pending.",
            Recovery = "Bounded exploratory recovery. Caller return M/X modes and inferred dispatch extents are not proof of valid instructions. Raw source spans are authoritative."
        }, options) + "\n");
        File.WriteAllText(Path.Combine(output, "frames.json"),
            JsonSerializer.Serialize(SpriteExtractor.Frames(rom, 0x10).Frames, options) + "\n");
        File.WriteAllText(Path.Combine(output, "animations.json"),
            JsonSerializer.Serialize(animations, options) + "\n");
        File.WriteAllText(Path.Combine(output, "X3FrostShieldData.g.cs"), FrostShieldData(rom, animations));
        foreach (var (name, entry) in new[] { ("ordinary", 0x01A672), ("charged", 0x01BAC8) })
        {
            var code = Cpu65816.Recover(rom, entry, 1800, 0, tables.ToDictionary(t => t.Address, t => t.Targets.Length));
            File.WriteAllText(Path.Combine(output, name + ".asm"), Cpu65816.Assembly(code));
            File.WriteAllText(Path.Combine(output, name + "-recovery.json"),
                JsonSerializer.Serialize(code, options) + "\n");
        }
        SourceSpan Span(int start, int end, string meaning) =>
            new(start, end - start, Convert.ToHexString(rom.Read(start, end - start)), meaning);
    }
    private static string FrostShieldData(RomImage rom, ExtractedAnimationMetadata metadata)
    {
        var text = new StringBuilder("// Generated by EnemyExtractor --player-weapon x3-frost-shield; do not edit.\n");
        text.Append("// X3 USA SHA1 " + rom.Sha1 + ".\nnamespace XSharp.Engine.Players;\n");
        text.Append("internal static class X3FrostShieldData\n{\n");
        text.Append("    private static readonly X3BusterAnimationScript[] Scripts =\n    [\n");
        for (int selector = 0; selector < metadata.Entries.Length; selector++)
        {
            int pc = metadata.Entries[selector];
            var seen = new Dictionary<int, int>();
            var rows = new List<byte[]>();
            while (!seen.ContainsKey(pc))
            {
                if (seen.Count >= 512) throw new InvalidDataException("Unbounded Frost Shield animation.");
                seen.Add(pc, rows.Count);
                byte[] row = rom.Read(pc, 3);
                if (row[0] == 0 || row[2] >= 63) throw new InvalidDataException("Invalid Frost Shield animation.");
                rows.Add(row);
                pc += 3;
                if ((row[1] & 128) != 0) pc += (short)rom.Number(pc, 2);
            }
            text.Append($"        new(0x{metadata.Entries[selector] & 65535:X4}, [");
            text.Append(string.Join(", ", rows.Select(r => $"new({r[0]}, 0x{r[1]:X2}, {r[2]})")));
            text.Append($"], {seen[pc]}),\n");
        }
        text.Append("    ];\n    internal static X3BusterAnimationScript Get(byte selector) => Scripts[selector];\n");
        text.Append("    internal static readonly byte[] CollisionAndMotion = [" +
            string.Join(",", rom.Read(0x06B9EA, 72)) + "];\n");
        text.Append("    internal static readonly byte[] Charged = [" +
            string.Join(",", rom.Read(0x06BACA, 36)) + "];\n}\n");
        return text.ToString();
    }

}
