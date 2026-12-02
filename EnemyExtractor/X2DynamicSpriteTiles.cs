namespace XSharp.Tools.Enemies;

/// <summary>Replays reviewed page-zero X2 bank-05 uploads ($08:C9B8) from a decompressed object resource.</summary>
public static class X2DynamicSpriteTiles
{
    public static byte[][] ForFrame(RomImage rom, int resource, int table, int frame,
        int initialFrame = 0, int vramWord = 0x6000)
    {
        if (rom.Profile.Game != "x2" || resource is < 0 or > 254 || table >> 16 != 5 ||
            frame is < 0 or > 127 || initialFrame is < 0 or > 127 || vramWord is < 0 or > 0x7FFF || vramWord % 16 != 0)
            throw new InvalidDataException("Unsupported X2 dynamic tile layout.");
        int descriptor = rom.Profile.Graphics + resource * 5;
        int source = rom.Number(descriptor + 2, 3), size = rom.Number(descriptor + 5, 2);
        byte[] decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(source), size, "x2").Bytes;
        var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
        void Apply(int pose)
        {
            int pointer = (table & 0xFF0000) | ((table + rom.Number(table + pose * 2, 2)) & 0xFFFF);
            if ((pointer & 0xFFFF) < 0x8000)
                throw new InvalidDataException("Frame upload table leaves its ROM bank.");
            if (rom.Number(pointer) == 0)
                return; // Keep preceding uploads.
            for (int record = 0; record < 128; record++, pointer += 6)
            {
                if (pointer >> 16 != 5 || (pointer & 0xFFFF) > 0xFFFA)
                    throw new InvalidDataException("Frame upload list leaves its ROM bank.");
                int count = rom.Number(pointer) * 16, offset = rom.Number(pointer + 1, 2);
                int bank = rom.Number(pointer + 3), destination = rom.Number(pointer + 4, 2);
                int firstTile = ((destination & 0x7FFF) - vramWord) / 16;
                if (bank != 0x7F || count == 0 || count % 32 != 0 || offset % 32 != 0 ||
                    offset + count > decoded.Length || (destination & 15) != 0 || firstTile < 0 || firstTile + count / 32 > tiles.Length)
                    throw new InvalidDataException("Unreviewed X2 dynamic upload descriptor.");
                var uploaded = GraphicsDecoder.Tiles4Bpp(decoded.AsSpan(offset, count).ToArray());
                Array.Copy(uploaded, 0, tiles, firstTile, uploaded.Length);
                if ((destination & 0x8000) != 0)
                    return;
            }
            throw new InvalidDataException("Unterminated X2 dynamic upload list.");
        }
        Apply(initialFrame);
        for (int pose = initialFrame + 1; pose <= frame; pose++)
            Apply(pose);
        if (frame < initialFrame)
            Apply(frame);
        return tiles;
    }
}
