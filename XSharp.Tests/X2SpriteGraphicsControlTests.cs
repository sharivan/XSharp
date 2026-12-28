using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteGraphicsControlTests
{
    [SourceRomFact]
    public void EveryNativePlayerGraphicsUpdateQueuesExactlyTheCapturedTransfers()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        VerifyCapturedTransfers(rom.AsSpan(5 * 0x8000, 0x8000));
    }

    [Fact]
    public void CompiledPlayerMetadataReproducesTheCompleteTransferCaptureWithoutARomFile()
    {
        VerifyCapturedTransfers(X2PlayerGraphicsData.Bank05);
    }

    [SourceRomFact]
    public void All112CompiledPlayerFrameDescriptorsMatchTheirOriginalTransfers()
    {
        var rom = X2PlayerAnimationClockTests.ReadRom();
        var original = new X2SpriteGraphicsControl();
        var compiled = new X2SpriteGraphicsControl();
        for (int frame = 0; frame < 112; frame++)
        {
            var expected = original.Step((byte) (frame | 128), true, 0x12, 0x9609, 0x1234, rom.AsSpan(5 * 0x8000, 0x8000));
            var actual = compiled.Step((byte) (frame | 128), true, 0x12, 0x9609, 0x1234, X2PlayerGraphicsData.Bank05);
            Assert.Equal(expected.FrameFlags, actual.FrameFlags);
            Assert.Equal(expected.Transfers, actual.Transfers);
        }
    }

    [SourceRomFact]
    public void BothArmPagesAndEveryAirborneImageUseTheNativeTransfers()
    {
        var original = X2PlayerAnimationClockTests.ReadRom().AsSpan(5 * 0x8000, 0x8000);
        foreach (byte page in new byte[] { 8, 12 })
        {
            for (byte frame = 0; frame <= 4; frame++)
            {
                byte flags = (byte)(frame | 128);
                var expected = new X2SpriteGraphicsControl().Step(flags, true, page, 0x9C58, 0x1234, original);
                var actual = new X2SpriteGraphicsControl().Step(flags, true, page, 0x9C58, 0x1234, X2PlayerGraphicsData.Bank05);
                Assert.Equal(expected.FrameFlags, actual.FrameFlags);
                Assert.Equal(expected.Transfers, actual.Transfers);
            }
        }
    }

    private static void VerifyCapturedTransfers(ReadOnlySpan<byte> bank)
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        string text = File.ReadAllText(Path.Combine(directory, "player-graphics-transfers-gap.csv")).Replace("\r\n", "\n");
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-player-graphics-source.json")));
        Assert.Equal(metadata.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))));
        var rows = text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(line => line.Split(',')).ToArray();
        var control = new X2SpriteGraphicsControl();
        control.Reset(byte.Parse(rows[0][2]));
        int transfers = 0, bytes = 0;
        foreach (var row in rows)
        {
            Assert.Equal(byte.Parse(row[2]), control.CachedFrame);
            var update = control.Step(byte.Parse(row[1]), row[3] != "0", byte.Parse(row[4]), ushort.Parse(row[5]), ushort.Parse(row[6]), bank);
            Assert.Equal(byte.Parse(row[7]), update.FrameFlags);
            string actual = string.Join(';', update.Transfers.Select(transfer => $"{transfer.VramIncrement}:{transfer.DestinationWord}:{transfer.SourceAddress}:{transfer.ByteCount}"));
            Assert.True(row[9] == actual, $"Native graphics request frame {row[0]}: expected {row[9]}, got {actual}.");
            transfers += update.Transfers.Count;
            bytes += update.Transfers.Sum(transfer => transfer.ByteCount);
        }
        Assert.Equal(metadata.RootElement.GetProperty("logic_updates").GetInt32(), rows.Length);
        Assert.Equal(metadata.RootElement.GetProperty("transfers").GetInt32(), transfers);
        Assert.Equal(metadata.RootElement.GetProperty("transfer_bytes").GetInt32(), bytes);
    }
    [Fact]
    public void RepeatedFrameKeepsItsPendingBitAndDoesNotReadGraphicsMetadata()
    {
        var control = new X2SpriteGraphicsControl();
        control.Reset(56);
        var result = control.Step(184, false, 0, 0, 0, []);
        Assert.Equal(184, result.FrameFlags);
        Assert.Empty(result.Transfers);
        Assert.Equal(56, control.CachedFrame);
    }
    [Fact]
    public void FrameWithoutPendingGraphicsBitOnlyUpdatesTheCache()
    {
        var control = new X2SpriteGraphicsControl();
        var result = control.Step(7, true, 0, 0, 0, []);
        Assert.Equal(7, result.FrameFlags);
        Assert.Empty(result.Transfers);
        Assert.Equal(7, control.CachedFrame);
    }
    [Fact]
    public void TransferUsesItsDeclaredBankAndRetainsNativeSixteenBitOffsets()
    {
        byte[] bank = new byte[0x8000];
        bank[0] = 4;
        byte[] descriptor = [1, 0x34, 0x12, 0x2E, 0, 0xE0];
        descriptor.CopyTo(bank, 4);
        var control = new X2SpriteGraphicsControl();
        var update = control.Step(128, true, 3, 0x8000, 0xFF00, bank);
        Assert.Equal(0, update.FrameFlags);
        Assert.Equal(new X2SpriteTileTransfer(128, 0x6030, 0x2E1134, 16), Assert.Single(update.Transfers));
        Assert.Empty(control.Step(128, false, 3, 0x8000, 0xFF00, bank).Transfers);
    }
    [Fact]
    public void EmptyFrameConsumesThePendingBitWithoutQueuingATransfer()
    {
        byte[] bank = new byte[0x8000];
        bank[0] = 4;
        var result = new X2SpriteGraphicsControl().Step(128, true, 0, 0x8000, 0, bank);
        Assert.Equal(0, result.FrameFlags);
        Assert.Empty(result.Transfers);
    }
    [Fact]
    public void CacheRestorationDoesNotRepeatAnAlreadyQueuedFrame()
    {
        var control = new X2SpriteGraphicsControl();
        control.Reset(56);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(control);
        stream.Position = 0;
        var restored = (X2SpriteGraphicsControl) serializer.ReadObject();
        Assert.Equal(56, restored.CachedFrame);
        Assert.Empty(restored.Step(184, false, 0, 0, 0, []).Transfers);
    }
    [Fact]
    public void MalformedMetadataDoesNotCommitTheCache()
    {
        var control = new X2SpriteGraphicsControl();
        control.Reset(5);
        Assert.Throws<ArgumentException>(() => control.Step(128, false, 0, 0x8000, 0, []));
        byte[] bank = new byte[0x8000];
        bank[0] = 255;
        bank[1] = 127;
        bank[^1] = 1;
        Assert.Throws<InvalidDataException>(() => control.Step(128, false, 0, 0x8000, 0, bank));
        Assert.Equal(5, control.CachedFrame);
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM to check original graphics requests.";
        }
    }
}
