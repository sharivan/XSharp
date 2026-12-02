using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WallKickDustTests
{
    [Fact]
    public void EveryOriginalKickFlashRetainsItsSelectedWallProbeAcrossThePendingUpdate()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "wall-kick-dust-gap.json")));
        int count = 0;
        foreach (var row in fixture.RootElement.GetProperty("cases").EnumerateArray())
        {
            var control = new X2WallKickDustControl();
            var samples = row.GetProperty("samples").EnumerateArray().ToDictionary(cell => (cell[0].GetInt32(), cell[1].GetInt32()), cell => (byte) cell[2].GetInt32());
            byte Tile(int x, int y) => samples[(x, y)];
            Vector request = (FixedSingle.FromSubpixels(row.GetProperty("request_x").GetInt32()), FixedSingle.FromSubpixels(row.GetProperty("request_y").GetInt32()));
            Assert.Null(control.Step(1, request, true, Tile));
            using var stream = new MemoryStream();
            using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(control);
            stream.Position = 0;
            var restored = (X2WallKickDustControl) serializer.ReadObject();
            Vector current = (FixedSingle.FromSubpixels(row.GetProperty("player_x").GetInt32()), FixedSingle.FromSubpixels(row.GetProperty("player_y").GetInt32()));
            var actual = restored.Step(2, current, true, (_, _) => throw new InvalidOperationException("The initializer uses the retained probe."));
            Assert.NotNull(actual);
            Assert.Equal((row.GetProperty("effect_x").GetInt32() >> 8, row.GetProperty("effect_y").GetInt32() >> 8),
                (actual.Value.Origin.X.Floor(), actual.Value.Origin.Y.Floor()));
            Assert.Equal(row.GetProperty("facing_right").GetBoolean(), actual.Value.FacingRight);
            Assert.Null(restored.Step(2, current, true, Tile));
            count++;
        }
        Assert.Equal(24, count);
    }

    [Fact]
    public void FullPoolsAndCancelledKicksDoNotRetryTheRequest()
    {
        var control = new X2WallKickDustControl();
        byte Wall(int x, int y) => 59;
        Assert.Null(control.Step(1, (100, 100), true, Wall));
        Assert.Null(control.Step(2, (100, 100), false, Wall));
        Assert.Null(control.Step(3, (100, 100), true, Wall));
        Assert.Null(control.Step(1, (100, 100), true, Wall));
        Assert.Null(control.Step(0, (100, 100), true, Wall));
        Assert.Null(control.Step(2, (100, 100), true, Wall));
    }

    [Fact]
    public void NativeFlashAnimationHasTwoInitialUpdatesAndAVisibleCompletionMarker()
    {
        var animation = new NativeAnimation(23, 6);
        Assert.Equal((2, 0, 0xC728), ((int) animation.Remaining, (int) animation.Flags, (int) animation.Address));
        animation.Advance();
        Assert.Equal(1, animation.Remaining);
        animation.Advance();
        Assert.True(animation.Marker);
        Assert.Equal(0xC72B, animation.Address);
        Assert.Equal(new X2WallDustOriginalState(2, 0, 0, 0xC728), new NativeWallKickDust().OriginalState);
    }
}
