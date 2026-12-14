using System.Text.Json;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string GravityWellId = "x3-gravity-well";

    /// <summary>Source-only packet. Resident graphics and runtime adaptation are separate.</summary>
    public static void ExportGravityWellSource(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x3" || rom.Sha1 != RomImage.Profiles[2].Sha1)
            throw new InvalidDataException("Gravity Well requires the supported X3 USA ROM.");
        foreach (var (actor, stub, entry) in new[] { (0x0C, 0x80F830, 0x01A3CD), (0x15, 0x80F85D, 0x01B915) })
            if (rom.Number(0x80F7A8 + 2 * actor, 2) != (stub & 65535) ||
                rom.Number(stub) != 0x22 || rom.Number(stub + 1, 3) != entry ||
                rom.Number(stub + 4) != 0x60)
                throw new InvalidDataException("Unreviewed Gravity Well player weapon dispatch.");
        if (rom.Number(0x06B38B + 6) != 0x0C || rom.Number(0x06B396 + 6) != 0x15)
            throw new InvalidDataException("Unreviewed Gravity Well selected-weapon mapping.");
        var sources = new[]
        {
            Span(0x80F7A8, 0x80F86C, "Player weapon directory and wrapper calls."),
            Span(0x01A3CD, 0x01A672, "Ordinary controller, child allocation and contact helpers."),
            Span(0x01B915, 0x01BAC8, "Charged controller and cleanup, bounded by the next weapon."),
            Span(0x06B336, 0x06B3A1, "Admission, ordinary/charged mapping and energy tables."),
            Span(0x06B9E0, 0x06BA32, "Collision and motion records preceding Tornado Fang."),
            Span(0x018B99, 0x018CC2, "Gun placement and signed facing helpers."),
            Span(0x02DB3F, 0x02DDF6, "Gravity Well target phase dispatch, shake, pull, lift, release and expiry."),
            Span(0x02E15C, 0x02E1AC, "Common enemy initialization, including receiver row +28."),
            Span(0x06BC06, 0x06BC0E, "Four signed shake offsets."),
            Span(0x06E10E, 0x06E20E, "Two 32-direction movement tables."),
            Span(0x02D58A, 0x02D5AB, "Effect retirement window, tested before motion."),
            Span(0x02D859, 0x02D873, "First free effect record at 1818 with stride 20."),
            Span(0x02F263, 0x02F2CE, "Effect 10 initialization and secondary dispatch."),
            Span(0x02F414, 0x02F42A, "Charged particle retirement, animation, movement and draw."),
            Span(0x06D8EA, 0x06D8FA, "Particle variants 3-6, assembly 0F, selectors 5-8 and drawing queues."),
            Span(0x02D636, 0x02D67A, "Drawing window and visibility flag."),
            Span(0x02D78E, 0x02D810, "Movement and acceleration services."),
            Span(0x04A4CA, 0x04A5D9, "Player weapon admission and ordinary/charged energy."),
            Span(0x04B94A, 0x04BCB0, "Animation services. Return processor modes require review."),
        };
        var tables = new[] { (0x01A3D2, 6), (0x01A457, 5), (0x01B91A, 6), (0x01B971, 3) }
            .Select(t => new { Address = t.Item1, Targets = Enumerable.Range(0, t.Item2)
                .Select(i => 0x010000 | rom.Number(t.Item1 + 2 * i, 2)).ToArray() }).ToArray();
        Directory.CreateDirectory(output);
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(Path.Combine(output, "source.json"), JsonSerializer.Serialize(new
        {
            Weapon = GravityWellId, RomSha1 = rom.Sha1, OrdinaryActor = 0x0C, ChargedActor = 0x15,
            Selection = 0x0C, SpriteAssembly = 0x0F, Sources = sources, DispatchTables = tables,
            Status = "Gameplay uses both controllers. Native graphics composition, audio and movie parity remain under review.",
            Recovery = "Bounded exploratory recovery. Caller return M/X modes and inferred dispatch extents are not proof of valid instructions. Raw source spans are authoritative."
        }, options) + "\n");
        File.WriteAllText(Path.Combine(output, "frames.json"),
            JsonSerializer.Serialize(SpriteExtractor.Frames(rom, 0x0F).Frames, options) + "\n");
        var animations = NativeAnimationExtractor.Extract(rom, 0x0F, 9);
        if (animations.Table != 0x3F8A38 || rom.Number(animations.Table, 2) != 18)
            throw new InvalidDataException("Unreviewed Gravity Well animation table.");
        File.WriteAllText(Path.Combine(output, "animations.json"), JsonSerializer.Serialize(animations, options) + "\n");
        var data = WeaponScripts(rom, animations, GravityWellId, "X3GravityWellData", 31);
        data.Append("    internal static readonly byte[] Octants = [" + string.Join(",", rom.Read(0x06B42C, 64)) + "];\n");
        data.Append("    internal static readonly short[] Speeds = [" +
            string.Join(",", Enumerable.Range(0, 64).Select(i => unchecked((short)rom.Number(0x06E18E + i * 2, 2)))) + "];\n");
        data.Append("    internal static readonly short[] Pull = [" +
            string.Join(",", Enumerable.Range(0, 64).Select(i => unchecked((short)rom.Number(0x06E10E + i * 2, 2)))) + "];\n");
        data.Append("    internal static readonly short[] Shake = [" +
            string.Join(",", Enumerable.Range(0, 4).Select(i => unchecked((short)rom.Number(0x06BC06 + i * 2, 2)))) + "];\n");
        data.Append("    internal static byte Response(int actor, bool charged) => actor switch\n    {\n");
        // Only reviewed actors that dispatch routine 6 to $02:DB3F.
        foreach (int actor in new[] { 3, 6, 8, 11, 13, 14, 28, 31 })
        {
            int row = rom.Number(0x06E292 + (actor - 1) * 5, 1);
            int address = 0x06E4A5 + rom.Number(0x06E4A5 + row * 2, 2);
            int normal = rom.Number(address + 12, 1), charged = rom.Number(address + 21, 1);
            if (normal is not (1 or 2) || charged != 4)
                throw new InvalidDataException("Unreviewed Gravity Well response.");
            data.Append($"        0x{actor:X2} => charged ? (byte){charged} : (byte){normal}, // row {row:X2}\n");
        }
        data.Append("        _ => 0\n    };\n}\n");
        File.WriteAllText(Path.Combine(output, "X3GravityWellData.g.cs"), data.ToString());
        foreach (var (name, entry) in new[] { ("ordinary", 0x01A3CD), ("charged", 0x01B915) })
        {
            var code = Cpu65816.Recover(rom, entry, 1800, 0, tables.ToDictionary(t => t.Address, t => t.Targets.Length));
            File.WriteAllText(Path.Combine(output, name + ".asm"), Cpu65816.Assembly(code));
            File.WriteAllText(Path.Combine(output, name + "-recovery.json"),
                JsonSerializer.Serialize(code, options) + "\n");
        }
        SourceSpan Span(int start, int end, string meaning) =>
            new(start, end - start, Convert.ToHexString(rom.Read(start, end - start)), meaning);
    }
}
