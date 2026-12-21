using XSharp.Engine;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class ChimeraCombatTests
{
    [Theory]
    [InlineData(ChimeraState.Punch, 12)]
    [InlineData(ChimeraState.AirPunch, 12)]
    [InlineData(ChimeraState.DashPunch, 9)]
    public void HitWindowsFollowPostAdvanceFlags(ChimeraState state, int end)
    {
        for (int tick = 0; tick <= 20; tick++)
        {
            int expected = tick == 0 || tick >= end ? -1 : tick < 3 ? 0 : tick < 6 ? 1 : 2;
            Assert.Equal(expected, ChimeraRideArmor.PunchStage(state, tick));
            Assert.Equal(-1, ChimeraRideArmor.PunchStage(ChimeraState.Walking, tick));
        }
    }

    [Theory]
    [InlineData(0, 7, 7, 15)]
    [InlineData(1, 32, 2, 15)]
    [InlineData(2, 40, 4, 19)]
    public void FistCentersUseIntegerOriginAndMirrorOnlyHorizontally(int stage, int reach, int y, int height)
    {
        Vector origin = (100 + FixedSingle.FromSubpixels(255), 96 + FixedSingle.FromSubpixels(129));
        foreach (Direction facing in new[] { Direction.LEFT, Direction.RIGHT })
        {
            var box = ChimeraRideArmor.PunchBox(stage, origin, facing);
            int x = facing == Direction.LEFT ? 100 - reach : 100 + reach;
            Assert.Equal(new Vector(x, 96 + y), box.Center);
            Assert.Equal((FixedSingle)(x - 21), box.Left);
            Assert.Equal((FixedSingle)(x + 21), box.Right);
            Assert.Equal((FixedSingle)(96 + y - height), box.Top);
            Assert.Equal((FixedSingle)(96 + y + height), box.Bottom);
        }
    }
}
