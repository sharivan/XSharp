namespace XSharp.Tools.Enemies;

/// <summary>Reads X1's raw per-frame player tile uploads ($84:8FCA..9085).
/// These are DMA descriptors in bank 85, not compressed graphics-directory IDs.
/// A zero descriptor retains preceding uploads in the canonical forward frame sequence.</summary>
public static class X1DynamicSpriteTiles
{
    public static byte[][] ForFrame(RomImage rom, int table, int frame, int initialFrame = 0, int vramWord = 0x6000)
    {
        return Compose(rom, table, frame, initialFrame, vramWord, null);
    }

    // $84:9026 adds the cache base of the selected graphics resource to WRAM offsets.
    internal static byte[][] FromCache(RomImage rom, int table, int frame, byte[] cached) =>
        Compose(rom, table, frame, 0, 0x6000, cached);

    private static byte[][] Compose(RomImage rom, int table, int frame, int initialFrame, int vramWord, byte[]? cached)
    {
        if (rom.Profile.Game != "x1" || frame is < 0 or > 127 || initialFrame is < 0 or > 127 ||
            table >> 16 != 0x85 || vramWord % 16 != 0)
            throw new InvalidDataException("Unsupported X1 dynamic tile layout.");
        var tiles = Enumerable.Range(0, 512).Select(_ => cached == null ? new byte[64] : Array.Empty<byte>()).ToArray();
        void Apply(int index)
        {
            int pointer = rom.RelativeWordTarget(table, index);
            if (rom.Number(pointer) == 0)
                return;
            for (int record = 0; record < 32; record++, pointer += 5)
            {
                if (pointer > 0x85FFFB)
                    throw new InvalidDataException("X1 pose uploads left their bank.");
                int count = rom.Number(pointer) * 16;
                int source = rom.Number(pointer + 1, 3);
                int destination = rom.Number(pointer + 4);
                int offset = (((destination & 127) << 8) - vramWord) / 16;
                if (count == 0 || count % 32 != 0 || offset < 0 || offset + count / 32 > tiles.Length)
                    throw new InvalidDataException("Unreviewed dynamic tile descriptor.");
                if (cached != null && (source >> 16 != 0x7F || (source & 65535) + count > cached.Length))
                    throw new InvalidDataException("Invalid cached OBJ tile range.");
                var decoded = GraphicsDecoder.Tiles4Bpp(cached == null
                    ? rom.Read(source, count) : cached.AsSpan(source & 65535, count).ToArray());
                for (int tile = 0; tile < decoded.Length; tile++)
                    tiles[offset + tile] = decoded[tile];
                if ((destination & 128) != 0)
                    return;
            }
            throw new InvalidDataException("Unterminated dynamic tile descriptor list.");
        }
        // $848FCA does nothing for a zero descriptor. In the rider's punch,
        // frames 4/5 therefore retain frame 3's fist/head tiles, not frame 0's.
        Apply(initialFrame);
        for (int index = initialFrame + 1; index <= frame; index++)
            Apply(index);
        if (frame < initialFrame)
            Apply(frame);
        return tiles;
    }
}
