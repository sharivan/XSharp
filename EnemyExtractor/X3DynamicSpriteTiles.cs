namespace XSharp.Tools.Enemies;

/// <summary>X3 page-one OBJ art. Combine the static $00:B2DB layout with
/// direct ROM uploads selected by the current pose at $04:BCA2.</summary>
internal sealed class X3DynamicSpriteTiles
{
    private readonly RomImage rom;
    private readonly int table;
    private readonly bool crushCrawfish;
    private readonly byte[][] background = new byte[256][];

    public X3DynamicSpriteTiles(RomImage rom, int graphicsId, int table)
    {
        if (rom.Profile.Game != "x3" || graphicsId is < 0 or > 254 || table is < 0x058000 or > 0x05FFFE)
            throw new InvalidDataException("Unsupported X3 dynamic tile layout.");
        this.rom = rom;
        this.table = table;
        crushCrawfish = graphicsId == 0x5F && table == 0x05F128;

        int descriptor = rom.Profile.Graphics + graphicsId * 5;
        int source = rom.Number(descriptor + 2, 3), size = rom.Number(descriptor + 5, 2);
        byte[] raw = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(source), size, "x3").Bytes;
        int consumed = 0;
        foreach (var upload in X3StageSpriteUploads.Read(rom, graphicsId, 0x1000))
        {
            int bytes = upload.ByteCount;
            // The final $12 EE transfer for $5F extends two tiles beyond the
            // decoded $14E0 bytes. Leave $E7/$E8 unresolved, never pad them.
            if (crushCrawfish && raw.Length == 0x14E0 && upload is
                { Address: 0x88DB97, SourceOffset: 0x1400, ByteCount: 0x120, DestinationWord: 0x7E00 })
                bytes = 0xE0;
            if (upload.SourceOffset + bytes > raw.Length)
                throw new InvalidDataException("Invalid X3 static tile span.");
            Upload(background, upload.DestinationWord, raw.AsSpan(upload.SourceOffset, bytes).ToArray());
            consumed += bytes;
        }
        if (consumed != raw.Length)
            throw new InvalidDataException("Incomplete X3 static object layout.");
    }

    public byte[][] ForFrame(SpriteFrame pose)
    {
        if (pose.Index is < 0 or > 127 || table + pose.Index * 2 > 0x05FFFE)
            throw new InvalidDataException("Invalid X3 pose index.");
        // Assembly order is not animation order. Never carry tiles across unrelated poses.
        var tiles = (byte[][])background.Clone();
        int list = table + rom.Number(table + pose.Index * 2, 2);
        if (list > 0x05FFFF)
            throw new InvalidDataException("X3 pose table left its bank.");
        // Unscripted composite 37 contains every piece of pose 17, but
        // requests no upload. Reconstruct its retained tiles from that pose.
        if (crushCrawfish && pose is { Index: 37, Address: 0x10CB4A } && list == 0x05F1D6)
            list = table + rom.Number(table + 17 * 2, 2);
        if (rom.Number(list) != 0)
            UploadPose(tiles, list);
        foreach (var part in pose.Parts)
        {
            if (((part.Flags >> 1) & 7) != 0)
                throw new InvalidDataException("X3 pose needs additional palette rows.");
            for (int y = 0; y < part.Size / 8; y++)
                for (int x = 0; x < part.Size / 8; x++)
                {
                    int index = part.Tile + x + y * 16;
                    if ((uint)index >= tiles.Length || tiles[index] == null)
                        throw new InvalidDataException($"X3 pose {pose.Index} needs retained OBJ tile {index}.");
                }
        }
        return tiles;
    }

    private void UploadPose(byte[][] tiles, int address)
    {
        // Direct ROM transfers with zero source displacement. Compressed $7F
        // sources and uploads that straddle banks require separate review.
        for (int i = 0; i < 128; i++, address += 6)
        {
            if (address > 0x05FFFA)
                throw new InvalidDataException("X3 pose uploads left their bank.");
            int bytes = rom.Number(address) * 16;
            int source = rom.Number(address + 1, 3);
            int target = rom.Number(address + 4, 2);
            if ((source & 0xFFFF) + bytes > 0x10000)
                throw new InvalidDataException("X3 pose upload crossed its source bank.");
            Upload(tiles, target & 0x7FFF, rom.Read(source, bytes));
            if ((target & 0x8000) != 0)
                return;
        }
        throw new InvalidDataException("Unterminated X3 pose uploads.");
    }

    private static void Upload(byte[][] page, int destination, byte[] bytes)
    {
        int first = (destination - 0x7000) / 16;
        if (bytes.Length == 0 || bytes.Length % 32 != 0 || destination % 16 != 0 || first < 0 || first + bytes.Length / 32 > page.Length)
            throw new InvalidDataException("Invalid X3 OBJ transfer.");
        var tiles = GraphicsDecoder.Tiles4Bpp(bytes);
        Array.Copy(tiles, 0, page, first, tiles.Length);
    }
}
