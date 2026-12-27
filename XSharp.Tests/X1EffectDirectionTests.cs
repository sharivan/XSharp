using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Tombot;
using XSharp.Engine.Graphics;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.RIGHT)]
    public void X1DashSmokeKeepsTheFacingAtAllocation(Direction side)
    {
        var player = PrepareX1DashEffects(0);
        player.Direction = side;
        SpriteEffect emitted = engine.StartDashSmokeEffect(player);
        var dust = Assert.IsType<X1DashDust>(emitted);
        player.Direction = side == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        engine.CompleteGameplaySpawns();
        StepScenery(dust);
        dust.PostThink();
        Assert.True(dust.Visible);
        Assert.Equal(side, dust.Direction);
        Assert.Equal(side == Direction.RIGHT, dust.CurrentAnimation.Mirrored);
    }

    [Theory]
    [InlineData(0x39, Direction.LEFT)]
    [InlineData(0x79, Direction.RIGHT)]
    public void X1TombotSmokeReadsFacingFromTheEmitterAttributes(byte flags, Direction expected)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<TombotTakeoffDust>("TombotDust", "Expand", 6);
        var dust = engine.Entities.Create<TombotTakeoffDust>().Target;
        dust.Origin = (100, 100);
        dust.SourceAttributes = flags;
        dust.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal(Direction.LEFT, dust.DefaultDirection);
        Assert.Equal(expected, dust.Direction);
    }

    [Fact]
    public void X1StationarySmokeAndExplosionsClearTheHorizontalFlip()
    {
        PrepareExplosionSlotFixture();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<RideArmorDust>("TombotDust", "Expand", 6);
        var dust = engine.Entities.Create<RideArmorDust>().Target;
        dust.Origin = (100, 100);
        dust.Spawn();
        engine.SpawnX1ImpactExplosion((128, 96));
        var burst = Assert.Single(engine.Entities.OfType<X1SmallExplosionEffect>());
        var impactType = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[impactType.AssemblyQualifiedName!] =
            new PrecacheAction(impactType) { Called = true };
        PrepareBusterSheet();
        X1LemonImpact.Emit((120, 100), 0x1228);
        var impact = Assert.Single(engine.Entities.OfType<X1LemonImpact>());
        foreach (var sprite in new Sprite[] { dust, burst, impact })
        {
            Assert.Equal(Direction.LEFT, sprite.DefaultDirection);
            Assert.Equal(Direction.LEFT, sprite.Direction);
        }
    }
}
