using System.Buffers.Binary;
using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class ExtractionTests
{
    private static RomImage Fixture(byte[] code, RomProfile? profile = null)
    {
        var raw = new byte[0x80000];
        code.CopyTo(raw, 0);
        return new RomImage(raw, profile ?? RomImage.Profiles[0]);
    }

    [Fact]
    public void AllOpcodesDecodeInEveryWidthMode()
    {
        for (int opcode = 0; opcode < 256; opcode++)
            foreach (bool m8 in new[] { true, false })
                foreach (bool x8 in new[] { true, false })
                {
                    var row = Cpu65816.Decode(Fixture([(byte) opcode, 0x12, 0x34, 0x56]), 0x808000, m8, x8);
                    Assert.InRange(row.Length, 1, 4);
                    Assert.Equal(row.Length, Convert.FromHexString(row.Bytes.Replace(" ", "")).Length);
                }
    }

    [Fact]
    public void RepSepChangeImmediateWidths()
    {
        var graph = Cpu65816.Recover(Fixture(Convert.FromHexString("C230A93412A27856E220A912E210A23460")), 0x808000);
        Assert.Equal(new[] { 2, 3, 3, 2, 2, 2, 2, 1 }, graph.Instructions.Select(row => row.Length));
        Assert.Equal("#$1234", graph.Instructions[1].Operand);
        Assert.Equal("#$5678", graph.Instructions[2].Operand);
        Assert.Equal("#$12", graph.Instructions[4].Operand);
    }

    [Fact]
    public void PhpPlpRestoresWidthsAndUnknownStatusStops()
    {
        var graph = Cpu65816.Recover(Fixture(Convert.FromHexString("08C220A9341228A95660")), 0x808000);
        Assert.Equal(2, graph.Instructions[^2].Length);
        graph = Cpu65816.Recover(Fixture(Convert.FromHexString("28A9341260")), 0x808000);
        Assert.Single(graph.Instructions);
        Assert.Contains(graph.Diagnostics, issue => issue.Contains("Unknown PLP"));
    }

    [Fact]
    public void BranchRecoveryKeepsBothAlternatives()
    {
        var graph = Cpu65816.Recover(Fixture(Convert.FromHexString("D003A91260A93460")), 0x808000);
        Assert.Equal(new[] { 0x808000, 0x808002, 0x808004, 0x808005, 0x808007 }, graph.Instructions.Select(row => row.Address));
        Assert.Equal(0x808000, Cpu65816.Decode(Fixture([0x80, 0xFE]), 0x808000).Value);
    }

    [Fact]
    public void PerPushesAnAddressWithoutBranching()
    {
        var graph = Cpu65816.Recover(Fixture(Convert.FromHexString("620400A91260EA60")), 0x808000);
        Assert.Equal(new[] { 0x808000, 0x808003, 0x808005 }, graph.Instructions.Select(row => row.Address));
        Assert.Equal(0x808007, graph.Instructions[0].Value);
    }

    [Fact]
    public void DirectCallsRetainExplicitModeAssumptions()
    {
        var graph = Cpu65816.Recover(Fixture(Convert.FromHexString("200680A9126060")), 0x808000);
        Assert.Equal(new[] { 0x808006 }, graph.Calls);
        Assert.Contains(graph.Diagnostics, issue => issue.Contains("fall-through M/X"));
        Assert.Contains("file $000000", Cpu65816.Assembly(graph));
        Assert.Equal("requires-review", graph.Coverage);
    }

    [Fact]
    public void IndexedTablesHaveBoundedProvisionalTargets()
    {
        var graph = Cpu65816.Recover(Fixture(Convert.FromHexString("A601FC088060EAEA0C800D806060")), 0x808000);
        Assert.Equal(new[] { 0x80800C, 0x80800D }, Assert.Single(graph.JumpTables).Targets);
        Assert.Contains(graph.Diagnostics, issue => issue.Contains("inferred extent"));
    }

    [Fact]
    public void BudgetAndUnknownIndirectFlowRemainVisible()
    {
        var graph = Cpu65816.Recover(Fixture(Enumerable.Repeat((byte) 0xEA, 100).ToArray()), 0x808000, 16);
        Assert.Equal(16, graph.Instructions.Count);
        Assert.Contains(graph.Diagnostics, issue => issue.Contains("budget"));
        graph = Cpu65816.Recover(Fixture([0x6C, 0, 0x80]), 0x808000);
        Assert.Single(graph.Instructions);
        Assert.Contains(graph.Diagnostics, issue => issue.Contains("indirect jump"));
    }

    [Fact]
    public void InstructionsCannotAccidentallyReadAcrossProgramBanks()
    {
        var raw = new byte[0x10000];
        raw[0x7FFF] = 0xA9;
        Assert.Throws<InvalidDataException>(() => Cpu65816.Decode(new RomImage(raw, RomImage.Profiles[0]), 0x80FFFF));
    }

    [Theory]
    [InlineData(0x7E8000)]
    [InlineData(0x7F8000)]
    [InlineData(0x801234)]
    [InlineData(0x1000000)]
    [InlineData(-1)]
    public void NonRomBusAddressesAreRejected(int address)
    {
        Assert.Throws<InvalidDataException>(() => Fixture([]).Offset(address));
    }

    [Fact]
    public void LoRomMirrorsAndBoundsAreExplicit()
    {
        var rom = Fixture([1, 2, 3]);
        Assert.Equal(rom.Offset(0x808000), rom.Offset(0x008000));
        Assert.Equal(0x030201, rom.Number(0x808000, 3));
        Assert.Throws<InvalidDataException>(() => rom.Offset(0x8FFFFF, 2));
        Assert.Throws<InvalidDataException>(() => rom.Offset(0x808000, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => rom.Number(0x808000, 4));
    }

    [Theory]
    [InlineData(0x8000)]
    [InlineData(0x8200)]
    public void UnknownRevisionCannotSelectGuessedPointers(int size)
    {
        Assert.Throws<InvalidDataException>(() => new RomImage(new byte[size]));
    }

    [Fact]
    public void ResourceArraysStopBeforeRecordBytes()
    {
        var raw = new byte[0x10000];
        foreach (var (position, value) in new[] { (0x100, 4), (0x102, 8), (0x104, 12), (0x106, 30), (0x108, 20), (0x10A, 12) })
            BinaryPrimitives.WriteUInt16LittleEndian(raw.AsSpan(position), (ushort) value);
        var profile = RomImage.Profiles[0] with
        {
            Resources = 0x808100,
            Levels = 2
        };
        Assert.Equal(new[] { (0x808104, 2), (0x808108, 2) }, SpriteExtractor.ResourceTableExtents(new RomImage(raw, profile)));
    }

    [Fact]
    public void ZeroGraphicsIdsAndWordPaletteSelectorsArePreserved()
    {
        var raw = new byte[0x40000];
        void Word(int position, int value) => BinaryPrimitives.WriteUInt16LittleEndian(raw.AsSpan(position), (ushort) value);
        Word(0x100, 2);
        Word(0x102, 4); // Single stage, one load-set, records at +4.
        raw[0x104] = 0;
        Word(0x107, 0x100);
        raw[0x10A] = 0xFF;
        raw[0x202] = 0;
        raw[0x203] = 0x80;
        raw[0x204] = 0x80;
        Word(0x400, 0x8100);
        Word(0x30101, 0x8000);
        var profile = RomImage.Profiles[0] with
        {
            Resources = 0x808100,
            Graphics = 0x808200,
            Palettes = 0x808300,
            Levels = 1
        };
        var contexts = SpriteExtractor.ResourceContexts(new RomImage(raw, profile));
        var record = Assert.Single(contexts[0]);
        Assert.Equal(0x100, record.PaletteIndex);
        Assert.True(record.PaletteBindingValid);
    }

    [Fact]
    public void X1RleMixesRepeatedAndLiteralBytes()
    {
        var result = GraphicsDecoder.Decompress([0xA1, 9, 1, 2, 3, 0, 4, 0, 4, 0, 4], 0, 32, "x1");
        Assert.Equal(new byte[] { 1, 9, 2, 9, 9, 9, 9, 3 }.Concat(Enumerable.Repeat((byte) 4, 24)), result.Bytes);
        Assert.Equal(11, result.ConsumedBytes);
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("x3")]
    public void LzAllowsOverlappingReferencesAndPartialFinalTiles(string game)
    {
        var result = GraphicsDecoder.Decompress([0x40, 0xAB, 31 << 2, 1, 0xCD], 0, 33, game);
        Assert.Equal(Enumerable.Repeat((byte) 0xAB, 32).Append((byte) 0xCD), result.Bytes);
        Assert.Equal(5, result.ConsumedBytes);
    }

    [Fact]
    public void MalformedCompressionNeverProducesGuessedGraphics()
    {
        foreach (byte[] raw in new byte[][] { [], [0x80, 0, 1], [0x80, 4, 0], [0x80, 4, 1], [0x40, 1, 63 << 2, 1] })
            Assert.Throws<InvalidDataException>(() => GraphicsDecoder.Decompress(raw, 0, 32, "x2"));
        Assert.Throws<InvalidDataException>(() => GraphicsDecoder.Decompress(new byte[5], 0, 32, "x1"));
        Assert.Throws<InvalidDataException>(() => GraphicsDecoder.Decompress(new byte[10], 0, 7, "x1"));
        Assert.Throws<InvalidDataException>(() => GraphicsDecoder.Decompress([], 0, 0x20001, "x3"));
    }

    [Fact]
    public void AllFourBitplanesKeepTheirPixelBits()
    {
        for (int plane = 0; plane < 4; plane++)
        {
            var raw = new byte[32];
            raw[(plane / 2) * 16 + plane % 2] = 0x80;
            byte[] tile = Assert.Single(GraphicsDecoder.Tiles4Bpp(raw));
            Assert.Equal(1 << plane, tile[0]);
            Assert.Single(tile, value => value != 0);
        }
        Assert.Throws<InvalidDataException>(() => GraphicsDecoder.Tiles4Bpp(new byte[31]));
    }

    [Fact]
    public void PaletteKeepsOriginalChannelScaleAndTransparentZero()
    {
        var raw = new byte[32];
        foreach (var (index, value) in new[] { (0, 0x7FFF), (1, 0x001F), (2, 0x03E0), (3, 0x7C00) })
            BinaryPrimitives.WriteUInt16LittleEndian(raw.AsSpan(index * 2), (ushort) value);
        var colors = GraphicsDecoder.Palette(raw);
        Assert.Equal(new Rgba(248, 248, 248, 0), colors[0]);
        Assert.Equal(new Rgba(248, 0, 0, 255), colors[1]);
        Assert.Equal(new Rgba(0, 248, 0, 255), colors[2]);
        Assert.Equal(new Rgba(0, 0, 248, 255), colors[3]);
        Assert.Throws<InvalidDataException>(() => GraphicsDecoder.Palette([]));
    }

    [Fact]
    public void LargeSpritesPreserveStrideFlipsAndOrigin()
    {
        var colors = Enumerable.Range(0, 16).Select(value => new Rgba((byte) value, 0, 0, value == 0 ? (byte) 0 : (byte) 255)).ToArray();
        var tiles = Enumerable.Range(0, 18).Select(_ => new byte[64]).ToArray();
        foreach (var (tile, color) in new[] { (0, 1), (1, 2), (16, 3), (17, 4) })
            Array.Fill(tiles[tile], (byte) color);
        foreach (var (flags, expected) in new[] { (0x20, new byte[] { 1, 2, 3, 4 }), (0x60, new byte[] { 2, 1, 4, 3 }), (0xA0, new byte[] { 3, 4, 1, 2 }), (0xE0, new byte[] { 4, 3, 2, 1 }) })
        {
            var frame = SpriteExtractor.Compose(new(0, 0, [new(-8, -6, 0, flags, 16)]), tiles, colors);
            Assert.Equal((16, 16), (frame.Width, frame.Height));
            Assert.Equal(new[] { 8, 6 }, frame.Origin);
            Assert.Empty(frame.MissingTiles);
            Assert.Equal(expected, new[] { (0, 0), (8, 0), (0, 8), (8, 8) }.Select(point => frame.Pixels[(point.Item2 * 16 + point.Item1) * 4]));
        }
    }

    [Fact]
    public void UnloadedTilesAreReportedWithoutModuloWrapping()
    {
        var result = SpriteExtractor.Compose(new(0, 0, [new(0, 0, 3, 0, 8)]), [new byte[64]], new Rgba[16]);
        Assert.Equal(new[] { 3 }, result.MissingTiles);
        Assert.All(result.Pixels, value => Assert.Equal(0, value));
    }

    [Fact]
    public void SpritePartOrderKeepsFirstOpaquePartInFront()
    {
        var colors = new Rgba[16];
        colors[1] = new(10, 0, 0, 255);
        colors[2] = new(20, 0, 0, 255);
        var result = SpriteExtractor.Compose(new(0, 0, [new(0, 0, 0, 0, 8), new(0, 0, 1, 0, 8)]),
            [Enumerable.Repeat((byte) 1, 64).ToArray(), Enumerable.Repeat((byte) 2, 64).ToArray()], colors);
        Assert.Equal(10, result.Pixels[0]);
    }

    [Fact]
    public void PngChunksHaveValidCrcAndRoundTripPixels()
    {
        using var temp = new TempDirectory();
        string path = Path.Combine(temp.Path, "test.png");
        byte[] pixels = Enumerable.Range(0, 16).Select(value => (byte) value).ToArray();
        PngWriter.Write(path, 2, 2, pixels);
        byte[] raw = File.ReadAllBytes(path);
        Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, raw[..8]);
        for (int position = 8; position < raw.Length;)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(raw.AsSpan(position));
            uint crc = uint.MaxValue;
            foreach (byte value in raw.AsSpan(position + 4, length + 4))
            {
                crc ^= value;
                for (int bit = 0; bit < 8; bit++)
                    crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xEDB88320u : 0);
            }
            Assert.Equal(crc ^ uint.MaxValue, BinaryPrimitives.ReadUInt32BigEndian(raw.AsSpan(position + length + 8)));
            if (Encoding.ASCII.GetString(raw, position + 4, 4) == "IDAT")
            {
                using var input = new MemoryStream(raw, position + 8, length);
                using var zlib = new ZLibStream(input, CompressionMode.Decompress);
                using var decoded = new MemoryStream();
                zlib.CopyTo(decoded);
                Assert.Equal(new byte[] { 0 }.Concat(pixels[..8]).Append((byte) 0).Concat(pixels[8..]), decoded.ToArray());
            }
            position += length + 12;
        }
    }

    [Fact]
    public void EmbeddedCatalogPreservesAliasesAndInvalidSourceIds()
    {
        using var stream = typeof(EnemyExtractorService).Assembly.GetManifestResourceStream("EnemyExtractor.catalog.json")!;
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        Assert.Contains(root.GetProperty("games").GetProperty("x2").EnumerateArray(), row => !row.GetProperty("valid_event_id").GetBoolean());
        Assert.Equal(new[] { "Ice de Voux", "Iwan de Voux" }, root.GetProperty("games").GetProperty("x3").EnumerateArray()
            .Where(row => row.GetProperty("event_id").GetInt32() == 0x29).Select(row => row.GetProperty("name").GetString()));
        Assert.DoesNotContain(typeof(EnemyExtractorService).Assembly.GetReferencedAssemblies(), assembly => assembly.Name!.StartsWith("XSharp") || assembly.Name.StartsWith("SharpDX"));
    }

    [Fact]
    public void ApiRejectsInvalidBatchesBeforeCreatingOutput()
    {
        using var temp = new TempDirectory();
        string badRom = Path.Combine(temp.Path, "bad.sfc"), output = Path.Combine(temp.Path, "output");
        File.WriteAllBytes(badRom, new byte[0x8000]);
        var service = new EnemyExtractorService();
        Assert.Throws<ArgumentException>(() => service.Extract(new([], output)));
        Assert.Throws<ArgumentException>(() => service.Extract(new([badRom], output, [0x100])));
        Assert.Throws<ArgumentException>(() => service.Extract(new([badRom], output, InstructionLimit: 0)));
        Assert.Throws<InvalidDataException>(() => service.Extract(new([badRom], output)));
        Assert.False(Directory.Exists(output));
    }

    [Theory]
    [InlineData(0, "--help", "")]
    [InlineData(2, "", "")]
    [InlineData(1, "--unknown-option", "")]
    [InlineData(1, "--ids", "")]
    [InlineData(1, "--ids", "xyz")]
    [InlineData(1, "--ids", "FFFFFFFFFF")]
    [InlineData(1, "--instruction-limit", "99999999999999")]
    public async Task ConsoleReportsArgumentErrorsWithoutUnhandledExceptions(int expected, string option, string value)
    {
        var result = await RunConsole(new[] { option, value }.Where(item => item.Length > 0).ToArray());
        Assert.Equal(expected, result.Code);
        Assert.DoesNotContain("Unhandled exception", result.Error);
    }

    [Fact]
    public async Task ConsoleRejectsUnsupportedRomWithoutCrashingOrWritingOutput()
    {
        using var temp = new TempDirectory();
        string rom = Path.Combine(temp.Path, "unsupported.sfc"), output = Path.Combine(temp.Path, "output");
        File.WriteAllBytes(rom, new byte[0x8000]);
        var result = await RunConsole(["--rom", rom, "--output", output]);
        Assert.Equal(1, result.Code);
        Assert.Contains("Unsupported ROM revision", result.Error);
        Assert.DoesNotContain("Unhandled exception", result.Error);
        Assert.False(Directory.Exists(output));
    }

    private static async Task<(int Code, string Error)> RunConsole(string[] arguments)
    {
        var info = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        info.ArgumentList.Add(typeof(EnemyExtractorService).Assembly.Location);
        foreach (string argument in arguments)
            info.ArgumentList.Add(argument);
        using var process = Process.Start(info)!;
        Task<string> stdout = process.StandardOutput.ReadToEndAsync(), stderr = process.StandardError.ReadToEndAsync();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            await process.WaitForExitAsync(deadline.Token);
        }
        finally { if (!process.HasExited) process.Kill(entireProcessTree: true); }
        await stdout;
        return (process.ExitCode, await stderr);
    }

    private sealed class TempDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "XSharp-Extractor-Test-" + Guid.NewGuid().ToString("N"));
        public TempDirectory() => Directory.CreateDirectory(Path);
        public void Dispose()
        {
            Directory.Delete(Path, true);
        }
    }
}
