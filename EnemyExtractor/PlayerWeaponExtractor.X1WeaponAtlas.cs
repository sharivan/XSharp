using System.Text.Json;

namespace XSharp.Tools.Enemies;

public static partial class PlayerWeaponExtractor
{
    private static void ExportX1WeaponAtlas(RomImage rom, string output, string stem, int selection,
        int ordinaryId, int chargedId, int tableOperand, IReadOnlyList<SpriteFrame> ordinary,
        IEnumerable<SpriteFrame> charged, JsonSerializerOptions options)
    {
        // $81:9A28 uses the selected weapon byte + $3E to queue $80:8A7B.
        // Reconstruct the two OBJ rows at their actual 16-tile pitch.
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
                throw new InvalidDataException("Invalid X1 weapon tile transfer.");
            rom.Read(source, size).CopyTo(rows, offset);
            written.AsSpan(offset, size).Fill(true);
            transfers.Add((address, size, target, source));
        }
        byte[][] Decode()
        {
            // Some streams update only a few tiles. Never inherit stale bytes
            // from a previously decoded frame, even if the layouts overlap.
            var tiles = GraphicsDecoder.Tiles4Bpp(rows);
            for (int i = 0; i < tiles.Length; i++)
                if (written.AsSpan(i * 32, 32).Contains(false)) tiles[i] = [];
            Array.Clear(rows);
            Array.Clear(written);
            return tiles;
        }
        for (int at = list; (rom.Number(at) & 1) == 0; at += 7)
            Transfer(at, rom.Number(at, 2), rom.Number(at + 2, 2), rom.Number(at + 4, 3));
        var normal = Decode();

        // The actor sets +31 to a DMA table offset. $84:8FCA uses DB=$85 and a
        // frame-relative offset to pick each sequence of five-byte DMA records.
        int table = 0x850000 | rom.Number(tableOperand, 2);
        var banks = new Dictionary<int, byte[][]>();
        var frames = ordinary.Concat(charged).Select((frame, index) => frame with { Index = index }).ToArray();
        var tiles = new byte[frames.Length][][];
        var streams = new int[frames.Length];
        foreach (var frame in frames)
        {
            int i = frame.Index;
            int stream = i < ordinary.Count ? list : table + rom.Number(table + 2 * (i - ordinary.Count), 2);
            streams[i] = stream;
            if (i < ordinary.Count) tiles[i] = normal;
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

        foreach (var frame in frames)
            foreach (var part in frame.Parts)
                for (int y = 0; y < part.Size; y += 8)
                    for (int x = 0; x < part.Size; x += 8)
                    {
                        int tile = part.Tile - 0x20 + x / 8 + 16 * (y / 8);
                        if ((uint)tile >= tiles[frame.Index].Length || tiles[frame.Index][tile].Length != 64)
                            throw new InvalidDataException($"Unresolved {stem} frame {frame.Index} tile {tile}.");
                    }

        byte[] Palette(int offset, int destination)
        {
            int descriptor = 0x860000 | rom.Number(0x868133 + selection + offset, 2);
            if (rom.Number(descriptor) != 16 || rom.Number(descriptor + 3) != destination)
                throw new InvalidDataException("Unexpected X1 weapon palette descriptor.");
            return rom.Read(0x850000 | rom.Number(descriptor + 1, 2), 32);
        }
        var projectile = Palette(0x40, 0x80);
        var player = Palette(0x100, 0x90);
        var colors = GraphicsDecoder.Palette(projectile);
        var sheet = SpriteExtractor.ComposeSheet(frames, index => tiles[index], colors, 0x20);
        if (sheet.Frames.Any(f => f.MissingTiles.Length != 0))
            throw new InvalidDataException("Missing X1 weapon tiles.");
        PngWriter.Write(Path.Combine(output, stem + ".png"), sheet.Canvas.Width, sheet.Canvas.Height, sheet.Canvas.Pixels);
        var metadata = new
        {
            Schema = 1, Game = "X1", SpriteAssembly = ordinaryId,
            Palette = colors.Select(c => new int[] { c.R, c.G, c.B, c.A }), sheet.Frames,
            Source = new
            {
                rom.Sha1, ChargedAssembly = chargedId, Streams = streams,
                Transfers = transfers.Select(t => new { t.Address, t.Size, t.Target, t.Source }),
                Palettes = new[] { new { Role = "Player", Hex = Convert.ToHexString(player) },
                    new { Role = "Projectile", Hex = Convert.ToHexString(projectile) } }
            }
        };
        File.WriteAllText(Path.Combine(output, stem + ".json"), JsonSerializer.Serialize(metadata, options) + "\n");
    }
}
