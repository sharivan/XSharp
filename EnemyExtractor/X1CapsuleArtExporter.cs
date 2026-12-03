using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Tools.Enemies;

/// <summary>Revision-pinned X1 capsule body and ordinary/Hadouken Dr. Light presentation.
/// Graphics IDs and animation assemblies are separate native fields; the OAM
/// frames address the resident graphics at tile64, not the start of the cache.</summary>
public static class X1CapsuleArtExporter
{
    private static Action PrepareCrystal(RomImage rom, string output)
    {
        if (!rom.Read(0x86DDD5, 4).SequenceEqual(new byte[] { 0x9B, 0xA3, 0, 0 }))
            throw new InvalidDataException("Unreviewed X1 crystal small-pool definition.");
        var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
        var available = new bool[512]; var uploads = new List<object>();
        int request = 0x860000 | rom.Number(0x8698C5 + 0x16, 2);
        for (int row = request; ; row += 7)
        {
            if (row - request > 224) throw new InvalidDataException("Unterminated X1 crystal graphics request.");
            int count = rom.Number(row, 2);
            if ((count & 1) != 0) break;
            int destination = rom.Number(row + 2, 2), source = rom.Number(row + 4, 3);
            //9B is a temporary runtime mapping, not the compressed graphics9B.
            //81:9AAD assigns tile base08; normalize the raw request by eight tiles.
            X3CapsuleArtExporter.Upload(tiles, available, rom.Read(source, count),
                [new(row, 0, count, destination - 0x80)]);
            uploads.Add(new { Address = row, Source = source, ByteCount = count, DestinationWord = destination });
        }
        var frames = SpriteExtractor.Frames(rom, 0xA3).Frames.Select(f => f with
        { Parts = f.Parts.Select(p => p with { X = -p.X - p.Size, Flags = p.Flags ^ 0x40 }).ToArray() }).ToArray();
        if (frames.Length != 4) throw new InvalidDataException("Unexpected X1 crystal frame count.");
        foreach (var frame in frames) foreach (var part in frame.Parts)
            for (int y = 0; y < part.Size / 8; y++) for (int x = 0; x < part.Size / 8; x++)
                if (!available[part.Tile + x + y * 16]) throw new InvalidDataException("Unloaded X1 crystal tile.");
        //81:9AA9 maps the child to OBJ0 (flags30), independently of Light's
        //palette bank. Native resourceA0 supplies that white glint bank.
        var (paletteAddress, raw) = SpriteExtractor.ReadPalette(rom, 0xA0);
        var colors = Enumerable.Range(0, 16).Select(i =>
        {
            int color = raw[i * 2] | raw[i * 2 + 1] << 8;
            static byte Expand(int v) => (byte)((v << 3) | (v >> 2));
            return new Rgba(Expand(color & 31), Expand(color >> 5 & 31), Expand(color >> 10 & 31), i == 0 ? (byte)0 : (byte)255);
        }).ToArray();
        var sheet = SpriteExtractor.ComposeSheet(frames, tiles, colors);
        return () => TechniqueArtExporter.Write(rom, output, "ArmorCapsuleCrystalX1", 0xA3, sheet, colors,
            new { Definition = 0x86DDD5, GraphicsRequest = 0x16, TileOffset = 8, PaletteResource = 0xA0, PaletteAddress = paletteAddress, Uploads = uploads });
    }
    public static void ExportOverlays(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x1") throw new InvalidDataException("X1 overlays require X1 USA.");
        int scatterDescriptor = rom.Profile.Graphics + 0x7C * 5;
        int scatterSource = rom.Number(scatterDescriptor + 2, 3), scatterBytes = rom.Number(scatterDescriptor, 2);
        byte[] scatter = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(scatterSource), scatterBytes, "x1").Bytes;
        var pending = new List<Action>();
        string[] names = ["Helmet", "Arms", "Body", "Legs"];
        for (int part = 0; part < names.Length; part++)
        {
            int assembly = rom.Number(0x86D3CD + part * 2);
            int graphics = rom.Number(0x86D3CE + part * 2);
            int descriptor = rom.Profile.Graphics + graphics * 5;
            int source = rom.Number(descriptor + 2, 3), size = rom.Number(descriptor, 2);
            byte[] decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(source), size, "x1").Bytes;
            byte[] ResolveSource(byte[] cache, int address, int bytes)
            {
                if ((address >> 16) != 0x7F) return rom.Read(address, bytes);
                int offset = address & 65535;
                if ((long)offset + bytes > cache.Length) throw new InvalidDataException("Overlay DMA exceeds its decompressed cache.");
                return cache.AsSpan(offset, bytes).ToArray();
            }
            int rawTable = 0x850000 | rom.Number(0x86D3C5 + part * 2, 2);
            // Actor+10 starts at7C. Animation bit01 switches it to the part's
            // graphics ID at87:D06E. 84:8FEF resolves that ID through7F8000,
            // so identical7F0000 upload addresses refer to different caches.
            // Incoming20 loads scatter art;7 switches to the part. Outgoing9
            // starts with the part. Keep the two image0 contexts distinct.
            var images = Enumerable.Range(0, 30).Where(i => i is not (9 or 10))
                .Select(i => (Outbound: false, Image: i)).Concat(new (bool Outbound, int Image)[] { (true, 0), (true, 9), (true, 10) }).ToArray();
            var originals = SpriteExtractor.Frames(rom, assembly).Frames;
            var poses = images.Select(row => CapsuleWaitArtExporter.ReadRawPose(rom, rawTable, row.Image, 5,
                row.Outbound ? 9 : row.Image is <= 8 ? 7 : 20,
                (address, bytes) => ResolveSource(!row.Outbound && row.Image >= 11 ? scatter : decoded, address, bytes))).ToArray();
            var frames = images.Select((row, i) => originals[row.Image] with
            {
                Index = i,
                Parts = originals[row.Image].Parts.Select(p => p with { X = -p.X - p.Size, Flags = p.Flags ^ 0x40 }).ToArray()
            }).ToArray();
            for (int i = 0; i < frames.Length; i++)
                foreach (var sprite in frames[i].Parts)
                    for (int y = 0; y < sprite.Size / 8; y++) for (int x = 0; x < sprite.Size / 8; x++)
                        if (!poses[i].Available[sprite.Tile + x + y * 16])
                            throw new InvalidDataException($"Unloaded X1 overlay tile {names[part]}/{i}/{sprite.Tile}.");
            var colors = TechniqueArtExporter.PlayerCarrierPalette("X1");
            var sheet = SpriteExtractor.ComposeSheet(frames, i => poses[i].Tiles, colors);
            string name = "ArmorCapsule" + names[part] + "OverlayX1";
            var recipe = new { RawTable = rawTable, GraphicsId = graphics, GraphicsSource = source, GraphicsBytes = size,
                    GraphicsSha256 = Convert.ToHexString(SHA256.HashData(decoded)),
                    ScatterGraphicsId = 0x7C, ScatterSource = scatterSource, ScatterBytes = scatterBytes,
                    ScatterSha256 = Convert.ToHexString(SHA256.HashData(scatter)),
                    Images = images.Select(row => new { row.Outbound, row.Image }),
                    Poses = poses.Select(p => new { p.Uploads, p.InheritedImage }) };
            pending.Add(() => TechniqueArtExporter.Write(rom, output, name, assembly, sheet, colors, recipe));
        }
        foreach (var write in pending) write();
    }

    public static int Export(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x1") throw new InvalidDataException("X1 capsule art requires X1 USA.");
        var prepared = new List<(string Name, RgbaCanvas Canvas, object Metadata)>();
        foreach (var (name, actor, assembly, graphics, count) in new[]
        {
            ("ArmorCapsuleBodyX1", 0x4D, 0x26, 0x25, 14),
            ("ArmorCapsuleHologramX1", 0x5C, 0x9A, 0x92, 11),
            ("ArmorCapsuleHadoukenHologramX1", 0x5C, 0xAC, 0x9E, 11)
        })
        {
            int record = rom.Profile.Sprites + (actor - 1) * 2;
            if (assembly != 0xAC && (rom.Number(record) != assembly || rom.Number(record + 1) != graphics))
                throw new InvalidDataException("Unreviewed X1 capsule sprite record.");
            // Stage3 overrides both fields in actor5C's initializer,88:A7AD.
            if (assembly == 0xAC && !rom.Read(0x88A7AD, 8).SequenceEqual(new byte[] { 0xA9, 0x9E, 0x85, 0x10, 0xA9, 0xAC, 0x85, 0x16 }))
                throw new InvalidDataException("Unreviewed Hadouken hologram binding.");
            var contexts = SpriteExtractor.ResourceContexts(rom)[graphics];
            if (!contexts.Any(c => c.PaletteBindingValid && c.PaletteIndex == 0x38))
                throw new InvalidDataException("Missing X1 capsule scene palette binding.");
            int descriptor = rom.Profile.Graphics + graphics * 5;
            int source = rom.Number(descriptor + 2, 3), size = rom.Number(descriptor, 2);
            byte[] decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(source), size, "x1").Bytes;
            var resident = GraphicsDecoder.Tiles4Bpp(decoded);
            var tiles = Enumerable.Range(0, 64 + resident.Length).Select(_ => new byte[64]).ToArray();
            Array.Copy(resident, 0, tiles, 64, resident.Length);
            var (table, frames) = SpriteExtractor.Frames(rom, assembly);
            if (frames.Count != count) throw new InvalidDataException("Unexpected X1 capsule frame count.");
            foreach (var frame in frames)
            foreach (var part in frame.Parts)
            for (int y = 0; y < part.Size / 8; y++) for (int x = 0; x < part.Size / 8; x++)
            {
                int tile = part.Tile + x + y * 16;
                if (tile < 64 || tile >= tiles.Length)
                    throw new InvalidDataException($"Unresolved X1 capsule tile {name}/{frame.Index}/{tile}.");
            }
            var (paletteAddress, raw) = SpriteExtractor.ReadPalette(rom, 0x38);
            var colors = Enumerable.Range(0, 16).Select(i =>
            {
                int color = raw[i * 2] | raw[i * 2 + 1] << 8;
                static byte Expand(int v) => (byte)((v << 3) | (v >> 2));
                return new Rgba(Expand(color & 31), Expand(color >> 5 & 31), Expand(color >> 10 & 31), i == 0 ? (byte)0 : (byte)255);
            }).ToArray();
            var composed = SpriteExtractor.ComposeSheet(frames, tiles, colors);
            if (composed.Frames.Any(f => f.MissingTiles.Length != 0))
                throw new InvalidDataException("Incomplete X1 capsule atlas.");
            prepared.Add((name, composed.Canvas, new
            {
                Schema = 1, Game = "X1", RomSha1 = rom.Sha1, Actor = actor,
                SpriteAssembly = assembly, GraphicsId = graphics, GraphicsSource = source,
                GraphicsBytes = size, GraphicsSha256 = Convert.ToHexString(SHA256.HashData(decoded)),
                TileBias = 64, PaletteIndex = 0x38, PaletteAddress = paletteAddress,
                PaletteSha256 = Convert.ToHexString(SHA256.HashData(raw)),
                Palette = colors.Select(c => new[] { (int)c.R, c.G, c.B, c.A }).ToArray(),
                FrameTable = table, Frames = composed.Frames,
                Fidelity = assembly == 0xAC
                    ? "Hadouken stage3 Dr. Light: original OAM assemblyAC, graphics9E, resident tile64 and scene palette38. Dialogue and complete capsule scheduler integration are separate."
                    : "Original OAM geometry, resident tile64 graphics and scene palette38. Ordinary body/NPC only; part overlays, particles, dialogue and scheduler integration are separate."
            }));
        }
        // Validate all complete atlases before replacing any previous output.
        var writeCrystal = PrepareCrystal(rom, output);
        string palettes = X1CapsulePaletteExporter.Prepare(rom);
        Directory.CreateDirectory(output);
        foreach (var (name, canvas, metadata) in prepared)
        {
            PngWriter.Write(Path.Combine(output, name + ".png"), canvas.Width, canvas.Height, canvas.Pixels);
            File.WriteAllText(Path.Combine(output, name + ".json"), JsonSerializer.Serialize(metadata,
                new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        writeCrystal();
        File.WriteAllText(Path.Combine(output, "ArmorCapsulePalettesX1.json"), palettes);
        return prepared.Count + 1;
    }
}
