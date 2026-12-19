using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using ProbeShot = XSharp.Tests.LadderGapPhysicsTests.WeaponPolicyProbeShot;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WalkBlaster SpawnWalkBlaster(int playerX = 150, bool support = true)
    {
        Floor();
        for (int x = 0; x < (support ? 320 : 128); x += 16)
            engine.World.ForegroundLayout.AddMap((x, 112), CollisionData.SOLID);
        Target().Origin = (playerX, 100);
        Prepare(typeof(WalkBlaster));
        var body = (WalkBlaster) Spawn(typeof(WalkBlaster));
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickWalkBlaster(Entity entity, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            entity.PreThink();
            entity.DoFrame();
            entity.PostThink();
        }
    }

    [Fact]
    public void X3WalkBlasterStepsOncePerFlagAndReversesGaitAtUnsupportedEdge()
    {
        var body = SpawnWalkBlaster(support: false);
        Assert.False(body.UsesGenericController);
        Assert.Equal(new Vector(100, 90), body.Origin);
        Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body);
        Assert.Equal(18, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 11);
        Assert.Equal(new Vector(100, 90), body.Origin);
        TickWalkBlaster(body);
        Assert.Equal(15, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(99, 90), body.Origin);
        Assert.Equal(Direction.RIGHT, body.Direction);
        TickWalkBlaster(body, 3);
        Assert.Equal(new Vector(99, 90), body.Origin);
        TickWalkBlaster(body);
        Assert.Equal(new Vector(97, 90), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Theory]
    [InlineData(150, 1)]
    [InlineData(50, -1)]
    public void X3WalkBlasterSeventhEndTickBeginsTwoHeightSalvo(int playerX, int facing)
    {
        var body = SpawnWalkBlaster(playerX);
        TickWalkBlaster(body, 109);
        Assert.Equal(18, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100 + facing * 24, 90), body.Origin);
        TickWalkBlaster(body);
        Assert.Equal(6, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 35);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        var upper = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(body.Origin + (32 * facing, -3), upper.Origin);
        Assert.Equal(new Vector(3 * facing, 0), upper.LaunchVelocity);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 40);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        var lower = Assert.Single(engine.Entities.OfType<EnemyShot>(), shot => shot != upper);
        Assert.Equal(body.Origin + (4 * facing, 16), lower.Origin);
        Assert.Equal(new Vector(3 * facing, 0), lower.LaunchVelocity);
        Assert.Equal(25, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body, 69);
        Assert.Equal(5, body.CurrentAnimation.CurrentFrame);
        TickWalkBlaster(body);
        Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
    }

    [Theory]
    [InlineData(211, true)]
    [InlineData(212, false)]
    public void X3WalkBlasterReactsOnlyToRisingNearbyShotCount(int playerX, bool reacts)
    {
        var body = SpawnWalkBlaster(playerX);
        var type = typeof(ProbeShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var probe = engine.Entities.Create<ProbeShot>().Target;
        probe.Prepare(engine.Player);
        TickWalkBlaster(body);
        Assert.Equal(reacts ? 0 : 17, body.CurrentAnimation.CurrentFrame);
        engine.Player.Origin = (150, 100);
        TickWalkBlaster(body, 39);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        if (!reacts)
        {
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Equal(15, body.CurrentAnimation.CurrentFrame);
            return;
        }
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(body.Origin + (4, 16), shot.Origin);
        TickWalkBlaster(body, 28);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        TickWalkBlaster(body);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
        probe.Kill();
        TickWalkBlaster(body, 29);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
    }

    [Fact]
    public void X3WalkBlasterShotHasTwoTickFramesAndFiniteIndependentFlight()
    {
        var body = SpawnWalkBlaster();
        TickWalkBlaster(body, 146);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        shot.CheckTouchingEntities = false;
        body.Kill();
        Vector start = shot.Origin;
        Assert.Equal((FixedSingle) 1, shot.ContactDamage);
        TickWalkBlaster(shot);
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        TickWalkBlaster(shot);
        Assert.Equal((FixedSingle) 14, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal(start + (6, 0), shot.Origin);
        TickWalkBlaster(shot, 62);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal((FixedSingle) 0, shot.ContactDamage);
        TickWalkBlaster(shot, 31);
        Assert.False(shot.MarkedToRemove);
        TickWalkBlaster(shot);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void X3WalkBlasterQueuesLethalDamageBeforeTheNextShot()
    {
        var body = SpawnWalkBlaster();
        PrepareEnemyExplosion();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        TickWalkBlaster(body, 145);
        engine.Player.Hurt(body, body.Health);
        Assert.Equal((FixedSingle) 0, body.Health);
        Assert.Equal((FixedSingle) 0, body.ContactDamage);
        Assert.False(body.MarkedToRemove);
        TickWalkBlaster(body);
        Assert.True(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
