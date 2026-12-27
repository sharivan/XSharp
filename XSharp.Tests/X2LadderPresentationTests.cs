using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2LadderMountHasItsOwnClockWhileTheRenderedFrameIsStopped()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-ladder-mount.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        int?[] ticks = [null, 6, 5, 4, 3, 2, 1, 255, 255, null];
        for (int i = 0; i < ticks.Length; i++)
        {
            var row = trace[i + 1];
            player.Tick(Input(row) | (row.GetProperty("buttons").GetString()![0] == '.' ? Keys.NONE : Keys.UP), animate: true);
            Assert.Equal(ticks[i], player.X2LadderClockOverride);
            if (ticks[i].HasValue)
            {
                Assert.Equal("PreLadderClimbing", player.CurrentAnimationName);
                Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
            }
        }
        Assert.Equal("LadderMoving", player.CurrentAnimationName);
    }

    [Theory]
    [InlineData(true, "gap-ladder-top-climb.json", 18)]
    [InlineData(false, "gap-landing-ladder-descent.json", 16)]
    public void X2LadderTopReportsTheEndMarkerOnlyWhenTheControllerFinishes(bool climbing, string file, int end)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", file)));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData)cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        engine.Camera.SetOrigin(climbing ? (256, 512) : (384, 320), false);
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        if (climbing)
            player.ClingToLadder();
        else
        {
            player.Direction = Direction.LEFT;
            player.SetAirSpeed(player.Physics.DashSpeed);
        }

        for (int i = 1; i <= end + 1; i++)
        {
            var row = trace[i];
            string buttons = row.GetProperty("buttons").GetString()!;
            var keys = Input(row) | (buttons[0] == '.' ? Keys.NONE : Keys.UP) | (buttons[1] == '.' ? Keys.NONE : Keys.DOWN);
            player.Tick(keys, animate: true);
            Assert.Equal(i == end ? (int?)255 : null, player.X2LadderClockOverride);
        }
    }
}
