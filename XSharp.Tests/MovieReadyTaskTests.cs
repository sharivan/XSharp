using System.Text.Json;

using XSharp.Engine.Demos;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public sealed class MovieReadyTaskTests
{
    [Theory]
    [InlineData(165, false, false, false, 0, 0, 0)]
    [InlineData(164, true, false, false, 0, 0, 0)]
    [InlineData(163, true, true, false, 2, 0, 32)]
    [InlineData(131, true, true, false, 2, 0, 0)]
    [InlineData(130, true, true, true, 1, 0, 0)]
    [InlineData(2, true, true, true, 1, 0, 0)]
    [InlineData(1, true, true, true, 8, 0x80, 0)]
    [InlineData(0, false, false, false, 0, 0, 0)]
    public void ReadyOwnershipFollowsTheAcceptedState(int remaining, bool owned, bool initialized,
        bool enabled, int ticks, int flags, int delay)
    {
        var center = new Vector(128, 1136);
        Assert.Null(MovieSceneTrace.ObserveReady(null, center));
        Check(new X1StageOpening(remaining), 0x1CE8, 0xAF76);
        Check(new X2StageOpening(remaining), 0x1CF8, 0xC7D1);
        Check(new X3StageOpening(remaining), 0x1CF8, 0xAAC4);

        void Check(IStageReady task, int slot, int firstScript)
        {
            var value = MovieSceneTrace.ObserveReady(task, center);
            Assert.Equal(owned, value != null);
            if (!owned) return;
            var row = JsonSerializer.SerializeToElement(value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.Equal(slot, row.GetProperty("slot").GetInt32());
            Assert.Equal(initialized, row.GetProperty("initialized").GetBoolean());
            Assert.Equal(enabled, row.GetProperty("enabled").GetBoolean());
            Assert.Equal(128 << 16, row.GetProperty("position")[0].GetInt32());
            Assert.Equal(1136 << 16, row.GetProperty("position")[1].GetInt32());
            Assert.Equal(ticks, row.GetProperty("remaining").GetInt32());
            Assert.Equal(flags, row.GetProperty("flags").GetInt32());
            Assert.Equal(delay, row.GetProperty("delay").GetInt32());
            int entry = remaining switch { 1 => 25, 2 => 24, _ => 0 };
            Assert.Equal(initialized ? firstScript + 3 * entry : 0, row.GetProperty("cursor").GetInt32());
            Assert.Equal(remaining <= 2 ? 12 : 0, row.GetProperty("image").GetInt32());
        }
    }
}
