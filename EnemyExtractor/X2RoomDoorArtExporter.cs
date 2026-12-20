namespace XSharp.Tools.Enemies;

/// <summary>Horizontal X2 Intro door, event $06 and assembly $1B poses 9 through 17.</summary>
public static class X2RoomDoorArtExporter
{
    public static RgbaCanvas Compose(RomImage rom)
    {
        if (rom.Sha1 != "637079014421563283CDED6AEAA0604597B2E33C")
            throw new InvalidDataException("Unsupported X2 horizontal door source.");

        int graphics = rom.Number(0x81DCA8);
        int assembly = rom.Number(0x81DCC7);
        int descriptor = rom.Profile.Graphics + 2 + graphics * 5;
        var source = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(rom.Number(descriptor, 3)),
            rom.Number(descriptor + 3, 2), "x2");
        var tiles = GraphicsDecoder.Tiles4Bpp(source.Bytes);
        // $AA:B4D7 links OBJ resource $38 to palette $34 in the Intro.
        var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, rom.Number(0xAAB4DA, 2)).Raw);
        var (_, frames) = SpriteExtractor.Frames(rom, assembly);
        if (frames.Count != 18 || tiles.Length != 11)
            throw new InvalidDataException("Invalid X2 horizontal door resources.");

        const int width = 48, height = 16, poses = 9;
        const int stride = width * poses * 4;
        var pixels = new byte[stride * height];
        foreach (var frame in frames.Skip(9))
        {
            var cut = SpriteExtractor.Compose(frame, tiles, palette);
            if (cut.Width != width || cut.Height != height || cut.Origin is not [24, 8] || cut.MissingTiles.Length != 0)
                throw new InvalidDataException($"Invalid X2 horizontal door pose {frame.Index}.");
            for (int row = 0; row < height; row++)
                Array.Copy(cut.Pixels, row * width * 4, pixels, row * stride + (frame.Index - 9) * width * 4, width * 4);
        }
        return new(width * poses, height, pixels);
    }

    public static void Export(RomImage rom, string output)
    {
        var sheet = Compose(rom);
        Directory.CreateDirectory(output);
        PngWriter.Write(Path.Combine(output, "HorizontalDoor.png"), sheet.Width, sheet.Height, sheet.Pixels);
    }
}
