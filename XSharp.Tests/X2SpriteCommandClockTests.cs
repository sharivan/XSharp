using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpriteCommandClockTests
{
    [Theory]
    [InlineData(true, true, 13, 33, 140660)]
    [InlineData(false, true, 30, 33, 142026)]
    [InlineData(true, false, 13, 50, 142026)]
    public void CacheFillsAreChargedToTheirOwnPolls(bool previousResident, bool commandResident,
        int pageReads, int commandReads, int end)
    {
        var work = X2Cx4SpriteWork.Measure(X2Cx4SpriteWorkTests.Image(1), 0, 16, [new(0, 0, 0, 0)]);
        var clock = Start(100, 0);
        var result = X2SpriteCommandClock.Run(clock, work, previousResident, commandResident);
        Assert.Equal(pageReads, result.PageReads);
        Assert.Equal(commandReads, result.CommandReads);
        Assert.Equal(end, clock.MasterCycles);
        Assert.Equal(0, result.NmiCount);
    }

    [Theory]
    [InlineData(928, 2)]
    [InlineData(930, 2)]
    [InlineData(932, 1)]
    public void StatusIsSampledFourClocksBeforeTheEndOfTheRead(int horizontal, int expectedReads)
    {
        var result = X2SpriteCommandClock.Run(Start(100, horizontal),
            X2Cx4SpriteWork.Measure([], 0, 16, []), true, true);
        Assert.Equal(expectedReads, result.PageReads);
    }

    [Fact]
    public void MaskedVBlankVectorsAfterRestoreAndRtlWithoutAcknowledgingTheOldPost()
    {
        var clock = Start(224, 0);
        var result = X2SpriteCommandClock.Run(clock, X2Cx4SpriteWork.Measure([], 0, 16, []), true, true);
        Assert.Equal(305754, result.Masked);
        Assert.Equal(308386, result.Restored);
        Assert.Equal(1, result.NmiCount);
        Assert.Equal(result.Restored + 44 + 62 + 32, result.LastNmiEntry);
        Assert.Equal(308524, result.LastNmiEntry); // Line 226, H=260.

        // $26A2 keeps automatic reads enabled. The line 225 poll starts at
        // 307200 and HVBJOY bit zero clears at 311424, even with NMI masked.
        // The $2596 strobes at 311380 and 311446 bracket that transition.
        // 2380 handler clocks + 22 retries of 66 + three refreshes + 52 for RTI.
        Assert.Equal(312528, clock.MasterCycles);
        Assert.Equal(229, clock.Scanline);
        Assert.Equal(172, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void AnAlreadySampledNmiVectorsAfterTheMaskWriteAndKeepsItsOriginalWriteTime()
    {
        var clock = Start(224, 1160);
        var result = X2SpriteCommandClock.Run(clock, X2Cx4SpriteWork.Measure([], 0, 16, []), true, true);
        Assert.Equal(225 * 1364 + 14, result.Masked);
        Assert.Equal(1, result.NmiCount);
        Assert.Equal(result.Masked + 62 + 32, result.LastNmiEntry);
        Assert.True(result.PageSelected > result.LastNmiEntry);
    }

    [Fact]
    public void AmbiguousDeviceRetirementIsNotRoundedIntoAChosenScanline()
    {
        var work = X2Cx4SpriteWork.Measure([], 0, 15, []);
        Assert.Equal(1266, work.DeviceCycles);
        // H=0 was only ambiguous with the two independent +/-6-clock
        // bounds. The actual steps debit 1364 + 0 - 2 clocks here.
        var resolved = Start(100, 0);
        Assert.Equal(16, X2SpriteCommandClock.Run(resolved, work, true, true).CommandReads);
        Assert.Equal(139294, resolved.MasterCycles);

        // H=74 crosses the first line in the branch idle with four clocks
        // left. 1364 + 0 - 4 yields either 1266 or 1267 device clocks.
        var unknown = Start(100, 74);
        Assert.Throws<NotSupportedException>(() => X2SpriteCommandClock.Run(unknown, work, true, true));
        Assert.Equal(130, unknown.HorizontalMasterCycles);
        Assert.Equal(101, unknown.Scanline);
    }

    [Theory]
    [InlineData(0, true, 137898, 33, 140660)]   // 2728 + 2 - 2
    [InlineData(22, true, 137920, 33, 140682)]  // 2728 + 4 - 0
    [InlineData(24, true, 137922, 50, 142050)]  // 2728 + 0 - 2
    [InlineData(26, true, 137924, 33, 140686)]  // 2728 + 2 - 0
    [InlineData(0, false, 139264, 33, 142026)]  // A cache miss shifts the first poll.
    public void TheRetirementLineDependsOnTheStepsAtBothEndsOfThePollingInterval(
        int horizontal, bool previousResident, long command, int reads, long end)
    {
        var work = X2Cx4SpriteWork.Measure(X2Cx4SpriteWorkTests.Image(4), 0, 35, new X2Cx4SpriteRecord[3]);
        Assert.Equal(2539, work.DeviceCycles);
        var clock = Start(100, horizontal);
        var result = X2SpriteCommandClock.Run(clock, work, previousResident, true);
        Assert.Equal(command, result.CommandStarted);
        Assert.Equal(reads, result.CommandReads);
        Assert.Equal(end, clock.MasterCycles);
    }

    [Fact]
    public void TheShortLineCanDelayRetirementEvenWhenTheTwoStepsMatch()
    {
        var work = X2Cx4SpriteWork.Measure(X2Cx4SpriteWorkTests.Image(4), 0, 35, new X2Cx4SpriteRecord[3]);
        var clock = new SnesNtscCpuClock(238 * 1364, 0, 238, oddField: true);
        var result = X2SpriteCommandClock.Run(clock, work, true, true);
        Assert.Equal(326130, result.CommandStarted);
        Assert.Equal(50, result.CommandReads);
        Assert.Equal(330258, clock.MasterCycles);
    }

    [SourceRomFact]
    public void NativeStageOneDirectoryReachesTheNinthColumnBeforeTheLinkedLife()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (image.Length % 0x8000 == 512) image = image[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));
        var bank = image.AsSpan(0x29 * 0x8000, 0x8000);
        var (memory, _) = X2CameraColumnInterruptTests.RisingBand();
        memory[0x1FAD] = 1;
        Assert.Equal(14344, X2CameraEventScan.Measure(576, 705, 577, 702, bank, 1, [0xFA34]));
        var pass = X2SpriteCommandClock.PrepareAfterTriggers(Start(214, 1302), memory, bank);
        Assert.Equal(216 * 1364 + 930, pass.PostMainEntry);
        Assert.Equal(307008L, pass.Work.NmiEntry);
        Assert.Equal(24476 + 3234 + 2 * 1828 + 796 + 2 * 740, pass.Work.IntrinsicMasterCycles);
        memory[0x1518] = 0;
        Assert.Throws<NotSupportedException>(() => X2SpriteCommandClock.PrepareAfterTriggers(
            Start(214, 1302), memory, image.AsSpan(0x29 * 0x8000, 0x8000)));
    }

    [SourceRomFact]
    public void TwoNativePostMainIntervalsUseOnlyTheLiveRecordMetadataAndEntryClock()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (image.Length % 0x8000 == 512)
            image = image[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));

        // $D42A registers, independently recorded before the two $7E:2680 calls.
        Check(image, [new(23, 3, 64, 445), new(96, 5, 64, 431), new(0, 56, 64, 431)],
            new(4641952254, 1154, 91, true), 13, 2864,
            new(4641971408, 4641971586, 18, 4641973078, 50, 4641977162, 0, 0),
            4641977206, 4641978550);
        Check(image, [new(0, 27, 64, 405)], new(4767381882, 774, 87), 10, 2407,
            new(4767396924, 4767397102, 6, 4767397618, 33, 4767400336, 0, 0),
            4767400380, 4767401724);
    }

    private static void Check(byte[] image, ReadOnlySpan<X2Cx4SpriteRecord> records, SnesNtscCpuClock clock,
        int parts, int deviceWork, X2SpriteCommandResult expected, long returned, long slotOne)
    {
        clock.AdvanceCpuWork(X2SpriteCommandWorkPlanner.PrepareNormal(5261, 280, 5264, 280,
            18, 18, true, records.Length - 1));
        var work = X2Cx4SpriteWork.Measure(image, 280, 16, records);
        Assert.Equal(deviceWork, work.DeviceCycles);
        Assert.Equal(parts, work.Accepted);
        Assert.Equal(parts, work.Examined);
        var result = X2SpriteCommandClock.Run(clock, work, previousResident: true, commandResident: true);
        Assert.Equal(expected, result);
        Assert.Equal(returned, clock.MasterCycles);
        clock.AdvanceCpuWork(X2SpriteCommandWorkPlanner.ReturnToSlotOneMasterCycles);
        Assert.Equal(slotOne, clock.MasterCycles);
    }

    private static SnesNtscCpuClock Start(int line, int horizontal) =>
        new(line * 1364 + horizontal, horizontal, line);

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned X2 USA ROM.";
        }
    }
}
