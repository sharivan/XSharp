using System.Buffers.Binary;
using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using XSharp.Tools.Enemies;

if (args.Length is 3 or 4 && args[0] is "--verify-x1" or "--verify-x2" or "--verify-x3")
{
    using var encoded = File.OpenRead(args[1]);
    var package = SnesMenuPackage.Load(encoded);
    string captureRoot = Path.GetFullPath(args[2]), label = args.Length == 4 ? args[3] : "opened";
    byte[] memory = File.ReadAllBytes(Path.Combine(captureRoot, label + "-WRAM.bin"));
    bool x1 = args[0] == "--verify-x1", x3 = args[0] == "--verify-x3";
    int cursor = x1 ? memory[0x1ED2] : memory[0x1EE2] / 2;
    int preview = 0;
    var colors = SnesTileRenderer.Palette(File.ReadAllBytes(Path.Combine(captureRoot, label + "-CGRAM.bin")));
    preview = Enumerable.Range(0, x1 ? 9 : x3 ? 10 : 11).First(index => package.PreviewPalette(index).Span.SequenceEqual(colors));
    NativePauseMenuView defaults = x1 ? new X1PauseMenuView() : x3 ? new X3PauseMenuView { RideArmorMask = memory[0x1FD7] & 15 } : new X2PauseMenuView
    {
        ZeroPartsMask = Enumerable.Range(0, 3).Sum(part => (memory[0x1FD6 + part] & 128) != 0 ? 1 << part : 0)
    };
    int weaponBase = x1 ? 0x1F88 : x3 ? 0x1FBC : 0x1FBB, tankBase = x1 ? 0x1F83 : x3 ? 0x1FB7 : 0x1FB6;
    var view = defaults with
    {
        Health = memory[x1 ? 0xBCF : 0x9FF] & 0x7F,
        HealthCapacity = memory[x1 ? 0x1F9A : x3 ? 0x1FD2 : 0x1FD1],
        Lives = memory[x1 ? 0x1F80 : x3 ? 0x1FB4 : 0x1FB3],
        ArmorMask = memory[x1 ? 0x1F99 : x3 ? 0x1FD1 : 0x1FD0] & 15,
        Cursor = cursor,
        PreviewWeapon = preview,
        WeaponEnergy = Enumerable.Range(0, x1 ? 8 : x3 ? 9 : 10).Select(i => (memory[weaponBase + i * 2] & 64) == 0 ? -1 : memory[weaponBase + i * 2] & 31).ToImmutableArray(),
        TankEnergy = Enumerable.Range(0, 4).Select(i => (memory[tankBase + i] & 128) == 0 ? -1 : memory[tankBase + i] & 15).ToImmutableArray()
    };
    INativePauseMenuRaster renderer = x1 ? new X1PauseMenuRaster(package) : x3 ? new X3PauseMenuRaster(package) : new X2PauseMenuRaster(package);
    uint[] pixels = new uint[256 * 224];
    renderer.Render(pixels, view);
    byte[] goldBytes = File.ReadAllBytes(Path.Combine(captureRoot, label + ".bgra"));
    int matches = Enumerable.Range(0, pixels.Length).Count(i => pixels[i] == BinaryPrimitives.ReadUInt32LittleEndian(goldBytes.AsSpan(i * 4, 4)));
    PngWriter.Write(Path.Combine(captureRoot, label + "-xsharp-menu.png"), 256, 224,
        pixels.SelectMany(p => new[] { (byte) (p >> 16), (byte) (p >> 8), (byte) p, (byte) (p >> 24) }).ToArray());
    Console.WriteLine(JsonSerializer.Serialize(new
    {
        label,
        matches,
        total = pixels.Length,
        exact = matches == pixels.Length,
        view
    }));
    return matches == pixels.Length ? 0 : 1;
}

// This probe verifies a declarative native PPU configuration against an original
// unmodified framebuffer. Searching configurations is research, never runtime UI logic.
if (args.Length is not (2 or 3)) throw new ArgumentException("Use PauseMenuRasterProbe <capture directory> <background scroll Y> [original ROM].");
string root = Path.GetFullPath(args[0]);
int scrollY = int.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture);
byte[] vram = File.ReadAllBytes(Path.Combine(root, "opened-VRAM.bin"));
byte[] oam = File.ReadAllBytes(Path.Combine(root, "opened-OAM.bin"));
byte[] wram = File.ReadAllBytes(Path.Combine(root, "opened-WRAM.bin"));
var palette = SnesTileRenderer.Palette(File.ReadAllBytes(Path.Combine(root, "opened-CGRAM.bin")));
byte[] gold = File.ReadAllBytes(Path.Combine(root, "opened.bgra"));
using var captureMetadata = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "manifest.json")));
foreach (string file in new[] { "opened-VRAM.bin", "opened-CGRAM.bin", "opened-OAM.bin", "opened-WRAM.bin", "opened-DMA.bin" })
{
    string expected = captureMetadata.RootElement.GetProperty("files").GetProperty(file).GetString()!;
    if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(root, file)))) != expected)
        throw new InvalidDataException($"Capture checksum mismatch: {file}.");
}
if (captureMetadata.RootElement.TryGetProperty("reference", out var original) &&
    original.GetProperty("bgraSha256").GetString() != Convert.ToHexString(SHA256.HashData(gold)))
    throw new InvalidDataException("Reference framebuffer checksum mismatch.");
