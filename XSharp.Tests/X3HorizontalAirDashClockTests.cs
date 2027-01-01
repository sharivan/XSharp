using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3HorizontalAirDashClockTests
{
    [Fact]
    public void UnderflowKeepsTheMoveAndStopsBeforeTheArmTick()
    {
        foreach (bool right in new[] { false, true })
        {
            int turn = right ? 0 : 20;
            Assert.Equal(1198 + turn, X3PlayerActionClock.HorizontalAirDash(right, false, false));
            Assert.Equal(1258 + turn, X3PlayerActionClock.HorizontalAirDash(right, false, true));
            Assert.Equal(1988 + turn, X3PlayerActionClock.HorizontalAirDash(right, false, true) +
                X3MovementSparkClock.GroundRequest(0, null));
            Assert.Equal(1150 + turn, X3PlayerActionClock.HorizontalAirDash(right, true, true));
            Assert.Equal(1150 + turn, X3PlayerActionClock.HorizontalAirDash(right, true, false));
        }
        Assert.Equal(new X3SparkStep(false, false, false, 424),
            new X3MovementSparkClock(0x1858, 1, 2, 0).Advance(0x56));
    }
}
