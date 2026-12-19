using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(0.75, true)]
    [InlineData(1, false)]
    public void PlantyProximityIncludesTouchingPixelEdges(double gap, bool opens)
    {
        Prepare(typeof(Planty));
        var player = Target();
        // The right edge of the proximity box is 100 + 59.
        player.Origin += (159 - player.Hitbox.Left, 0);
        player.Origin += new Vector(gap, 0);
        var plant = (Planty) Spawn(typeof(Planty));
        AdvancePlanty(plant, 1);
        Assert.True(plant.Invincible);
        AdvancePlanty(plant, 2);
        Assert.Equal(opens, !plant.Invincible);
        Assert.True(plant.IgnoreShots);
        Assert.Equal(0, (int) plant.ContactDamage);
    }

    [Fact]
    public void PlantyEnablesItsBodyOnEmergenceAndKeepsItThroughTheClosingDebrisMarker()
    {
        Prepare(typeof(Planty));
        Prepare(typeof(Iworm));
        var player = Target();
        player.Origin = (50, 100);
        var plant = (Planty) Spawn(typeof(Planty));
        AdvancePlanty(plant, 69);
        Assert.Equal(5, plant.CurrentAnimation.CurrentFrame);
        Assert.Equal(0, (int) plant.ContactDamage);
        Assert.True(plant.IgnoreShots);
        Assert.Equal(0, (int) plant.Hitbox.Width);
        AdvancePlanty(plant, 70);
        Assert.Equal(5, plant.CurrentAnimation.CurrentFrame);
        Assert.True(plant.AcceptShots);
        Assert.Equal(3, (int) plant.ContactDamage);
        Assert.Equal(new Vector(99, 95), plant.Hitbox.Center);
        Assert.Equal(12, (int) plant.Hitbox.Width);
        Assert.Equal(24, (int) plant.Hitbox.Height);

        AdvancePlanty(plant, 82);
        Assert.Equal(2, plant.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<Iworm>());
        player.Origin = (240, 100);
        AdvancePlanty(plant, 83);
        var worm = Assert.Single(engine.Entities.OfType<Iworm>());
        Assert.Same(plant, worm.ParentPlant.Target);
        Assert.Equal(plant.Origin + (0, -6), worm.Origin);
        Assert.Equal(new Vector(101, 95), plant.Hitbox.Center);

        AdvancePlanty(plant, 197);
        Assert.Equal(1, plant.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, (int) plant.ContactDamage);
        AdvancePlanty(plant, 198);
        Assert.Equal(1, plant.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, (int) plant.ContactDamage);
        AdvancePlanty(plant, 202);
        Assert.Equal(0, plant.CurrentAnimation.CurrentFrame);
        Assert.True(plant.AcceptShots);
        Assert.Equal(3, (int) plant.ContactDamage);
        AdvancePlanty(plant, 203);
        Assert.True(plant.Invincible);
        Assert.True(plant.IgnoreShots);
        Assert.Equal(0, (int) plant.ContactDamage);
        Assert.Equal(0, (int) plant.Hitbox.Width);
        Assert.Single(engine.Entities.OfType<Iworm>());
    }

    private static void AdvancePlanty(Planty plant, int throughUpdate)
    {
        for (int i = plant.ControllerAge; i < throughUpdate; i++)
        {
            plant.PreThink();
            plant.DoFrame();
            plant.PostThink();
        }
        Assert.Equal(throughUpdate, plant.ControllerAge);
    }
}
