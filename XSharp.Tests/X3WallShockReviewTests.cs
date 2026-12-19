using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void TickWallShock(WallShock actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(16, -3, -288)] // Sector 7.
    [InlineData(16, -2, 288)]  // Sector 8 includes the exact 1/8 slope.
    [InlineData(-16, 2, -288)] // Sector 24.
    [InlineData(-16, 3, 288)]  // Sector 23.
    [InlineData(0, 0, -288)]
    [InlineData(0, 1, 288)]
    public void WallShockLatchesIntegerAimOneUpdateBeforeMotion(int dx, int dy, int speed)
    {
        Prepare(typeof(WallShock));
        var player = Target();
        var actor = (WallShock) Spawn(typeof(WallShock));
        Vector start = actor.Origin;
        player.Origin = start + (dx, dy);
        Vector step = new(0, FixedSingle.FromSubpixels(speed));
        TickWallShock(actor);
        Assert.Equal(start, actor.Origin);
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);

        player.Origin = start + (0, speed > 0 ? -24 : 24);
        TickWallShock(actor);
        Assert.Equal(start + step, actor.Origin);
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(4, actor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(335, 336, false)]
    [InlineData(336, 335, false)]
    [InlineData(336, 336, true)]
    [InlineData(-336, 336, true)]
    [InlineData(336, -336, false)] // Negative Y uses the original 12-bit XOR.
    public void WallShockChecksBothPlayerDistancesAndDefersRemoval(int dx, int dy, bool leaving)
    {
        Prepare(typeof(WallShock));
        var player = Target();
        Vector start = new(500, 500);
        player.Origin = start + (32, 0);
        WallShock actor = engine.Entities.Create<WallShock>(new { Origin = start });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        TickWallShock(actor);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(start, actor.Origin);

        player.Origin = start - new Vector(dx, dy);
        TickWallShock(actor);
        Assert.False(actor.MarkedToRemove);
        Vector step = new(0, FixedSingle.FromSubpixels(288));
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(leaving ? start : start + step, actor.Origin);
        Assert.Equal(leaving ? 0 : 4, actor.CurrentAnimation.CurrentFrame);

        player.Origin = start + (32, 0);
        TickWallShock(actor);
        Assert.Equal(leaving, actor.MarkedToRemove);
    }
}
