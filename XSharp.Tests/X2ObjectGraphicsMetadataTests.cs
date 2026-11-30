using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ObjectGraphicsMetadataTests
{
    [Fact]
    public void StageTablesNeedNotFollowStageNumberOrderAndListsCanBeEmpty()
    {
        byte[] bank = new byte[0x8000];
        WriteWord(bank, 0xB2D4, 6);
        WriteWord(bank, 0xB2D6, 12);
        WriteWord(bank, 0xB2D8, 8);
        WriteWord(bank, 0xB2DA, 14); // Stage 0: one list.
        WriteWord(bank, 0xB2DC, 15);
        WriteWord(bank, 0xB2DE, 15); // Stage 2: two aliases.
        WriteWord(bank, 0xB2E0, 14); // Stage 1: one list.
        bank[0xB2E2 - 0x8000] = 255;
        byte[] list = [25, 0x34, 0x12, 0x78, 0x56, 0x40, 255];
        list.CopyTo(bank, 0xB2E3 - 0x8000);
        Assert.Equal(3, X2ObjectGraphicsMetadata.GetStageCount(bank));
        Assert.Equal(1, X2ObjectGraphicsMetadata.GetLoadSetCount(bank, 0));
        Assert.Equal(1, X2ObjectGraphicsMetadata.GetLoadSetCount(bank, 1));
        Assert.Equal(2, X2ObjectGraphicsMetadata.GetLoadSetCount(bank, 2));
        Assert.Empty(X2ObjectGraphicsMetadata.ReadLoadSet(bank, 0, 0));
        Assert.Equal(new X2ObjectGraphicsLoad(25, 0x1234, 0x5678, 0x40),
            Assert.Single(X2ObjectGraphicsMetadata.ReadLoadSet(bank, 2, 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ObjectGraphicsMetadata.ReadLoadSet(bank, 2, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ObjectGraphicsMetadata.GetLoadSetCount(bank, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ObjectGraphicsMetadata.GetLoadSetCount(bank, 3));
    }

    [Fact]
    public void Bank06ResourcePointersAndBank2ATransferScriptsAreSeparate()
    {
        byte[] bank06 = new byte[0x8000], bank2A = new byte[0x8000];
        int resource = 25, pointer = 0xFA01 + resource * 5;
        WriteWord(bank06, pointer, 0xC7C9);
        bank06[pointer + 2 - 0x8000] = 0x1D;
        WriteWord(bank06, pointer + 3, 0x160);
        Assert.Equal(new X2CompressedGraphicsResource(0x1DC7C9, 352), X2ObjectGraphicsMetadata.ReadResource(bank06, 25));
        Assert.Throws<InvalidDataException>(() => X2ObjectGraphicsMetadata.ReadResource(bank2A, 25));
        WriteWord(bank2A, 0xFB02 + resource * 2, 0x100);
        byte[] script = [64, 96, 255, 22, 224];
        script.CopyTo(bank2A, 0xFC02 - 0x8000);
        Assert.Equal(script, X2ObjectGraphicsMetadata.ReadTransferScript(bank2A, 25));
        bank2A[0xFC02 - 0x8000] = 0;
        Assert.Equal(new byte[] { 0 }, X2ObjectGraphicsMetadata.ReadTransferScript(bank2A, 25));
    }

    [Fact]
    public void OutOfBankPointersAndMalformedTransferListsFailExplicitly()
    {
        byte[] bank = new byte[0x8000];
        Assert.Throws<ArgumentException>(() => X2ObjectGraphicsMetadata.GetStageCount(new byte[12]));
        Assert.Throws<InvalidDataException>(() => X2ObjectGraphicsMetadata.GetStageCount(bank));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ObjectGraphicsMetadata.ReadResource(bank, 255));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2ObjectGraphicsMetadata.ReadTransferScript(bank, 255));
        WriteWord(bank, 0xFB02, 0x4FD);
        bank[^1] = 64;
        Assert.Throws<InvalidDataException>(() => X2ObjectGraphicsMetadata.ReadTransferScript(bank, 0));
        WriteWord(bank, 0xFB02, 0x100);
        bank[0xFC02 - 0x8000] = 255;
        Assert.Throws<InvalidDataException>(() => X2ObjectGraphicsMetadata.ReadTransferScript(bank, 0));
        WriteWord(bank, 0xB2D4, 2);
        WriteWord(bank, 0xB2D6, 0xFFFF);
        Assert.Throws<InvalidDataException>(() => X2ObjectGraphicsMetadata.ReadLoadSet(bank, 0, 0));
    }

    [SourceRomFact]
    public void OriginalStageBoundsListsAndSevenResourceScriptsMatchThePinnedSource()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        var bank2A = rom.AsSpan(0x2A * 0x8000, 0x8000);
        var bank06 = rom.AsSpan(6 * 0x8000, 0x8000);
        Assert.Equal(15, X2ObjectGraphicsMetadata.GetStageCount(bank2A));
        int[] counts = [13, 19, 12, 14, 9, 17, 12, 14, 12, 10, 8, 11, 10, 8, 1];
        for (int stage = 0; stage < counts.Length; stage++)
        {
            Assert.Equal(counts[stage], X2ObjectGraphicsMetadata.GetLoadSetCount(bank2A, stage));
            for (int set = 0; set < counts[stage]; set++)
                X2ObjectGraphicsMetadata.ReadLoadSet(bank2A, stage, set);
        }
        Assert.Equal(new X2ObjectGraphicsLoad[]
        {
            new(21, 0x1000, 0x36, 0x40), new(60, 0x1600, 0xA6, 0x50), new(45, 0x1800, 0x8C, 0x60)
        }, X2ObjectGraphicsMetadata.ReadLoadSet(bank2A, 2, 5));
        Assert.Equal(new X2ObjectGraphicsLoad[]
        {
            new(25, 0x1000, 0x34, 0x40), new(3, 0x1600, 0xA, 0x50),
            new(59, 0x1900, 0x15E, 0x60), new(87, 0x1C00, 0xF4, 0x70)
        }, X2ObjectGraphicsMetadata.ReadLoadSet(bank2A, 2, 6));
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "x2-object-graphics-source.json")));
        foreach (var resource in source.RootElement.GetProperty("resources").EnumerateArray())
        {
            byte id = resource.GetProperty("resource").GetByte();
            Assert.Equal(new X2CompressedGraphicsResource(resource.GetProperty("source_address").GetInt32(),
                resource.GetProperty("output_size").GetUInt16()), X2ObjectGraphicsMetadata.ReadResource(bank06, id));
            Assert.Equal(Convert.FromHexString(resource.GetProperty("transfer_script").GetString()!),
                X2ObjectGraphicsMetadata.ReadTransferScript(bank2A, id));
        }
    }

    private static void WriteWord(byte[] bank, int address, int value)
    {
        bank[address - 0x8000] = (byte) value;
        bank[address + 1 - 0x8000] = (byte) (value >> 8);
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned X2 USA ROM to check object graphics metadata.";
        }
    }
}
