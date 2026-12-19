using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private CannonDriver SpawnStationaryCannonDriver()
    {
        var body = engine.Entities.Create<CannonDriver>(new
        {
            Origin = new Vector(100, 100),
            Deployment = CannonDriverDeployment.Stationary
        }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.True(body.OriginalState.Active);
        return body;
    }

    [Fact]
    public void NativeCannonDriverZeroRetainedHealthWaitsForItsFirstControlUpdateWithoutStartingDeath()
    {
        Prepare(typeof(CannonDriver));
        engine.UseOriginalObjectSlots = true;
        var body = SpawnStationaryCannonDriver();
        Assert.Equal(0, (int) body.Health);
        Assert.True(body.Alive);
        Assert.False(body.OriginalState.Dying);
        for (int i = 0; i < 2; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Assert.Equal(40, (int) body.Health);
        Assert.False(body.OriginalState.Dying);
    }

    [Fact]
    public void NativeCannonDriverDefersExternalBreakWithoutRecursingThroughTheHealthSetter()
    {
        Prepare(typeof(CannonDriver));
        var body = SpawnStationaryCannonDriver();
        body.Break();
        Assert.True(body.Alive);
        Assert.True(body.OriginalState.Dying);
        Assert.Equal(0, (int) body.Health);
        for (int i = 0; i < 2; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Assert.Equal(175, body.OriginalState.DeathTimer);
        Assert.False(body.MarkedToRemove);
    }

    [Fact]
    public void IntroductoryCannonDriverStillStaysIdleUntilItsSceneBridgeIsReviewed()
    {
        Prepare(typeof(CannonDriver));
        Target();
        var body = (CannonDriver) Spawn(typeof(CannonDriver));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.Equal(CannonDriverDeployment.Introductory, body.Deployment);
        Vector origin = body.Origin;
        for (int i = 0; i < 240; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            Assert.True(body.UsesGenericController);
            Assert.Equal(origin, body.Origin);
            Assert.Equal("Idle", body.CurrentAnimationName);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
        }
        Assert.Empty(cues);
        Assert.False(body.OriginalState.Active);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(3, 8)]
    [InlineData(6, 5)]
    public void CannonDriverBodyUsesItsOwnNativeClassThreeWeaponRow(int weapon, int damage)
    {
        Assert.Equal(damage, CannonDriver.Data.Art.OriginalAnimation.Read(0x06F4C8 + weapon, true));
    }
}
