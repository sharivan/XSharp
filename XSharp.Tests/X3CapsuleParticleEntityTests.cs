using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 1)] [InlineData(true, 7)]
    public void NativeCapsuleParticleKeepsItsArtAndConsumesVelocityRngOnlyOnInitialization(bool enhanced, byte growth)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X3ArmorCapsuleParticleEffect>(X3CapsulePresentation.BodyKey(enhanced), "Original", 14);
        var calls = new List<(ushort Before, ushort After)>(); engine.RNG.Advanced += (a, b) => calls.Add((a, b));
        var effect = engine.Entities.Create<X3ArmorCapsuleParticleEffect>(new
        { Origin = new Vector(70.75, 618.5), Direction = Direction.LEFT, GrowthStage = growth, Enhanced = enhanced }).Target;
        Assert.Empty(calls);
        effect.Spawn(); FinishSpawn(effect);
        Assert.Single(calls);
        Assert.Equal(70, effect.Origin.X.Floor()); Assert.True(effect.Origin.Y > 618);
        Assert.Equal(Direction.LEFT, effect.Direction);
        Assert.Equal(12, effect.CurrentAnimation.CurrentFrame);
        var initial = effect.ControlState;
        effect.PreThink(); effect.DoFrame(); effect.PostThink();
        Assert.Equal(initial, effect.ControlState);
        for (int tick = 0; tick < 200 && !effect.MarkedToRemove; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            effect.PreThink(); effect.DoFrame(); effect.PostThink();
            Assert.Equal(70, effect.Origin.X.Floor());
            Assert.Equal(effect.ControlState!.Value.YRaw / 256.0, (double)effect.Origin.Y);
            if (!effect.MarkedToRemove) Assert.Equal(12, effect.CurrentAnimation.CurrentFrame);
        }
        Assert.True(effect.MarkedToRemove); Assert.Single(calls);
        Assert.False(effect.CheckCollisionWithWorld); Assert.False(effect.CheckTouchingEntities);
        Assert.Throws<InvalidOperationException>(() => effect.GrowthStage = growth == 1 ? (byte)2 : (byte)1);
    }
}
