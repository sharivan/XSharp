using System.Text.Json;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string TriadThunderId = "x3-triad-thunder";

    public static void ExportTriadThunderSource(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x3" || rom.Sha1 != RomImage.Profiles[2].Sha1)
            throw new InvalidDataException("Triad Thunder requires the supported X3 USA ROM.");
        var actors = new[]
        {
            (Name: "ordinary", Id: 9, Entry: 0x019A0B),
            (Name: "arc", Id: 27, Entry: 0x019CD3),
            (Name: "charged", Id: 18, Entry: 0x01B167),
            (Name: "ground", Id: 15, Entry: 0x01B230)
        };
        foreach (var actor in actors)
        {
            int stub = 0x800000 | rom.Number(0x80F7A8 + actor.Id * 2, 2);
            if (rom.Number(stub) != 0x22 || rom.Number(stub + 1, 3) != actor.Entry || rom.Number(stub + 4) != 0x60)
                throw new InvalidDataException("Unreviewed Triad Thunder weapon dispatch.");
        }
        if (rom.Number(0x06B38E) != 9 || rom.Number(0x06B399) != 18)
            throw new InvalidDataException("Unreviewed Triad Thunder selection.");
        var counts = new Dictionary<int, int>
        {
            [0x019A10] = 6, [0x019AE2] = 4, [0x019CD8] = 6, [0x019DA9] = 4,
            [0x01B16C] = 6, [0x01B1AB] = 2, [0x01B235] = 6, [0x01B29F] = 3
        };
        var tables = counts.Select(t => new { Address = t.Key, Targets = Enumerable.Range(0, t.Value)
            .Select(i => 0x010000 | rom.Number(t.Key + 2 * i, 2)).ToArray() }).ToArray();
        SourceSpan Span(int start, int end, string meaning) =>
            new(start, end - start, Convert.ToHexString(rom.Read(start, end - start)), meaning);
        var sources = new[]
        {
            Span(0x80F7A8, 0x80F880, "Weapon directory, including actors 09, 1B, 12 and 0F."),
            Span(0x019A0B, 0x01A035, "Three ordinary nodes and child arc controller."),
            Span(0x01B167, 0x01B423, "Charged field and paired ground projectiles."),
            Span(0x06B352, 0x06B3A1, "Base and extra costs, admission and actor maps."),
            Span(0x06B93C, 0x06B998, "Node and arc contact records, arc orientation and placement."),
            Span(0x06E18E, 0x06E20E, "Arc flight and fragment direction table."),
            Span(0x018CA4, 0x018CC2, "Horizontal and vertical speed and offset sign helpers."),
            Span(0x06D922, 0x06D926, "Effect 10 subtype 11 uses assembly 0B and animation 09."),
            Span(0x02F263, 0x02F2CE, "Effect 10 startup and service dispatch."),
            Span(0x02F414, 0x02F42A, "Service 1C checks bounds then animates and moves."),
            Span(0x02D6F8, 0x02D78E, "Spent node acceleration."),
            Span(0x06B998, 0x06B9E0, "Launch vectors, reverse vectors and arc data."),
            Span(0x06B9E0, 0x06BA1C, "Odd-clock diagonal contact lookup extends into adjacent data."),
            Span(0x06BA72, 0x06BA82, "Charged field, ground hit and terrain boxes followed by travel speed."),
            Span(0x04A2B3, 0x04A30F, "Charged player state 72, landing and selector 22."),
            Span(0x04D5A2, 0x04D5BC, "Screen shake request parameters."),
            Span(0x04A556, 0x04A5D9, "Ammo debit and armor discounts."),
            Span(0x02D78E, 0x02D832, "Native displacement helpers.")
        };
        var animations = NativeAnimationExtractor.Extract(rom, 11, 11);
        var frames = SpriteExtractor.Frames(rom, 11).Frames;
        if (animations.Table != 0x3F871B || rom.Number(animations.Table, 2) != 22)
            throw new InvalidDataException("Unreviewed Triad Thunder animation table.");
        if (frames.Count() != 48) throw new InvalidDataException("Unreviewed Triad Thunder frame count.");
        var data = WeaponScripts(rom, animations, TriadThunderId, "X3TriadThunderData", 48);
        if (rom.Number(0x06D922, 2) != 0x0BFF || rom.Number(0x06D924, 2) != 9 || rom.Number(0x02F2C8, 2) != 0xF414)
            throw new InvalidDataException("Unreviewed Triad Thunder scatter effect.");
        data.Append("    internal static readonly byte[] Scatter = [" + string.Join(",", rom.Read(0x019FA0, 0x95)) + "];\n");
        data.Append("    internal static readonly byte[] ArcData = [" + string.Join(",", rom.Read(0x06B93C, 224)) + "];\n");
        data.Append("    internal static readonly short[] Speeds = [" +
            string.Join(",", Enumerable.Range(0, 64).Select(i => unchecked((short)rom.Number(0x06E18E + i * 2, 2)))) + "];\n");
        data.Append($"    internal const int GroundSpeed = {rom.Number(0x06BA80, 2)};\n");
        data.Append("    internal static readonly byte[] ChargedBoxes = [" + string.Join(",", rom.Read(0x06BA72, 14)) + "];\n");
        data.Append("    internal static readonly short[] Vectors = [" +
            string.Join(",", Enumerable.Range(0, 12).Select(i => unchecked((short)rom.Number(0x06B998 + 2 * i, 2)))) + "];\n}\n");
        Directory.CreateDirectory(output);
        var options = new JsonSerializerOptions { WriteIndented = true };
        void Write(string name, object value) => File.WriteAllText(Path.Combine(output, name + ".json"),
            JsonSerializer.Serialize(value, options) + "\n");
        Write("source", new
        {
            Weapon = TriadThunderId, RomSha1 = rom.Sha1, Selection = 6, SpriteAssembly = 11,
            Actors = actors.Select(a => new { a.Name, a.Id, a.Entry }), Sources = sources, DispatchTables = tables,
            Recovery = "Exploratory control flow. Raw spans retain bytes outside inferred paths."
        });
        Write("animations", animations);
        Write("frames", frames);
        File.WriteAllText(Path.Combine(output, "X3TriadThunderData.g.cs"), data.ToString());
        foreach (var actor in actors)
        {
            var code = Cpu65816.Recover(rom, actor.Entry, 1800, 0, counts);
            File.WriteAllText(Path.Combine(output, actor.Name + ".asm"), Cpu65816.Assembly(code));
            Write(actor.Name + "-recovery", code);
        }
    }
}
