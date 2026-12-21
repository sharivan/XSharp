using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-64, 127)]
    [InlineData(-128, 63)]
    [InlineData(-256, 31)]
    [InlineData(-512, 31)]
    [InlineData(-1024, 15)]
    [InlineData(-2048, 7)]
    public void CurrentParticleRateMatchesCameraBand(int speed, int mask) =>
        Assert.Equal(mask, CurrentParticles.RateMask(FixedSingle.FromSubpixels(speed)));

    [Fact]
    public void CurrentParticleUsesOneRollAndOnlyDrawsHeightAfterAllocation()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<CurrentParticle>("Current spray", "Original", 6);
        var player = Target();
        foreach (var type in new[] { typeof(CurrentParticles), typeof(TriggerPush) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        TriggerPush lower = engine.Entities.Create<TriggerPush>(new { TargetName = "lower" });
        lower.Spawn();
        FinishSpawn(lower);
        lower.Hitbox = new Box(64, 128, 160, 64);
        lower.Push = (-FixedSingle.HALF, 0);
        CurrentParticles emitter = engine.Entities.Create<CurrentParticles>();
        emitter.Spawn();
        FinishSpawn(emitter);
        emitter.LowerCurrent = "lower";
        emitter.MinimumPlayerX = 150;
        emitter.MaximumPlayerX = 200;
        void Emit(ushort expected)
        {
            engine.RNG.UpdateSeed(0x08E6);
            emitter.PreThink();
            emitter.DoFrame();
            Assert.Equal(expected, engine.RNG.Value);
        }
        player.Origin = (200, 100);
        Emit(0x08E6);
        player.Origin = (150, 100);
        lower.Disable();
        Emit(0x08E6);
        lower.Enable();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var ram = new byte[8192];
        for (int i = 1; i < 40; i++) ram[0x1818 + i * 32] = 1;
        pool.ImportInitialState(ram);
        Assert.True(pool.TryAllocate(999, out _));
        Emit(0x1A00);
        Assert.Empty(engine.Entities.OfType<CurrentParticle>());

        pool.Release(999, (FixedSingle.HALF, FixedSingle.FromSubpixels(64)));
        Emit(0x4E4E);
        var spray = Assert.Single(engine.Entities.OfType<CurrentParticle>());
        Assert.Equal(new Vector(224 + FixedSingle.HALF, 142 + FixedSingle.FromSubpixels(64)), spray.Origin);
        Assert.False(pool.HasFree);
        FinishSpawn(spray);
        spray.Origin = (engine.Camera.Left - 65, 128);
        spray.PreThink();
        spray.DoFrame();
        spray.DoFrame();
        Assert.True(spray.MarkedToRemove);
        FinishRemoval(spray);
        Assert.True(pool.HasFree);
    }

    [Fact]
    public void CurrentParticlePresentationAndRetirementFollowEffectDispatch()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<CurrentParticle>("Current spray", "Original", 6);
        CurrentParticle particle = engine.Entities.Create<CurrentParticle>();
        particle.Origin = (216, 140);
        particle.Drift = FixedSingle.FromSubpixels(-64);
        particle.Spawn();
        FinishSpawn(particle);
        int[] frames = [10, 11, 12, 11, 7, 8, 9, 8];
        for (int age = 0; age <= 255; age++)
        {
            particle.PreThink();
            particle.DoFrame();
            Assert.False(particle.MarkedToRemove);
            Assert.Equal(age != 0, particle.Visible);
            Assert.Equal(new Vector(216 - FixedSingle.FromSubpixels(64 * age), 140), particle.Origin);
            if (age > 0)
                Assert.Equal(frames[age < 20 ? age / 5 : 4 + age / 5 % 4] - 7, particle.CurrentAnimation.CurrentFrame);
        }
        particle.DoFrame();
        Assert.True(particle.MarkedToRemove);
        Assert.Equal(216 - FixedSingle.FromSubpixels(64 * 255), particle.Origin.X);
    }
}
