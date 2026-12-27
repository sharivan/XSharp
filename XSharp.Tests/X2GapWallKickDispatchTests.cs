using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void X2DirectFallKickPublishesTheKickBeforeReplacingTheFallCell(int caseIndex)
    {
        using var geometry = LoadGeometry();
        var trace = geometry.RootElement.GetProperty("cases")[caseIndex].GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        var origin = player.Origin;
        var wall = player.GetWallJumpDir();
        Assert.NotEqual(Direction.NONE, wall);
        player.Direction = wall.Oposite();
        for (int age = 1; age <= 2; age++)
        {
            var row = trace[age];
            player.Tick(Input(row), true);
            Assert.Equal(0x10, row.GetProperty("state").GetInt32());
            Assert.Equal(age == 1 ? 0 : 2, row.GetProperty("substate").GetInt32());
            Assert.Equal(PlayerState.WALL_JUMP, player.State);
            Assert.Equal(age, player.WallJumpAge);
            Assert.True(player.AirborneForEnemyReaction);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(age == 1 ? wall.Oposite() : wall, player.Direction);
            Assert.Equal(wall == Direction.RIGHT ? 0x40 : 0, player.WalkingResumeUpdatesRemaining);
            Assert.Equal(age == 1 ? "Falling" : "WallJumping", player.CurrentAnimationName);
            Assert.True(player.AirPresentation is { Ticks: 3 } pose && pose.Image == (age == 1 ? 25 : 42));
        }
    }

    [Fact]
    public void X2SlideKickPublishesTheNativeActionOnEntryAndExitsBeforeItsAgeClears()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-wall-slide.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(7);

        int age = 0;
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int state = row.GetProperty("state").GetInt32();
            if (state == 0x12)
            {
                Assert.Equal(PlayerState.WALL_SLIDE, player.State);
                Assert.False(player.WallJumping);
                Assert.Equal(0, player.WallJumpAge);
            }
            else if (state == 0x10)
            {
                age++;
                Assert.True(player.WallJumping);
                Assert.Equal(age, player.WallJumpAge);
                Assert.Equal(PlayerState.WALL_JUMP, player.State);
                Assert.False(player.WallSliding);
                Assert.False(player.AirborneForEnemyReaction);
                Assert.Equal(age == 1 ? 0 : age < 6 ? 2 : 4, row.GetProperty("substate").GetInt32());
            }
            else if (age != 0)
            {
                Assert.Equal(0x06, state);
                Assert.Equal(PlayerState.GOING_UP, player.State);
                Assert.Equal(14, player.WallJumpAge);
                player.Tick(Input(trace[index + 1]));
                Assert.Equal(0, player.WallJumpAge);
                Assert.False(player.WallJumping);
                break;
            }
        }
        Assert.Equal(13, age);
    }
}
