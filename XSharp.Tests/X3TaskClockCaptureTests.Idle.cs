using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record IdleInput(X3PlayerIdleClock Before, byte Facing, X3PlayerIdleClock After, int? Tick, int Other);

    private static int IdleWork(SweepInput pass, int before, byte[] image, int nested)
    {
        if (pass.Idle is not { } idle) return nested;
        Assert.NotEmpty(pass.Visits);
        Assert.NotNull(pass.Action);
        Assert.Null(pass.Action.Walk);
        Assert.Null(pass.Action.Dash);
        Assert.InRange(idle.Other, 0, before);
        Assert.Equal(idle.Other, nested);
        X3AnimationTick? tick = null;
        if (idle.Tick is int index)
        {
            Assert.NotNull(pass.Display);
            var call = pass.Display.Ticks[index];
            Assert.Equal(idle.Before.Frame, call.Before);
            tick = call.After;
        }
        var after = idle.Before.Advance(idle.Facing, tick, image.AsSpan(0x3F * 0x8000, 0x8000), out int clocks);
        Assert.Equal(idle.After, after);
        Assert.Equal(before, nested + clocks);
        return nested + clocks;
    }
}
