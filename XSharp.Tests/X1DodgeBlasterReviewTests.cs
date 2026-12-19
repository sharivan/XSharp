using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 132.00, 0)] // 32 integer pixels below, despite a 31.75 pixel separation.
    [InlineData(true, 131.00, 8)]
    [InlineData(true, 68.75, 0)]  // 32 integer pixels above.
    [InlineData(true, 69.00, 4)]
    [InlineData(true, 100.75, 4)] // Equal pixel rows choose script 2, even with a lower fraction.
    [InlineData(true, 101.00, 8)]
    [InlineData(false, 104.00, 0)] // A half-pixel step still leaves four full rows to the target.
    [InlineData(false, 103.00, 1)]
    public void X1DodgeBlasterUsesIntegerRowsForDodgeDirectionAndShotPreparation(
        bool shooting, double playerY, int expectedFrame)
    {
        Prepare(typeof(DodgeBlaster));
        var player = Target();
        var actor = (DodgeBlaster) Spawn(typeof(DodgeBlaster));
        actor.Origin = new Vector(actor.Origin.X, (FixedSingle) 100.25);
        player.Origin = new Vector(actor.Origin.X - 50, (FixedSingle) playerY);
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, shooting);

        void Tick()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }

        Vector start = actor.Origin;
        Tick(); // Open the horizontal approach gate without running the tracking state yet.
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(start, actor.Origin);
        Tick();
        Assert.Equal(expectedFrame, actor.CurrentAnimation.CurrentFrame);
        if (expectedFrame is 4 or 8)
        {
            Assert.Equal(start, actor.Origin);
            Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
            for (int i = 0; i < 15; i++)
                Tick();
            Assert.InRange(actor.CurrentAnimation.CurrentFrame, expectedFrame, expectedFrame + 3);
            Tick();
            Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        }
    }
}
