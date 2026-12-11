using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Exporter;
using Xunit;

namespace XSharp.Tests;

public class LevelExporterGraphicsTests
{
    [Fact]
    public void NativeReaderCanShareAReadOnlyRomWithoutAcquiringWriteAccess()
    {
        string path = Path.Combine(Path.GetTempPath(), "xsharp-rom-read-" + Guid.NewGuid().ToString("N") + ".sfc");
        File.WriteAllBytes(path, new byte[0x8000]);
        try
        {
            File.SetAttributes(path, FileAttributes.ReadOnly);
            using var otherReader = File.OpenRead(path);
            using var core = new XSharp.MegaEDX.MegaEDCore();
            Assert.True(core.LoadNewRom(path));
        }
        finally { File.SetAttributes(path, FileAttributes.Normal); File.Delete(path); }
    }
    [Fact]
    public void ExportedVectorsPreserveFractionalCoordinatesAndParallax()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new XSharp.Exporter.JSON.VectorConverter());
        options.Converters.Add(new XSharp.Exporter.JSON.FixedSingleConverter());
        var vector = new XSharp.Math.Fixed.Geometry.Vector(-0.75, 0.5);
        string json = JsonSerializer.Serialize(vector, options);
        Assert.Equal(vector, JsonSerializer.Deserialize<XSharp.Math.Fixed.Geometry.Vector>(json, options));
        Assert.Equal((XSharp.Math.Fixed.FixedSingle)0.5, JsonSerializer.Deserialize<XSharp.Math.Fixed.FixedSingle>(
            JsonSerializer.Serialize((XSharp.Math.Fixed.FixedSingle)0.5, options), options));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NativeMapWordsKeepTheirRowMajorQuadrantsPixelsAndAttributes(bool background)
    {
        var writer = new LevelWriter();
        using var loader = new SyntheticMapLoader(writer);
        loader.RefreshMapCache(background);
        string prefix = background ? "Background" : "Foreground";
        var map = writer.GetTilemapByName(prefix + "Tilemap")[0];
        // Native words are TL, TR, BL, BR. Distinct patterns and attributes
        // expose a TR/BL transpose even when a room still loads successfully.
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(map));
        var cells = document.RootElement.GetProperty("cells");
        var tiles = writer.GetTilesetByName(prefix + "Tileset");
        AssertCell(0, 0, 1, 1, false, false, false);
        AssertCell(0, 1, 2, 2, true, false, true);
        AssertCell(1, 0, 3, 3, false, true, false);
        AssertCell(1, 1, 4, 4, true, true, true);

        void AssertCell(int row, int col, int pixel, int palette, bool flipped, bool mirrored, bool priority)
        {
            var cell = cells[row][col];
            Assert.Equal(palette, cell.GetProperty("palette").GetInt32());
            Assert.Equal(flipped, cell.GetProperty("flipped").GetBoolean());
            Assert.Equal(mirrored, cell.GetProperty("mirrored").GetBoolean());
            Assert.Equal(priority, cell.GetProperty("upLayer").GetBoolean());
            var tile = tiles[cell.GetProperty("tile").GetInt32()];
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    Assert.Equal((byte) ((pixel + x + 2 * y) & 15), tile.Data[y, x]);
        }
    }

    private sealed class SyntheticMapLoader : XSharp.Exporter.MegaEDX.MMXCoreLoader
    {
        public SyntheticMapLoader(LevelWriter writer) : base(writer)
        {
            pMaps = 0;
            pCollisions = 0x2000;
            rom = new byte[0x2400];
            ms = new MemoryStream(rom);
            reader = new BinaryReader(ms);
            writter = new BinaryWriter(ms);
            ushort[] words = [0x0401, 0xA802, 0x4C03, 0xF004];
            for (int i = 0; i < words.Length; i++)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(rom.AsSpan(i * 2), words[i]);
                for (int y = 0; y < 8; y++)
                    for (int x = 0; x < 8; x++)
                        vramCache[(i + 1) * 64 + y * 8 + x] = (byte) ((i + 1 + x + 2 * y) & 15);
            }
        }
    }
}
