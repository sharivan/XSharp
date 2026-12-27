using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapControlTests
{
    [Fact]
    public void InitialTaskWaitsForBothAWorkerAndASubsequentOrdinaryPass()
    {
        var boot = new X2BootstrapControl(headerMatches: true);
        Assert.Equal(1, boot.SlotState);
        Assert.Equal(1, boot.Delay);
        Assert.Equal(0x80, boot.Brightness);
        Assert.False(boot.TryRunPass());
        Assert.Throws<InvalidOperationException>(() => boot.CompleteGraphics(15));
        Assert.Throws<InvalidOperationException>(() => boot.YieldDiagnostic());
        Assert.Throws<InvalidOperationException>(() => boot.CompleteService(X2BootstrapService.None));

        Tick(boot);
        Assert.Equal(2, boot.SlotState);
        Assert.Equal(1, boot.Delay);
        Assert.Equal((byte) 15, boot.GraphicsResource);
        Assert.True(boot.GraphicsRunning);
        Assert.Throws<InvalidOperationException>(() => boot.YieldGraphics());
        Assert.Throws<InvalidOperationException>(() => boot.CompleteGraphics(36));
        boot.PostNmi(Keys.START);
        Assert.False(boot.TryRunPass());
        Assert.Equal(1, boot.PassCount);
        boot.YieldGraphics();
        Assert.True(boot.TryRunPass());
        Assert.Equal(2, boot.PassCount);
        Assert.True(boot.GraphicsRunning);
        Assert.Equal(0, boot.UploadBytes);
        boot.CompleteGraphics(15);
        Assert.False(boot.TryRunPass());
        Assert.Null(boot.GraphicsResource);
        Assert.Equal(0, boot.UploadBytes);

        Tick(boot);
        Assert.Equal(0xA00, boot.UploadBytes);
        Tick(boot);
        Assert.Equal(0, boot.UploadBytes);
        Assert.Equal((byte) 36, boot.GraphicsResource);
        // $8125 consumes even a late post after the final checkpoint.
        boot.PostNmi(Keys.DOWN);
        boot.CompleteGraphics(36);
        Assert.False(boot.TryRunPass());
        Assert.Equal(Keys.DOWN, boot.Pad.Held);
        Tick(boot);
        Assert.Equal(0x480, boot.UploadBytes);
        Assert.Equal(0x80, boot.Brightness);
        Tick(boot);
        Assert.Equal(0, boot.Brightness);
        Tick(boot);
        Assert.Equal(0, boot.Brightness);
        for (int i = 1; i <= 8; i++)
        {
            Tick(boot);
            Assert.Equal(System.Math.Min(2 * i, 15), boot.Brightness);
            Assert.Equal(X2BootstrapService.None, boot.Service);
        }
        Tick(boot);
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
        Assert.Equal(3, boot.SlotState);
        Assert.Equal(0, boot.Delay);
        Assert.True(boot.DisplaySignalPending);
        boot.YieldDiagnostic();
        Assert.False(boot.DisplaySignalPending);
        Assert.Equal(1, boot.Delay);
        Assert.False(boot.TryRunPass());
        Tick(boot);
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
    }

    [Fact]
    public void InterruptsReplaceThePadButCannotReenterAWaitingCall()
    {
        var boot = AtColdTransfer();
        byte previousPass = boot.PassCount;
        byte previousInterrupt = boot.NmiCount;
        Assert.Throws<InvalidOperationException>(() => boot.CompleteService(X2BootstrapService.Selector11));
        for (int i = 0; i < 260; i++)
        {
            boot.PostNmi(Keys.START);
            Assert.False(boot.TryRunPass());
            Assert.Equal(previousPass, boot.PassCount);
            Assert.Equal(Keys.START, boot.Pad.Held);
            Assert.Equal(i == 0 ? Keys.START : Keys.NONE, boot.Pad.Pressed);
        }
        Assert.Equal((previousInterrupt + 260) & 255, boot.NmiCount);
        Assert.True(boot.DisplaySignalPending);
        Assert.Equal(0, boot.ColdMarker);
        boot.CompleteService(X2BootstrapService.Transfer00);
        Assert.Equal(1, boot.ColdMarker);
        Assert.Equal(X2BootstrapService.Transfer01, boot.Service);
        Assert.True(boot.DisplaySignalPending);
        boot.CompleteService(X2BootstrapService.Transfer01);
        Assert.Equal(X2BootstrapService.Transfer02, boot.Service);
        boot.CompleteService(X2BootstrapService.Transfer02);
        Assert.False(boot.DisplaySignalPending);
        Assert.Equal(14, boot.Brightness);
        Assert.Equal(2, boot.Delay);
        Assert.False(boot.TryRunPass());
        Assert.Equal(previousPass, boot.PassCount);
        Tick(boot);
        Assert.Equal(1, boot.Delay);
        Assert.Equal(14, boot.Brightness);
        Assert.Equal(Keys.START, boot.Pad.Previous);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SecondMarkerReadCanSuppressAllThreeRequestsAndHeaderMismatchAddsThirtyVisits(bool headerMatches)
    {
        var boot = AtDiagnostic(headerMatches);
        boot.CompleteService(X2BootstrapService.Diagnostic);
        Assert.Equal(14, boot.Brightness);
        Repeat(boot, 15);
        Assert.Equal(0x80, boot.Brightness);
        Repeat(boot, 5); // Refresh and extra wait, twice.
        Assert.Equal(2, boot.Brightness); // $80 + one + carry, with forced blank masked off.
        Repeat(boot, 28);
        Assert.Equal(120, boot.Delay);
        boot.ColdMarker = 0x80;
        Repeat(boot, 120, Keys.START);
        Assert.Equal(X2BootstrapService.None, boot.Service);
        Assert.Equal(14, boot.Brightness);
        Assert.Equal(0, boot.SkipMask);
        Repeat(boot, 30);
        Assert.Equal(0x80, boot.Brightness);
        Tick(boot);
        Assert.Equal(30, boot.Delay);
        Repeat(boot, 30);
        Assert.Equal(0, boot.Brightness);
        Tick(boot);
        if (!headerMatches)
        {
            Assert.Equal(30, boot.Delay);
            Repeat(boot, 30);
        }
        Assert.Equal(1, boot.Delay);
        Tick(boot);
        Assert.Equal(X2BootstrapService.Selector11, boot.Service);
    }

    [Theory]
    [InlineData(Keys.START, 0x10)]
    [InlineData(Keys.RWS, 0x10)]
    [InlineData(Keys.LWS | Keys.SELECT, 0x20)]
    [InlineData(Keys.SHOT, 0x40)]
    [InlineData(Keys.WEAPON, 0x40)]
    [InlineData(Keys.JUMP, 0x80)]
    [InlineData(Keys.DASH, 0x80)]
    [InlineData(Keys.LEFT | Keys.JUMP | Keys.WEAPON | Keys.SELECT | Keys.RWS, 0xF0)]
    public void TheFirstPollFoldsBothHeldBytesAfterTheTwoCountWait(Keys held, int mask)
    {
        var boot = BeforeColorRamp();
        Repeat(boot, 30, held);
        Assert.Equal(15, boot.Brightness);
        Assert.Equal(0xBF, boot.ColorMath);
        Assert.Equal(0xFF, boot.FixedColor);
        Assert.Equal(2, boot.Delay);
        Tick(boot, held);
        Assert.Equal(0, boot.SkipMask);
        Tick(boot, held);
        Assert.Equal(Keys.NONE, boot.Pad.Pressed);
        Assert.Equal(mask, boot.SkipMask);
        Assert.Equal(31, boot.SkipArgument);
        Assert.Equal(0x80, boot.Brightness);
        Assert.False(boot.OpeningReady);
        Tick(boot);
        CheckHandoff(boot);
    }

    [Fact]
    public void AnInputReleasedBeforePollingIsIgnoredAndLateSkipRepeatsTheCurrentLevel()
    {
        var boot = BeforeColorRamp();
        Repeat(boot, 31, Keys.START);
        Tick(boot);
        Assert.Equal(0, boot.SkipMask);
        Assert.Equal(0xFE, boot.FixedColor);
        Repeat(boot, 2, Keys.JUMP);
        Assert.Equal(0x80, boot.SkipMask);
        Assert.Equal(30, boot.SkipArgument);
        Assert.Equal(0xFE, boot.FixedColor);
        Assert.Equal(1, boot.Delay);
        Assert.Equal(15, boot.Brightness);
        Tick(boot);
        Assert.Equal(0x80, boot.Brightness);
        Assert.Equal(0xFE, boot.FixedColor);
        Tick(boot);
        CheckHandoff(boot);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyCompletedCopiesCanSkipAndTheFinalHoldNeverPolls(bool skipLastCopy)
    {
        var boot = BeforeColorRamp();
        Repeat(boot, 30 + 31 * 2, Keys.MOVEMENT_KEYS);
        Assert.Equal(0, boot.ColorMath);
        Assert.Equal(0xE1, boot.FixedColor);
        Assert.Equal(28, boot.Delay);
        Repeat(boot, 28, Keys.START);
        Assert.Equal(0, boot.SkipMask);
        foreach (int wait in new int[] { 5, 2, 4, 2, 5, 1 })
        {
            Assert.Equal(wait, boot.Delay);
            Repeat(boot, wait, wait == 1 && skipLastCopy ? Keys.SHOT : Keys.NONE);
        }
        if (skipLastCopy)
        {
            Assert.Equal(0x40, boot.SkipMask);
            Assert.Equal(0x20, boot.SkipArgument);
        }
        else
        {
            Assert.Equal(50, boot.Delay);
            Repeat(boot, 50, Keys.START);
            Assert.Equal(0, boot.SkipMask);
        }

        for (int level = 1; level <= 30; level++)
        {
            Assert.Equal(0xBF, boot.ColorMath);
            Assert.Equal(0xE0 | level, boot.FixedColor);
            Assert.Equal(15, boot.Brightness);
            Tick(boot);
        }
        Assert.Equal(0x80, boot.Brightness);
        Tick(boot);
        CheckHandoff(boot);
    }

    private static X2BootstrapControl AtDiagnostic(bool headerMatches)
    {
        var boot = new X2BootstrapControl(headerMatches);
        Tick(boot);
        boot.CompleteGraphics(15);
        Tick(boot);
        Tick(boot);
        boot.CompleteGraphics(36);
        Repeat(boot, 12); // End of list, refresh, explicit wait, eight rise steps, service.
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
        return boot;
    }

    private static X2BootstrapControl AtColdTransfer()
    {
        var boot = AtDiagnostic(headerMatches: false);
        boot.CompleteService(X2BootstrapService.Diagnostic);
        Repeat(boot, 15 + 5 + 28 + 120);
        Assert.Equal(X2BootstrapService.Transfer00, boot.Service);
        return boot;
    }

    private static X2BootstrapControl BeforeColorRamp()
    {
        var boot = AtDiagnostic(headerMatches: true);
        boot.ColdMarker = 1;
        boot.CompleteService(X2BootstrapService.Diagnostic);
        Repeat(boot, 15 + 3); // Both marker checks succeed. Fall from forced blank still yields.
        Assert.Equal(0x80, boot.Brightness);
        Assert.Equal(1, boot.Delay);
        Tick(boot);
        Assert.Equal(30, boot.Delay);
        Repeat(boot, 32); // Two clears and refresh, queue the setting, enter the selector.
        Assert.Equal(X2BootstrapService.Selector11, boot.Service);
        boot.CompleteService(X2BootstrapService.Selector11);
        Assert.Equal(30, boot.Delay);
        return boot;
    }

    private static void Tick(X2BootstrapControl boot, Keys keys = Keys.NONE)
    {
        boot.PostNmi(keys);
        Assert.True(boot.TryRunPass());
    }

    private static void Repeat(X2BootstrapControl boot, int count, Keys keys = Keys.NONE)
    {
        for (int i = 0; i < count; i++)
            Tick(boot, keys);
    }

    private static void CheckHandoff(X2BootstrapControl boot)
    {
        Assert.True(boot.OpeningReady);
        Assert.Equal(0, boot.SkipMask);
        Assert.Equal(0, boot.ColorMath);
        Assert.Equal(0xE0, boot.FixedColor);
        Assert.Equal(3, boot.SlotState);
        Assert.True(boot.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => boot.TryRunPass());
    }
}
