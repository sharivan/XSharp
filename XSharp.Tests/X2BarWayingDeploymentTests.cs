using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BarWaying PlaceBarWaying(string stage, int x, int y)
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(BarWaying));
        var package = X2EncounterTerrain(stage, new Box(x - 40, (y & ~15) - 48, 80, 176));
        var placement = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x1B &&
            e.GetProperty("x").GetInt32() == x && e.GetProperty("y").GetInt32() == y);
        Target().Origin = (x - 64, y + 24);
        engine.Camera.SetOrigin(x, y, false);
        var parameter = placement.GetProperty("subtype").GetUInt16();
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x1B, engine, parameter, (x, y), out var placed));
        var body = Assert.IsType<BarWaying>(placed);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(body.Alive && body.CeilingMounted);
        return body;
    }

    private (BarWaying Body, BarWayingExtension Tip) OpenBarWaying(string stage, int x, int y, bool exhaustSlots = false)
    {
        var body = PlaceBarWaying(stage, x, y);
        if (exhaustSlots)
        {
            var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
            for (int i = 0; i < 13; i++)
                Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 100 + i }, out _));
            var last = new Scriver { Index = 113 };
            Assert.True(dispatcher.AllocateLinkedEnemy(last, out _));
            Assert.False(dispatcher.HasFreeEnemySlot);
            StepCrystalRoom(body, 54);
            Assert.Empty(engine.Entities.OfType<BarWayingExtension>());
            Assert.Equal(23, body.CurrentAnimation.CurrentFrame);
            dispatcher.ReleaseEnemySlot(last);
            StepCrystalRoom(body);
        }
        else StepCrystalRoom(body, 54);
        var tip = Assert.Single(engine.Entities.OfType<BarWayingExtension>());
        Assert.True(tip.Alive && tip.UpsideDown);
        return (body, tip);
    }

    [Theory]
    [InlineData("00", 4568, 574, 656, 96, 19)]
    [InlineData("00", 4888, 590, 640, 64, 10)]
    [InlineData("00", 5208, 590, 640, 64, 10)]
    [InlineData("04", 840, 1808, 1856, 64, 10)]
    public void BarWayingDeploymentTravelEndsFlushWithEachInstalledFloorAndExposesTheShaft(
        string stage, int x, int y, int floor, int height, int steps)
    {
        var (body, tip) = OpenBarWaying(stage, x, y);
        Assert.Equal(new Vector(x, y - 48), tip.Origin);
        Assert.Equal(15, tip.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, 3.5), tip.Velocity);
        for (int i = 1; i <= steps; i++)
        {
            StepCrystalRoom(tip);
            StepCrystalRoom(body);
            if (i < steps) Assert.Equal(new Vector(x, y - 48 + i * 3.5), tip.Origin);
            Assert.Equal(i * 7 / 2, tip.Motion.Extension);
            Assert.Equal(i < 8 ? 32 : i < 18 ? 64 : 96, body.Hitbox.Height.Floor());
            Assert.Equal(15 + (i % 12) / 2, tip.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal(Vector.NULL_VECTOR, tip.Velocity);
        Assert.Equal(floor - 64, tip.PixelOrigin.Y.Floor());
        Assert.False(tip.Motion.Linked);
        for (int i = steps; i <= 24 && !tip.Motion.Linked; i++) StepCrystalRoom(tip);
        Assert.True(tip.Motion.Linked);
        StepCrystalRoom(body);
        Assert.Equal(27, body.Health.Floor());
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.Equal(2, tip.ContactDamage.Floor());
        Assert.Equal(15, tip.CurrentAnimation.CurrentFrame);
        Assert.Equal(floor, tip.CollisionBox.Bottom.Floor());
        Assert.Equal(24, tip.Hitbox.Width.Floor());
        Assert.Equal(floor, tip.PlayerDamageBox.Bottom.Floor());
        Assert.Equal(8, tip.PlayerDamageBox.Width.Floor());
        Assert.Equal(112, tip.PlayerDamageBox.Height.Floor());
        Assert.True(tip.OwnsWeaponCollisionPass);
        Assert.Equal(y - 16, body.Hitbox.Top.Floor());
        Assert.Equal(height, body.Hitbox.Height.Floor());
        Assert.Equal(24, body.Hitbox.Width.Floor());
        StepCrystalRoom(body, 10);
        Assert.Equal(27, body.Health.Floor());
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(x, y), body.PixelOrigin);
    }

    [Fact]
    public void BarWayingBeforeExtensionEmitsAroundTheBody()
    {
        var body = PlaceBarWaying("00", 4568, 574);
        PrepareBeetronEffects();
        var clock = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        body.Health = 0;
        Assert.False(body.MarkedToRemove);
        engine.RNG.UpdateSeed(0x0D37);
        clock.AlignLogicClock(0);
        StepCrystalRoom(body, 8);
        Assert.Equal(new Vector(4576, 590), Assert.Single(engine.Entities.OfType<X2EnemyExplosion>()).PixelOrigin);
        Assert.Empty(engine.Entities.OfType<BarWayingExtension>());
        StepCrystalRoom(body, 52);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(7, engine.Entities.OfType<X2EnemyExplosion>().Count());
    }

    [Theory]
    [InlineData(4568, 574, false)]
    [InlineData(4888, 590, false)]
    [InlineData(5208, 590, false)]
    [InlineData(4568, 574, true)]
    public void BarWayingDeploymentBlinksForSixtyVisitsWithOnlyOneEmitter(int x, int y, bool full)
    {
        var (body, tip) = OpenBarWaying("00", x, y);
        StepCrystalRoom(tip, 25);
        StepCrystalRoom(body);
        Assert.True(tip.Motion.Linked);
        PrepareBeetronEffects();
        if (full)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(400 + i, out _));
        }
        var clock = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        body.Health = 1;
        var shot = X2ContactBullet(body, 0, 0);
        shot.Hit(body);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove || tip.MarkedToRemove);
        var anchor = tip.PixelOrigin;
        StepCrystalRoom(tip);
        Assert.Equal(0, tip.ContactDamage.Floor());
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        engine.RNG.UpdateSeed(0x0D37);
        for (int t = 1; t <= 60; t++)
        {
            clock.AlignLogicClock((byte)(t - 1));
            StepCrystalRoom(body);
            TickSandActor(tip);
            engine.CompleteGameplaySpawns();
            Assert.Equal(t == 60, body.MarkedToRemove);
            Assert.Equal(t == 60, tip.MarkedToRemove);
            if (t == 60) break;
            Assert.Equal((t & 1) == 0, body.Visible);
            Assert.Equal(body.Visible, tip.Visible);
            Assert.Equal(anchor, tip.PixelOrigin);
            Assert.Equal(full ? 0 : t / 8, engine.Entities.OfType<X2EnemyExplosion>().Count());
        }
        Assert.Equal(3, cues.Count(c => c.Command is 0x23 or 0x26));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(24)]
    [InlineData(60)]
    [InlineData(76)]
    public void BarWayingDeploymentRealPurpleBusterReachesTheBodyOverTheWholeDeployedReceiver(int dy)
    {
        var (body, tip) = OpenBarWaying("00", 4568, 574);
        StepCrystalRoom(tip, 25);
        StepCrystalRoom(body);
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        PrepareFacingSprite<X2PurpleBuster>("X Weapons", BusterProfile.X2.Sequence("ArmCore"), 4);
        var shot = engine.Entities.Create<X2PurpleBuster>(new
        {
            Origin = body.PixelOrigin + (-8, dy),
            PlayerOwner = engine.Player,
            InitialDirection = Direction.RIGHT
        }).Target;
        shot.Spawn();
        engine.CompleteGameplaySpawns();
        var point = shot.Origin;
        shot.Origin = point + (64, 0);
        Assert.False(shot.CanHit(body));
        StepCrystalRoom(body);
        Assert.Equal(27, body.Health.Floor());
        Assert.Equal(0, shot.OriginalState.DamageFlags);
        shot.Origin = point;
        Assert.True(shot.CanHit(body));
        StepCrystalRoom(body);
        Assert.Equal(17, body.Health.Floor());
        Assert.Equal(1, shot.OriginalState.DamageFlags);
        Assert.False(tip.MarkedToRemove);
    }

    [Fact]
    public void BarWayingDeploymentKeepsTheBodyInFrontAndRetriesTheLastEnemySlot()
    {
        var (body, tip) = OpenBarWaying("04", 840, 1808, exhaustSlots: true);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.False(dispatcher.HasFreeEnemySlot);
        Assert.Equal(body.Layer, tip.Layer);
        Assert.True(tip.Priority < body.Priority);
        Assert.Equal(114, tip.ControllerPriority);
        body.Kill();
        Assert.True(tip.MarkedToRemove);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 200 }, out var first));
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 201 }, out var last));
        Assert.Equal(0xD18, first.Address);
        Assert.Equal(0x1098, last.Address);
        Assert.False(dispatcher.HasFreeEnemySlot);
    }

    [Theory]
    [InlineData(true, -48, 1)]
    [InlineData(false, 48, -1)]
    public void BarWayingDeploymentReversesTheBodyPivotSeparatelyFromTravel(bool inverted, int offset, int sign)
    {
        var tip = new BarWayingTipMotion((100, 150), inverted, bodyPivot: true);
        Assert.Equal(150 + offset, tip.Origin.Y.Floor());
        for (int i = 1; i <= 20; i++)
        {
            tip.Advance(_ => false);
            Assert.Equal(new Vector(100, 150 + offset + i * 3.5 * sign), tip.Origin);
            Assert.Equal(i * 7 / 2, tip.Extension);
        }
    }
}
