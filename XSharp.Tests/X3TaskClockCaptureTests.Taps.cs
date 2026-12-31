using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record ThresholdInput(byte Cursor, byte Latch, bool Suppressed, int? FirstFree,
        byte Next, byte LatchAfter, ushort? Command, byte? Slot, byte? Family, ushort Blink, byte Index);

    private sealed record TapInput(X3PlayerTapClock Before, bool Held, byte Pressed, bool Locked,
        X3PlayerTapClock After, int Other, ThresholdInput? Threshold = null);

    private static int TapWork(SweepInput pass, int before, int nested)
    {
        if (pass.Taps is not { } taps) return nested;
        Assert.True(pass.Visits.Length > 0 || pass.Recovery != null);
        Assert.NotNull(pass.Action);
        Assert.Null(pass.Action.Prepare);
        Assert.NotNull(pass.Display);
        Assert.NotEmpty(pass.Display.Palette);
        Assert.InRange(taps.Other, 0, before);
        X3ChargeStart? start = null;
        X3ChargeEffect? expected = null;
        if (taps.Threshold is { } input)
        {
            start = new(input.Cursor, input.Latch, input.Suppressed, input.FirstFree);
            expected = new(input.Next, input.LatchAfter, input.Command, input.Slot, input.Family, input.Blink, input.Index);
        }
        var after = taps.Before.Advance(taps.Held, taps.Pressed, taps.Locked, start, out var effect, out int clocks);
        Assert.Equal(taps.After, after);
        Assert.Equal(expected, effect);
        Assert.Equal(taps.Other, nested);
        Assert.Equal(before, nested + clocks);
        return nested + clocks;
    }
}
