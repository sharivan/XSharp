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

    private XSharp.Engine.Parity.ContentObjectSlotPool MetaCapsuleSlots()
    {
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        return SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
    }

    [Fact]
    public void MetaCapsuleMissesTheShotAndSoundWhenAllEightRecordsAreBusy()
    {
        var body = PlaceMetaCapsule(3);
        var pool = MetaCapsuleSlots();
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceMetaCapsule(body, 36);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
        Assert.Empty(cues);
        pool.Release(2000, (0, 0));
        AdvanceMetaCapsule(body, 86);
        Assert.True(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
        Assert.Empty(cues);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(-1)]
    public void MetaCapsuleSplitRespectsSlotOrderAndRetainedFractions(int copyOrder)
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(1);
        player.Origin = body.Origin + (0, 72);
        var pool = MetaCapsuleSlots();
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        int parent = copyOrder < 0 ? 1 : 0;
        pool.Release(2000 + parent, (0.25, 0));
        AdvanceMetaCapsule(body, 36);
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        Assert.Equal(-100 + parent, shot.ControllerPriority);
        Assert.Equal(new Vector(100.25, 108), shot.Origin);
        Assert.False(pool.HasFree);
        CompleteSpawns();
        AdvanceMetaCapsule(shot);
        Assert.Equal(30, shot.Remaining);
        Assert.Equal(20, shot.CurrentAnimation.CurrentFrame);
        Assert.False(shot.Visible);
        // Selector 7 at $3F:96DD advances before the first submission.
        foreach (int pose in new[] { 20, 21, 21, 20, 20, 22, 22, 20 })
        {
            AdvanceMetaCapsule(shot);
            Assert.True(shot.Visible);
            Assert.Equal(pose, shot.CurrentAnimation.CurrentFrame);
        }
        AdvanceMetaCapsule(shot, 21);
        Assert.Equal(1, shot.Remaining);
        AdvanceMetaCapsule(shot);
        Assert.Equal(119, shot.Remaining);
        Assert.Equal(new Vector(0, 2), shot.Velocity);
        if (copyOrder != 0) pool.Release(2001 - parent, (0.75, 0));
        for (int i = 0; i < 48 && shot.Velocity.X == 0; i++)
            AdvanceMetaCapsule(shot);
        Assert.Equal(new Vector(2, 0), shot.Velocity);
        Assert.False(pool.HasFree);
        if (copyOrder == 0)
        {
            pool.Release(2001, (0, 0));
            AdvanceMetaCapsule(shot, 2);
            Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
            return;
        }
        var copy = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>(), other => other != shot);
        Assert.Equal(-100 + parent + copyOrder, copy.ControllerPriority);
        Assert.True(copy.InitializeInCurrentUpdate);
        CompleteSpawns();
        var initial = copy.Origin;
        Assert.Equal(new Vector(100.75, shot.Origin.Y), initial);
        Assert.Equal(new Vector(-2, 0), copy.Velocity);
        Assert.True(copy.Visible);
        Assert.Equal(20, copy.CurrentAnimation.CurrentFrame);
        int time = shot.Remaining + 1;
        Assert.Equal(time, copy.Remaining);
        if (copyOrder < 0)
        {
            AdvanceMetaCapsule(copy);
            Assert.Equal(initial, copy.Origin);
            Assert.Equal(time, copy.Remaining);
        }
        AdvanceMetaCapsule(copy);
        Assert.Equal(initial - (2, 0), copy.Origin);
        Assert.Equal(time - 1, copy.Remaining);
        AdvanceMetaCapsule(copy);
        Assert.Equal(21, copy.CurrentAnimation.CurrentFrame);
        copy.Kill();
        Assert.True(pool.TryAllocate(2010, out var reuse));
        Assert.Equal(0x1318 + 64 * (1 - parent), reuse.Address);
        Assert.Equal(192, reuse.FractionX);
    }

    [Fact]
    public void CarryArmPayloadConsumesTheLastSparkSlotAndKeepsItsOwnFractions()
    {
        var (arm, _) = SpawnCarryArmArena();
        var pool = MetaCapsuleSlots();
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        engine.Camera.SetOrigin((0x1480, 0x580), false);
        TickCarryArm(arm, 241);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        TickCarryArm(arm, 137);
        Assert.Equal(1, draws);
        Assert.Empty(engine.Entities.OfType<CarryArmPayload>());
        pool.Release(2007, (0.75, 0.25));
        TickCarryArm(arm, 255);
        Assert.Empty(engine.Entities.OfType<CarryArmPayload>());
        TickCarryArm(arm);
        Assert.Equal(2, draws);
        var payload = Assert.Single(engine.Entities.OfType<CarryArmPayload>());
        Assert.False(payload.SecondBay);
        Assert.Equal(0x14D8, payload.CameraEventSlotAddress);
        Assert.Equal(-93, payload.ControllerPriority);
        Assert.False(pool.HasFree);
        CompleteSpawns();
        TickCarryArm(payload, 420);
        Assert.True(payload.Released);
        Assert.Equal(new Vector(0x14B0 + 0.75, 0x588 + 0.25), payload.Origin);
        payload.Kill();
        Assert.True(pool.TryAllocate(2010, out var freed));
        Assert.Equal(0x14D8, freed.Address);
        Assert.Equal(192, freed.FractionX);
        Assert.Equal(64, freed.FractionY);
    }

    [Fact]
    public void MetaCapsuleKeepsTheLastRecordUntilTheRetirementPass()
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(0);
        var pool = MetaCapsuleSlots();
        for (int i = 0; i < 7; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        player.Origin = body.Origin + (100, -8);
        AdvanceMetaCapsule(body, 36);
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        shot.KillOnOffscreen = false;
        CompleteSpawns();
        engine.Camera.SetOrigin((256, 128), false);
        AdvanceMetaCapsule(shot, 1 + 30 + 118);
        Assert.Equal(1, shot.Remaining);
        Assert.False(shot.Visible);
        AdvanceMetaCapsule(shot);
        Assert.Equal(0, shot.Remaining);
        Assert.True(shot.Visible);
        Assert.False(shot.MarkedToRemove);
        Assert.False(pool.HasFree);
        var end = shot.Origin;
        AdvanceMetaCapsule(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(end, shot.Origin);
        Assert.Equal(1, pool.FreeCount);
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
