using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, CannonDriverDeployment.Introductory)]
    [InlineData(1, CannonDriverDeployment.Stationary)]
    [InlineData(2, CannonDriverDeployment.AlternateStationary)]
    [InlineData(3, CannonDriverDeployment.Unsupported)]
    [InlineData(0x101, CannonDriverDeployment.Unsupported)]
    [InlineData(0xFFFF, CannonDriverDeployment.Unsupported)]
    public void CannonDriverFactoryTranslatesOnlyReviewedPlacementsIntoNamedDeployments(int source, CannonDriverDeployment expected)
    {
        var definition = Prepare(typeof(CannonDriver));
        var origin = new Vector(100, 110);
        Assert.NotNull(definition.PlacementParameters);
        var parameters = definition.PlacementParameters((ushort) source, origin);
        Assert.Null(parameters.GetType().GetProperty(nameof(CannonDriver.Subtype)));
        var actor = Assert.IsType<CannonDriver>(ContentEnemyRegistration.Create(engine, definition, (ushort) source, origin));
        Assert.Equal(expected, actor.Deployment);
        Assert.Equal((ushort) 0, actor.Subtype);
        Assert.Equal(origin, actor.Origin);
        Assert.True(actor.SpawnOnNear);
    }

    [Theory]
    [InlineData(0, 10, false, 0)]
    [InlineData(1, 40, true, 0)]
    [InlineData(2, 40, true, 2)]
    [InlineData(3, 10, false, 0)]
    [InlineData(0x101, 10, false, 0)]
    public void CannonDriverPlacementSelectsNativeInitialResistance(int source, int health, bool active, byte lightSelector)
    {
        var definition = Prepare(typeof(CannonDriver));
        var actor = engine.Entities.Create<CannonDriver>(
            definition.PlacementParameters((ushort) source, new Vector(100, 100))).Target;
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        Assert.Equal(health, (int) actor.Health);
        Assert.Equal(2, (int) actor.ContactDamage);
        Assert.True(actor.Alive);
        Assert.Equal(!active, actor.UsesGenericController);
        Assert.Equal(active, actor.OriginalState.Active);
        Assert.Equal(lightSelector, actor.OriginalState.LightSelector);
        Assert.Equal(active ? "Original" : "Idle", actor.CurrentAnimationName);
    }
}
