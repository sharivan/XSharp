using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.NPCs.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IntroRescueAllyInitializesOnceAtItsOwnSweepPosition(bool later)
    {
        var armor = PrepareIntroArmorTarget();
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        if (!later)
            Assert.True(slots.Pool.TryAllocate(5000, out _));
        Assert.True(slots.TryReserveUntilDeath(armor, out var previous));
        if (!later)
            slots.Pool.Release(5000, (0.25, 0.9375));
        var zero = engine.Entities.Create<Zero>().Target;
        Assert.True(zero.TryReserveRescue(slots, armor, out var record));
        Assert.Equal(later, record.Address > previous.Address);
        Assert.Equal(later, zero.InitializeInCurrentUpdate);
        zero.Origin = record.ApplyFractions(new Vector(7155, 431));
        zero.Spawn();
        engine.spawnedEntities.Remove(zero);
        FinishSpawn(zero);
        Assert.True(zero.Alive);
        Assert.False(zero.Visible);
        Assert.Equal(127, zero.Health.Floor());
        Assert.Equal("Intro", zero.CurrentAnimation.Name);
        Assert.Equal(0, zero.CurrentAnimation.CurrentFrame);
        Assert.Equal(!later, zero.ConsumeRescueInitialization());
        Assert.False(zero.ConsumeRescueInitialization());
        if (!later)
            Assert.Equal(new Vector(7155.25, 431.9375), zero.Origin);

        zero.Visible = true;
        zero.ShowImage(18);
        zero.ShowImage(4, suspend: true);
        Assert.Equal(18, zero.CurrentAnimation.CurrentFrame);
        Assert.True(zero.Visible);
        Assert.Equal(4, zero.IntroImage);
        Assert.False(zero.IntroSubmitted);
        zero.ShowImage(4);
        Assert.Equal(4, zero.CurrentAnimation.CurrentFrame);
        Assert.True(zero.IntroSubmitted);
    }
}
