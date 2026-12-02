using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 40)]
    [InlineData(2, 40)]
    public void CannonDriverPlacementSelectsNativeInitialResistance(int subtype, int health)
    {
        Prepare(typeof(XSharp.Enemies.X2.CannonDriver));
        var actor = engine.Entities.Create<XSharp.Enemies.X2.CannonDriver>(new
        {
            Origin = new Vector(100, 100),
            Subtype = (ushort) subtype
        }).Target;
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        Assert.Equal(health, (int) actor.Health);
        Assert.Equal(2, (int) actor.ContactDamage);
        Assert.True(actor.Alive);
        Assert.Equal((ushort) subtype, actor.Subtype);
    }
}
