using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapCaptureTests
{
    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void AssistedServiceBoundariesPreserveAllOrdinaryPassesAndPadPolls(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        byte[] ram = capture.Ram;
        // The initial residue is external. The reset clock predicts the first
        // cleared address and registration without importing either observation.
        Assert.True(capture.ReadNext());
        ushort retained = capture.Word(0x1FDE);
        var reset = new X2BootstrapReset(headerMatches: false); // Header is above the captured range.
        while (reset.Control == null)
        {
            reset.AdvanceToDisplay();
            Assert.True(capture.ReadNext());
            Assert.Equal(retained, capture.Word(0x1FDE));
            Assert.Equal(0x2000, capture.Word(0x1FF0));
            Assert.Equal(0x23C0, capture.Word(0x1FF4));
            if (reset.Control == null)
            {
                int first = reset.FirstClearedAddress;
                Assert.NotEqual(0, capture.Word(first - 2));
                Assert.Equal(-1, ram.AsSpan(first, 0x1FDE - first).IndexOfAnyExcept((byte) 0));
            }
        }
        Assert.Equal(2, capture.Frame);
        Assert.Equal(0x81D7, capture.Word(0x32));
        Assert.Equal(0x013F, capture.Word(0x36));
        var boot = reset.Control;
        X2BootstrapListClock? lists = null;
        if (BootstrapGraphicsSource.Available)
        {
            var image = BootstrapGraphicsSource.ReadImage();
            lists = new X2BootstrapListClock(reset, BootstrapGraphicsSource.ReadRequest(image, 0x0F),
                BootstrapGraphicsSource.ReadRequest(image, 0x24), validationWord: 0);
        }
        for (int sample = 2; sample <= 448; sample++)
        {
            if (sample > 2)
            {
                Assert.True(capture.ReadNext());
                // External assistance is confined to the service boundaries below.
                // While the external diagnostic holds the CPU here, normal NMIs
                // are masked. Cold transfers, in contrast, still take controller polls.
                if (boot.Service != X2BootstrapService.Diagnostic)
                {
                    if (lists is { Completed: false })
                        lists.Advance(capture.Input);
                    else if (lists is { AtDiagnostic: false })
                        lists.AdvanceSetup(capture.Input);
                    else if (boot.SlotState == 1)
                        reset.BeginFirstPass(capture.Input);
                    else
                    {
                        boot.PostNmi(capture.Input);
                        // Without a ROM the capture supplies slot-six checkpoints.
                        if (lists == null && boot.GraphicsRunning)
                            boot.YieldGraphics();
                        boot.TryRunPass();
                        if (lists == null && boot.GraphicsResource is byte id && ram[0xF5] == 0)
                            boot.CompleteGraphics(id);
                    }
                }
                switch (boot.Service)
                {
                    case X2BootstrapService.Diagnostic when ram[0x30] == 2:
                        if (capture.Word(0x013C) == 0xCE68)
                            boot.CompleteService(X2BootstrapService.Diagnostic);
                        else
                            boot.YieldDiagnostic();
                        break;
                    case X2BootstrapService.Transfer00 when capture.Word(0x013E) == 0x825F:
                    case X2BootstrapService.Transfer01 when capture.Word(0x013E) == 0x8266:
                    case X2BootstrapService.Transfer02 when capture.Word(0x013E) == 0x8273:
                    case X2BootstrapService.Selector11 when capture.Word(0x013E) == 0x82D1:
                        boot.CompleteService(boot.Service);
                        break;
                }
            }

            Assert.Equal(boot.SlotState, ram[0x30]);
            Assert.Equal(boot.Delay, ram[0x31]);
            Assert.Equal(boot.PassCount, ram[0x09CB]);
            Assert.Equal(boot.NmiCount, ram[0x09CF]);
            Assert.Equal(boot.DisplaySignalPending ? 255 : 0, ram[0x09CE]);
            Assert.Equal(0, ram[0x09CC]);
            Assert.Equal(RNG.INITIAL_SEED, capture.Word(0x09D6));
            Assert.Equal(boot.GraphicsRunning ? 3 : 0, ram[0x90]);
            Assert.Equal(boot.GraphicsRunning ? 1 : 0, capture.Word(0xF5));
            if (boot.GraphicsResource is byte resource)
            {
                Assert.Equal(resource, ram[0x98]);
                Assert.Equal(0xB25E, capture.Word(0x92));
            }
            if (lists is { AtDiagnostic: false })
            {
                Assert.Equal(lists.PalettePending ? 1 : 0, ram[0xA1]);
                Assert.Equal(lists.FixedFillMask, ram[0xA3]);
            }
            Assert.Equal(boot.UploadBytes == 0 ? 0 : 8, ram[0xA4]);
            if (boot.UploadBytes != 0)
                Assert.Equal(boot.UploadBytes, capture.Word(0x0503));

            Assert.Equal(0, ram[0x1F63]);
            Assert.Equal(Joy(boot.Pad.Held), capture.Word(0xA8));
            Assert.Equal(Joy(boot.Pad.Previous), capture.Word(0xAA));
            Assert.Equal(Joy(boot.Pad.Pressed), capture.Word(0xAC));
            Assert.Equal(boot.SkipMask, ram[0x1FAD]);
            Assert.Equal(boot.ColorMath, ram[0xCA]);
            for (int address = 0xCB; address <= 0xCD; address++)
                Assert.Equal(boot.FixedColor, ram[address]);
            if (!boot.OpeningReady)
                Assert.Equal(boot.Brightness, ram[0xB4]);
            else
            {
                // $8815 has already changed $B4 by the end of this same sample.
                Assert.Equal(448, sample);
                var opening = new X2OpeningSequenceControl();
                opening.Advance(boot.Pad);
                Assert.Equal(X2OpeningWork.ResetOpening, opening.PendingWork);
                Assert.Equal(opening.Mode, ram[0x38]);
                Assert.Equal(opening.Phase, ram[0x39]);
                Assert.Equal(opening.Scene, ram[0x3A]);
                Assert.Equal(opening.Brightness, ram[0xB4]);
            }
        }
        Assert.True(boot.OpeningReady);
    }

    private static int Joy(Keys keys) =>
        (keys.HasJump() ? 0x8000 : 0) | (keys.HasShot() ? 0x4000 : 0) |
        (keys.HasSelect() ? 0x2000 : 0) | (keys.HasStart() ? 0x1000 : 0) |
        (keys.HasUp() ? 0x800 : 0) | (keys.HasDown() ? 0x400 : 0) |
        (keys.HasLeft() ? 0x200 : 0) | (keys.HasRight() ? 0x100 : 0) |
        (keys.HasDash() ? 0x80 : 0) | (keys.HasWeapon() ? 0x40 : 0) |
        (keys.HasLeftWeaponSwitch() ? 0x20 : 0) | (keys.HasRightWeaponSwitch() ? 0x10 : 0);
}
