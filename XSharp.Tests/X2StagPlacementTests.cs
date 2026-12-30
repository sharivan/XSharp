using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2StagPlacementTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyOffscreenRetirementRearmsThePlacedMorgun(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        stage.LoadX2(4, 1);
        for (int t = 0; t < 330; t++) stage.Tick();
        var game = stage.Game;
        var camera = game.Camera;
        camera.NoConstraints = true;
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        void Scan(int x)
        {
            camera.SetOrigin(x, 264, false);
            scanner.RestartScan(e => e is GasPipe or Morgun);
            game.CompleteGameplaySpawns();
        }

        // Marker 76 owns one Morgun between the opposing vents.
        var morgun = Assert.Single(game.Entities.OfType<Morgun>(), m => m.ProximitySpawnOrigin == (2672, 264));
        Scan(2200);
        Scan(2672);
        Assert.True(morgun.Alive);
        var pipe = Assert.Single(game.AliveEntities.OfType<GasPipe>(), p => p.ProximitySpawnOrigin == (2662, 295));
        Assert.True(pipe.IgnoreShots);
        Assert.True(pipe.OwnsWeaponCollisionPass);
        morgun.RetireForProximity();
        stage.Tick();
        Assert.False(morgun.Alive);
        Scan(2200);
        Scan(2672);
        Assert.True(morgun.Alive);
        morgun.Break();
        stage.Tick();
        Assert.False(morgun.Alive);
        Scan(2200);
        Scan(2672);
        Assert.DoesNotContain(game.Entities.OfType<Morgun>(), m => m.ProximitySpawnOrigin == (2672, 264));
    }
}
