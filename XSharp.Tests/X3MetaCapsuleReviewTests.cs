using Moq;
using XSharp.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceMetaCapsule(Sprite actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Fact]
    public void MetaCapsuleMissesTheShotAndSoundWhenAllEightRecordsAreBusy()
    {
        var body = PlaceMetaCapsule(3);
        var pool = EnableX3ProjectileSlots();
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceMetaCapsule(body, 36);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
        Assert.Empty(cues);
        pool.Release(2000, (0, 0));
        AdvanceMetaCapsule(body, 86);
        Assert.False(body.CheckTouchingEntities);
        AdvanceMetaCapsule(body);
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
        var pool = EnableX3ProjectileSlots();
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
        var pool = EnableX3ProjectileSlots();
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
        var pool = EnableX3ProjectileSlots();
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

    [Fact]
    public void MetaCapsuleSwitchesBetweenReceiver0DAnd04AtExtensionAndRetraction()
    {
        var body = PlaceMetaCapsule(2);
        byte[] open = [3, 5, 30, 9, 18, 4, 5, 9, 0, 15, 9, 5, 0, 15, 2, 9, 9, 5, 15,
            30, 9, 0, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
        AdvanceMetaCapsule(body, 21);
        for (byte i = 0; i < open.Length; i++)
        {
            var shot = new DrimoleAttack(i) { Alive = true };
            Assert.Equal(0, body.ResolvePersistentWeaponDamage(shot, 99).Floor());
            shot.Hurt(body, 99);
            Assert.Equal(i is not (8 or 12 or 21 or 30), shot.Reflected);
            Assert.Equal(5, body.Health.Floor());
        }
        AdvanceMetaCapsule(body);
        for (byte i = 0; i < open.Length; i++)
            Assert.Equal(open[i], body.ResolvePersistentWeaponDamage(new DrimoleAttack(i), 99).Floor());
        Assert.Equal(7, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X2, 0, true), 7).Floor());
        var attack = new Receiver02Shot(OriginalGame.X3, 0, true) { Alive = true };
        attack.Hurt(body, 1);
        Assert.Equal(2, body.Health.Floor());
        AdvanceMetaCapsule(body, 78);
        Assert.Equal(3, body.ResolvePersistentWeaponDamage(attack, 1).Floor());
        AdvanceMetaCapsule(body);
        Assert.Equal(0, body.ResolvePersistentWeaponDamage(attack, 1).Floor());
    }

    [Theory]
    [InlineData(0, 132)]
    [InlineData(1, 68)]
    public void MetaCapsuleMountUsesTheExistingPoseOnlyWhileOpening(ushort variant, int y)
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(variant);
        CompleteSpawns();
        var mount = Assert.Single(engine.Entities.OfType<SpriteEffect>(), e => e.SpriteSheetName == body.SpriteSheetName);
        Assert.Equal(new Vector(100, y), mount.Origin);
        Assert.Equal(variant != 0, mount.UpsideDown);
        // $02:F70A clears the priority bits only on this small effect.
        Assert.Equal((byte)0, mount.OriginalObjectPriority);
        Assert.Equal(-2, mount.ObjectPlane);
        Assert.Equal(0, body.ObjectPlane);
        // $06:C079 has center Y +2, negated once on ceiling mounts.
        Assert.Equal(variant == 0 ? 93 : 89, body.Hitbox.Top.Floor());
        Assert.Equal(variant == 0 ? 111 : 107, body.Hitbox.Bottom.Floor());
        Assert.Equal(23, mount.CurrentAnimation.CurrentFrame);
        player.Origin = (180, 100);
        AdvanceMetaCapsule(body, 20);
        AdvanceMetaCapsule(mount);
        Assert.False(mount.MarkedToRemove);
        AdvanceMetaCapsule(body);
        AdvanceMetaCapsule(mount);
        Assert.True(mount.MarkedToRemove);
    }

    [Fact]
    public void MetaCapsuleOffscreenExitDoesNotReleaseASparkOrBreakTheBody()
    {
        Floor();
        var body = PlaceMetaCapsule(3);
        AdvanceMetaCapsule(body, 35);
        body.Origin = engine.WorldCameraLeftTop + (288, 112);
        AdvanceMetaCapsule(body);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleShot>());
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        AdvanceMetaCapsule(body);
        Assert.True(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MetaCapsuleLethalHitCancelsContactAndOnlyInvalidatesSuspendedSparks(bool launched)
    {
        Floor();
        var player = CreateX3ContactTarget();
        player.Origin = (200, 108);
        var body = PlaceMetaCapsule(3);
        EnableX3ProjectileSlots();
        PrepareVictoroidEffects();
        AdvanceMetaCapsule(body, 36);
        CompleteSpawns();
        var spark = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(spark, launched ? 31 : 2);
        player.Origin = body.Origin;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var shot = ArmNotorProbe(body.Origin, 3);
        AdvanceMetaCapsule(body);
        Assert.Equal(1, shot.Hits);
        Assert.Empty(player.Contacts);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove);
        Assert.False(body.CheckTouchingEntities);
        AdvanceMetaCapsule(spark);
        Assert.Equal(launched, spark.CheckTouchingEntities);
        AdvanceMetaCapsule(spark);
        Assert.Equal(!launched, spark.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        int rolls = 0;
        engine.RNG.UpdateSeed(0);
        engine.RNG.Advanced += (_, _) => rolls++;
        AdvanceMetaCapsule(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(8, rolls);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        CompleteSpawns();
        Assert.All(engine.Entities.OfType<X3ShatterPiece>(), piece => Assert.True(piece.UpsideDown));
        Assert.Equal(new[] { 24, 25, 26, 26, 26, 27, 27 },
            engine.Entities.OfType<X3ShatterPiece>().Select(e => e.CurrentAnimation.CurrentFrame));
    }

    [Fact]
    public void MetaCapsuleSparkTestsThePreviousSubmissionAndKeepsFlyingAfterContact()
    {
        Floor();
        var player = CreateX3ContactTarget();
        var body = PlaceMetaCapsule(3);
        EnableX3ProjectileSlots();
        player.Origin = (180, 100);
        AdvanceMetaCapsule(body, 36);
        CompleteSpawns();
        var spark = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        player.Origin = spark.Origin;
        player.AcceptContact = true;
        AdvanceMetaCapsule(spark, 2);
        Assert.True(spark.Visible);
        Assert.Empty(player.Contacts);
        AdvanceMetaCapsule(spark);
        Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.False(spark.MarkedToRemove);
        Assert.Equal(28, spark.Remaining);
    }

    [Theory]
    [InlineData(3, 347, 219, null)]
    [InlineData(3, 348, 220, typeof(SmallAmmoRecover))]
    [InlineData(3, 605, 243, typeof(SmallAmmoRecover))]
    [InlineData(3, 606, 244, typeof(BigAmmoRecover))]
    [InlineData(13, 87, 127, typeof(SmallHealthRecover))]
    [InlineData(22, 88, 128, typeof(BigHealthRecover))]
    [InlineData(7, 87, 127, typeof(SmallAmmoRecover))]
    [InlineData(16, 88, 128, typeof(BigAmmoRecover))]
    public void MetaCapsuleRollsAfterSevenDebrisAttemptsEvenWhenTheirPoolIsFull(
        byte column, ushort seed, int roll, Type expected)
    {
        Floor();
        var body = PlaceMetaCapsule(3);
        PrepareVictoroidEffects();
        if (expected != null) PrepareDropSheet(expected);
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        AdvanceMetaCapsule(body, 22);
        engine.RNG.UpdateSeed(seed);
        new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true }.Hurt(body, 1);
        Assert.Equal(seed, engine.RNG.Value);
        AdvanceMetaCapsule(body);
        Assert.Equal(roll, engine.RNG.Value & 255);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(expected, engine.Entities.OfType<Item>().SingleOrDefault()?.GetType());
    }

    [Theory]
    [InlineData((ushort)0)]
    [InlineData((ushort)1)]
    [InlineData((ushort)3)]
    public void MetaCapsuleMountOccludesTheBodyBeforeTerrainComposition(ushort variant)
    {
        PrepareRegionSheet(typeof(MetaCapsule));
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(variant);
        CompleteSpawns();
        var mount = Assert.Single(engine.Entities.OfType<MetaCapsuleMount>());
        var renderer = Mock.Get(engine);
        renderer.Setup(t => t.TryRenderRegion(It.IsAny<ITexture>(), It.IsAny<Palette>(),
            It.IsAny<FadingControl>(), It.IsAny<Box>(), It.IsAny<Vector>(),
            It.IsAny<XSharp.Math.Geometry.Matrix>())).Returns(true);
        var calls = renderer.Invocations;
        void Draw(int? height)
        {
            calls.Clear();
            body.Render(null!);
            if (!height.HasValue)
            {
                Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.TryRenderRegion));
                Assert.Contains(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
                return;
            }
            var draw = Assert.Single(calls, c => c.Method.Name == nameof(BaseEngine.TryRenderRegion));
            Assert.Equal(new Box(0, 0, 32, height.Value), (Box)draw.Arguments[3]);
            Assert.Equal(body.PixelOrigin + (-16, 16 - height.Value), (Vector)draw.Arguments[4]);
            Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        }
        player.Origin = (180, 100);
        AdvanceMetaCapsule(mount);
        Assert.True(mount.Visible);
        Assert.Equal((byte)6, body.ReleasedQueue);
        Assert.Equal((byte)0, mount.ReleasedQueue);
        Assert.Equal((byte)2, body.OriginalObjectPriority);
        Assert.Equal((byte)0, mount.OriginalObjectPriority);
        if (!body.SingleUse)
        {
            Assert.Equal(24, body.CurrentAnimation.CurrentFrame);
            Draw(null);
        }
        for (int visit = 0; visit <= 20; visit++)
        {
            AdvanceMetaCapsule(body);
            AdvanceMetaCapsule(mount);
            int image = 10 - (visit + 1) / 2;
            Assert.Equal(image, body.CurrentAnimation.CurrentFrame);
            Draw(image > 2 ? 30 - 2 * image : null);
            if (image == 10)
            {
                mount.Visible = false;
                Draw(null);
                mount.Visible = true;
            }
        }
        Assert.True(mount.MarkedToRemove);
        if (!body.SingleUse) return;

        AdvanceMetaCapsule(body, 81); // Visit 102 starts closing with a fresh mount.
        CompleteSpawns();
        var closing = Assert.Single(engine.Entities.OfType<MetaCapsuleMount>(), cover => !cover.MarkedToRemove);
        Assert.NotSame(mount, closing);
        for (int step = 1; step <= 20; step++)
        {
            if (step > 1) AdvanceMetaCapsule(body);
            AdvanceMetaCapsule(closing);
            int image = step / 2;
            Assert.Equal(image, body.CurrentAnimation.CurrentFrame);
            Draw(image > 2 ? 30 - 2 * image : null);
        }
        AdvanceMetaCapsule(body);
        AdvanceMetaCapsule(closing);
        Assert.True(closing.MarkedToRemove);
    }

    [Fact]
    public void MetaCapsuleCanFireWithoutASpareMountSlot()
    {
        Floor();
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        var body = PlaceMetaCapsule(3);
        AdvanceMetaCapsule(body, 36);
        Assert.Empty(engine.Entities.OfType<MetaCapsuleMount>());
        Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
    }

    [Fact]
    public void MetaCapsuleSplitsAtTheFourPixelFloorProbeAndClimbsAnInsideCorner()
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(1);
        for (int y = 80; y < 192; y += 16) engine.World.ForegroundLayout.AddMap((144, y), CollisionData.SOLID);
        player.Origin = (100, 180);
        AdvanceMetaCapsule(body, 36);
        CompleteSpawns();
        var spark = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(spark, 30 + 36);
        Assert.Equal(new Vector(100, 180), spark.Origin);
        Assert.Equal(new Vector(0, 2), spark.Velocity);
        AdvanceMetaCapsule(spark);
        Assert.Equal(new Vector(100, 184), spark.Origin);
        Assert.Equal(new Vector(2, 0), spark.Velocity);
        AdvanceMetaCapsule(spark, 19);
        Assert.Equal(new Vector(136, 184), spark.Origin);
        Assert.Equal(new Vector(0, -2), spark.Velocity);
        AdvanceMetaCapsule(spark, 6);
        Assert.Equal(new Vector(136, 172), spark.Origin);
        Assert.Equal(2, engine.Entities.OfType<MetaCapsuleShot>().Count());
    }

    [Fact]
    public void MetaCapsuleWallExitReturnsToFreeFlightWithoutAnotherSplit()
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(0);
        engine.World.ForegroundLayout.AddMap((144, 80), CollisionData.SOLID);
        player.Origin = (190, 92);
        AdvanceMetaCapsule(body, 36);
        CompleteSpawns();
        var spark = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        AdvanceMetaCapsule(spark, 30 + 19);
        Assert.Equal(new Vector(136, 92), spark.Origin);
        Assert.Equal(new Vector(0, -2), spark.Velocity);
        AdvanceMetaCapsule(spark, 11);
        Assert.Equal(new Vector(136, 70), spark.Origin);
        Assert.Equal(new Vector(2, 2), spark.Velocity);
        AdvanceMetaCapsule(spark);
        Assert.Equal(new Vector(138, 72), spark.Origin);
        AdvanceMetaCapsule(spark, 5);
        Assert.Equal(2, engine.Entities.OfType<MetaCapsuleShot>().Count());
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
        Assert.False(body.CheckTouchingEntities);
        Assert.False(body.MarkedToRemove);
        AdvanceMetaCapsule(body); // $07:C12B releases the record on the next dispatch.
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
