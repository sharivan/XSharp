using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PowerOnStageInputTests
{
    // These are the ordinary X2 bindings used by the existing admission tests.
    // The observation records end before the high-memory button table.
    private readonly record struct MappedPad(ushort Held, ushort Previous, ushort Pressed)
    {
        public MappedPad Observe(Keys input, int nmi, int pass, int logic)
        {
            if (nmi is < 0 or > 1 || pass != logic || logic is < 0 or > 1 || logic > nmi)
                throw new InvalidDataException("Expected an ordinary X2 polling and player admission interval.");
            if (logic == 0)
                return this;
            var mapped = X2NormalPlayerAdmission.Decode((ushort)X2OpeningCapture.Joy(input),
                Held, 0, [0x40, 0x80, 0x20, 8, 4, 1]);
            return new(mapped.Held, Held, mapped.Pressed);
        }
    }

    [Fact]
    public void PortPollsWithoutPlayerAdmissionsDoNotChangeTheMappedHistory()
    {
        var right = new MappedPad().Observe(Keys.RIGHT, 1, 1, 1);
        Assert.Equal(new MappedPad(0x100, 0, 0x100), right);
        var stalled = right.Observe(Keys.JUMP, 1, 0, 0).Observe(Keys.NONE, 0, 0, 0);
        Assert.Equal(right, stalled);
        var resumed = stalled.Observe(Keys.RIGHT | Keys.DASH, 1, 1, 1);
        Assert.Equal(new MappedPad(0x180, 0x100, 0x80), resumed);
        Assert.Throws<InvalidDataException>(() => right.Observe(Keys.NONE, 0, 1, 1));
        Assert.Throws<InvalidDataException>(() => right.Observe(Keys.NONE, 1, 1, 0));
        Assert.Throws<InvalidDataException>(() => right.Observe(Keys.NONE, 2, 0, 0));
    }

    // $08:C43E runs after the pad mapper, before the weapon pass updates
    // the selection, active count or override observed at the next boundary.
    private static bool HasChainRequest(byte[] ram) =>
        ram[0xA0B] == 0x0C && ram[0xA0D] != 0 && ram[0x1F35] != 0;

    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData(X2OpeningCapture.PowerOnMovieSha256)]
    public void FirstOrdinaryPlayerInputsFollowReadyReleaseOnTheOriginalSession(string movieSha256)
    {
        using var capture = X2OpeningCapture.OpenPowerOn(movieSha256);
        int terminal = -1, request = -1, first = -1, limit = -1;
        int visits = 0, holds = 0, masked = 0, physicalEdges = 0, extra = 0, extraVisits = 0;
        int firstEdge = -1, firstExtra = -1, chainRequests = 0, effectivePressed = 0;
        bool chain = false;
        var pad = new MappedPad();
        byte nmi = 0, pass = 0, logic = 0;

        // Observe the existing session from its origin. Title tasks can both
        // occupy the player slot and increment $09CC before gameplay starts.
        foreach (var frame in X2PowerOnInputDiagnostic.Read(capture.Movie))
        {
            Assert.True(capture.ReadNext());
            Assert.Equal(capture.Frame, frame.Frame);
            var ram = capture.Ram;
            if (terminal < 0)
            {
                if (X2StageOpening.ReadRemaining(ram) == 1)
                    terminal = frame.Frame;
                continue;
            }

            // $98D2 requests the player. $98D6 is a later admission.
            if ((ram[0x1F32] & 0x80) != 0)
            {
                limit = frame.Frame;
                break;
            }
            Assert.True(ram.AsSpan(0xD0, 4).SequenceEqual<byte>([2, 4, 4, 0]));
            Assert.Equal(0, ram[0x1F24] | ram[0x1F37]);
            Assert.Equal(1, ram[0x1F39]);
            if (request < 0)
            {
                request = frame.Frame;
                chain = HasChainRequest(ram);
                Assert.Equal(0, ram[0x1CF8] | ram[0x9D9]);
                Assert.Equal(0, capture.Word(0xA0E) | capture.Word(0xA10) | capture.Word(0xA12));
                (nmi, pass, logic) = (ram[0x9CF], ram[0x9CB], ram[0x9CC]);
                continue;
            }

            Assert.Equal(2, ram[0x9D9]);
            int poll = (ram[0x9CF] - nmi) & 255;
            int admitted = (ram[0x9CC] - logic) & 255;
            pad = pad.Observe(frame.Input!.Value, poll, (ram[0x9CB] - pass) & 255, admitted);
            (nmi, pass, logic) = (ram[0x9CF], ram[0x9CB], ram[0x9CC]);
            if (first < 0)
            {
                first = frame.Frame;
                Assert.Equal(1, admitted);
                Assert.Equal(0x22, ram[0x9DA]);
            }
            visits += admitted;
            holds += 1 - admitted;
            masked += 1 - poll;
            Assert.Equal(pad.Held, capture.Word(0xA0E));
            Assert.Equal(pad.Previous, capture.Word(0xA10));
            if (admitted != 0)
            {
                if (pad.Pressed != 0)
                {
                    physicalEdges++;
                    if (firstEdge < 0)
                    {
                        firstEdge = frame.Frame;
                        Assert.Equal(0x100, pad.Pressed);
                    }
                }

                // $08:C44F sets bit 14 in the player's pressed word. Use
                // prior owner observations only for this post-dispatch check.
                // The extra bit never enters the physical input history.
                effectivePressed = pad.Pressed | (chain ? 0x4000 : 0);
                if (chain)
                    chainRequests++;
            }
            Assert.Equal(effectivePressed, capture.Word(0xA12));
            if (effectivePressed != pad.Pressed)
            {
                if (firstExtra < 0)
                    firstExtra = frame.Frame;
                extra++;
                extraVisits += admitted;
            }
            chain = HasChainRequest(ram);
        }

        Assert.Equal((2975, 2976, 2977, 3006, 6032), (terminal, request, first, firstEdge, limit));
        Assert.Equal((3034, 21, 3, 119), (visits, holds, masked, physicalEdges));
        Assert.Equal((4926, 170, 186, 168), (firstExtra, chainRequests, extra, extraVisits));
    }
}
