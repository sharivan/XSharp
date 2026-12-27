using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapCommandTests
{
    [Fact]
    public void MissingOrUnsupportedResultsLeaveTheSameAdmissionAvailableToTheHost()
    {
        var entry = FirstCommand();
        var boot = entry.Control!;
        var pad = boot.Pad;
        var start = entry.Clock.MasterCycles;

        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, [], true));
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, [0, 0, 0x40], true));
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, [0, 0, 0, 0], true));
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, [0, 0, 0], null));
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, [0, 0, 0], false));
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x89, [0, 0, 0], true));
        Assert.False(entry.TryAdvanceDiagnosticCheck(null, [], true));

        // Even a complete transcript is outside this path if another
        // physical display arrives before the scheduler can poll again.
        byte[] slow = new byte[4503];
        Array.Fill(slow, (byte) 0x40, 0, 4500);
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, slow, true));
        Assert.Equal(start, entry.Clock.MasterCycles);
        Assert.Equal(X2BootstrapStop.DiagnosticCommand, entry.Stop);
        Assert.Equal((byte) 0x5C, entry.DiagnosticClock!.PendingCommand);
        Assert.Equal(6, entry.DiagnosticClock.SecondaryOffset);
        Assert.Equal(pad, boot.Pad);
        Assert.Equal(23, boot.NmiCount);
        Assert.Equal(23, boot.PassCount);
        Assert.True(boot.DisplaySignalPending);
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);

        entry.Clock.AdvanceCpuWork(2000); // Arbitrary external return phase.
        Assert.Throws<InvalidOperationException>(() => entry.TryAdvanceDiagnosticCheck(0x5C, [0, 0, 0], true));
        entry.ResumeDiagnostic();
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.Null(entry.DiagnosticClock);
    }

    [Fact]
    public void HostSuppliedChecksUseThreePollsAndYieldEvenAfterPositiveCompletion()
    {
        var entry = FirstCommand();
        var diagnostic = entry.DiagnosticClock!;
        var boot = entry.Control!;

        // Synthetic bit-six responses. Retry once before masking, once
        // after the page write and twice after the command write.
        Assert.True(entry.TryAdvanceDiagnosticCheck(0x5C, [0x40, 0xBF, 0xFF, 0, 0x40, 0x40, 0x80], true));
        Assert.Equal(21772242, entry.Clock.MasterCycles); // 770 + 4*78 + 5866 + 658 + 1798 and seven refreshes.
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.Null(diagnostic.PendingCommand);
        Assert.Equal(8, diagnostic.SecondaryOffset);
        Assert.Equal(6, diagnostic.Check);
        Assert.Equal(Keys.RIGHT, boot.Pad.Held);
        Assert.Equal(23, boot.PassCount);
        Assert.Equal(23, boot.NmiCount);
        Assert.False(boot.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => entry.TryAdvanceDiagnosticCheck(0x5C, [0, 0, 0], true));

        entry.AdvanceField(Keys.START);
        Assert.Equal(new X2OpeningPad(Keys.START, Keys.RIGHT, Keys.START), boot.Pad);
        Assert.Equal(X2BootstrapStop.DiagnosticCommand, entry.Stop);
        Assert.Equal((byte) 0x89, diagnostic.PendingCommand);
        Assert.Equal(7, diagnostic.Check);
        Assert.Equal(24, boot.PassCount);
        Assert.Equal(24, boot.NmiCount);
        Assert.True(boot.DisplaySignalPending);
        Assert.Equal(22119950, entry.Clock.MasterCycles);
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x89, [0, 0, 0], false));
        Assert.True(entry.TryAdvanceDiagnosticCheck(0x89, [0, 0, 0], true));
        Assert.Equal(22123494, entry.Clock.MasterCycles); // 770 + 198 + 658 + 1798 and three refreshes.
        Assert.Equal(10, diagnostic.SecondaryOffset);
        Assert.Null(diagnostic.PendingCommand);

        entry.AdvanceField(Keys.JUMP);
        Assert.Equal(X2BootstrapStop.DiagnosticRegisters, entry.Stop);
        Assert.Equal(0, diagnostic.Check);
        Assert.Equal(25, boot.PassCount);
        Assert.Equal(25, boot.NmiCount);
        Assert.Equal(22477254, entry.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.False(entry.TryAdvanceDiagnosticCheck(null, [], null));
        Assert.False(entry.TryAdvanceDiagnosticCheck(null, [0], true));
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x89, [0, 0, 0], true));
        Assert.True(entry.TryAdvanceDiagnosticCheck(null, [], true));
        Assert.Equal(22482268, entry.Clock.MasterCycles); // 2398 + 658 + 1798 and four refreshes.
        Assert.Equal(12, diagnostic.SecondaryOffset);
        Assert.Equal(0, diagnostic.Completion);

        entry.AdvanceField(Keys.JUMP);
        Assert.Equal(22836916, entry.Clock.MasterCycles);
        Assert.Equal(1, diagnostic.Completion);
        Assert.Equal(12, diagnostic.SecondaryOffset);
        Assert.Equal(26, boot.PassCount);
        Assert.Equal(26, boot.NmiCount);
        Assert.False(boot.DisplaySignalPending);
        Assert.Equal(2, boot.SlotState);
        Assert.Equal(1, boot.Delay);
        Assert.Same(diagnostic, entry.DiagnosticClock);
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);

        entry.AdvanceField(Keys.LEFT);
        Assert.Equal(23193630, entry.Clock.MasterCycles); // Return at 23191570 and the first fade step.
        Assert.Equal(14, boot.Brightness);
        Assert.Equal(0, diagnostic.Completion);
        Assert.Equal(0, diagnostic.SecondaryOffset);
        Assert.Null(entry.DiagnosticClock);
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.Equal(new X2OpeningPad(Keys.LEFT, Keys.JUMP, Keys.LEFT), boot.Pad);
        Assert.Equal(27, boot.PassCount);
        Assert.Equal(27, boot.NmiCount);
        Assert.False(boot.DisplaySignalPending);
        Assert.Equal(X2BootstrapService.None, boot.Service);
        Assert.False(boot.HeaderKnown);
        Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());
    }

    [Fact]
    public void ALongReadMustLeaveEnoughTimeForTheSchedulerToEnterItsDisplayPoll()
    {
        var entry = FirstCommand();
        byte[] replies = new byte[4163];
        Array.Fill(replies, (byte) 0x40, 0, 4160);

        // The longer path would finish its yield 18 clocks before line
        // 225, inside the 82 clocks needed to reach the interruptible poll.
        Assert.False(entry.TryAdvanceDiagnosticCheck(0x5C, replies, true));
        Assert.Equal(21762558, entry.Clock.MasterCycles);
        Assert.True(entry.TryAdvanceDiagnosticCheck(0x5C, replies.AsSpan(1), true));
        Assert.Equal(22106132, entry.Clock.MasterCycles);
        entry.AdvanceField(Keys.NONE);
        Assert.Equal(X2BootstrapStop.DiagnosticCommand, entry.Stop);
        Assert.Equal((byte) 0x89, entry.DiagnosticClock!.PendingCommand);
        Assert.Equal(24, entry.Control!.NmiCount);
        Assert.Equal(24, entry.Control.PassCount);
    }

    private static X2BootstrapEntry FirstCommand()
    {
        var entry = X2BootstrapEntryTests.WithLiteralLists();
        for (int i = 0; entry.Stop == X2BootstrapStop.Field && i < 32; i++)
            entry.AdvanceField(Keys.NONE);
        entry.BeginDiagnosticReadback(secondPadBHeld: false);
        for (int i = 0; i < 48 && entry.Stop != X2BootstrapStop.DiagnosticCommand; i++)
        {
            if (entry.Stop == X2BootstrapStop.MaskedDisplay)
                entry.AdvanceMaskedDisplay();
            else
                entry.AdvanceField(Keys.RIGHT);
        }
        Assert.Equal(X2BootstrapStop.DiagnosticCommand, entry.Stop);
        Assert.Equal(21762558, entry.Clock.MasterCycles);
        return entry;
    }
}
