using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(Direction.LEFT, Keys.LEFT)]
    [InlineData(Direction.RIGHT, Keys.RIGHT)]
    public void X3WalkingPickupRestartsTheRowBeforeItsFirstMotion(Direction side, Keys held)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, held);
        player.Walk(side);
        for (int i = 0; i < 7; i++) player.Tick(held, animate: true);
        var point = player.Origin;
        var velocity = player.Velocity;

        player.ResumeX3PickupMotion();
        Assert.Equal(point, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        player.Tick(held, animate: true);
        Assert.Equal(point + velocity, player.Origin);

        // A stop copies the outgoing cell before any further walk tick.
        player.Tick(Keys.UP, animate: true);
        Assert.True(player.MovementRequestPresentation is { Sequence: "Walking", Image: 3 });
    }
}
