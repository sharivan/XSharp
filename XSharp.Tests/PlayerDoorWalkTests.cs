using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", "x1", false)]
    [InlineData("x2", "x2", false)]
    [InlineData("x2", "x2", true)]
    [InlineData("x3", "x3", false)]
    [InlineData("x3", "x3", true)]
    public void WalkingThroughDoorKeepsTheIncomingWalkClock(string physics, string profile, bool roomDoor)
    {
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(physics));
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Walk(Direction.RIGHT);
        player.Tick(Keys.RIGHT);
        Assert.True(player.WalkingOnly);
        Assert.NotNull(player.WalkingPresentationTicks);
        var initial = (player.WalkingPresentationIndex, player.WalkingPresentationTicks);
        var origin = player.Origin;
        player.InputLocked = true;
        player.StartBossDoorCrossing(roomDoor);
        player.Animating = false;
        for (int i = 0; i < 4; i++)
        {
            player.Tick(Keys.NONE);
            Assert.Equal(initial, (player.WalkingPresentationIndex, player.WalkingPresentationTicks));
            Assert.Equal(origin, player.Origin);
        }

        player.Animating = true;
        player.EndX1DoorHold();
        if (!roomDoor)
            player.DoorMotion = (1, 0);
        player.Velocity = (1, 0);
        var cells = new HashSet<int?>();
        for (int i = 1; i <= 26; i++)
        {
            player.Tick(Keys.NONE);
            if (roomDoor) player.AdvanceRoomDoorCrossing(true);
            Assert.Equal(origin + new Vector(i, 0), player.Origin);
            cells.Add(player.WalkingPresentationIndex);
        }
        Assert.Equal(new int?[] { 0, 1, 3, 6, 9, 12, 14, 16, 19, 22 }, cells.OrderBy(i => i));
        Assert.Equal(initial, (player.WalkingPresentationIndex, player.WalkingPresentationTicks));
        player.BeginDoorLanding();
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        Assert.Null(player.WalkingPresentationTicks);
    }
}
