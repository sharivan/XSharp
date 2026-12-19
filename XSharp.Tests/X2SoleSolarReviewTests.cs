using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void StepSoleSolar(Entity actor, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Fact]
    public void SoleSolarWaitsOutside128AndRisesExactly64StepsAfterWakeMarker()
    {
        Prepare(typeof(SoleSolar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        var player = Target();
        player.Origin = (228, 36);
        var body = (SoleSolar) Spawn(typeof(SoleSolar));
        StepSoleSolar(body, 90);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        player.Origin = (227, 36);
        StepSoleSolar(body, 15);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepSoleSolar(body, 1);
        Assert.Equal(new Vector(0, -1), body.Velocity);
        Assert.Equal(new Vector(100, 100), body.Origin);
        StepSoleSolar(body, 63);
        Assert.Equal(new Vector(100, 37), body.Origin);
        StepSoleSolar(body, 1);
        Assert.Equal(new Vector(100, 36), body.Origin);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        StepSoleSolar(body, 1);
        Assert.Equal(new Vector(100, 36), body.Origin);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(50, 0, 206, -1, 5)]
    [InlineData(100, 0, 206, 1, 5)]
    [InlineData(150, 1, 249, 1, 3)]
    public void SoleSolarFiresOnceOnBeamMarkerUsingLatchedFacingAndLight(
        int playerX, int light, int firingTick, int facing, int damage)
    {
        Prepare(typeof(SoleSolar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        var player = Target();
        player.Origin = (playerX, 36);
        var body = (SoleSolar) Spawn(typeof(SoleSolar));
        body.Light = (SoleSolarLight) light;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        StepSoleSolar(body, firingTick - 1);
        Assert.Empty(requests);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(14, body.CurrentAnimation.CurrentFrame);
        player.Origin = (100 - facing * 40, 100);
        body.Light = SoleSolarLight.Dark;
        StepSoleSolar(body, 1);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(new Vector(100 + 8 * facing, 31), shot.Origin);
        Assert.Equal(new Vector(4 * facing, 0), shot.LaunchVelocity);
        Assert.Equal(damage, shot.ContactDamage.Floor());
        Assert.Equal(0x5E, Assert.Single(requests).Command);
        StepSoleSolar(body, 34);
        Assert.Single(requests);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        StepSoleSolar(shot, 95);
        Assert.False(shot.MarkedToRemove);
        StepSoleSolar(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void SoleSolarRejectedBeamStillConsumesMarker()
    {
        Prepare(typeof(SoleSolar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        Target().Origin = (150, 36);
        var body = (SoleSolar) Spawn(typeof(SoleSolar));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        StepSoleSolar(body, 205);
        var slots = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            slots.SetValue(engine.Entities, Consts.MAX_ENTITIES - 8);
            StepSoleSolar(body, 1);
        }
        finally { slots.SetValue(engine.Entities, previous); }
        StepSoleSolar(body, 34);
        Assert.Empty(requests);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(SoleSolarPhase.Open, body.Phase);
    }

    [Theory]
    [InlineData(0, -8, 0)]
    [InlineData(1, -8, 0)]
    [InlineData(2, -8, 1)]
    [InlineData(8, -8, 4)]
    [InlineData(8, 0, 8)]
    [InlineData(8, 8, 12)]
    [InlineData(0, 8, 16)]
    [InlineData(-8, 8, 20)]
    [InlineData(-8, 0, 24)]
    [InlineData(-8, -8, 28)]
    public void SoleSolarSeekerUsesNativeOctantThresholds(int dx, int dy, int expected)
    {
        Assert.Equal(expected, SoleSolarSeeker.Aim(dx, dy));
    }

    [Fact]
    public void SoleSolarLossOfLightClosesBeforeReturningToBase()
    {
        Prepare(typeof(SoleSolar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        Target().Origin = (150, 36);
        var body = (SoleSolar) Spawn(typeof(SoleSolar));
        body.Light = SoleSolarLight.Dim;
        StepSoleSolar(body, 90);
        Assert.Equal(SoleSolarPhase.Dormant, body.Phase);
        body.Light = SoleSolarLight.Bright;
        StepSoleSolar(body, 142);
        Assert.Equal(SoleSolarPhase.Charging, body.Phase);
        body.Light = SoleSolarLight.Dim;
        StepSoleSolar(body, 1);
        Assert.Equal(SoleSolarPhase.Retracting, body.Phase);
        StepSoleSolar(body, 70);
        Assert.Equal(new Vector(100, 36), body.Origin);
        StepSoleSolar(body, 1);
        Assert.Equal(new Vector(0, 1), body.Velocity);
        StepSoleSolar(body, 64);
        Assert.Equal(new Vector(100, 100), body.Origin);
        StepSoleSolar(body, 1);
        Assert.Equal(SoleSolarPhase.Dormant, body.Phase);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(0, 212, 3)]
    [InlineData(1, 255, 2)]
    [InlineData(2, 425, 1)]
    public void SoleSolarPlacedHomingVariantUsesSeparateMarkerAndBurst(int light, int first, int count)
    {
        Prepare(typeof(SoleSolar));
        var type = typeof(SoleSolarSeeker);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        Target().Origin = (150, 36);
        var body = (SoleSolar) ContentEnemyRegistration.Create(engine, SoleSolar.Data, 1, (100, 100));
        Assert.True(body.HomingBurst);
        Assert.Equal((ushort) 0, body.Subtype);
        body.Light = (SoleSolarLight) light;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        StepSoleSolar(body, first - 1);
        Assert.Equal(16, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(requests);
        StepSoleSolar(body, 1);
        var seeker = Assert.Single(engine.Entities.OfType<SoleSolarSeeker>());
        Assert.Equal(new Vector(112, 31), seeker.Origin);
        seeker.NotifySpawn();
        seeker.PostSpawn();
        Assert.Equal(32, seeker.CurrentAnimation.CurrentFrame);
        StepSoleSolar(seeker, 1);
        Assert.True(seeker.Velocity.X > 0);
        StepSoleSolar(body, (count - 1) * 20 + 19);
        Assert.Equal(count, requests.Count);
        Assert.All(requests, request => Assert.Equal(0x13, request.Command));
        Assert.Equal(count, engine.Entities.OfType<SoleSolarSeeker>().Count());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
