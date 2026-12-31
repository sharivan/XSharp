using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    [PrivateClockFact(requireBreaks: true)]
    public void MissingBodyCostsBeforeTheCleanSuffixDoNotMoveTheFirstDiscard()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var rows = Read("Frost Shield", "continuous.jsonl").TakeWhile(row => row.Sample <= 733).ToArray();
        Assert.Equal(Enumerable.Range(13, 721), rows.Select(r => r.Sample));
        var work = rows.Select(row =>
        {
            int total = FrontWork(row, image, out int residual);
            Assert.InRange(residual, 0, total);
            return (Known: total - residual, Residual: residual);
        }).ToArray();

        // The suffix covers all seventy body sweeps through the first
        // interruption. Allow future service clocks to reduce the remainder.
        Assert.InRange(work.Sum(w => w.Residual), 0, 870718);
        Assert.All(work.TakeLast(70), w => Assert.Equal(0, w.Residual));
        var origin = rows[0];
        foreach (int scale in new[] { 1, 0, 2, 4 })
        {
            var clock = FromCounter(origin.Start, origin.H, origin.V, origin.Odd);
            for (int i = 0; i < rows.Length; ++i)
            {
                // Only perturb the unpriced body work. All costs for the
                // camera, DMA, event lists and CX4 polls remain in force.
                var row = rows[i];
                if (row.Sample == 721)
                    Assert.Equal(6_944_308_092, clock.MasterCycles);
                if (row.Sample == 733)
                    Assert.Equal(6_948_586_944, clock.MasterCycles);
                int front = work[i].Known + scale * work[i].Residual;
                Assert.Equal(0, clock.AdvanceCpuWork(front).VBlankEdges);
                if (scale == 1 && row.Camera != 0)
                    Assert.Equal(row.Camera, clock.MasterCycles);
                var result = ResumeTask(row, clock, image, resident: true);
                Assert.Equal(i == rows.Length - 1, result.Task.DiscardedPost.HasValue);
                if (!result.Task.DiscardedPost.HasValue) continue;
                Assert.Equal(135, result.Command!.Value.CommandReads);
                Assert.Equal(0x038DF0, result.Task.Acknowledgement.Interrupt!.Value.ResumePc);
                Assert.Equal(20, result.Task.DiscardedPost.Value.BusyReads);
                Assert.Equal(6_949_318_244, clock.MasterCycles);
            }
        }
    }

    [PrivateClockFact]
    public void APhaseChangeCanCrossTheDiscardBoundaryInBothDirections()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var row = Read("Frost Shield", "continuous.jsonl").First(r => r.Sample == 733);
        int front = FrontWork(row, image);
        // These paired, deliberately shifted counter origins are sensitivity
        // controls. A single cutoff on the clock count misses the poll alignment.
        foreach (var (offset, held) in new[] { (-4046, false), (-4044, true), (-3688, false), (-3686, true) })
        {
            var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(6_948_586_944L + offset);
            Assert.Equal(0, clock.AdvanceCpuWork(front).VBlankEdges);
            var result = ResumeTask(row, clock, image, resident: true);
            Assert.Equal(held, result.Task.DiscardedPost.HasValue);
        }
    }
}
