using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WallCancer PrepareWallCancer()
    {
        Prepare(typeof(WallCancer));
        Floor();
        return (WallCancer)Spawn(typeof(WallCancer));
    }

    private static void StepWallCancer(Sprite actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private WallCancerShot[] StartWallCancerShots()
    {
        var pair = engine.Entities.OfType<WallCancerShot>().OrderBy(s => s.Second).ToArray();
        Assert.Equal(2, pair.Length);
        foreach (var orb in pair)
        {
            orb.NotifySpawn();
            orb.PostSpawn();
        }
        return pair;
    }

    [Fact]
    public void WallCancerAdvancesOncePerCrawlPoseAndTurnsWhenTheWallEnds()
    {
        var body = PrepareWallCancer();
        Assert.False(body.UsesGenericController);
        Assert.Equal(Direction.LEFT, body.Direction);
        Assert.Equal(2, body.AnimationSelector);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
        StepWallCancer(body, 7);
        Assert.Equal(new Vector(100, 102), body.Origin);
        Assert.Equal(1, body.AnimationTicks);
        StepWallCancer(body);
        Assert.Equal(new Vector(100, 104), body.Origin);
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        StepWallCancer(body, 9);
        Assert.Equal(new Vector(100, 108), body.Origin);
        StepWallCancer(body, 17);
        Assert.True(body.Descending);
        StepWallCancer(body);
        Assert.False(body.Descending);
        Assert.Equal(1, body.AnimationSelector);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepWallCancer(body);
        Assert.Equal(new Vector(100, 106), body.Origin);
    }

    [Fact]
    public void WallCancerMirroredPlacementKeepsItsWallUntilTheSixthStep()
    {
        Prepare(typeof(WallCancer));
        Floor();
        for (int y = 128; y < 176; y += 16)
            engine.World.ForegroundLayout.AddMap((96, y), CollisionData.SOLID);
        WallCancer body = engine.Entities.Create<WallCancer>(
            WallCancer.Data.PlacementParameters(1, new Vector(118, 100)));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.True(body.WallOnLeft);
        Assert.Equal(Direction.RIGHT, body.Direction);
        StepWallCancer(body, 143);
        Assert.Equal(4, body.ActionCode);
        Assert.Equal(new Vector(118, 132), body.Origin);
        StepWallCancer(body, 167);
        Assert.True(body.Descending);
        StepWallCancer(body);
        Assert.False(body.Descending);
        Assert.Equal(new Vector(118, 148), body.Origin);
    }

    [Fact]
    public void WallCancerFirstPairWaitsForReleaseThenFadesAtTheMissingWall()
    {
        var body = PrepareWallCancer();
        StepWallCancer(body, 140);
        Assert.Equal(4, body.ActionCode);
        Assert.Equal(1, body.AttackTicks);
        Assert.Empty(engine.Entities.OfType<WallCancerShot>());
        StepWallCancer(body);
        var shots = StartWallCancerShots();
        Assert.All(shots, shot =>
        {
            Assert.Equal(body.Origin, shot.Origin);
            Assert.Equal(5, shot.AnimationSelector);
            Assert.Equal(WallCancerShot.Pattern.Vertical, shot.Attack);
        });
        StepWallCancer(body, 47);
        foreach (var shot in shots)
        {
            StepWallCancer(shot);
            Assert.False(shot.Released);
        }
        StepWallCancer(body);
        Assert.Equal(2, body.AttackStage);
        foreach (var shot in shots)
        {
            StepWallCancer(shot);
            Assert.Equal(6, shot.AnimationSelector);
            Assert.Equal(new Vector(0, shot.Second ? -3 : 3), shot.Velocity);
            Assert.Equal(body.Origin, shot.Origin);
        }
        body.Kill();
        foreach (var shot in shots)
        {
            StepWallCancer(shot);
            Assert.Equal(new Vector(100, shot.Second ? 97 : 103), shot.Origin);
            Assert.Equal(48, shot.FadeTicks);
            StepWallCancer(shot, 48);
            Assert.False(shot.MarkedToRemove);
            StepWallCancer(shot);
            Assert.True(shot.MarkedToRemove);
        }
    }

    [Fact]
    public void WallCancerAlternatesWithSilentSidePortsAndCancelsAttachedShotsOnDeath()
    {
        var body = PrepareWallCancer();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        StepWallCancer(body, 237);
        Assert.Equal(0, body.ActionCode);
        Assert.Equal(0x47, Assert.Single(sounds).Command);
        StepWallCancer(body, 140);
        Assert.Equal(2, body.ActionCode);
        StepWallCancer(body);
        var sideShots = engine.Entities.OfType<WallCancerShot>()
            .Where(s => s.Attack == WallCancerShot.Pattern.Horizontal).OrderBy(s => s.Second).ToArray();
        Assert.Equal(2, sideShots.Length);
        Assert.Single(sounds);
        Assert.Equal(body.Origin + (-23, -8), sideShots[0].Origin);
        Assert.Equal(body.Origin + (-23, 9), sideShots[1].Origin);
        foreach (var shot in sideShots)
        {
            shot.NotifySpawn();
            shot.PostSpawn();
        }
        body.Kill();
        foreach (var shot in sideShots)
        {
            StepWallCancer(shot);
            Assert.True(shot.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WallCancerChargeReleaseBeforeAndAfterTheSecondStageSelectsDifferentSpeeds(bool held)
    {
        var player = Target();
        player.PushKeys(Keys.SHOT);
        var body = PrepareWallCancer();
        StepWallCancer(body, 35);
        Assert.Equal(6, body.ActionCode);
        Assert.Equal(48, body.AttackTicks);
        StepWallCancer(body, 47);
        Assert.Empty(engine.Entities.OfType<WallCancerShot>());
        StepWallCancer(body);
        var shot = StartWallCancerShots()[0];
        Assert.Equal(WallCancerShot.Pattern.Charged, shot.Attack);
        if (held)
        {
            for (int i = 0; i < 48; i++)
            {
                StepWallCancer(body);
                StepWallCancer(shot);
            }
            Assert.Equal(90, body.AttackTicks);
            Assert.Equal(4, body.AnimationSelector);
            Assert.Equal(7, shot.AnimationSelector);
        }
        player.PushKeys(Keys.NONE);
        StepWallCancer(body, held ? 89 : 1);
        StepWallCancer(shot);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        StepWallCancer(body);
        StepWallCancer(shot);
        Assert.Equal(new Vector(held ? -5 : -3, 0), shot.Velocity);
        Assert.Equal(held ? 8 : 4, (int)shot.ContactDamage);
        Assert.Equal(held ? 8 : 6, shot.AnimationSelector);
    }
}
