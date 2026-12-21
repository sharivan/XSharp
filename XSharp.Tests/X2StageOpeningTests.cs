using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StageOpeningTests
{
    private static byte[] Transfer()
    {
        var ram = new byte[8192];
        ram[0x1FAD] = 1;
        ram[0] = 0x53;
        ram[2] = 0xF9;
        ram[0x12] = 11;
        Convert.FromHexString("02040200").CopyTo(ram, 0xD0);
        Convert.FromHexString("0300D78138013F01").CopyTo(ram, 0x30);
        Convert.FromHexString("7C488E0045FF65EE83099784297484123D96").CopyTo(ram, 0x12C);
        return ram;
    }

    [Fact]
    public void IncompleteOrUnrelatedTransfersDoNotStartThePlayer()
    {
        var ram = Transfer();
        Assert.Equal(188, X2StageOpening.ReadRemaining(ram));
        Assert.Equal(0, X2StageOpening.ReadRemaining(ram.AsSpan(0, 1024)));
        foreach (int offset in new[] { 0, 2, 0x12, 0x30, 0x34, 0xB4, 0xD0, 0xD1, 0xD2, 0xD3, 0x12C,
            0x12E, 0x133, 0x135, 0x136, 0x138, 0x139, 0x13C, 0x9D9, 0x1CF8, 0x1F18, 0x1FAD, 0x1FAE, 0x1FB2 })
        {
            ram[offset] ^= 1;
            Assert.Equal(0, X2StageOpening.ReadRemaining(ram));
            ram[offset] ^= 1;
        }
    }

    [Theory]
    [InlineData(1, "35748B167CC365DF83009784297484123D96", 11)]
    [InlineData(9, "26009B0A6C0E65EB83009784297484123D96", 12)]
    [InlineData(16, "980A2900DE1165EB830F97842A7484123D96", 12)]
    [InlineData(17, "13364301E00065EB832797842A7484123D96", 10)]
    [InlineData(18, "133C20060000F407FFFFAABB25CA83CC3D96", 10)]
    [InlineData(19, "133C2006000051093606570865EE83003D96", 10)]
    [InlineData(22, "133C20060000CB0DBC01D12865EB83003D96", 10)]
    [InlineData(23, "133C20060000490F3E004FBA65358A004096", 10)]
    public void TransferResumesThroughBankWrapAndSongAcknowledgement(int elapsed, string stack, byte bank)
    {
        var ram = Transfer();
        ram[0x12] = bank;
        if (elapsed == 16) ram[0] = 0x5A;
        if (elapsed >= 17) { ram[0] = 0x12; ram[2] = 0xFA; }
        if (elapsed == 23) { ram[0x30] = 2; ram[0x31] = 1; }
        Convert.FromHexString(stack).CopyTo(ram, 0x12C);
        Assert.Equal(188 - elapsed, X2StageOpening.ReadRemaining(ram));
    }

    [Theory]
    [InlineData("Basic Movements", 2)]
    [InlineData("Gator Capsule", 8)]
    public void ReadyDelayIsSeparateFromTheFirstImage(string name, byte stage)
    {
        var ram = new byte[8192];
        ram[0x1FAD] = stage;
        Convert.FromHexString("02040201").CopyTo(ram, 0xD0);
        ram[0x1CF8] = 1;
        ram[0x1D02] = 10;
        Assert.Equal(164, X2StageOpening.ReadRemaining(ram));
        ram[0x1CF9] = 1;
        ram[0x1D04] = 11;
        Convert.FromHexString("02D1C71980").CopyTo(ram, 0x1D0B);
        Assert.Equal(142, X2StageOpening.ReadRemaining(ram));
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_MOVIES") is { Length: > 0 } folder)
        {
            var movie = Bk2MovieFile.Read(Path.Combine(folder, name + ".bk2")).BizHawk!;
            Assert.Equal(stage, movie.Stage);
            Assert.Equal(142, movie.ReadyFrames);
            Assert.False(movie.LoadingCheckpoint);
        }
        foreach (int offset in new[] { 0x1CF8, 0x1D02, 0x1D0B, 0x1D0C, 0x1D0E, 0x9D9 })
        {
            ram[offset] ^= 1;
            Assert.Equal(0, X2StageOpening.ReadRemaining(ram));
            ram[offset] ^= 1;
        }
    }

    [Theory]
    [InlineData("neons", "7C11C018AFE607DF15FEA33A159329247E50087DDAAD32D956E8BC913AA37D80")]
    [InlineData("burner", "7FECC7272ADEB7AC347582004A70E3391CE82F840A06449328D5CF7DEC35F80D")]
    public void MothOpeningMatchesEveryReadyInstruction(string route, string digest)
    {
        byte[]? capture = null;
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_OPENINGS") is { Length: > 0 } root)
        {
            capture = File.ReadAllBytes(Path.Combine(root, $"Moth Stage (begin with {route})", "scene-memory.bin"));
            Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(capture)));
        }
        for (int frame = 0; frame <= 188; frame++)
        {
            var task = new X2StageOpening(188 - frame);
            Assert.Equal(frame is >= 24 and < 188, task.HasReady);
            Assert.Equal(frame is >= 58 and < 188, task.Enabled);
            Assert.Equal(frame < 24 ? 0 : System.Math.Min(15, 1 + (frame - 24) / 2), task.Brightness);
            if (capture == null) continue;
            var row = capture.AsSpan(8192 * frame, 8192);
            Assert.True(188 - frame == X2StageOpening.ReadRemaining(row), $"Invalid transfer at {frame}.");
            Assert.Equal(row[0xB4], task.Brightness);
            Assert.Equal(row[0x1CF8] != 0, task.HasReady);
            Assert.Equal(row[0x1D06] != 0, task.Enabled);
            if (frame is >= 25 and < 188)
            {
                Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(row[0x1D0C..]), task.Script);
                Assert.Equal(row[0x1D0B], task.Ticks);
                Assert.Equal(row[0x1D0F] & 127, task.Image);
            }
        }
    }
}
