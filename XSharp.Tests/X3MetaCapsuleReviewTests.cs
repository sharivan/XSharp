using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceMetaCapsule(ContentEnemy actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private MetaCapsule PlaceMetaCapsule(ushort variant)
    {
        var data = Prepare(typeof(MetaCapsule));
        var type = typeof(MetaCapsuleShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var body = (MetaCapsule) engine.Entities.Create(typeof(MetaCapsule),
            data.PlacementParameters(variant, new Vector(100, 100))).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        return body;
    }

    [Theory]
    [InlineData(-112, false)]
    [InlineData(-111, true)]
    [InlineData(111, true)]
    [InlineData(112, false)]
    public void MetaCapsuleOpensOnlyInsideTheHorizontalWindow(int dx, bool opens)
    {
        var player = Target();
        var body = PlaceMetaCapsule(0);
        Assert.False(body.UsesGenericController);
        Assert.Equal(24, body.CurrentAnimation.CurrentFrame);
        player.Origin = body.Origin + (dx, 80);
        AdvanceMetaCapsule(body);
        Assert.Equal(opens ? 10 : 24, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
    }

    [Theory]
    [InlineData(0, -8, 1, 176)]
    [InlineData(1, 8, 2, 240)]
    public void MetaCapsuleLaunchesOneTimedShotAndRearmsEvenAfterPlayerLeaves(
        ushort variant, int y, ushort seed, int expectedCooldown)
    {
        var player = Target();
        var body = PlaceMetaCapsule(variant);
        engine.RNG.UpdateSeed(seed);
        int rolls = 0;
        engine.RNG.Advanced += (_, _) => rolls++;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        player.Origin = body.Origin + (80, 0);
        AdvanceMetaCapsule(body);
        player.Origin = body.Origin + (160, 0);
        AdvanceMetaCapsule(body, 20);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(HitResponse.REFLECT, body.HitResponse);
        AdvanceMetaCapsule(body, 14);
        Assert.Equal(HitResponse.ACCEPT, body.HitResponse);
        Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(body);
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        Assert.Equal(0x2F, Assert.Single(cues).Command);
        Assert.Equal(body.Origin + (0, y), shot.Origin);
        AdvanceMetaCapsule(body, 64);
        Assert.Equal(HitResponse.ACCEPT, body.HitResponse);
        AdvanceMetaCapsule(body);
        Assert.Equal(HitResponse.REFLECT, body.HitResponse);
        Assert.Equal(2, rolls);
        Assert.Equal(expectedCooldown, body.Cooldown);
        AdvanceMetaCapsule(body, body.Cooldown);
        Assert.Equal(HitResponse.REFLECT, body.HitResponse);
        AdvanceMetaCapsule(body);
        Assert.Equal(HitResponse.ACCEPT, body.HitResponse);
        AdvanceMetaCapsule(body, 13);
        Assert.Single(cues);
        AdvanceMetaCapsule(body);
        Assert.Equal(2, cues.Count);
    }

    [Fact]
    public void MetaCapsuleCarryArmVariantOpensImmediatelyAndClosesAfterOneShot()
    {
        var body = PlaceMetaCapsule(3);
        Assert.True(body.CeilingMounted);
        Assert.True(body.SingleUse);
        Assert.True(body.UpsideDown);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(10, body.CurrentAnimation.CurrentFrame);
        AdvanceMetaCapsule(body, 35);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(body);
        Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(body, 85);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(10, body.CurrentAnimation.CurrentFrame);
        AdvanceMetaCapsule(body);
        Assert.True(body.MarkedToRemove);
    }

    [Fact]
    public void MetaCapsuleShotRetiresIfTheMountDiesDuringTheDelay()
    {
        var body = PlaceMetaCapsule(3);
        AdvanceMetaCapsule(body, 36);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        body.Kill();
        AdvanceMetaCapsule(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
    }

    [Fact]
    public void MetaCapsuleShotSplitsIntoOppositeTangentsOnTheFirstFloorContact()
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(1);
        player.Origin = body.Origin + (0, 72);
        AdvanceMetaCapsule(body, 36);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(shot, 30);
        Assert.Equal(new Vector(0, 2), shot.Velocity);
        for (int i = 0; i < 48 && engine.Entities.OfType<MetaCapsuleShot>().Count() == 1; i++)
            AdvanceMetaCapsule(shot);
        CompleteSpawns();
        var copy = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>(), other => other != shot);
        Assert.Equal(shot.Origin, copy.Origin);
        Assert.Equal(new Vector(2, 0), shot.Velocity);
        Assert.Equal(new Vector(-2, 0), copy.Velocity);
        Assert.Equal(shot.Remaining + 1, copy.Remaining);
        AdvanceMetaCapsule(shot);
        AdvanceMetaCapsule(copy);
        Assert.Equal(4, (shot.Origin.X - copy.Origin.X).Floor());
        Assert.Equal(2, engine.Entities.OfType<MetaCapsuleShot>().Count());
    }

    [Fact]
    public void MetaCapsuleShotHoldsThenAimsOnceAndExpires()
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(0);
        player.Origin = body.Origin + (100, -8);
        AdvanceMetaCapsule(body, 36);
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        shot.KillOnOffscreen = false;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var start = shot.Origin;
        AdvanceMetaCapsule(shot, 29);
        Assert.Equal(1, shot.Remaining);
        Assert.Equal(start, shot.Origin);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        AdvanceMetaCapsule(shot);
        Assert.Equal(119, shot.Remaining);
        Assert.Equal(start, shot.Origin);
        Assert.Equal(new Vector(2, 0), shot.Velocity);
        player.Origin = start + (-60, 40);
        AdvanceMetaCapsule(shot);
        Assert.Equal(start + (2, 0), shot.Origin);
        Assert.Equal(new Vector(2, 0), shot.Velocity);
        AdvanceMetaCapsule(shot, 117);
        Assert.False(shot.MarkedToRemove);
        AdvanceMetaCapsule(shot);
        Assert.True(shot.MarkedToRemove);
    }
}
