using XSharp.Enemies.X1;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, false, 0x2E, 0x40)]
    [InlineData(false, false, 0x34, 0)]
    [InlineData(false, true, 0x74, 0)]
    public void IntroHighwayEmitterCopiesTheRoadAttributesOnlyForLooseChips(
        bool debris, bool right, int attributes, int palette)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var type = typeof(HighwayCollapseEffect);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        engine.Camera.SetOrigin(256, 256, false);
        Assert.True(HighwayCollapseEffect.Emit((256, 256), debris, 4, right));
        var effect = Assert.Single(engine.Entities.OfType<HighwayCollapseEffect>());
        Assert.True(effect.Spawning);
        Assert.Equal(debris ? attributes : right ? 0x40 : 0, effect.Motion.Attributes);
        Assert.Equal(palette, effect.Motion.Palette);

        engine.spawnedEntities.Remove(effect);
        FinishSpawn(effect);
        Assert.True(effect.Motion.Initialized);
        Assert.Equal(attributes, effect.Motion.Attributes);
        Assert.Equal(palette, effect.Motion.Palette);
        Assert.Equal((byte?)(debris ? 7 : 2), effect.OriginalObjectPalette);
    }
}
