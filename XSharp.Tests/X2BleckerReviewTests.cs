using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void TickBlecker(Entity entity, int ticks = 1)
    {
        for (int i = 0; i < ticks; i++)
        {
            entity.PreThink();
            entity.DoFrame();
            entity.PostThink();
        }
    }

    [Fact]
    public void BleckerWaitsForTheStagePulseAndDelaysTheFirstIntegratedStep()
    {
        Prepare(typeof(Blecker));
        Target();
        var actor = (Blecker) Spawn(typeof(Blecker));
        actor.KillOnOffscreen = false;
        Assert.False(actor.UsesGenericController);
        Assert.Equal(18, (int) actor.Health);
        Assert.Equal(CollisionData.SOLID, actor.CollisionData);
        var start = actor.Origin;
        TickBlecker(actor, 140);
        Assert.Equal(start, actor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        Assert.Equal(BleckerPhase.Suspended, actor.Phase);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());

        actor.SignalRelease();
        TickBlecker(actor);
        Assert.Equal(BleckerPhase.Releasing, actor.Phase);
        Assert.Equal(start, actor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        TickBlecker(actor);
        Assert.Equal(BleckerPhase.Falling, actor.Phase);
        Assert.Equal(CollisionData.NONE, actor.CollisionData);
        Assert.Equal(start, actor.Origin);
        Assert.Equal(new Vector(0, -2), actor.Velocity);
        TickBlecker(actor);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-448)), actor.Velocity);
        Assert.Equal(start + actor.Velocity, actor.Origin);
        TickBlecker(actor, 7);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        Assert.Equal(start + (0, -7), actor.Origin);
        TickBlecker(actor);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), actor.Velocity);
    }

    [Fact]
    public void BleckerOpensOnImpactAndChangesOnlyTheNextReloadWhenSignaled()
    {
        Prepare(typeof(Blecker));
        Floor();
        Target();
        var actor = (Blecker) Spawn(typeof(Blecker));
        actor.KillOnOffscreen = false;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        actor.SignalRelease();
        for (int i = 0; i < 55 && !actor.Landed; i++)
            TickBlecker(actor);

        Assert.True(actor.Landed);
        Assert.Equal(BleckerPhase.Opening, actor.Phase);
        Assert.Equal(3, actor.BodyFrame);
        Assert.Equal(0x33, Assert.Single(cues).Command);
        Vector impact = actor.Origin;
        TickBlecker(actor, 13);
        Assert.Equal(3, actor.BodyFrame);
        TickBlecker(actor);
        Assert.Equal(4, actor.BodyFrame);
        TickBlecker(actor, 22);
        Assert.Equal(10, actor.BodyFrame);
        Assert.Equal(BleckerPhase.Opening, actor.Phase);
        TickBlecker(actor);
        Assert.Equal(BleckerPhase.Firing, actor.Phase);
        Assert.Equal(11, actor.BodyFrame);
        Assert.Equal(0, actor.Reload);
        TickBlecker(actor);
        Assert.Equal(60, actor.Reload);
        Assert.Equal(11, actor.BodyFrame);

        for (int i = 0; i < 4; i++)
        {
            actor.SignalRelease();
            TickBlecker(actor);
            Assert.Equal(59 - i, actor.Reload);
        }
        TickBlecker(actor, 55);
        Assert.Equal(1, actor.Reload);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TickBlecker(actor);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(impact.RoundToFloor() + (0, -20), shot.Origin);
        Assert.Equal(impact, actor.Origin);
        Assert.Equal(0, actor.Reload);
        Assert.Equal(0x7C, cues[1].Command);
        Assert.Equal("Overlay-5B", cues[1].Context);
        TickBlecker(actor);
        Assert.Equal(30, actor.Reload);
        TickBlecker(actor, 29);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        TickBlecker(actor);
        Assert.Equal(2, engine.Entities.OfType<EnemyShot>().Count());
        Assert.Single(cues, r => r.Command == 0x33);
    }

    [Theory]
    [InlineData(0, 60)]
    [InlineData(1, 50)]
    [InlineData(2, 40)]
    [InlineData(3, 30)]
    [InlineData(4, 30)]
    public void BleckerSamplesTheAlarmOnlyInTheFiringPhase(int alarmTicks, int nextReload)
    {
        Prepare(typeof(Blecker));
        Floor();
        Target();
        var actor = (Blecker) Spawn(typeof(Blecker));
        actor.KillOnOffscreen = false;
        actor.AlarmActive = true;
        Assert.True(actor.IgnoreShots);
        TickBlecker(actor, 2);
        Assert.True(actor.AcceptShots);
        for (int i = 0; i < 100 && actor.Phase != BleckerPhase.Firing; i++)
            TickBlecker(actor);
        Assert.Equal(BleckerPhase.Firing, actor.Phase);
        actor.AlarmActive = false;
        TickBlecker(actor);
        Assert.Equal(60, actor.Reload);
        actor.AlarmActive = true;
        TickBlecker(actor, alarmTicks);
        actor.AlarmActive = false;
        TickBlecker(actor, 60 - alarmTicks);
        Assert.Equal(0, actor.Reload);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        TickBlecker(actor);
        Assert.Equal(nextReload, actor.Reload);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 0, 3)]
    [InlineData(OriginalGame.X2, 9, 15)]
    [InlineData(OriginalGame.X2, 37, 127)]
    [InlineData(OriginalGame.X2, 38, 99)]
    [InlineData(OriginalGame.X1, 0, 99)]
    public void BleckerSelectsOnlyNativeX2ReceiverColumns(OriginalGame game, byte column, int expected)
    {
        var actor = new Blecker();
        var damage = (FixedSingle) typeof(Blecker).GetMethod("GetWeaponDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(actor, [new BleckerAttack(game, column), (FixedSingle) 99])!;
        Assert.Equal(expected, damage.Floor());
        Assert.True(actor.ReflectCrystalHunter);
    }

    private sealed class BleckerAttack(OriginalGame game, byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
    }

    [Theory]
    [InlineData(50)]
    [InlineData(150)]
    public void BleckerShotHasSixPixelContactRadiiThroughoutItsSixteenPixelSpin(int targetX)
    {
        Prepare(typeof(Blecker));
        var actor = (Blecker) Spawn(typeof(Blecker));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(actor, [new Vector(targetX, 80)]);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int frame = 0; frame < 4; frame++)
        {
            Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            Assert.Equal(shot.Origin, shot.Hitbox.Center);
            Assert.Equal((FixedSingle) 12, shot.Hitbox.Width);
            Assert.Equal((FixedSingle) 12, shot.Hitbox.Height);
            Assert.True(Touches(-6, 0));
            Assert.True(Touches(5, 0));
            Assert.True(Touches(0, -6));
            Assert.True(Touches(0, 5));
            Assert.False(Touches(-7, 0));
            Assert.False(Touches(6, 0));
            Assert.False(Touches(0, -7));
            Assert.False(Touches(0, 6));
            TickBlecker(shot);
        }

        bool Touches(int dx, int dy) => shot.IntersectsHitbox(shot.Origin + new Box(dx, dy, 1, 1));
    }

    [Fact]
    public void BleckerContactOverrideLeavesOtherSharedShotsAtTheirFrameSize()
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));
        var owner = Spawn(typeof(XSharp.Enemies.X1.LiftCannon));
        EnemyShot shot = engine.Entities.Create<EnemyShot>(new { Origin = new Vector(110, 100) });
        shot.Configure(owner);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(shot.Origin, shot.Hitbox.Center);
        Assert.Equal((FixedSingle) 8, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 8, shot.Hitbox.Height);
    }

    [Theory]
    [InlineData(150, 80, 768, 0)]
    [InlineData(100, 30, 0, -768)]
    [InlineData(150, 30, 541, -541)]
    [InlineData(50, 130, -542, 542)]
    public void BleckerAimsFromItsRaisedMuzzleAndLeavesAnIndependentTimedShot(int x, int y, int vx, int vy)
    {
        Prepare(typeof(Blecker));
        var actor = (Blecker) Spawn(typeof(Blecker));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(actor, [new Vector(x, y)]);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.True(shot.Beam);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.Beam); // PostSpawn reapplies the creation parameters.
        shot.KillOnOffscreen = false;
        var muzzle = new Vector(100, 80);
        var speed = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(speed, shot.Velocity);
        actor.Kill();
        TickBlecker(shot);
        Assert.Equal(muzzle + speed, shot.Origin);
        Assert.Equal(6, shot.CurrentAnimation.CurrentFrame);
        TickBlecker(shot, 3);
        Assert.Equal(0, shot.CurrentAnimation.CurrentFrame);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter & ~1);
        TickBlecker(shot, 21);
        Assert.True(shot.Visible);
        TickBlecker(shot);
        Assert.False(shot.Visible);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter | 1);
        TickBlecker(shot);
        Assert.True(shot.Visible);
        TickBlecker(shot, 17);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(speed, shot.Velocity);
        TickBlecker(shot);
        Assert.True(shot.MarkedToRemove);
    }
}
