using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void VisitTiranos(Tiranos body)
    {
        body.PreThink();
        body.DoFrame();
        body.PostThink();
    }

    [Fact]
    public void X2TiranosRetiresAfterMotionAndReturnsTheLastFractionsToItsCameraSlot()
    {
        PrepareX2Health(out _);
        PrepareSlidameDestruction();
        Prepare(typeof(Tiranos));
        var body = (Tiranos)Spawn(typeof(Tiranos));
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, body));
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(body));
        for (int i = 0; i < 35; i++) VisitTiranos(body);
        Assert.Equal(new Vector(100, 175.75), body.Origin);
        Assert.True(body.Visible);

        // The Y windows are half open. Leaving the draw window keeps
        // the actor moving until the separate lifetime boundary at +288.
        engine.Camera.SetOrigin(128, 175 - 239 + 128, false);
        VisitTiranos(body);
        Assert.True(body.Visible);
        engine.Camera.SetOrigin(128, 175 - 240 + 128, false);
        VisitTiranos(body);
        Assert.False(body.Visible);
        engine.Camera.SetOrigin(128, 175 - 287 + 128, false);
        VisitTiranos(body);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(body));
        VisitTiranos(body);
        Assert.Equal(new Vector(94, 175.75), body.Origin);

        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.Camera.SetOrigin(128, 175 - 288 + 128, false);
        VisitTiranos(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(body.KilledOnOffscreen);
        Assert.Equal(0, dispatcher.LinkedEnemyPriority(body));
        Assert.Equal(new Vector(92.5, 175.75), body.Origin);
        Assert.Equal(0, draws);
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());

        var replacement = engine.Entities.Create<Tiranos>(new { Origin = new Vector(160, 100) }).Target;
        Assert.True(X2ActorDispatcher.AdmitCameraEnemy(engine, replacement));
        Assert.Equal(100, dispatcher.LinkedEnemyPriority(replacement));
        Assert.Equal(new Vector(160.5, 100.75), replacement.Origin);
    }

    [Fact]
    public void X2TiranosWeaponScanUsesThePreviousSubmissionAndThePublishedScroll()
    {
        PrepareX2Health(out var player);
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        Prepare(typeof(Tiranos));
        engine.PlayerBuster = BusterProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var body = (Tiranos)Spawn(typeof(Tiranos));
        engine.Camera.SetOrigin(131 + 128, 128, false);
        engine.Camera.RestoreX2Scroll(null, new Vector(2, 0));
        VisitTiranos(body);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);

        // Removing the two-pixel pulse puts the actor back at X = -31.
        // The incoming shot is already in range when the body reappears.
        engine.Camera.RestoreX2Scroll(null, Vector.NULL_VECTOR);
        var shot = Assert.IsType<BusterLemon>(engine.ShootLemon(player, (100, 100), true).Target);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.Origin = (100, 100);
        Assert.True(shot.CanHit(body));
        VisitTiranos(body);
        Assert.True(body.Visible);
        Assert.Equal(10, body.Health.Floor());
        VisitTiranos(body);
        Assert.Equal(5, body.Health.Floor());
    }
}
