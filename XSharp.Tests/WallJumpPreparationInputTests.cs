using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void X2FreshJumpCannotRestartTheStationaryWallKickPreparation(int previousAge)
    {
        using var geometry = LoadGeometry();
        var initial = geometry.RootElement.GetProperty("cases")[0].GetProperty("trace")[0];
        var player = FallingPlayer(initial, PlayerPhysicsProfile.MegaManX2);
        var origin = player.Origin;
        for (int age = 1; age <= previousAge; age++)
            player.Tick(age == 1 ? Keys.JUMP : Keys.NONE);
        Assert.Equal(previousAge, player.WallJumpAge);
        player.Tick(Keys.JUMP);
        Assert.Equal(previousAge + 1, player.WallJumpAge);
        for (int age = previousAge + 2; age <= 6; age++)
            player.Tick(Keys.JUMP);
        Assert.Equal(6, player.WallJumpAge);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        player.Tick(Keys.JUMP);
        Assert.Equal(7, player.WallJumpAge);
        Assert.True(player.Origin.Y < origin.Y);
    }

    [Fact]
    public void X2PreparedImpulseStillAdmitsANewWallKickBeforeItsFirstMotion()
    {
        using var geometry = LoadGeometry();
        var initial = geometry.RootElement.GetProperty("cases")[0].GetProperty("trace")[0];
        var player = FallingPlayer(initial, PlayerPhysicsProfile.MegaManX2);
        for (int age = 1; age <= 6; age++)
            player.Tick(age == 1 ? Keys.JUMP : Keys.NONE);
        Assert.Equal(6, player.WallJumpAge);
        var origin = player.Origin;
        player.Tick(Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(origin, player.Origin);
    }

    [Fact]
    public void LegacyWallKickKeepsItsExistingEarlyRestartExtension()
    {
        using var geometry = LoadGeometry();
        var initial = geometry.RootElement.GetProperty("cases")[0].GetProperty("trace")[0];
        var player = FallingPlayer(initial, PlayerPhysicsProfile.Legacy);
        player.Tick(Keys.JUMP);
        player.Tick(Keys.NONE);
        player.Tick(Keys.NONE);
        Assert.Equal(3, player.WallJumpAge);
        player.Tick(Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
    }
}