const int width = 256, height = 224;
if (gold.Length != width * height * 4) throw new InvalidDataException("Expected an original 256x224 BGRA framebuffer.");
uint[] reference = Enumerable.Range(0, width * height).Select(i => BinaryPrimitives.ReadUInt32LittleEndian(gold.AsSpan(i * 4, 4))).ToArray();
byte[] colorMask = [];
if (args.Length == 3)
{
    var rom = RomImage.Load(args[2]);
    if (captureMetadata.RootElement.GetProperty("romSha1").GetString() != rom.Sha1)
        throw new InvalidDataException("Capture and ROM revisions differ.");
    byte[] dma = File.ReadAllBytes(Path.Combine(root, "opened-DMA.bin"));
    int mathWindow = wram[0xC9] >> 4 & 3;
    if ((dma[112] & 0x47) != 1 || dma[113] != 0x26 || mathWindow is not (1 or 2) || (wram[0xCA] & 0x80) == 0)
        throw new InvalidDataException("Expected direct WH0/WH1 HDMA and a native subtraction window.");
    int address = dma[114] | dma[115] << 8 | dma[116] << 16;
    byte[] table = (address >> 16) switch
    {
        0x7E or 0x7F => wram.AsSpan(address - 0x7E0000, 1024).ToArray(),
        0 when (address & 65535) < 8192 => wram.AsSpan(address & 8191, 1024).ToArray(),
        _ => rom.Read(address, 1024)
    };
    byte[] bounds = SnesHdmaTable.Decode(table, 2);
    colorMask = new byte[width * height];
    for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            bool inside = x >= bounds[y * 2] && x <= bounds[y * 2 + 1];
            colorMask[y * width + x] = (mathWindow == 2 ? !inside : inside) ? (byte) 1 : (byte) 0;
        }
}
uint[] background = Enumerable.Repeat(palette[0], width * height).ToArray();
SnesTileRenderer.Background(background, width, height, vram, palette, new(0xB000, 0x2000, ScrollY: scrollY),
    colorMask: (wram[0xCA] & 2) != 0 ? colorMask : [],
    subtractRed: wram[0xCB] & 31, subtractGreen: wram[0xCC] & 31, subtractBlue: wram[0xCD] & 31);
int Matches(uint[] image) => image.Zip(reference).Count(pair => pair.First == pair.Second);
int bestMatches = Matches(background);
uint[] best = background;
var geometry = new Dictionary<string, int>();
foreach (int characterBase in new[] { 0, 0x4000, 0x8000, 0xC000 })
    foreach (int nameOffset in new[] { 0x2000, 0x4000, 0x6000, 0x8000 })
        foreach (int largeSize in new[] { 16, 32, 64 })
            foreach (int yOffset in new[] { -1, 0, 1 })
            {
                uint[] candidate = (uint[]) background.Clone();
                SnesTileRenderer.Objects(candidate, width, height, vram, palette, oam, characterBase, nameOffset, largeSize: largeSize, yOffset: yOffset);
                int matches = Matches(candidate);
                if (matches <= bestMatches)
                    continue;
                bestMatches = matches;
                best = candidate;
                geometry = new()
                {
                    ["characterBase"] = characterBase,
                    ["nameOffset"] = nameOffset,
                    ["largeSize"] = largeSize,
                    ["yOffset"] = yOffset
                };
            }
var foreground = new Dictionary<string, int>();
uint[] objectBase = (uint[]) best.Clone();
foreach (int mapBase in Enumerable.Range(0, 32).Select(i => i * 2048))
    foreach (int characterBase in Enumerable.Range(0, 8).Select(i => i * 8192))
        foreach (int bpp in new[] { 2, 4 })
            foreach (int dy in new[] { 0, 1, 7 })
            {
                uint[] candidate = (uint[]) objectBase.Clone();
                SnesTileRenderer.Background(candidate, width, height, vram, palette, new(mapBase, characterBase, bpp, ScrollY: dy),
                    colorMask: (wram[0xCA] & 1) != 0 ? colorMask : [],
                    subtractRed: wram[0xCB] & 31, subtractGreen: wram[0xCC] & 31, subtractBlue: wram[0xCD] & 31);
                int matches = Matches(candidate);
                if (matches <= bestMatches)
                    continue;
                bestMatches = matches;
                best = candidate;
                foreground = new()
                {
                    ["mapBase"] = mapBase,
                    ["characterBase"] = characterBase,
                    ["bpp"] = bpp,
                    ["scrollY"] = dy
                };
            }
byte[] rgba = best.SelectMany(p => new[] { (byte) (p >> 16), (byte) (p >> 8), (byte) p, (byte) (p >> 24) }).ToArray();
PngWriter.Write(Path.Combine(root, "reconstructed.png"), width, height, rgba);
var report = new
{
    schema = 1,
    width,
    height,
    scrollY,
    backgroundMatches = Matches(background),
    matches = bestMatches,
    pixels = width * height,
    exact = bestMatches == width * height,
    objectGeometry = geometry,
    foregroundGeometry = foreground,
    originalBgraSha256 = Convert.ToHexString(SHA256.HashData(gold)),
    vramSha256 = Convert.ToHexString(SHA256.HashData(vram)),
    boundary = "Single captured PPU state. Does not establish native menu logic, transitions or buffering parity."
};
string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(Path.Combine(root, "raster-report.json"), json + "\n");
Console.WriteLine(json);
return 0;
