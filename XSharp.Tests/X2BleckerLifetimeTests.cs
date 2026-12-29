using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Blecker body, CameraEventSpawner scanner) PrepareBleckerPlacement()
    {
        PrepareEventSpawning();
        RegisterBleckerRoom();
        PrepareEnemyExplosion();
        engine.Camera.SetOrigin(832, 352, false);
        Target().Origin = (710, 376);
        var body = SpawnBleckerPlacement<Blecker>(0x37, 0, (784, 287));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        body.MinimumIntervalToKillOnOffScreen = 0;
        return (body, scanner);
    }

    private void RescanBleckerColumn(CameraEventSpawner scanner)
    {
        engine.Camera.SetOrigin(1104, 352, false);
        scanner.OnCameraUpdated();
        for (int x = 1088; x >= 832; x -= 16)
        {
            engine.Camera.SetOrigin(x, 352, false);
            scanner.OnCameraUpdated();
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2BleckerOffscreenReleaseRearmsThePlacementEvenAfterFalling(bool release)
    {
        var (body, scanner) = PrepareBleckerPlacement();
        if (release)
        {
            body.SignalRelease();
            TickBlecker(body, 2);
            Assert.Equal(BleckerPhase.Falling, body.Phase);
        }
        body.Origin += (1000, 0);
        TickBlecker(body);
        Assert.True(body.KilledOnOffscreen);
        FinishRemoval(body);
        Assert.Contains(body, engine.Entities);
        Assert.False(body.Alive);
        RescanBleckerColumn(scanner);
        Assert.True(body.Spawning);
        FinishSpawn(body);
        Assert.Equal(new Vector(784, 287), body.Origin);
        Assert.Equal(BleckerPhase.Suspended, body.Phase);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.False(body.KilledOnOffscreen);
        body.SignalRelease();
        TickBlecker(body);
        Assert.Equal(BleckerPhase.Releasing, body.Phase);
    }

    [Fact]
    public void X2BleckerDestroyedByThePlayerStaysConsumedUntilTheStageReloads()
    {
        var (body, scanner) = PrepareBleckerPlacement();
        body.SignalRelease();
        TickBlecker(body, 2);
        Assert.Equal(BleckerPhase.Falling, body.Phase);
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        body.Break();
        Assert.True(body.MarkedToRemove);
        Assert.False(body.KilledOnOffscreen);
        FinishRemoval(body);
        RescanBleckerColumn(scanner);
        Assert.Empty(engine.Entities.OfType<Blecker>());
        // Another alarm and another column visit must not reconstruct the source.
        var light = SpawnBleckerPlacement<BleckerSpotlight>(0x55, 0x80, (800, 345));
        TickBlecker(light);
        Assert.True(BleckerSpotlight.AlarmRaised(engine));
        RescanBleckerColumn(scanner);
        Assert.Empty(engine.Entities.OfType<Blecker>());

        // Reloading the stage reconstructs this event from the level data.
        var fresh = SpawnBleckerPlacement<Blecker>(0x37, 0, (784, 287));
        Assert.Equal(BleckerPhase.Suspended, fresh.Phase);
        Assert.Equal(18, fresh.Health);
        Assert.True(fresh.Alive);
    }
}
