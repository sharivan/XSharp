namespace XSharp.Tools.Enemies;

/// <summary>Packages the existing X3 OBJ data without rasterizing or recoloring any frame.</summary>
public static class X3RideArmorResources
{
    // Shared group $17 uses the global OBJ upload, independent of the mounted model.
    public static byte[] ReadWeaponEffects(RomImage rom)
    {
        if (rom.Sha1 != "B226F7EC59283B05C1E276E2F433893F45027CAC" ||
            !rom.Read(0x06F4A5, 5).SequenceEqual(new byte[] { 10, 0, 16, 0, 0xE8 }) ||
            !rom.Read(0x06D912, 4).SequenceEqual(new byte[] { 10, 0x17, 0, 2 }))
            throw new InvalidDataException("Unsupported X3 weapon effects source.");
        int descriptor = rom.Profile.Graphics + 5 * 0x0A;
        var tiles = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(rom.Number(descriptor + 2, 3)), 4096, "x3");
        var (_, frames) = SpriteExtractor.Frames(rom, 0x17);
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write("X3FX"u8);
        writer.Write((byte)1);
        writer.Write(tiles.Bytes);
        writer.Write(SpriteExtractor.ReadPalette(rom, 0x1C).Raw);
        foreach (int image in new[] { 0, 1, 2, 3, 4, 5, 6, 7, 31 })
        {
            var frame = frames[image];
            writer.Write(rom.Read(frame.Address, 1 + frame.Parts.Count * 4));
        }
        // $01:F62B selects GFX $18, group $1A. Stage 04 loads the same
        // palette as the shared effects. Only tiles $09 and $19 are used.
        var load = SpriteExtractor.ResourceContexts(rom)[0x18].Single(r => r.Level == 4 && r.LoadSet == 3);
        var transfer = X3StageSpriteUploads.Read(rom, 0x18).Single();
        if (load.PaletteIndex != 0x1C || transfer.ByteCount != 1024)
            throw new InvalidDataException("Unexpected X3 bubble upload.");
        int bubbles = rom.Profile.Graphics + 5 * 0x18;
        var raw = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(rom.Number(bubbles + 2, 3)), 1024, "x3");
        foreach (int tile in new[] { 9, 25 })
            writer.Write(raw.Bytes, tile * 32, 32);
        var (_, poses) = SpriteExtractor.Frames(rom, 0x1A);
        for (int i = 7; i <= 12; i++)
        {
            var part = poses[i].Parts.Single();
            if (part.Size != 8 || part.Tile != (i < 10 ? 25 : 9))
                throw new InvalidDataException("Unexpected X3 bubble pose.");
            writer.Write(rom.Read(poses[i].Address, 5));
        }
        return stream.ToArray();
    }

    public static byte[] Read(RomImage rom)
    {
        if (rom.Sha1 != "B226F7EC59283B05C1E276E2F433893F45027CAC")
            throw new InvalidDataException("Unsupported Ride Armor source.");

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write("X3RA"u8);
        writer.Write((byte)3);

        // $02:E15C indexes the five-byte object descriptors with (event ID - 1).
        int station = rom.Profile.Sprites + 5 * (0x2F - 1);
        var resources = SpriteExtractor.ResourceContexts(rom);
        int deck = rom.Number(station + 1);
        var load = resources[deck].Single(r => r.Level == 1 && r.LoadSet == 1);
        WriteTiles(deck);
        WriteGroup(rom.Number(station), load.PaletteIndex, 1);

        // $03:9428 reads the slot of resource $25 from $7F:8225.
        // $03:DA0F appends the model at word $7400, 64 tiles after the chassis.
        WriteTiles(rom.Number(0x039429));
        // Group $3D shares the selected model's OBJ tiles and palette. Identical
        // tile numbers can therefore mean different parts on different models.
        int attacks = rom.Number(0x01C777);
        if (attacks != 0x3D || rom.Number(0x01C8C3) != attacks || rom.Number(0x01C98E) != attacks)
            throw new InvalidDataException("Unexpected Ride Armor weapon group.");
        var (_, weapons) = SpriteExtractor.Frames(rom, attacks);
        for (int model = 0; model < 4; model++)
        {
            int upload = 0x060000 | rom.Number(0x06F3C3 + (rom.Number(0x03DA13) + model) * 2, 2);
            int gfx = rom.Number(upload);
            if (rom.Number(upload + 3, 2) != 0xF400 || rom.Number(upload + 5) != 255 ||
                rom.Number(upload + 1, 2) != rom.Number(rom.Profile.Graphics + 5 * gfx + 5, 2))
                throw new InvalidDataException("Unexpected station model transfer.");
            WriteTiles(gfx, upload);
            WriteGroup(rom.Number(0x06B517 + model), 2 * rom.Number(0x06B549 + model), 54);
            // $01:C7D3 advances selector 1 before its first draw. $01:C818
            // increments the shaft from 9 before use. Hawk uses selector 3
            // and Frog selects its absolute heading directly ($01:CA43).
            int[] indices = model switch
            {
                1 => [5, 6, 7, 8, 10, 11, 12, 13, 14, 15],
                2 => [0x1A, 0x1C, 0x1D],
                3 => [.. Enumerable.Range(0x1E, 16)],
                _ => []
            };
            foreach (int index in indices)
            {
                var frame = weapons[index];
                writer.Write(rom.Read(frame.Address, 1 + frame.Parts.Count * 4));
            }
        }
        // All four groups select the same animation scripts.
        int scripts = rom.Number(0x3F8000 + 3 * 0x1E, 3);
        if (scripts != 0x3FD589)
            throw new InvalidDataException("Unexpected station animation table.");
        writer.Write(rom.Read(scripts, 0x3FD722 - scripts));
        // $03:DAB2 creates five effects ($11). $02:F4AB selects group
        // $3E. $02:F54F looks up the dynamic tile and palette slots.
        int selector = rom.Number(0x02F4B4);
        int icons = rom.Number(0x02F550);
        int table = rom.Number(0x3F8000 + 3 * selector, 3);
        if (icons != rom.Number(0x02F556) || table != 0x3F9784)
            throw new InvalidDataException("Unexpected station selector resources.");
        int row = resources[icons].Where(r => r.Level == 1 && r.LoadSet == 1).Single().PaletteIndex;
        WriteTiles(icons);
        WriteGroup(selector, row, 20);
        writer.Write(rom.Read(0x06D9DA, 22)); // Y offsets, icon selectors, masks and cursor selectors
        writer.Write(rom.Read(table, 0x3F9816 - table));
        return stream.ToArray();

        void WriteTiles(int id, int modelUpload = 0)
        {
            int descriptor = rom.Profile.Graphics + 5 * id;
            int address = rom.Number(descriptor + 2, 3);
            int size = rom.Number(descriptor + 5, 2);
            var raw = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(address), size, "x3");
            // The station uses a direct transfer, not the stage load set.
            if (modelUpload != 0)
            {
                writer.Write(checked((ushort)size));
                writer.Write(raw.Bytes);
                return;
            }
            var uploads = X3StageSpriteUploads.Read(rom, id);
            int start = uploads.Min(u => u.DestinationWord);
            int end = uploads.Max(u => u.DestinationWord + u.ByteCount / 2);
            if (uploads.Sum(u => u.ByteCount) != size)
                throw new InvalidDataException("Incomplete Ride Armor upload.");
            byte[] tiles = new byte[2 * (end - start)];
            foreach (var u in uploads)
                Array.Copy(raw.Bytes, u.SourceOffset, tiles, 2 * (u.DestinationWord - start), u.ByteCount);
            writer.Write(checked((ushort)tiles.Length));
            writer.Write(tiles);
        }

        void WriteGroup(int group, int palette, int count)
        {
            writer.Write(SpriteExtractor.ReadPalette(rom, palette).Raw);
            var (_, frames) = SpriteExtractor.Frames(rom, group);
            if (frames.Count != count)
                throw new InvalidDataException($"Unexpected assembly count in group {group:X2}.");
            foreach (var frame in frames)
                writer.Write(rom.Read(frame.Address, 1 + frame.Parts.Count * 4));
        }
    }
}
