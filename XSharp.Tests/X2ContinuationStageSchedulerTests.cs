using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;
using Step = XSharp.Gameplay.X2.X2ContinuationStageStep;

namespace XSharp.Tests;

public sealed class X2ContinuationStageSchedulerTests
{
    private static SnesNtscCpuClock AdmittedGate(bool odd)
    {
        var clock = new SnesNtscCpuClock(scanline: 225, oddField: odd);
        X2OpeningWorkClock.NormalNmi(clock, [], [], fixedFills: true);
        clock.AdvanceCpuWork(X2OpeningListWorker.AdmitResume);
        return clock;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LongGateWorkPollsWithoutAnotherAdmissionAndEachListWaitsBeforeCompletion(bool odd)
    {
        var requests = new List<byte>();
        X2OpeningListRequest Tiny(byte id)
        {
            requests.Add(id);
            return new(id, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);
        }
        var pad = new X2OpeningPad().Poll(Keys.START);
        var closed = new X2StageSelectControl(new(0));
        Assert.Throws<ArgumentException>(() => new X2ContinuationStageScheduler(closed, Tiny, AdmittedGate(odd), pad, 0, 0));
        var selector = new X2StageSelectControl(new(1, WeaponMask: 0xFF));
        var scheduler = new X2ContinuationStageScheduler(selector, Tiny, AdmittedGate(odd), pad, 0, 0);
        Assert.Equal(Step.Gate, scheduler.Step);
        Assert.Equal(1, scheduler.Admissions);
        Assert.Empty(requests);
        scheduler.AdvanceField(Keys.UP, bypass: true);
        Assert.Equal(pad, scheduler.Pad);
        Assert.Equal(1, scheduler.Admissions);
        Assert.Equal(Step.Publish, scheduler.Step);
        Assert.Single(requests);

        for (int i = 1; i <= 8; i++)
        {
            scheduler.AdvanceField(Keys.RIGHT);
            Assert.Equal(Step.ListWait, scheduler.Step);
            Assert.Equal(i, requests.Count);
            Assert.Equal(i == 1 ? Keys.RIGHT : Keys.NONE, scheduler.Pad.Pressed);
            scheduler.AdvanceField(Keys.RIGHT);
            Assert.Equal(Keys.NONE, scheduler.Pad.Pressed);
            Assert.Equal(i == 8 ? Step.SetupCommand : Step.Publish, scheduler.Step);
        }
        Assert.Equal(new byte[] { 0x2E, 0x72, 0x40, 0x20, 0x44, 0x42, 0x7A, 0x80 }, requests);
        Assert.Equal(17, scheduler.Admissions);
        Assert.Equal(17, scheduler.Nmis);
        Assert.Equal(8, selector.WeaponCount);
        Assert.Equal(new X2StageWork(X2StageService.SetupCommand, 0x23), Assert.IsType<X2StageWork>(selector.PendingWork));
        Assert.Throws<InvalidOperationException>(() => scheduler.AdvanceField(Keys.NONE));
    }

    // Establish the open gate, pad history and external inventory once.
    // Every subsequent field is advanced without any observed service signal.
    [SourceCaptureFact]
    public void PredictedListAdmissionsAndWorkerStateMatchThroughTheSelectorCommand()
    {
        using var capture = X2OpeningCapture.Open("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C");
        var image = BootstrapGraphicsSource.ReadImage();
        var pad = new X2OpeningPad();
        byte[] ram = capture.Ram;
        while (capture.ReadNext())
        {
            pad = pad.Poll(capture.Input);
            if (ram[0xD0] == 2 && ram[0xD1] == 0 && ram[0xD2] == 1 && ram[0x1FD2] != 0 &&
                ram[0x30] == 2 && capture.Word(capture.Word(0x34) + 4) == 0x96D0)
                break;
        }

        Assert.Equal(7, ram[0xA3] & 7);
        var progress = X2StageProgress.Read(ram.AsSpan(X2StageProgress.Address, X2StageProgress.ByteCount));
        int initialPass = ram[0x9CB];
        int initialNmi = ram[0x9CF];
        Assert.True(capture.ReadNext());
        var scheduler = new X2ContinuationStageScheduler(progress.Selector,
            id => X2OpeningListSource.Read(image, id), AdmittedGate(false), pad.Poll(capture.Input), 0, 0);
        int waits = 0;
        while (true)
        {
            Assert.Equal((initialPass + scheduler.Admissions) & 255, ram[0x9CB]);
            Assert.Equal((initialNmi + 1 + scheduler.Nmis) & 255, ram[0x9CF]);
            Assert.Equal(scheduler.ActiveResource.HasValue ? 1 : 0, ram[0xF5]);
            if (scheduler.ActiveResource is byte resource)
                Assert.Equal(resource, ram[0x98]);
            Assert.Equal(progress.Selector.WeaponCount, ram[0x1E84]);
            Assert.Equal(progress.Selector.PreviousCursor, ram[0x1E82]);
            Assert.Equal(progress.Selector.Phase, ram[0x1E59]);
            Assert.Equal(progress.Bytes.ToArray(), ram[0x1FAD..0x1FDA]);
            if (scheduler.Step is Step.Gate or Step.SetupCommand)
                Assert.Equal(3, ram[0x30]);
            else
            {
                Assert.Equal(2, ram[0x30]);
                int pc = scheduler.Step == Step.ListWait ? 0xBCAB + 8 * waits++ : 0xAFD9;
                Assert.Equal(pc, capture.Word(capture.Word(0x34) + 4));
            }
            if (scheduler.Step == Step.SetupCommand)
                break;
            Assert.True(capture.ReadNext());
            scheduler.AdvanceField(capture.Input);
        }
        Assert.Equal(8, waits);
        Assert.Equal(new X2StageWork(X2StageService.SetupCommand, 0x1D),
            Assert.IsType<X2StageWork>(progress.Selector.PendingWork));
    }

    private sealed class SourceCaptureFactAttribute : FactAttribute
    {
        public SourceCaptureFactAttribute()
        {
            if (!BootstrapGraphicsSource.Available ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(X2OpeningCapture.Root)))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_OPENING for the gate comparison.";
        }
    }
}
