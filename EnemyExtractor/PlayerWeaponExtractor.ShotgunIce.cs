using System.Text;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    public const string ShotgunIceId = "x1-shotgun-ice";

    private static void ExportIceAtlas(RomImage rom, string output, IEnumerable<SpriteFrame> ordinary,
        IEnumerable<SpriteFrame> charged, JsonSerializerOptions options)
    {
        // $81:9A28 uses the selected weapon byte + $3E to queue $80:8A7B.
        // Reconstruct the two OBJ rows at their actual 16-tile pitch.
        const int selection = 0x10;
        int list = 0x860000 | rom.Number(0x8698C5 + selection + 0x3E, 2);
        var transfers = new List<(int Address, int Size, int Target, int Source)>();
        var rows = new byte[0x400];
        var written = new bool[rows.Length];
        void Transfer(int address, int size, int target, int source)
        {
            // VRAM destinations are word addresses. Keep all sixteen tiles
            // per row even though the weapon writes only the first eight.
            int offset = (target - 0x6200) * 2;
            if (size <= 0 || offset < 0 || offset + size > rows.Length ||
                (offset & 511) + size > 256 || written.AsSpan(offset, size).Contains(true))
                throw new InvalidDataException("Invalid Shotgun Ice tile transfer.");
            rom.Read(source, size).CopyTo(rows, offset);
            written.AsSpan(offset, size).Fill(true);
            transfers.Add((address, size, target, source));
        }
        byte[][] Decode()
        {
            if (written.AsSpan(0, 256).Contains(false) || written.AsSpan(512, 256).Contains(false)) throw new InvalidDataException("Incomplete Shotgun Ice tile rows.");
            var tiles = GraphicsDecoder.Tiles4Bpp(rows);
            Array.Clear(written);
            return tiles;
        }
        for (int at = list; (rom.Number(at) & 1) == 0; at += 7)
            Transfer(at, rom.Number(at, 2), rom.Number(at + 2, 2), rom.Number(at + 4, 3));
        var normal = Decode();

        // $83:A406 sets +31 to $B049. $84:8FCA uses DB=$85 and a
        // frame-relative offset to pick each sequence of five-byte DMA records.
        int table = 0x850000 | rom.Number(0x83A407, 2);
        var banks = new Dictionary<int, byte[][]>();
        var frames = ordinary.Concat(charged).Select((frame, index) => frame with { Index = index }).ToArray();
        var tiles = new byte[frames.Length][][];
        var streams = new int[frames.Length];
        foreach (var frame in frames)
        {
            int i = frame.Index;
            int stream = i < 8 ? list : table + rom.Number(table + 2 * (i - 8), 2);
            streams[i] = stream;
            if (i < 8) tiles[i] = normal;
            else
            {
                if (!banks.TryGetValue(stream, out var bank))
                {
                    for (int at = stream; ; at += 5)
                    {
                        int dest = rom.Number(at + 4);
                        Transfer(at, rom.Number(at) * 16, (dest & 127) << 8, rom.Number(at + 1, 3));
                        if ((dest & 128) != 0) break;
                    }
                    banks.Add(stream, bank = Decode());
                }
                tiles[i] = bank;
            }
        }

        byte[] Palette(int offset, int destination)
        {
            int descriptor = 0x860000 | rom.Number(0x868133 + selection + offset, 2);
            if (rom.Number(descriptor) != 16 || rom.Number(descriptor + 3) != destination)
                throw new InvalidDataException("Unexpected Shotgun Ice palette descriptor.");
            return rom.Read(0x850000 | rom.Number(descriptor + 1, 2), 32);
        }
        var projectile = Palette(0x40, 0x80);
        var player = Palette(0x100, 0x90);
        var colors = GraphicsDecoder.Palette(projectile);
        var sheet = SpriteExtractor.ComposeSheet(frames, index => tiles[index], colors, 0x20);
        if (sheet.Frames.Any(f => f.MissingTiles.Length != 0))
            throw new InvalidDataException("Missing Shotgun Ice tiles.");
        PngWriter.Write(Path.Combine(output, "ShotgunIceX1.png"), sheet.Canvas.Width, sheet.Canvas.Height, sheet.Canvas.Pixels);
        var metadata = new
        {
            Schema = 1, Game = "X1", SpriteAssembly = 0x44,
            Palette = colors.Select(c => new int[] { c.R, c.G, c.B, c.A }), sheet.Frames,
            Source = new
            {
                rom.Sha1, ChargedAssembly = 0x95, Streams = streams,
                Transfers = transfers.Select(t => new { t.Address, t.Size, t.Target, t.Source }),
                Palettes = new[] { new { Role = "Player", Hex = Convert.ToHexString(player) },
                    new { Role = "Projectile", Hex = Convert.ToHexString(projectile) } }
            }
        };
        File.WriteAllText(Path.Combine(output, "ShotgunIceX1.json"), JsonSerializer.Serialize(metadata, options) + "\n");
    }

    public static void ExportShotgunIceSource(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x1" || rom.Sha1 != RomImage.Profiles[0].Sha1)
            throw new InvalidDataException("Shotgun Ice requires the supported X1 USA v1.0 ROM.");
        const int selection = 16;
        var actors = new[]
        {
            (Name: "ordinary", Id: 14, Entry: 0x839807, Sheet: 0x44, Count: 5),
            (Name: "charged", Id: 23, Entry: 0x83A391, Sheet: 0x95, Count: 7)
        };
        var counts = new Dictionary<int, int> { [0x83980C] = 5, [0x83A39F] = 5, [0x83A446] = 5 };
        var animations = actors.Select(a => NativeAnimationExtractor.Extract(rom, a.Sheet, a.Count)).ToArray();
        var frames = actors.Select(a => SpriteExtractor.Frames(rom, a.Sheet).Frames).ToArray();
        int effectStub = 0x800000 | rom.Number(0x80F77B, 2);
        if (rom.Number(effectStub) != 0x22 || rom.Number(effectStub + 1, 3) != 0x878236)
            throw new InvalidDataException("Unreviewed Shotgun Ice effect dispatch.");
        foreach (var actor in actors)
        {
            int stub = 0x800000 | rom.Number(0x80F6A5 + actor.Id * 2, 2);
            if (rom.Number(stub) != 0x22 || rom.Number(stub + 1, 3) != actor.Entry || rom.Number(stub + 4) != 0x60)
                throw new InvalidDataException("Unreviewed Shotgun Ice weapon dispatch.");
        }
        if (animations[0].Table != 0xAFC1B3 || animations[1].Table != 0xAFE0E7 ||
            frames[0].Count() != 8 || frames[1].Count() != 12)
            throw new InvalidDataException("Unreviewed Shotgun Ice art tables.");
        SourceSpan Span(int start, int end, string meaning) =>
            new(start, end - start, Convert.ToHexString(rom.Read(start, end - start)), meaning);
        var sources = new[]
        {
            Span(0x80F6A5, 0x80F777, "Weapon directory and long-call stubs."),
            Span(0x80D450, 0x80D4A3, "Effect pool dispatch."),
            Span(0x80F777, 0x80F793, "Effect directory and stubs."),
            Span(0x878236, 0x8782CC, "Trail and sled shatter effect 02."),
            Span(0x86BDD7, 0x86BDFA, "Effect selectors and debris speeds."),
            Span(0x849086, 0x8490A0, "Random speed draws."),
            Span(0x81942B, 0x819536, "Admission, energy and actor selection."),
            Span(0x86BA92, 0x86BAB6, "Base and additional costs."),
            Span(0x839807, 0x83995D, "Ordinary shot, trail and fragment fan."),
            Span(0x83A391, 0x83A59B, "Charged sled, ground transitions, contact, shattering."),
            Span(0x82806E, 0x8280DD, "Retirement and presentation rectangles."),
            Span(0x828174, 0x82825D, "Signed acceleration and displacement."),
            Span(0x84AB77, 0x84AC2A, "Rider displacement and contact flags."),
            Span(0x86BE39, 0x86BE7D, "Gun offsets."),
            Span(0x86BF6C, 0x86BF84, "Contact and fan directions."),
            Span(0x86C020, 0x86C025, "Sled contact."),
            Span(0x86EE37, 0x86EEB7, "Fragment direction vectors.")
        };
        var data = new StringBuilder("// Generated by EnemyExtractor --player-weapon x1-shotgun-ice; do not edit.\n");
        data.Append($"// X1 USA SHA1 {rom.Sha1}.\nnamespace XSharp.Engine.Players;\ninternal static class X1ShotgunIceData\n{{\n");
        void Bytes(string name, int address, int length) =>
            data.Append($"    internal static readonly byte[] {name} = [" + string.Join(",", rom.Read(address, length)) + "];\n");
        Bytes("EffectSelectors", 0x86BDD7, 3);
        data.Append("    internal static readonly short[] DebrisSpeeds = [" +
            string.Join(",", Enumerable.Range(0, 16).Select(i => rom.Number(0x86BDDA + i * 2, 2))) + "];\n");
        Bytes("Gun", 0x86BE39, 68);
        Bytes("Contact", 0x86BF6C, 14);
        Bytes("Sled", 0x86C020, 5);
        Bytes("Fan", 0x86BF7A, 10);
        data.Append("    internal static readonly short[] Vectors = [" +
            string.Join(",", Enumerable.Range(0, 64).Select(i => unchecked((short)rom.Number(0x86EE37 + 2 * i, 2)))) + "];\n");
        data.Append($"    internal const int BaseCost = {rom.Number(0x86BA92 + selection, 2)}, ExtraCost = {rom.Number(0x86BAA4 + selection, 2)};\n");
        AppendWeaponScripts(text: data, rom, animations[0], 8, "internal", "Shot");
        AppendWeaponScripts(text: data, rom, animations[1], 12, "internal", "Ride");
        data.Append("}\n");
        Directory.CreateDirectory(output);
        var options = new JsonSerializerOptions { WriteIndented = true };
        void Write(string name, object value) => File.WriteAllText(Path.Combine(output, name + ".json"),
            JsonSerializer.Serialize(value, options) + "\n");
        Write("source", new
        {
            Weapon = ShotgunIceId, RomSha1 = rom.Sha1, Selection = selection,
            Actors = actors.Select(a => new { a.Name, a.Id, a.Entry, a.Sheet }), Sources = sources
        });
        Write("animations", animations);
        Write("frames", frames);
        ExportIceAtlas(rom, output, frames[0], frames[1], options);
        var effect = Cpu65816.Recover(rom, 0x878236, 200, 0, new Dictionary<int, int> { [0x87823B] = 3 });
        File.WriteAllText(Path.Combine(output, "effect.asm"), Cpu65816.Assembly(effect));
        Write("effect-recovery", effect);
        File.WriteAllText(Path.Combine(output, "X1ShotgunIceData.g.cs"), data.ToString());
        foreach (var actor in actors)
        {
            var code = Cpu65816.Recover(rom, actor.Entry, 1800, 0, counts);
            File.WriteAllText(Path.Combine(output, actor.Name + ".asm"), Cpu65816.Assembly(code));
            Write(actor.Name + "-recovery", code);
        }
    }
}
