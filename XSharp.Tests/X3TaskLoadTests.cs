using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;

using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TaskLoadTests
{
    private const long Edge = 225 * 1364;

    internal static byte[] Waiting()
    {
        var ram = new byte[8192];
        Convert.FromHexString("0201000038013F01").CopyTo(ram, 0x30);
        Convert.FromHexString("000130B7B502BF02").CopyTo(ram, 0x90);
        Convert.FromHexString("3600018E99").CopyTo(ram, 0x139);
        ram[0xC3] = 0xB1;
        ram[0x9CB] = ram[0x9CF] = 255;
        return ram;
    }

    [Theory]
    [InlineData(14)]
    [InlineData(20)]
    [InlineData(22)]
    [InlineData(28)]
    [InlineData(30)]
    public void TheOldZeroForcesOneMoreLoadAfterRti(int residue)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Edge);
        var ram = Waiting();
        var saved = ram.ToArray();
        var result = X3TaskReturnClock.ResumeFromPendingLoad(clock, ram, residue, new(0x4080));
        var handler = result.NormalHandler;
        Assert.Equal((0x13D, 0, 0), (result.StackPointer, result.TaskCounter, handler.VideoCounter));
        Assert.Equal(new X3Pad(0x4080, 0, 0x4080), handler.First);
        Assert.Equal((7538, 1, 544), (handler.CpuMasterCycles, handler.DmaTransfers, handler.PayloadBytes));
        var direct = SnesNtscCpuClock.FromNonInterlacedPowerOn(Edge);
        direct.AdvanceCpuWork(residue + handler.CpuMasterCycles + handler.DmaMasterCycles + 584);
        Assert.Equal(direct.MasterCycles, clock.MasterCycles);
        Assert.Equal(saved, ram);
    }

    [Theory]
    [InlineData(0x30, 3)]
    [InlineData(0x40, 1)]
    [InlineData(0x90, 3)]
    [InlineData(0xA0, 0x60)]
    [InlineData(0xF5, 1)]
    [InlineData(0x13C, 0x8B)]
    [InlineData(0x9CE, 255)]
    public void OnlyAWaitingPlayerWithAClearPostCanResume(int offset, byte value)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Edge);
        var ram = Waiting();
        ram[offset] = value;
        Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.ResumeFromPendingLoad(clock, ram, 22, default));
        Assert.Equal(Edge, clock.MasterCycles);
    }

    [Fact]
    public void TheLastCycleCannotSeeTheEdgeBeforeH6()
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Edge);
        foreach (int remaining in new[] { 0, 12, 13, 16, 18, 21, 24, 32 })
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                X3TaskReturnClock.ResumeFromPendingLoad(clock, Waiting(), remaining, default));
        Assert.Equal(Edge, clock.MasterCycles);
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeFromPendingLoad(
            SnesNtscCpuClock.FromNonInterlacedPowerOn(Edge + 2), Waiting(), 14, default));
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.ResumeFromPendingLoad(
            new(Edge, scanline: 225), Waiting(), 14, default));
    }

    private sealed class PrivateInputs : FactAttribute
    {
        public PrivateInputs()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")))
                Skip = "Requires the verified X3 recordings and memory observations.";
        }
    }

    [PrivateInputs]
    public void FourSavedLoadsPredictTheFirstPlayerVisit()
    {
        Check("Catfish Stage (heart tank)", 4_800_102_568L, 4384, 544,
            "1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62",
            "DB12B9814498B394EE71602B56E59CED531697E8B23489EF496A8FAFF85B71DE");
        Check("Catfish Stage (neons to heart tank)", 4_512_422_942L, 4376, 544,
            "19AD540E9F2F1E0BCA3E0006D7050A4F4B5A33855BC536281973AA3A42B5F636",
            "931BFD02446D98FFE459958B1D9695802CA5B7F9514EEC58163419E7AE38BE88");
        Check("Catfish Stage (climbing to body armor)", 4_972_000_128L, 8496, 1056,
            "8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB",
            "C1BBD12A24A9358A47CAF0CC04A63EB63F93CCE5D0CAEBBF18477EFAA48F5B9A");
        Check("Tornado Fang", 5_638_130_360L, 8496, 1056,
            "2DAF55675739638AC12762E83FF28794C4A9173BAA2CAB07CD8E3FAECD4157D4",
            "3CA0BBE55D844F1BCA5C9F328C78258362B48A656B5D0D848CE0784A64ED822F");
    }

    private static void Check(string title, long first, int dma, int bytes, string sceneHash, string movieHash)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        string input = Path.Combine(root, "source.bk2");
        byte[] scene = File.ReadAllBytes(Path.Combine(root, "scene-memory.bin"));
        Assert.Equal(sceneHash, Convert.ToHexString(SHA256.HashData(scene)));
        Assert.Equal(movieHash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(input))));
        using var archive = ZipFile.OpenRead(input);
        var start = BizHawkStart.TryRead("BSNESv115+", "B226F7EC59283B05C1E276E2F433893F45027CAC",
            archive.GetEntry("Core.bin.zst")!);
        Assert.NotNull(start);
        Assert.Equal(scene[..8192], start.LowRam.ToArray());
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(start.InitialMasterCycles!.Value);
        ushort joy = (ushort)X2OpeningCapture.Joy(Bk2MovieFile.Read(input)[0]);
        var result = X3TaskReturnClock.ResumeFromPendingLoad(clock, start.LowRam.Span,
            start.InitialX3Load!.Value.Clocks, new(joy));
        Assert.Equal(first, clock.MasterCycles);
        Assert.Equal((dma, bytes), (result.NormalHandler.DmaMasterCycles, result.NormalHandler.PayloadBytes));
        ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(scene.AsSpan(8192 + offset));
        Assert.Equal((scene[8192 + 0x9CB], scene[8192 + 0x9CF]), (result.TaskCounter, result.NormalHandler.VideoCounter));
        Assert.Equal(new X3Pad(Word(0xA8), Word(0xAA), Word(0xAC)), result.NormalHandler.First);
        Assert.Equal(new X3Pad(Word(0xAE), Word(0xB0), Word(0xB2)), result.NormalHandler.Second);
    }
}
