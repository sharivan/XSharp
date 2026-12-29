using System.Collections.Generic;
using System.Linq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrillWayingDrawsItsHubOverTheShaftOnOneObjectPlane(bool slots)
    {
        PrepareEventSpawning();
        Floor();
        Prepare(typeof(DrillWaying));
        if (slots) EnableX3ProjectileSlots(4);
        var body = engine.Entities.Create<DrillWaying>(new { Origin = new Vector(100, 100) }).Target;
        body.Spawn();
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        body.KillOnOffscreen = false;
        StepDrillWaying(body, 2);
        engine.CompleteGameplaySpawns();
        var parts = engine.Entities.OfType<DrillWayingPart>().ToDictionary(part => part.Role);
        var hub = parts[DrillWayingPart.Kind.Hub];
        var bit = parts[DrillWayingPart.Kind.Bit];
        var shaft = parts[DrillWayingPart.Kind.Shaft];
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(drawn);
        // $03:8EF9 consumes $07C0, $0800 and $0840 in that order. The
        // first packed sprite wins on SNES. The engine draws the winner last.
        Sprite[] backToFront = [shaft, bit, hub, body];
        Assert.Equal(backToFront, backToFront.OrderBy(sprite => drawn[sprite].Order).ToArray());
        foreach (var sprite in backToFront)
        {
            Assert.Equal(0, drawn[sprite].Layer);
            Assert.Equal(sprite.Priority, drawn[sprite].Order);
            Assert.Equal((byte)2, sprite.OriginalObjectPriority);
            Assert.Equal((byte)6, sprite.OriginalObjectPalette);
        }
    }

    [Theory]
    [InlineData(false, 20)]
    [InlineData(true, 34)]
    public void HellCrusherHeadAndChainFollowTheirOwnLaunchPlane(bool vertical, int launch)
    {
        PrepareEventSpawning();
        var body = PrepareHellCrusher(draw: true);
        var arm = Assert.Single(engine.Entities.OfType<HellCrusherPart>(), p => p.IsArm);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        pool.Release(2007, Vector.NULL_VECTOR);
        SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.Release(3000, Vector.NULL_VECTOR);
        engine.Player.Origin = (64, vertical ? 70 : 135);
        StepGansekiCarrier(body, 59 + launch);
        engine.CompleteGameplaySpawns();
        var drill = Assert.Single(engine.Entities.OfType<HellCrusherDrill>());
        StepGansekiCarrier(drill, 2);
        engine.CompleteGameplaySpawns();
        var link = Assert.Single(engine.Entities.OfType<HellCrusherLink>());
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(drawn);
        Assert.Equal(vertical ? 20 : 19, drill.CurrentAnimation.CurrentFrame);
        Assert.Equal(vertical ? 18 : 17, link.CurrentAnimation.CurrentFrame);
        var casing = vertical ? (Sprite)body : arm;
        foreach (var part in new Sprite[] { drill, link })
        {
            Assert.Equal(vertical ? 0 : 1, drawn[part].Layer);
            Assert.Equal((byte)(vertical ? 2 : 3), part.OriginalObjectPriority);
            Assert.Equal((byte)4, part.OriginalObjectPalette);
        }
        Assert.True(drawn[drill].Order > drawn[casing].Order);
        Assert.True(drawn[casing].Order > drawn[link].Order);
    }

    [Fact]
    public void HellCrusherDrawsTracksBehindChassisAndRaisesArmAboveHighTiles()
    {
        PrepareEventSpawning();
        var body = PrepareHellCrusher(draw: true);
        var arm = Assert.Single(engine.Entities.OfType<HellCrusherPart>(), p => p.IsArm);
        var tracks = Assert.Single(engine.Entities.OfType<HellCrusherPart>(), p => !p.IsArm);
        var drawn = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        engine.ObserveMovieDrawQueues(drawn);
        Assert.Equal(0, drawn[body].Layer);
        Assert.Equal(1, drawn[arm].Layer);
        Assert.True(drawn[tracks].Layer < drawn[body].Layer ||
            drawn[tracks].Layer == drawn[body].Layer && drawn[tracks].Order < drawn[body].Order);
        Assert.Equal((byte)2, body.OriginalObjectPriority);
        Assert.Equal((byte)3, arm.OriginalObjectPriority);
        Assert.Equal((byte)4, arm.OriginalObjectPalette);
    }
}
