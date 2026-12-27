using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningListWorkerTests
{
    [Fact]
    public void ACompletedWorkerMustWaitForItsRequesterAndKeepsThePartialUploadSize()
    {
        var request = new X2OpeningListRequest(7, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);
        var worker = new X2OpeningListWorker(request, 0);
        var clock = new SnesNtscCpuClock(scanline: 225);
        Assert.False(worker.Retired);
        Assert.Equal(0, worker.Admissions);
        Assert.True(worker.Advance(clock));
        Assert.True(worker.Retired);
        Assert.Equal(1, worker.Admissions);
        Assert.Equal(4, worker.ConsumedBytes);
        Assert.Equal(0, worker.RemainingBytes);
        Assert.Equal(4, worker.UploadBytes);
        Assert.Throws<InvalidOperationException>(() => worker.Advance(clock));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new X2OpeningListWorker(request with { UploadBytes = 8 }, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new X2OpeningListWorker(request with { Resource = 255 }, 0));
    }

    [Fact]
    public void CrossingDuringTheFinalCopyDiscardsThePostInsteadOfCountingAnotherPass()
    {
        var request = new X2OpeningListRequest(7, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);
        var worker = new X2OpeningListWorker(request, 0);
        // Four scanlines leave time to dispatch and reach the final copy.
        var clock = new SnesNtscCpuClock(scanline: 221);
        Assert.False(worker.Advance(clock));
        Assert.Equal(0, worker.RemainingBytes);
        Assert.Equal(1, worker.Admissions);
        Assert.False(worker.Retired);
        X2NormalNmiWorkPlanner.Run(clock, [], []);
        Assert.True(worker.Advance(clock));
        Assert.Equal(1, worker.Admissions);
        Assert.True(worker.Retired);
    }

    [Fact]
    public void TheSingleResourceReaderRejectsMultipleTransfersAndMissingTerminators()
    {
        var image = new byte[7 * 0x8000];
        int bank = 6 * 0x8000;
        image[bank + 0x7832] = 0x80;
        image[bank + 1] = 4;
        image[bank + 5] = 255;
        Assert.Throws<InvalidDataException>(() => X2OpeningListSource.Read(image, 0));
        image[bank + 4] = 0x80;
        image[bank + 5] = 1;
        Assert.Throws<InvalidDataException>(() => X2OpeningListSource.Read(image, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2OpeningListSource.Read(image, 1));
    }
}
