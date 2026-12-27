using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StageEntrySchedulerTests
{
    private const string Revision = "637079014421563283CDED6AEAA0604597B2E33C";
    private static SnesNtscCpuClock Edge(bool odd = false) =>
        new((225L + (odd ? 262 : 0)) * 1364, scanline: 225, oddField: odd);

    private static X2StageEntryScheduler Create(byte[] image, bool odd = false)
    {
        var selected = X2StageEntryControlTests.Select();
        var source = X2OpeningPointSourceReader.ReadStageFive(image);
        return new(selected, source, i => X2OpeningListSource.Read(image, i), Edge(odd), new RNG(), default, 0);
    }

    [Fact]
    public void MissingPointWorkOrAnUnrelatedClockIsRejectedBeforeRequestingAList()
    {
        var selected = X2StageEntryControlTests.Select();
        X2OpeningListRequest Unexpected(byte _) => throw new InvalidOperationException("Unexpected list.");
        Assert.Throws<ArgumentException>(() =>
            new X2StageEntryScheduler(selected, default, Unexpected, new(), new RNG(), default, 0));
        Assert.Throws<NotSupportedException>(() =>
            new X2StageEntryScheduler(selected, default, Unexpected, Edge(), new RNG(), default, 0));
    }

    [EntrySourceFact]
    public void TheFirstStageFivePointAndPortFramesMatchTheSuppliedRevision()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        var source = X2OpeningPointSourceReader.ReadStageFive(image).Point;
        Assert.Equal(4593688, X2OpeningLayoutWork.Estimate(source.Foreground, source.Background, 5));
        Assert.Equal(5, source.Objects.Length);
        Assert.Throws<ArgumentException>(() => new X2StageEntryScheduler(X2StageEntryControlTests.Select(),
            new(source, default, default), i => X2OpeningListSource.Read(image, i), Edge(), new RNG(), default, 0));
        Assert.Throws<NotSupportedException>(() => new X2StageEntryScheduler(X2StageEntryControlTests.Select(),
            X2OpeningPointSourceReader.ReadStageFive(image), _ => X2OpeningListSource.Read(image, 0x20),
            Edge(), new RNG(), default, 0));
        int bank = 6 * 0x8000;
        byte command = image[bank + 0x83A + 5];
        Assert.Equal(0x13, command);
        byte descriptor = image[bank + 0x77 + command];
        Assert.Equal(0x2D, descriptor);
        Assert.True(image.AsSpan(bank + 0x87 + descriptor, 7).SequenceEqual<byte>(
            [0x13, 0x4E, 0x50, 0x51, 0x55, 0x5B, 0xFF]));

        void Check(byte selector, int header, params ushort[] lengths)
        {
            // $8388..839E forms a LoROM address from the low 15 bits
            // and a bank number relative to the directory in bank $09.
            int offset = 9 * 0x8000 + selector * 3;
            int withinBank = BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(offset)) & 0x7FFF;
            int sourceBank = 9 + image[offset + 2];
            Assert.Equal(header, (sourceBank << 16) | 0x8000 | withinBank);
            int cursor = sourceBank * 0x8000 + withinBank;
            foreach (int size in lengths)
            {
                Assert.Equal(size, BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(cursor)));
                cursor += 4 + size;
            }
            Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(image.AsSpan(cursor)));
        }
        Check(0x4E, 0x0BAE81, 4, 6, 2134);
        Check(0x50, 0x0BC01F, 4, 6, 2260);
        Check(0x51, 0x0BC90E, 4, 6, 6678);
        Check(0x55, 0x0C9EAC, 4, 6, 2998);
        Check(0x5B, 0x0CB75A, 26, 982);
        Check(0x13, 0x0A8F8A, 2702);

        // Walk the US $2F:C7D1 task metadata in script order. No elapsed
        // time or captured ticks select the expected command or duration.
        var ready = X2StageOpening.BeginReady().AdvanceReady();
        while (ready.DisplayDelay > 0)
            ready = ready.AdvanceReady();
        for (int index = 0; index < 26; index++)
        {
            int at = 0x2F * 0x8000 + 0x47D1 + index * 3;
            int ticks = image[at];
            Assert.Equal(0xC7D1 + 3 * index, ready.Script);
            Assert.Equal(index == 25, (image[at + 1] & 128) != 0);
            Assert.Equal(image[at + 2], ready.Image);
            Assert.Equal(ticks, ready.Ticks);
            int consumed = index == 25 ? 1 : ticks;
            for (int i = 0; i < consumed; i++)
                ready = ready.AdvanceReady();
        }
        Assert.False(ready.HasReady);
    }

    [EntrySourceFact]
    public void AResponsiveTestReceiverCanReachSpawnWithoutAnyCapturedSceneOrElapsedCounts()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        foreach (bool odd in new[] { false, true })
        {
            var scheduler = Create(image, odd);
            Assert.Throws<InvalidOperationException>(() => scheduler.ReplyToPort(true));
            int comparisons = 0;
            for (int i = 0; i < 21000 && scheduler.Boundary != X2StageEntryBoundary.SpawnRequest; i++)
            {
                if (scheduler.Boundary == X2StageEntryBoundary.Field)
                {
                    scheduler.AdvanceField(Keys.LEFT);
                    continue;
                }
                Assert.Equal(X2StageEntryBoundary.PortComparison, scheduler.Boundary);
                if (comparisons++ == 0)
                {
                    Assert.Equal(X2PortTransferPoll.Shadow, scheduler.PortPoll);
                    Assert.Equal((byte) 0x4E, scheduler.PortSelector);
                    Assert.Throws<InvalidOperationException>(() => scheduler.AdvanceField(Keys.NONE));
                    Assert.True(scheduler.TryAdvancePort(check =>
                    {
                        Assert.Equal(0x4E, check.Selector);
                        Assert.Equal(X2PortTransferPoll.Shadow, check.Poll);
                        return new X2PortVisibility(check.SampleAt + 2);
                    }));
                    Assert.Equal(X2PortTransferPoll.Shadow, scheduler.PortPoll);
                    Assert.Equal((byte) 0x4E, scheduler.PortSelector);
                }
                // Explicit synthetic responses only. This is not a receiver latency estimate.
                scheduler.ReplyToPort(true);
            }
            Assert.Equal(X2StageEntryBoundary.SpawnRequest, scheduler.Boundary);
            Assert.Equal(4, scheduler.Submode);
            Assert.Equal(0, scheduler.Phase);
            Assert.Equal(15, scheduler.Brightness);
            Assert.Equal(18, scheduler.Health);
            Assert.Equal(264, scheduler.BackgroundY);
            Assert.Equal(264, scheduler.PreviousBackgroundY);
            Assert.Equal(2, scheduler.Palettes.Length);
            Assert.Equal(4, scheduler.Palettes[0].Routine);
            Assert.Equal(4, scheduler.Palettes[1].Routine);
            Assert.Equal(RNG.INITIAL_SEED, scheduler.PlayerListSeed);
            Assert.Equal(RNG.INITIAL_SEED, scheduler.ReadySeed);
            Assert.Equal(RNG.INITIAL_SEED, scheduler.Rng.Value);
            Assert.Equal(Keys.LEFT, scheduler.Pad.Held);
            Assert.Equal(Keys.NONE, scheduler.Pad.Pressed);
            Assert.True(scheduler.Nmis > scheduler.Admissions);
            Assert.Equal(17820 + 6 * 3 + 15, comparisons);
            Assert.Throws<InvalidOperationException>(() => scheduler.AdvanceField(Keys.NONE));
        }
    }

    [EntrySourceFact(capture: true)]
    public void SelectedUploadThroughPreloadMatchesEachFieldBeforeTheFirstPortComparison()
    {
        using var capture = X2OpeningCapture.Open("BSNESv115+", Revision);
        var scheduler = Create(BootstrapGraphicsSource.ReadImage());
        // Align the comparison at the preceding controller's published handoff.
        // Neither this observation nor any later one initializes the scheduler.
        while (capture.Frame < 2682)
            Assert.True(capture.ReadNext());
        int origin = capture.Frame;
        int initialPass = capture.Ram[0x9CB];
        while (scheduler.Boundary == X2StageEntryBoundary.Field)
        {
            Assert.True(scheduler.Nmis < 110);
            byte[] ram = capture.Ram;
            Assert.Equal(4, ram[0xD1]);
            Assert.Equal(ram[0xD2], scheduler.Submode);
            Assert.Equal(ram[0xD3], scheduler.Phase);
            Assert.Equal(capture.Frame - origin, scheduler.Nmis);
            Assert.Equal(ram[0x9CB], unchecked((byte) (initialPass + scheduler.Admissions)));
            Assert.Equal(ram[0x9CE] != 0, scheduler.BusyNmi);
            Assert.Equal(ram[0xA1] != 0, scheduler.PalettePending);
            Assert.Equal(ram[0xA3] != 0, scheduler.FixedFillsPending);
            Assert.Equal(ram[0xA4], scheduler.PendingUploads.Length * 8);
            for (int i = 0; i < scheduler.PendingUploads.Length; i++)
                Assert.Equal(capture.Word(0x503 + 8 * i), scheduler.PendingUploads[i]);
            Assert.Equal(capture.Word(0xA6), scheduler.TileQueueBytes);
            Assert.Equal(ram[0x40] != 0, scheduler.ObjectActive);
            Assert.Equal(ram[0xF5] != 0, scheduler.ActiveResource.HasValue);
            if (scheduler.ActiveResource is byte id)
                Assert.Equal(ram[0x98], id);
            Assert.Equal(ram[0x1E58] != 0, scheduler.CamerasActive);
            Assert.Equal(ram[0x1E98] != 0, scheduler.CamerasActive);
            Assert.Equal(ram[0x1FB5] != 0, scheduler.CheckpointLoaded);
            Assert.Equal(capture.Word(0x1E60), scheduler.CameraY);
            Assert.Equal(capture.Word(0x1E7C), scheduler.PreviousY);
            Assert.Equal(capture.Word(0x1EA0), scheduler.BackgroundY);
            Assert.Equal(capture.Word(0x1EBC), scheduler.PreviousBackgroundY);
            Assert.Equal(ram[0x1818] + ram[0x1838], scheduler.Palettes.Length);
            CheckPalettes(scheduler, capture);
            Assert.Equal(ram[0x09FF], scheduler.Health);
            Assert.Equal(ram[0xB4], scheduler.Brightness);
            Assert.True(capture.ReadNext());
            scheduler.AdvanceField(capture.Input);
        }

        Assert.Equal(X2StageEntryBoundary.PortComparison, scheduler.Boundary);
        Assert.Equal((byte) 0x4E, scheduler.PortSelector);
        Assert.Equal(X2PortTransferPoll.Shadow, scheduler.PortPoll);
        Assert.Equal(2763, capture.Frame);
        var point = Assert.IsType<X2StagePlayerPoint>(scheduler.PlayerPoint);
        Assert.Equal(capture.Word(0x09DD), point.X);
        Assert.Equal(capture.Word(0x09E0), point.Y);
        Assert.Equal(capture.Ram[0x0A3C], point.CollisionDelay);
        Assert.Equal(capture.Ram[0x0A41], point.Flags);
    }

    private static void CheckPalettes(X2StageEntryScheduler scheduler, X2OpeningCapture capture)
    {
        for (int i = 0; i < scheduler.Palettes.Length; i++)
        {
            int at = 0x1818 + 0x20 * i;
            var actor = scheduler.Palettes[i];
            Assert.Equal(0x33, capture.Ram[at + 10]);
            Assert.Equal(capture.Ram[at + 11], actor.Selector);
            Assert.Equal(capture.Ram[at + 1], actor.Routine);
            Assert.Equal(capture.Ram[at + 19], actor.Remaining);
            Assert.Equal(capture.Word(at + 20), actor.Instruction);
        }
    }

    [EntrySourceFact(capture: true)]
    public void ReadyRunsBothPlacedTasksAndTheHalfSpeedBackgroundOnEachAdmittedVisit()
    {
        var scheduler = Create(BootstrapGraphicsSource.ReadImage());
        // A synthetic receiver gets us to the first READY admission. The
        // comparison starts there, independently of the receiver's latency.
        for (int i = 0; !scheduler.Ready.HasReady; i++)
        {
            Assert.True(i < 21000);
            if (scheduler.Boundary == X2StageEntryBoundary.PortComparison)
                scheduler.ReplyToPort(true);
            else
                scheduler.AdvanceField(Keys.NONE);
        }
        using var capture = X2OpeningCapture.Open("BSNESv115+", Revision);
        while (capture.Frame < 2812)
            Assert.True(capture.ReadNext());
        while (true)
        {
            Assert.Equal(capture.Word(0x1E60), scheduler.CameraY);
            Assert.Equal(capture.Word(0x1EA0), scheduler.BackgroundY);
            Assert.Equal(capture.Word(0x1EBC), scheduler.PreviousBackgroundY);
            Assert.Equal(capture.Word(0xA6), scheduler.TileQueueBytes);
            if (scheduler.TileQueueBytes != 0)
                Assert.True(scheduler.PendingTiles.SequenceEqual<byte>([64, 64, 8, 8]));
            Assert.Equal(capture.Ram[0xA1], scheduler.ReadyPaletteRequests);
            Assert.Equal(capture.Ram[0xA1] != 0, scheduler.PalettePending);
            Assert.Equal(2, scheduler.Palettes.Length);
            CheckPalettes(scheduler, capture);
            if (scheduler.Boundary == X2StageEntryBoundary.SpawnRequest)
                break;
            Assert.True(capture.ReadNext());
            scheduler.AdvanceField(capture.Input);
        }
        Assert.Equal(2976, capture.Frame);
    }

    [EntrySourceFact(capture: true, image: false)]
    public void EveryReadyAdmissionAndTheSpawnRequestAgreeAfterTheExternalCommand()
    {
        var control = new X2StageEntryControl(X2StageEntryControlTests.Select());
        for (int i = 0; i < 12 && !control.PendingCommand.HasValue; i++)
            control.Advance();
        control.CompleteCommand(0x13);

        using var capture = X2OpeningCapture.Open("BSNESv115+", Revision);
        // Start an independent, post-service comparison. No receiver duration
        // or comparison outcome is reconstructed from the skipped interval.
        while (capture.Frame < 2811)
            Assert.True(capture.ReadNext());
        byte last = capture.Ram[0x9CB];
        do
        {
            control.Advance();
            Assert.True(capture.ReadNext());
            var ram = capture.Ram;
            Assert.Equal(unchecked(++last), ram[0x9CB]);
            Assert.Equal(0, ram[0x9CE]);
            Assert.Equal(ram[0xD2], control.Submode);
            Assert.Equal(ram[0xD3], control.Phase);
            Assert.Equal(ram[0xB4], control.Brightness);
            Assert.Equal(ram[0x09FF], control.Health);
            Assert.Equal(0, ram[0x09D9]);
            Assert.Equal(ram[0x1F39] != 0, control.SpawnRequested);
            Assert.Equal(ram[0x1CF8] != 0, control.Ready.HasReady);
            Assert.Equal(ram[0x1D06] != 0, control.Ready.Enabled);
            Assert.Equal(ram[0x1D04], control.Ready.DisplayDelay);
            if (control.Ready.HasReady)
            {
                Assert.Equal(10, ram[0x1D02]);
                Assert.Equal(ram[0x1D0B], control.Ready.Ticks);
                Assert.Equal(capture.Word(0x1D0C), control.Ready.Script);
                Assert.Equal(ram[0x1D0F] & 127, control.Ready.Image);
                Assert.Equal(X2StageOpening.ReadRemaining(ram), control.Ready.Remaining);
            }
        }
        while (!control.SpawnRequested);
        Assert.Equal(2976, capture.Frame);
        Assert.True(capture.ReadNext());
        Assert.Equal(2, capture.Ram[0x09D9]);
        Assert.Equal(0x22, capture.Ram[0x09DA]);
    }

    private sealed class EntrySourceFactAttribute : FactAttribute
    {
        public EntrySourceFactAttribute(bool capture = false, bool image = true)
        {
            if (image && !BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
            else if (capture && string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(X2OpeningCapture.Root)))
                Skip = "Set XSHARP_TEST_X2_OPENING to the reviewed X2 PowerOn capture.";
        }
    }
}
