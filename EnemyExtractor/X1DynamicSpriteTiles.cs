namespace XSharp.Tools.Enemies;

/// <summary>Reads X1's raw per-frame player tile uploads ($84:8FCA..9085).
/// These are DMA descriptors in bank 85, not compressed graphics-directory IDs.
/// A zero descriptor retains preceding uploads in the canonical forward frame sequence.</summary>
public static class X1DynamicSpriteTiles
{
    public static byte[][] ForFrame(RomImage rom, int table, int frame, int initialFrame = 0, int vramWord = 0x6000)
    {
        if (rom.Profile.Game != "x1" || frame is < 0 or > 127 || initialFrame is < 0 or > 127 ||
            table >> 16 != 0x85 || vramWord % 16 != 0)
            throw new InvalidDataException("Unsupported X1 dynamic tile layout.");
        var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
        void Apply(int index)
        {
            int pointer = table + rom.Number(table + index * 2, 2);
            if (rom.Number(pointer) == 0)
                return;
            for (int record = 0; record < 32; record++, pointer += 5)
            {
                int count = rom.Number(pointer) * 16;
                int source = rom.Number(pointer + 1, 3);
                int destination = rom.Number(pointer + 4);
                int offset = (((destination & 127) << 8) - vramWord) / 16;
                if (count == 0 || count % 32 != 0 || offset < 0 || offset + count / 32 > tiles.Length)
                    throw new InvalidDataException("Unreviewed dynamic tile descriptor.");
                var decoded = GraphicsDecoder.Tiles4Bpp(rom.Read(source, count));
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
