namespace XSharp.Tools.Enemies;

/// <summary>Stage item $11. One column of OBJ tiles replaces the foreground while the door moves.</summary>
public static class X3RoomDoorArtExporter
{
    public static RgbaCanvas Compose(RomImage rom)
    {
        if (rom.Sha1 != "B226F7EC59283B05C1E276E2F433893F45027CAC")
            throw new InvalidDataException("Unsupported X3 room door source.");

        int graphics = rom.Number(0x81E074);
        int assembly = rom.Number(0x81E076);
        int descriptor = 0x86F732 + 5 * graphics;
        var resource = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(rom.Number(descriptor, 3)),
            rom.Number(descriptor + 3, 2), "x3");
        var tiles = GraphicsDecoder.Tiles4Bpp(resource.Bytes);
        // $08:893B contains the shared 56 00 1F 34 00 70 stage record.
        var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, rom.Number(0x88893E, 2)).Raw);
        var (_, frames) = SpriteExtractor.Frames(rom, assembly);
        if (frames.Count != 10 || tiles.Length != 11)
            throw new InvalidDataException("Invalid X3 room door resources.");

        const int width = 16, height = 48;
        int stride = width * frames.Count * 4;
        var pixels = new byte[stride * height];
        foreach (var frame in frames)
        {
            var cut = SpriteExtractor.Compose(frame, tiles, palette);
            if (cut.Width != width || cut.Height != height || cut.Origin is not [8, 24] || cut.MissingTiles.Length != 0)
                throw new InvalidDataException($"Invalid X3 room door pose {frame.Index}.");
            for (int row = 0; row < height; row++)
                Array.Copy(cut.Pixels, row * width * 4, pixels, row * stride + frame.Index * width * 4, width * 4);
        }
        return new(width * frames.Count, height, pixels);
    }

    public static void Export(RomImage rom, string output)
    {
        var sheet = Compose(rom);
        Directory.CreateDirectory(output);
        PngWriter.Write(Path.Combine(output, "RoomDoor.png"), sheet.Width, sheet.Height, sheet.Pixels);
    }
}
