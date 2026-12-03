using System.Security.Cryptography;

namespace XSharp.Tools.Enemies;

/// <summary>Prepare actor4E's raw bank05 uploads before replacing any capsule
/// assets. Graphics98 is the shared cache; flag01 switches to the part cache.</summary>
internal static class X2CapsuleOverlayArt
{
    internal static IReadOnlyList<Action> Prepare(RomImage rom, string output)
    {
        if (rom.Profile.Game != "x2") throw new InvalidDataException("X2 overlay art requires X2 USA.");
        byte[] Decode(int graphics)
        {
            int entry = rom.Profile.Graphics + graphics * 5;
            return GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(entry + 2, 3)),
                rom.Number(entry + 5, 2), "x2").Bytes;
        }
        var scatter = Decode(0x98);
        var pending = new List<Action>();
        string[] names = ["Helmet", "Arms", "Body", "Legs"];
        for (int index = 0; index < names.Length; index++)
        {
            int assembly = rom.Number(0x86D7D7 + index * 2), graphics = rom.Number(0x86D7D8 + index * 2);
            if (assembly != 0x8D + index || graphics != 0x94 + index)
                throw new InvalidDataException("Unreviewed X2 part-art association.");
            var decoded = Decode(graphics);
            int table = 0x050000 | rom.Number(0x86D7CF + index * 2, 2);
            byte[] Resolve(byte[] cache, int address, int count)
            {
                if (address >> 16 != 0x7F) return rom.Read(address, count);
                int offset = address & 65535;
                if ((long)offset + count > cache.Length) throw new InvalidDataException("X2 overlay DMA exceeds its graphics cache.");
                return cache.AsSpan(offset, count).ToArray();
            }
            var images = Enumerable.Range(0, 30).Where(i => i is not (9 or 10))
                .Select(i => (Outbound: false, Image: i)).Concat(new (bool Outbound, int Image)[] { (true, 0), (true, 9), (true, 10) }).ToArray();
            var poses = images.Select(row => CapsuleWaitArtExporter.ReadRawPose(rom, table, row.Image, 6,
                row.Outbound ? 9 : row.Image <= 8 ? 7 : 20,
                (address, count) => Resolve(!row.Outbound && row.Image >= 11 ? scatter : decoded, address, count))).ToArray();
            var originals = SpriteExtractor.Frames(rom, assembly).Frames;
            var frames = images.Select((row, frame) => originals[row.Image] with
            {
                Index = frame,
                Parts = originals[row.Image].Parts.Select(p => p with { X = -p.X - p.Size, Flags = p.Flags ^ 0x40 }).ToArray()
            }).ToArray();
            for (int frame = 0; frame < frames.Length; frame++)
                foreach (var sprite in frames[frame].Parts)
                    for (int y = 0; y < sprite.Size / 8; y++) for (int x = 0; x < sprite.Size / 8; x++)
                        if (!poses[frame].Available[sprite.Tile + x + y * 16])
                            throw new InvalidDataException($"Unloaded X2 overlay tile {names[index]}/{frame}/{sprite.Tile}.");
            var colors = TechniqueArtExporter.PlayerCarrierPalette("X2");
            var composed = SpriteExtractor.ComposeSheet(frames, frame => poses[frame].Tiles, colors);
            string name = "ArmorCapsule" + names[index] + "OverlayX2";
            var recipe = new
            {
                RawTable = table, GraphicsId = graphics, SharedGraphicsId = 0x98,
                GraphicsSha256 = Convert.ToHexString(SHA256.HashData(decoded)),
                SharedGraphicsSha256 = Convert.ToHexString(SHA256.HashData(scatter)),
                Images = images.Select(row => new { row.Outbound, row.Image }),
                Poses = poses.Select(p => new { p.Uploads, p.InheritedImage })
            };
            pending.Add(() => TechniqueArtExporter.Write(rom, output, name, assembly, composed, colors, recipe));
        }
        return pending;
    }
}
