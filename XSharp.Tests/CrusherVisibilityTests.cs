using XSharp.Enemies.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Crusher Body, CrusherHead Head) PreparePlacedCrusher()
    {
        Prepare(typeof(Crusher));
        PrepareEnemyExplosion();
        Floor();
        Target().NoClip = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var carrier = engine.Entities.Create<Crusher>(new
        {
            Origin = new Vector(100, 100),
            SpawnOnCameraColumn = true
        }).Target;
        carrier.Spawn();
        carrier.CreateResources();
        carrier.NotifySpawn();
        carrier.PostSpawn();
        CompleteSpawns();
        return (carrier, Assert.Single(engine.Entities.OfType<CrusherHead>()));
    }

    [Fact]
    public void PlacedCrusherSubmitsBodyAndHeadOnSeparateUpdates()
    {
        var (body, head) = PreparePlacedCrusher();
        StepCrusher(0);
        Assert.False(body.Visible);
        Assert.False(head.Visible);
        StepCrusher(1);
        Assert.True(body.Visible);
        Assert.False(head.Visible);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        StepCrusher(2);
        Assert.True(body.Visible);
        Assert.True(head.Visible);
        Assert.Equal(20, head.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void CrusherHeadChecksTheFringeBeforeTheCarrierCopiesItsCoordinates()
    {
        var (body, head) = PreparePlacedCrusher();
        StepCrusher(0);
        StepCrusher(1);
        engine.Camera.SetOrigin((128 + 132, 112), false);
        // Head submits at relative X = -32, then the carrier moves to
        // integer X = -33 and copies it to the head after the head pass.
        StepCrusher(2);
        Assert.False(body.Visible);
        Assert.True(head.Visible);
        Assert.Equal(body.Origin.X.Floor(), head.Origin.X.Floor());
        StepCrusher(3);
        Assert.False(body.Visible);
        Assert.False(head.Visible);
        Assert.False(head.MarkedToRemove);
        Assert.False(body.MarkedToRemove);
        engine.Camera.SetOrigin((128, 112), false);
        StepCrusher(4);
        Assert.True(body.Visible);
        Assert.True(head.Visible);
    }

    [Fact]
    public void CrusherSubmitsTheLastBodyImageDuringExplosion()
    {
        var (body, head) = PreparePlacedCrusher();
        StepCrusher(0);
        StepCrusher(1);
        StepCrusher(2);
        var image = body.CurrentAnimation.CurrentFrame;
        engine.Player.Hurt(head, 4);
        StepCrusher(3);
        Assert.False(body.Motion.BodyAlive);
        Assert.False(body.MarkedToRemove);
        Assert.True(body.Visible);
        Assert.Equal(image, body.CurrentAnimation.CurrentFrame);
        Assert.False(head.Visible);
        StepCrusher(4);
        Assert.True(body.MarkedToRemove || !body.Alive);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CrusherDoesNotConsumeShotsWhileOutsideTheDrawWindow(bool targetHead)
    {
        var (body, head) = PreparePlacedCrusher();
        StepCrusher(0);
        StepCrusher(1);
        StepCrusher(2);
        engine.PlayerBuster = BusterProfile.X1;
        PrepareBusterSheet();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var shot = engine.ShootLemon(engine.Player, body.Origin, false).Target;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        // Run only the receiver pass. Advancing the shot itself would
        // release its own slot on the first offscreen update.
        Sprite receiver = targetHead ? head : body;
        shot.Origin = targetHead ? head.Origin + (0, 12) : body.Origin - (0, 12);
        engine.Camera.SetOrigin((128 + 136, 112), false);
        receiver.PreThink();
        receiver.DoFrame();
        receiver.PostThink();
        Assert.False(receiver.Visible);
        Assert.Equal(4, head.Health.Floor());
        Assert.Equal(4, body.Health.Floor());
        engine.Camera.SetOrigin((128, 112), false);
        receiver.PreThink();
        receiver.DoFrame();
        receiver.PostThink();
        Assert.True(receiver.Visible);
        // X1's normal shot deals 2 damage to either part ($86:EF7D).
        Assert.Equal(targetHead ? 2 : 4, head.Health.Floor());
        Assert.Equal(targetHead ? 4 : 2, body.Health.Floor());
    }

    [Fact]
    public void DetachedCrusherUsesItsPreviousDrawFlagForGravity()
    {
        var (body, head) = PreparePlacedCrusher();
        StepCrusher(0);
        StepCrusher(1);
        StepCrusher(2);
        engine.Player.Hurt(body, 4);
        StepCrusher(3);
        Assert.True(head.Visible);
        var previous = head.Origin;
        engine.Camera.SetOrigin((128 + 136, 112), false);
        StepCrusher(4);
        Assert.False(head.Visible);
        Assert.True(head.Motion.HeadAlive);
        Assert.Equal(previous + new Vector(0, 0.25), head.Origin);
        StepCrusher(5);
        Assert.False(head.Motion.HeadAlive);
        Assert.Equal(previous + new Vector(0, 0.25), head.Origin);
    }
}
