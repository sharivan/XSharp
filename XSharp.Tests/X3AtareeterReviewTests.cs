using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Atareeter PrepareCombatAtareeter(int sign = 1)
    {
        var actor = SpawnAtareeter(sign * 30);
        EnableX3ProjectileSlots();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareVictoroidEffects();
        return actor;
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void AtareeterCombatSubmitsTheCurrentBoxBeforeScanningTheFirstWeapon(int sign)
    {
        var actor = PrepareCombatAtareeter(sign);
        var player = CreateX3ContactTarget();
        player.Origin = actor.Origin;
        var last = ArmNotorProbe(actor.Origin + (0, -8), 2);
        var first = ArmNotorProbe(last.Origin, 9);
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(first.Index, 0, out _));
        Assert.True(engine.X3WeaponPool().Pool.TryAllocateAt(last.Index, 8, out _));
        AdvanceAtareeter(actor, 1);
        Assert.Equal(actor.Origin + (sign, -9), actor.Hitbox.Center);
        Assert.Equal(44, actor.Hitbox.Width.Floor());
        Assert.Equal(18, actor.Hitbox.Height.Floor());
        Assert.Equal(1, first.Hits);
        Assert.Equal(0, last.Hits);
        Assert.Equal(15, actor.Health.Floor());
        Assert.False(actor.TerrainEatingEnabled);
        Assert.Equal(8, Assert.Single(player.Contacts));
        first.Kill();
        AdvanceAtareeter(actor, 1);
        Assert.Equal(1, last.Hits);
        Assert.Single(player.Contacts);
        Assert.False(actor.MarkedToRemove);
    }

    [Theory]
    [InlineData(1036, 190, null)]
    [InlineData(1037, 191, typeof(SmallHealthRecover))]
    [InlineData(522, 230, typeof(SmallHealthRecover))]
    [InlineData(523, 231, typeof(SmallAmmoRecover))]
    [InlineData(424, 255, typeof(LifeUp))]
    public void AtareeterCombatDefeatConsumesFourRejectedSelectorsBeforeDrop(ushort seed, int roll, Type? expected)
    {
        var actor = PrepareCombatAtareeter();
        if (expected != null) PrepareDropSheet(expected);
        engine.RNG.UpdateSeed(seed);
        var draws = new List<int>();
        engine.RNG.Advanced += (_, value) => draws.Add(value & 255);
        var shot = ArmNotorProbe(actor.Origin + (0, -9), 2);
        AdvanceAtareeter(actor, 1);
        Assert.Equal(1, shot.Hits);
        Assert.Empty(draws);
        Assert.False(actor.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        AdvanceAtareeter(actor, 1);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(5, draws.Count);
        Assert.Equal(roll, draws[4]);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        var items = engine.Entities.OfType<Item>();
        if (expected == null) Assert.Empty(items);
        else Assert.IsType(expected, Assert.Single(items));
    }

    [Theory]
    [InlineData(-33, false)]
    [InlineData(-32, true)]
    [InlineData(287, true)]
    [InlineData(288, false)]
    public void AtareeterCombatChecksSubmissionAfterMovingBeforeWeaponContact(int x, bool inside)
    {
        var actor = PrepareCombatAtareeter();
        AdvanceAtareeter(actor, 28);
        actor.KillOnOffscreen = true;
        var point = engine.WorldCameraLeftTop + (x, 100);
        actor.Origin = point - actor.Velocity;
        var probe = ArmNotorProbe(point + (0, -9));
        AdvanceAtareeter(actor, 1);
        Assert.Equal(point, actor.Origin);
        Assert.Equal(inside ? 1 : 0, probe.Hits);
        if (inside) return;
        Assert.False(actor.Visible);
        Assert.False(actor.MarkedToRemove);
        AdvanceAtareeter(actor, 1);
        Assert.True(actor.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
    }

    [Fact]
    public void AtareeterCombatDrillFreezesMotionAndContactUntilRecovery()
    {
        var actor = PrepareCombatAtareeter();
        PrepareAtareeterTerrain().AddMap((112, 96), CollisionData.SOLID);
        AdvanceAtareeter(actor, 28);
        var player = CreateX3ContactTarget();
        player.Origin = actor.Origin;
        var shot = ArmNotorProbe(actor.Origin + (0, -9), 14);
        AdvanceAtareeter(actor, 1);
        Assert.Equal(1, shot.Hits);
        shot.Kill();
        var start = actor.Origin;
        player.Contacts.Clear();
        AdvanceAtareeter(actor, 17);
        Assert.Equal(start, actor.Origin);
        Assert.Empty(player.Contacts);
        AdvanceAtareeter(actor, 1);
        Assert.Equal(start + (0.125, 0), actor.Origin);
        Assert.Equal(8, Assert.Single(player.Contacts));
    }

    [Theory]
    [InlineData(1, 8, 40)]
    [InlineData(-1, 8, 40)]
    [InlineData(1, 7, 40)]
    [InlineData(-1, 8, 1)]
    [InlineData(1, 8, 0)]
    public void AtareeterCombatChewsAfterTheTrailAndBeforeAColumnNineHit(int sign, long frame, int free)
    {
        var layout = PrepareAtareeterTerrain();
        for (int i = 0; i <= 0x19; i++) layout.AddMap(CollisionData.SOLID);
        layout.SetMap((96, 96), layout.GetMapByID(0x19));
        var actor = PrepareCombatAtareeter(sign);
        typeof(Atareeter).GetField("originalTerrain", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, true);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = free; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        AdvanceAtareeter(actor, 28);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame);
        ArmNotorProbe(actor.Origin + (0, -9), 9);
        engine.RNG.UpdateSeed(523);
        var draws = new List<int>();
        engine.RNG.Advanced += (_, value) => draws.Add(value & 255);
        AdvanceAtareeter(actor, 1);
        Assert.Same(layout.GetMapByID(0x17), layout.GetMapFrom((100, 108)));
        Assert.False(actor.TerrainEatingEnabled);
        Assert.Equal(new[] { 17, 35, 89 }, draws);
        CompleteSpawns();
        var trails = engine.Entities.OfType<X3MovementTrail>().OrderBy(e => e.Index).ToArray();
        Assert.Equal(frame == 8 ? System.Math.Min(free, 2) : 0, trails.Length);
        for (int i = 0; i < trails.Length; i++)
        {
            Assert.Equal(actor.Origin.RoundToFloor() + (i == 0 ? sign * 10 : 0, 4), trails[i].Origin);
            Assert.Equal(new Vector(0, -0.25), trails[i].Velocity);
        }
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(e => e.Index);
        Assert.Equal(free < 3 ? Array.Empty<int>() : new[] { 6, 4, 6 }, pieces.Select(e => e.CurrentAnimation.CurrentFrame));
    }

    private Layout PrepareAtareeterTerrain()
    {
        // SetMap and SetMapLocal each request scenes. Keep the map IDs available for the stage 8 fixture.
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        return engine.World.ForegroundLayout;
    }

    private Atareeter SpawnAtareeter(int offset = 30)
    {
        Prepare(typeof(Atareeter));
        Target().Origin = (100 + offset, 100);
        var actor = (Atareeter) Spawn(typeof(Atareeter));
        actor.KillOnOffscreen = false;
        return actor;
    }

    private static void AdvanceAtareeter(Atareeter actor, int count)
    {
        for (int tick = 0; tick < count; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(-1, -1)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    public void AtareeterFacesOnceAndTakesItsFirstStepAfterTheOpeningMarker(int offset, int sign)
    {
        var actor = SpawnAtareeter(offset);
        Assert.Equal(sign < 0 ? Direction.LEFT : Direction.RIGHT, actor.Direction);
        engine.Player.Origin = (100 - sign * 40, 100);
        AdvanceAtareeter(actor, 21);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        AdvanceAtareeter(actor, 1);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        AdvanceAtareeter(actor, 5);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        AdvanceAtareeter(actor, 1);
        var step = new Vector(FixedSingle.FromSubpixels(sign * 32), 0);
        Assert.Equal(new Vector(100, 100), actor.Origin);
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(2, actor.CurrentAnimation.CurrentFrame);

        // No supporting cell. Motion still precedes the decision to close.
        AdvanceAtareeter(actor, 1);
        var stopped = new Vector(100, 100) + step;
        Assert.Equal(stopped, actor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        AdvanceAtareeter(actor, 5);
        Assert.Equal(2, actor.CurrentAnimation.CurrentFrame);
        AdvanceAtareeter(actor, 1);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        AdvanceAtareeter(actor, 6);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        AdvanceAtareeter(actor, 30);
        Assert.Equal(stopped, actor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(1, 0, 0, false)]
    [InlineData(1, 0, 1, true)]
    [InlineData(-1, 0, 2, true)]
    [InlineData(1, 0, 3, false)]
    [InlineData(-1, 0, 4, false)]
    [InlineData(-1, 0, 5, true)]
    [InlineData(1, 1, 0x3B, false)]
    [InlineData(-1, 0x80, 0x3B, true)]
    [InlineData(1, 0x81, 0x3B, false)]
    [InlineData(1, 0, 0x83, false)]
    public void AtareeterChecksMaskedCollisionCodesAtBothLeadingPoints(int sign, int upper, int lower, bool advances)
    {
        var layout = PrepareAtareeterTerrain();
        int x = sign > 0 ? 112 : 64;
        var high = layout.AddMap((x, 80), (CollisionData) upper);
        var low = layout.AddMap((x, 96), (CollisionData) lower);
        // The first definition (ID 0) is a real map. Native Y=95 is its last row.
        Assert.Equal(0, high.ID);
        Assert.Same(high, layout.GetMapFrom(new Vector(x, 95) + Consts.WORLD_OFFSET));
        Assert.Same(low, layout.GetMapFrom(new Vector(x, 96) + Consts.WORLD_OFFSET));
        var actor = SpawnAtareeter(sign * 30);
        AdvanceAtareeter(actor, 30);
        var step = new Vector(FixedSingle.FromSubpixels(sign * 32), 0);
        Assert.Equal(advances ? step : Vector.NULL_VECTOR, actor.Velocity);
        Assert.Equal(new Vector(100, 100) + step + (advances ? step : Vector.NULL_VECTOR), actor.Origin);
    }

    [Theory]
    [InlineData(1, 106, 128)]
    [InlineData(-1, 134, 96)]
    public void AtareeterLowerProbeCrossesTheTileBoundaryAtTwentyTwoPixels(int sign, int startX, int floorX)
    {
        var actor = SpawnAtareeter(sign * 30);
        actor.Origin = (startX, 94);
        PrepareAtareeterTerrain().AddMap((floorX, 96), CollisionData.SOLID);
        AdvanceAtareeter(actor, 29);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * 32), 0), actor.Velocity);
    }

    private sealed class AtareeterHit(OriginalGame game, byte column, bool native = true) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => native;
    }

    [Theory]
    [InlineData(OriginalGame.X3, 8, true, 0, true)]
    [InlineData(OriginalGame.X3, 9, true, 15, false)]
    [InlineData(OriginalGame.X3, 10, true, 9, true)]
    [InlineData(OriginalGame.X3, 37, true, 127, true)]
    [InlineData(OriginalGame.X3, 38, true, 7, true)]
    [InlineData(OriginalGame.X2, 9, true, 7, true)]
    [InlineData(OriginalGame.X3, 9, false, 7, true)]
    public void AtareeterOnlyDisablesEatingOnANativeX3ColumnNineHit(
        OriginalGame game, byte column, bool native, int expectedDamage, bool enabled)
    {
        var actor = SpawnAtareeter();
        var hit = new AtareeterHit(game, column, native);
        Assert.Equal((FixedSingle) expectedDamage, actor.ResolvePersistentWeaponDamage(hit, 7));
        Assert.Equal((FixedSingle) 0, actor.ResolvePersistentWeaponDamage(hit, 0));
        actor.Health = 200;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(hit, true);
        hit.Hurt(actor, 7);
        Assert.Equal((FixedSingle) (200 - expectedDamage), actor.Health);
        Assert.Equal(enabled, actor.TerrainEatingEnabled);
    }

    [Theory]
    [InlineData(0x14, 0x15, true, false)]
    [InlineData(0x15, 0x3B, true, true)]
    [InlineData(0x16, 0x3B, true, true)]
    [InlineData(0x17, 0x3E, true, false)]
    [InlineData(0x18, 0x3B, true, true)]
    [InlineData(0x19, 0x3B, true, true)]
    [InlineData(0x1A, 0x3B, true, false)]
    [InlineData(0x15, 0x80, true, false)]
    [InlineData(0x15, 0xBF, true, false)]
    [InlineData(0x15, 0x3B, false, false)]
    public void AtareeterChecksTheStageMapIdSeparatelyFromCollisionBeforeClosing(
        int id, int collision, bool eating, bool replace)
    {
        var layout = PrepareAtareeterTerrain();
        for (int i = 0; i <= 0x1A; i++)
            layout.AddMap();
        var original = layout.GetMapByID(id);
        original.CollisionData = (CollisionData) collision;
        layout.SetMap((96, 96), original);
        layout.SetMap((160, 96), original);
        var actor = SpawnAtareeter();
        // Supply the stage context for this in-memory layout without loading a campaign.
        typeof(Atareeter).GetField("originalTerrain", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, true);
        actor.TerrainEatingEnabled = eating;
        AdvanceAtareeter(actor, 28);
        Assert.Same(original, layout.GetMapFrom((100, 108)));
        AdvanceAtareeter(actor, 1);
        Assert.Same(replace ? layout.GetMapByID(0x17) : original, layout.GetMapFrom((100, 108)));
        Assert.Same(original, layout.GetMapFrom((160, 96)));
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
    }

    [Theory]
    [InlineData(87, true)]
    [InlineData(88, false)]
    public void AtareeterEatsTheSameNativeRowItProbedAtTheMapBoundary(int y, bool eatsUpper)
    {
        var layout = PrepareAtareeterTerrain();
        for (int i = 0; i <= 0x19; i++)
            layout.AddMap(CollisionData.SOLID);
        var upper = layout.GetMapByID(0x15);
        var lower = layout.GetMapByID(0x16);
        var replacement = layout.GetMapByID(0x17);
        layout.SetMap((96, 80), upper);
        layout.SetMap((96, 96), lower);
        var actor = SpawnAtareeter();
        actor.Origin = (100, y);
        typeof(Atareeter).GetField("originalTerrain", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, true);
        AdvanceAtareeter(actor, 29);
        Assert.Same(eatsUpper ? replacement : upper, layout.GetMapFrom((100, 80)));
        Assert.Same(eatsUpper ? lower : replacement, layout.GetMapFrom((100, 96)));
    }

    [Fact]
    public void AtareeterDoesNotEraseCustomTerrainWithANumericCollisionMatch()
    {
        var layout = PrepareAtareeterTerrain();
        var original = layout.AddMap((96, 96), (CollisionData) 0x15);
        var actor = SpawnAtareeter();
        AdvanceAtareeter(actor, 29);
        Assert.Same(original, layout.GetMapFrom((100, 108)));
    }
}
