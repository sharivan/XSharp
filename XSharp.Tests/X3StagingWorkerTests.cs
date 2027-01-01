using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3StagingWorkerTests
{
    private static readonly byte[] NineLiterals = [0, 1, 2, 3, 4, 5, 6, 7, 8, 0, 9];

    [Fact]
    public void AnInterruptBeforeBitSuspendsBeforeConsumingTheFirstControl()
    {
        var worker = new X3StagingWorker(NineLiterals, 9);
        var clock = new SnesNtscCpuClock(scanline: 224, horizontalMasterCycles: 596);
        var result = worker.Advance(clock);
        Assert.Equal((0x8189, 0x2BA, 790L), (result.Interrupt!.Value.ResumePc,
            result.Interrupt.Value.StackPointer, result.Interrupt.Value.AcceptedAt));
        Assert.Equal(0, result.ResumeToBit);
        Assert.Equal(472, result.ResumeToDispatch);
        Assert.Equal(0, worker.ConsumedBytes);
        Assert.Equal(9, worker.RemainingBytes);
        Assert.False(worker.Retired);
        Assert.Equal(790, clock.MasterCycles);
        var resumed = worker.Advance(new());
        Assert.Null(resumed.Interrupt);
        Assert.True(worker.Retired);
        Assert.Equal(NineLiterals.Length, worker.ConsumedBytes);
        Assert.Equal(0, worker.RemainingBytes);
    }

    [Theory]
    [InlineData(510, 0x818E, 24, 3712)]
    [InlineData(522, 0x818C, 20, 3728)]
    public void TheOldBitResultSurvivesAnInterruptAtTheTestOrItsBranch(
        int h, int pc, int acceptance, int remaining)
    {
        var worker = new X3StagingWorker(NineLiterals, 9);
        var clock = new SnesNtscCpuClock(scanline: 224, horizontalMasterCycles: h);
        var result = worker.Advance(clock);
        Assert.Equal(pc, result.Interrupt!.Value.ResumePc);
        Assert.Equal(acceptance, clock.HorizontalMasterCycles);
        Assert.Equal(remaining, result.ResumeToBit);
        Assert.Equal(remaining + 472, result.ResumeToDispatch);
        Assert.Equal(9, worker.ConsumedBytes);
        Assert.Equal(1, worker.RemainingBytes);
        Assert.False(worker.Retired);
        Assert.Null(worker.Advance(new()).Interrupt);
        Assert.True(worker.Retired);
    }

    [Fact]
    public void ALastLiteralReachesRetirementWithoutInventingAnotherBit()
    {
        var worker = new X3StagingWorker(NineLiterals, 1);
        var result = worker.Advance(new(scanline: 224, horizontalMasterCycles: 510));
        Assert.True(worker.Retired);
        Assert.Equal(2, worker.ConsumedBytes);
        Assert.Equal(0x818E, result.Interrupt!.Value.ResumePc);
        Assert.Null(result.ResumeToBit);
        Assert.Null(result.ResumeToDispatch);
        Assert.Equal(732, result.ResumeToRetire);
        Assert.Throws<InvalidOperationException>(() => worker.Advance(new()));
    }

    [Fact]
    public void SourceBankCarryAndHistoryComparisonEachHaveTheirOwnCost()
    {
        byte[] input = [0x40, 0x38, 0x0C, 1];
        int Cost(int bankOffset, int check)
        {
            var worker = new X3StagingWorker(input, 4, bankOffset, check);
            var result = worker.Advance(new());
            Assert.Null(result.Interrupt);
            Assert.True(worker.Retired);
            Assert.Equal(4, worker.ConsumedBytes);
            return result.CpuMasterCycles;
        }

        int fast = Cost(0, 4);
        Assert.Equal(fast + 8, Cost(0, 0x2000));
        Assert.Equal(fast, Cost(0x7FFB, 4));
        for (int i = 0x7FFC; i <= 0x7FFF; i++)
            Assert.Equal(fast + 56, Cost(i, 4));
    }

    [Fact]
    public void MalformedInputsDoNotContinueOnAnUnknownTimingPath()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new X3StagingWorker([], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X3StagingWorker([], 1, 0x8000));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X3StagingWorker([], 0x8001));
        foreach (byte[] malformed in new byte[][] {
            [], [0], [0x80, 4, 1], [0x40, 1, 0, 1], [0x40, 1, 4, 0], [0x40, 1, 12, 1] })
            Assert.Throws<InvalidDataException>(() => new X3StagingWorker(malformed, 2).Advance(new()));
    }
    [Fact]
    public void UnreviewedRequestsAndIncompletePointersDoNotStartWork()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => X3StagingWorker.FromDirectory([], 221));
        Assert.Throws<ArgumentOutOfRangeException>(() => X3StagingWorker.FromDirectory([], 256));
        Assert.Throws<InvalidDataException>(() => X3StagingWorker.FromDirectory([], 1));
        var image = new byte[0x38000];
        Assert.Throws<InvalidDataException>(() => X3StagingWorker.FromDirectory(image, 0));
        image[0x37733] = 0x80;
        image[0x37735] = 1;
        image[0x37734] = 7;
        Assert.Throws<InvalidDataException>(() => X3StagingWorker.FromDirectory(image, 0));
        image[0x37734] = 0;
        Assert.Equal(1, X3StagingWorker.FromDirectory(image, 0).RemainingBytes);
    }

    private sealed class PrivateStagingFact : FactAttribute
    {
        public PrivateStagingFact(bool captures = false)
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Requires the private X3 USA image.";
            else if (captures && !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")))
                Skip = "Requires the private X3 capture root.";
        }
    }

    // One start counter per scheduler entry. Each interval starts at
    // $B730 for new work or $8159 for a restored stack. Predicted clocks
    // end before the vector or at the scheduler's retirement instruction.
    private readonly record struct Entry(long At, int PC, int Stack, int Horizontal, int ToBit, int ToDispatch);

    private delegate SnesNtscCpuClock AtGrant(long at, int id, bool restored);
    private delegate void AtSlice(SnesNtscCpuClock clock, X3StagingSlice slice);

    private static void Verify(byte[] image, int id, Entry[] interrupted, long last, long exit, AtSlice? resume,
        AtGrant? grant)
    {
        var worker = X3StagingWorker.FromDirectory(image, id);
        bool restored = false;
        foreach (var row in interrupted)
        {
            var clock = grant?.Invoke(row.At, id, restored) ?? SnesNtscCpuClock.FromNonInterlacedPowerOn(row.At);
            restored = true;
            var slice = worker.Advance(clock);
            Assert.True(slice.Interrupt.HasValue);
            var vector = slice.Interrupt.Value;
            Assert.Equal((row.PC, row.Stack, row.Horizontal),
                (vector.ResumePc, vector.StackPointer, clock.HorizontalMasterCycles));
            Assert.Equal(225, clock.Scanline);
            Assert.Equal(clock.MasterCycles, vector.AcceptedAt);
            Assert.Equal(row.ToBit, slice.ResumeToBit);
            Assert.Equal(row.ToDispatch, slice.ResumeToDispatch);
            Assert.False(worker.Retired);
            resume?.Invoke(clock, slice);
        }
        var final = grant?.Invoke(last, id, restored) ?? SnesNtscCpuClock.FromNonInterlacedPowerOn(last);
        var finish = worker.Advance(final);
        Assert.Null(finish.Interrupt);
        Assert.True(worker.Retired);
        var jump = SnesNtscCpuClock.FromNonInterlacedPowerOn(exit);
        jump.AdvanceCpuWork(24);
        Assert.Equal(jump.MasterCycles, final.MasterCycles);
        resume?.Invoke(final, finish);
    }

    [PrivateStagingFact]
    public void HeartTankResumesEveryOriginalStagingJob() => HeartTankJobs(null);

    private static void HeartTankJobs(AtSlice? resume, AtGrant? grant = null)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Verify(image, 0x28,
        [
            new(4_908_907_420L, 0xB77B, 0x2BE, 28, 3142, 3614),
            new(4_909_244_518L, 0xB7FD, 0x2BE, 34, 280, 752),
            new(4_909_589_628L, 0xB7AC, 0x2BC, 34, 944, 1416),
            new(4_910_016_518L, 0xB7B0, 0x2BC, 20, 728, 1200),
            new(4_910_331_578L, 0xB7AF, 0x2BC, 44, 1398, 1870),
            new(4_910_678_090L, 0xB7C1, 0x2BE, 42, 468, 940),
        ], 4_911_040_896L, 4_911_187_600L, resume, grant);
        Verify(image, 0x29,
        [
            new(4_912_828_578L, 0xB7BA, 0x2BE, 26, 578, 1050),
            new(4_913_213_746L, 0xB7C6, 0x2BC, 32, 378, 850),
        ], 4_913_530_196L, 4_913_673_570L, resume, grant);
        Verify(image, 0x08,
        [
            new(4_914_313_956L, 0xB7BD, 0x2BE, 18, 532, 1004),
            new(4_914_619_970L, 0x818E, 0x2BA, 24, 2218, 2690),
            new(4_914_986_920L, 0xB7E4, 0x2BE, 26, 3038, 3510),
        ], 4_915_321_056L, 4_915_363_748L, resume, grant);
    }

    [PrivateStagingFact]
    public void NeonsResumesEveryOriginalStagingJob() => NeonsJobs(null);

    private static void NeonsJobs(AtSlice? resume, AtGrant? grant = null)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Verify(image, 0x28,
        [
            new(4_667_086_606L, 0xB802, 0x2BE, 20, 1618, 2090),
            new(4_667_367_728L, 0xB783, 0x2BE, 14, 1386, 1858),
            new(4_667_790_538L, 0xB765, 0x2BC, 30, 2340, 2812),
            new(4_668_081_072L, 0xB806, 0x2BE, 24, 598, 1070),
            new(4_668_499_886L, 0xB793, 0x2BE, 18, 2550, 3022),
            new(4_668_866_774L, 0xB7DB, 0x2BC, 32, 118, 590),
            new(4_669_150_510L, 0xB779, 0x2BE, 32, 4164, 4636),
            new(4_669_495_598L, 0xB7AC, 0x2BC, 46, 1108, 1580),
            new(4_669_843_392L, 0x8187, 0x2BA, 26, 22, 494),
            new(4_670_218_452L, 0x818C, 0x2BA, 42, 2124, 2596),
        ], 4_670_586_730L, 4_670_658_346L, resume, grant);
        Verify(image, 0x29,
        [
            new(4_671_988_386L, 0xB798, 0x2BE, 16, 1152, 1624),
            new(4_672_317_632L, 0xB783, 0x2BE, 20, 1386, 1858),
        ], 4_672_669_560L, 4_672_804_398L, resume, grant);
        Verify(image, 0x08,
        [
            new(4_673_405_612L, 0xB7AC, 0x2BC, 46, 1436, 1908),
            new(4_673_741_692L, 0xB7C7, 0x2BC, 18, 364, 836),
        ], 4_674_126_338L, 4_674_290_516L, resume, grant);
        Verify(image, 0x36,
        [
            new(4_733_817_180L, 0xB793, 0x2BE, 12, 1238, 1710),
        ], 4_734_126_986L, 4_734_203_356L, resume, grant);
    }

    [PrivateStagingFact]
    public void ClimbResumesEveryOriginalStagingJob() => ClimbJobs(null);

    private static void ClimbJobs(AtSlice? resume, AtGrant? grant = null)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Verify(image, 0x70,
        [
            new(5_160_547_630L, 0xB7D0, 0x2BC, 14, 254, 726),
        ], 5_160_850_662L, 5_160_993_220L, resume, grant);
        Verify(image, 0x88,
        [
            new(5_161_660_300L, 0xB77B, 0x2BE, 22, 1502, 1974),
            new(5_161_918_648L, 0xB77B, 0x2BE, 16, 1912, 2384),
            new(5_162_274_614L, 0xB787, 0x2BE, 18, 1314, 1786),
        ], 5_162_621_092L, 5_162_714_364L, resume, grant);
        Verify(image, 0x89,
        [
            new(5_163_332_568L, 0xB7A7, 0x2BC, 18, 1168, 1640),
            new(5_163_689_104L, 0xB779, 0x2BE, 20, 2032, 2504),
        ], 5_164_028_738L, 5_164_202_054L, resume, grant);
    }
}
