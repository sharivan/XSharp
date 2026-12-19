using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X1AirPresentationFollowsTheJumpScriptAcrossTheGoingUpTransition(bool immediate, bool shoot)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        if (immediate)
            player.Walk(Direction.RIGHT);
        var keys = Keys.JUMP | (immediate ? Keys.RIGHT : Keys.NONE);
        if (!immediate)
        {
            player.Tick(keys, true);
            Assert.Null(player.X1AirPresentation);
        }
        for (int age = 1; age <= 12; age++)
        {
            player.Tick(keys | (age == 1 && shoot ? Keys.SHOT : Keys.NONE), true);
            string row = age < 8 ? "Jumping" : "GoingUp";
            int pose = age < 4 ? 0 : age < 8 ? 1 : 2;
            var expected = new Player.X1AirPose((byte)((shoot ? 0x20 : 0x17) + pose),
                (byte)(4 - age % 4), shoot ? "Shoot" + row : row, pose == 1 ? 3 : 0);
            Assert.Equal(expected, player.X1AirPresentation);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1AirPresentationKeepsTheFirstFallPoseAndRepeatsOnlyTheLast(bool shoot)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin = (72, 210);
        player.Fall();
        Assert.Null(player.X1AirPresentation);
        for (int age = 1; age <= 15; age++)
        {
            player.Tick(age == 1 && shoot ? Keys.SHOT : Keys.NONE, true);
            string row = age < 4 ? "GoingUp" : "Falling";
            int pose = age < 4 ? 0 : age < 8 ? 1 : 2;
            var expected = new Player.X1AirPose((byte)((shoot ? 0x22 : 0x19) + pose),
                (byte)(4 - age % 4), shoot ? "Shoot" + row : row, pose == 2 ? 4 : 0);
            Assert.Equal(expected, player.X1AirPresentation);
        }
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        Assert.Null(player.X1AirPresentation);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void X1AirPresentationKeepsTheShotTimerOnJumpOrSupportLossRequests(bool strict, bool leaveFloor)
    {
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var buster = strict ? BusterProfile.X1Strict : BusterProfile.X1;
        engine.PlayerBuster = buster with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.SHOT, true);
        var keys = leaveFloor ? Keys.NONE : Keys.JUMP;
        if (leaveFloor)
            player.Origin = (72, 180);
        player.Tick(keys, true);
        Assert.Null(player.X1AirPresentation);
        for (int tick = 3; tick <= 17; tick++)
            player.Tick(keys, true);
        Assert.Equal(strict, player.Shooting);
        player.Tick(keys, true);
        Assert.False(player.Shooting);
        Assert.Single(shots);
    }
}
