using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void DrillWayingProbesNativeRecordsWithoutHoldingTheOtherThree(int free)
    {
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(free);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        if (free == 3)
        {
            Assert.Empty(engine.Entities.OfType<DrillWayingPart>());
            StepDrillWaying(body);
            Assert.True(body.MarkedToRemove);
            Assert.Equal(3, pool.FreeCount);
            return;
        }
        Assert.Equal(3, pool.FreeCount);
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        Assert.Equal(-96, hub.ControllerPriority);
        Assert.Equal(new Vector(100.25, 95.75), hub.Origin);
        Assert.Equal(new Vector(100, 108), body.Origin);
        Assert.Equal(15, (int) hub.Health);
        body.Kill();
        Assert.True(hub.MarkedToRemove);
        Assert.Equal(4, pool.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void DrillWayingRequestsBitAndShaftSeparatelyAfterTheHandshake(int free)
    {
        Floor();
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        for (int i = 0; i < 3 - free; i++)
            Assert.True(pool.TryAllocate(2100 + i, out _));
        StepDrillWaying(body);
        Assert.Single(engine.Entities.OfType<DrillWayingPart>());
        StepDrillWaying(body);
        Assert.Equal(free + 1, engine.Entities.OfType<DrillWayingPart>().Count());
        Assert.Equal(0, pool.FreeCount);
        CompleteSpawns();
        pool.Release(2100, (0, 0));
        StepDrillWaying(body, 28);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(free + 1, engine.Entities.OfType<DrillWayingPart>().Count());
        if (free > 0)
        {
            var bit = Assert.Single(engine.Entities.OfType<DrillWayingPart>(), p => p.Role == DrillWayingPart.Kind.Bit);
            Assert.Equal(-95 + 3 - free, bit.ControllerPriority);
            Assert.Equal(new Vector(100.25, 67.75), bit.Origin);
            Assert.Equal(new Vector(100.25, 83.75), hub.Origin);
            // Script 03 advances 27 times in 28 updates (one pause).
            Assert.Equal(2, bit.CurrentAnimation.CurrentFrame);
        }
        else
            Assert.Equal(new Vector(100.25, 95.75), hub.Origin);
        if (free == 2)
        {
            var shaft = Assert.Single(engine.Entities.OfType<DrillWayingPart>(), p => p.Role == DrillWayingPart.Kind.Shaft);
            Assert.Equal(-93, shaft.ControllerPriority);
            Assert.Equal(new Vector(100.25, 36.75), shaft.Origin);
            Assert.Equal(CollisionData.SOLID, shaft.CollisionData);
        }
        body.Kill();
        Assert.Equal(2 + free, pool.FreeCount);
    }

    [Fact]
    public void DrillWayingIntegerLinkPreservesEachRecordsIndependentFractions()
    {
        Floor();
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        pool.Release(2000, (0.5, 0.125));
        pool.Release(2001, (0.875, 0.5));
        StepDrillWaying(body, 2);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        Assert.Equal(new Vector(100.5, 95.125), bit.Origin);
        Assert.Equal(new Vector(100.875, 36.5), shaft.Origin);
        StepDrillWaying(body);
        Assert.Equal(2, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100.5, 95.125), bit.Origin);
        StepDrillWaying(body, 28);
        Assert.Equal(new Vector(100.5, 67.125), bit.Origin);
        Assert.Equal(new Vector(100.25, 83.75), hub.Origin);
        Assert.Equal(3, pool.FreeCount);
    }

    [Fact]
    public void DrillWayingReturnClampsOnlyTheIntegerCoordinateAndLeavesTheStoredSpeed()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 64), CollisionData.SOLID);
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        StepDrillWaying(body, 2);
        CompleteSpawns();
        StepDrillWaying(body, 33 + 48);
        Assert.Equal(1, pool.FreeCount);
        StepDrillWaying(body);
        Assert.Equal(2, pool.FreeCount);
        Assert.Equal(new Vector(100.25, 79.75), hub.Origin);
        StepDrillWaying(body, 47 + 40);
        Assert.Equal(new Vector(100.25, 94.75), hub.Origin);
        StepDrillWaying(body, 2);
        Assert.Equal(new Vector(100.25, 95.125), hub.Origin);
        Assert.Equal(new Vector(0, 0.375), hub.Velocity);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        body.Kill();
        Assert.Equal(4, pool.FreeCount);
    }

    private void StepDrillWaying(DrillWaying body, int ticks = 1)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            foreach (var part in engine.Entities.OfType<DrillWayingPart>()
                .Where(p => p.Alive && !p.MarkedToRemove).OrderBy(p => p.ControllerPriority).ToArray())
                StepGansekiCarrier(part);
            if (!body.MarkedToRemove) StepGansekiCarrier(body);
        }
    }

    private DrillWayingPart ActivateDrillPart(DrillWayingPart.Kind kind)
    {
        var part = Assert.Single(engine.Entities.OfType<DrillWayingPart>(), p => p.Role == kind);
        Assert.True(part.Spawning);
        part.CreateResources();
        part.NotifySpawn();
        part.PostSpawn();
        return part;
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void DrillWayingProbesFourFreeSlotsButInitiallyAllocatesOnlyTheHub(int occupied, bool fits)
    {
        Prepare(typeof(DrillWaying));
        for (int i = 0; i < occupied; i++)
        {
            EnemyShot slot = engine.Entities.Create<EnemyShot>();
            slot.Spawn();
        }
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        Assert.False(body.UsesGenericController);
        Assert.Equal(fits ? 1 : 0, engine.Entities.OfType<DrillWayingPart>().Count());
        StepDrillWaying(body);
        Assert.Equal(!fits, body.MarkedToRemove);
        Assert.Equal(occupied, engine.Entities.OfType<EnemyShot>().Count());
    }

    private (DrillWaying Body, DrillWayingPart Hub, DrillWayingPart Bit, DrillWayingPart Shaft) StartDrillWaying()
    {
        Prepare(typeof(DrillWaying));
        var body = (DrillWaying) Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        Assert.Equal(new Vector(100, 108), body.Origin);
        Assert.Equal(new Vector(100, 95), hub.Origin);
        Assert.Equal(body.Health, hub.Health);
        Assert.Equal(body.ContactDamage, hub.ContactDamage);
        Assert.True(hub.ExcludeFromShieldScan);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 2);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        Assert.Equal(hub.Origin, bit.Origin);
        Assert.Equal(hub.Origin - (0, 59), shaft.Origin);
        Assert.Equal(2, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(32, shaft.CurrentAnimation.CurrentFrame);
        return (body, hub, bit, shaft);
    }

    [Fact]
    public void DrillWayingDrillsPastTheFirstSolidProbeThenVibratesAndRetracts()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 64), CollisionData.SOLID);
        var (body, hub, bit, shaft) = StartDrillWaying();
        StepDrillWaying(body);
        Assert.Equal(3, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(95, bit.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(4, bit.CurrentAnimation.CurrentFrame);
        Assert.Equal(93, bit.Origin.Y.Floor());
        StepDrillWaying(body, 20);
        Assert.Equal(81, bit.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(79, bit.Origin.Y.Floor());
        StepDrillWaying(body, 2);
        Assert.Equal(95, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(75, bit.Origin.Y.Floor());
        Assert.Equal(91, hub.Origin.Y.Floor());
        StepDrillWaying(body, 7);
        Assert.Equal(61, bit.Origin.Y.Floor());
        Assert.Equal(77, hub.Origin.Y.Floor());
        Assert.Equal(80, body.CeilingEdge);
        Assert.Equal(16, bit.BuriedRows(53, 16));
        Assert.Equal(11, hub.BuriedRows(69, 16));
        Assert.Equal(0, shaft.BuriedRows(80, 16));
        Assert.Equal(16, shaft.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 47);
        Assert.False(bit.MarkedToRemove);
        Assert.Equal(79, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.False(bit.Visible);
        Assert.False(bit.MarkedToRemove);
        StepDrillWaying(body);
        Assert.True(bit.MarkedToRemove);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(96)), hub.Velocity);
        StepDrillWaying(body, 47);
        Assert.Equal(new Vector(100, 79), hub.Origin);
        StepDrillWaying(body);
        Assert.Equal((FixedSingle) 79 + FixedSingle.FromSubpixels(96), hub.Origin.Y);
        StepDrillWaying(body, 41);
        Assert.Equal(94, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        // $08:C41E writes +08 only, even without the optional slot pool.
        Assert.Equal(new Vector(100, 95.125), hub.Origin);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 12);
        Assert.Equal(new Vector(100, 95.125), hub.Origin);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void DrillWayingKeepsMovingAtFourPixelsUntilTheCeilingProbeHits()
    {
        Floor();
        var (body, hub, bit, _) = StartDrillWaying();
        StepDrillWaying(body, 28);
        Assert.Equal(new Vector(100, 67), bit.Origin);
        Assert.Equal(bit.Origin + (0, 16), hub.Origin);
        Assert.Equal(Vector.NULL_VECTOR, hub.Velocity);
    }

    private sealed class DrillWayingRomFactAttribute : FactAttribute
    {
        public DrillWayingRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [DrillWayingRomFact]
    public void DrillWayingHubContactMatchesOriginalCallsAndReceiver()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x0F03, rom.Number(0x06E362, 2)); // contact, HP
        Assert.Equal(0xD301, rom.Number(0x08C2C4, 2));
        foreach (int box in new[] { 0x06D301, 0x06D306 })
        {
            Assert.Equal(0, rom.Number(box, 2));
            Assert.Equal(0x0409, rom.Number(box + 2, 2));
        }
        Assert.Equal(0x02D5DA, rom.Number(0x08C36D, 3)); // submit
        Assert.Equal(0x04CB31, rom.Number(0x08C376, 3)); // touch
        Assert.Equal(0x02E13F, rom.Number(0x08C37E, 3)); // turn
        Assert.Equal(0x04CB74, rom.Number(0x08C386, 3)); // weapon
        Assert.Equal(0x10D8, rom.Number(0x04CB87, 2));
        Assert.Equal(0x1318, rom.Number(0x04CBBB, 2));
        Assert.Equal(3, rom.Number(0x06E55D));
        Assert.Equal(0x02D917, rom.Number(0x07F0EF, 3));
    }

    private sealed class DrillFieldProbe : Weapon, IGravityWellField
    {
        public bool FieldActive { get; set; }
        public void Arm(Player player)
        {
            Shooter = player;
            Alive = true;
            Origin = (230, 160);
        }
    }

    [Fact]
    public void DrillWayingGravityFieldStopsTheWeaponScanOnlyWhileActive()
    {
        Floor();
        var player = CreateX3ContactTarget();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, hub, _, _) = StartDrillWaying();
        var type = typeof(DrillFieldProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var field = engine.Entities.Create<DrillFieldProbe>().Target;
        field.Arm(player);
        var shot = ArmNotorProbe(hub.Origin);
        field.FieldActive = true;
        StepDrillWaying(body);
        Assert.Equal(0, shot.Hits);
        Assert.Equal(15, hub.Health.Floor());
        field.FieldActive = false;
        StepDrillWaying(body);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(12, hub.Health.Floor());
    }

    [Fact]
    public void DrillWayingHubTestsReusedWeaponRecordsInAddressOrder()
    {
        Floor();
        CreateX3ContactTarget();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        EnableX3ProjectileSlots();
        var (body, hub, _, _) = StartDrillWaying();
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryAllocate(2000, out _));
        var older = ArmNotorProbe(hub.Origin, 0);
        Assert.True(pool.TryAllocate(older.Index, out var high));
        pool.Release(2000, Vector.NULL_VECTOR);
        var newer = ArmNotorProbe(hub.Origin, 1);
        Assert.True(pool.TryAllocate(newer.Index, out var low));
        Assert.Equal(0x1118, high.Address);
        Assert.Equal(0x10D8, low.Address);
        StepDrillWaying(body);
        Assert.Equal(0, older.Hits);
        Assert.Equal(1, newer.Hits);
        Assert.Equal(10, hub.Health.Floor());
        newer.Origin += (32, 0);
        StepDrillWaying(body);
        Assert.Equal(1, older.Hits);
        Assert.Equal(1, newer.Hits);
        Assert.Equal(7, hub.Health.Floor());
    }

    [Fact]
    public void DrillWayingContactPrecedesTheFirstWeaponAndStopsAtALethalHit()
    {
        Floor();
        PrepareVictoroidEffects();
        var player = CreateX3ContactTarget();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, hub, bit, shaft) = StartDrillWaying();
        player.Origin = hub.Origin;
        var first = ArmNotorProbe(hub.Origin, 0);
        var lethal = ArmNotorProbe(hub.Origin, 2);
        StepDrillWaying(body);
        Assert.Equal(3, Assert.Single(player.Contacts));
        Assert.Equal(1, first.Hits);
        Assert.Equal(0, lethal.Hits);
        Assert.Equal(12, hub.Health.Floor());
        Assert.True(body.OwnsPlayerCollisionPass);
        Assert.True(hub.OwnsPlayerCollisionPass);
        Assert.True(hub.OwnsWeaponCollisionPass);
        Assert.All(new ContentEnemy[] { body, bit, shaft }, part =>
        {
            Assert.True(part.IgnoreShots);
            Assert.Equal(15, part.Health.Floor());
        });

        first.Kill();
        player.Origin = hub.Origin + (2, 0);
        StepDrillWaying(body);
        Assert.Equal(Direction.RIGHT, hub.Direction);
        Assert.Equal(hub.Direction, body.Direction);
        Assert.Equal(93, bit.Origin.Y.Floor()); // Last spin step precedes the disable check.
        Assert.Equal(new[] { 3, 3 }, player.Contacts);
        Assert.Equal(1, lethal.Hits);
        Assert.Equal(0, hub.Health.Floor());
        Assert.True(hub.Disabled && shaft.Disabled);
        Assert.False(bit.Visible);
        Assert.True(body.Alive && !body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Items.Item>());
        StepDrillWaying(body);
        Assert.Equal(2, player.Contacts.Count);
        Assert.Equal(1, lethal.Hits);
    }

    [Theory]
    [InlineData(-65, 95, false)]
    [InlineData(-64, 95, true)]
    [InlineData(319, 95, true)]
    [InlineData(320, 95, false)]
    [InlineData(100, -65, false)]
    [InlineData(100, -64, true)]
    [InlineData(100, 319, true)]
    [InlineData(100, 320, false)]
    public void DrillWayingHubTestsItsOwnSubmissionBeforeMotion(int x, int y, bool submitted)
    {
        Floor();
        var player = CreateX3ContactTarget();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, hub, _, _) = StartDrillWaying();
        hub.Origin = engine.WorldCameraLeftTop + (x, y);
        player.Origin = hub.Origin;
        var shot = ArmNotorProbe(hub.Origin);
        StepDrillWaying(body);
        Assert.Equal(submitted, hub.Visible);
        Assert.Equal(submitted ? 1 : 0, player.Contacts.Count);
        Assert.Equal(submitted ? 1 : 0, shot.Hits);
    }

    [DrillWayingRomFact]
    public void DrillWayingMatchesShaftDescriptorsAndContactOrderInTheSourceImage()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0xDC5920, rom.Number(0x00D9BB, 3));
        Assert.Equal(0xDCC020, rom.Number(0x00D9D5, 3));
        Assert.Equal(0x04D6FB, rom.Number(0x08C604, 3));
        Assert.Equal(0x0885, rom.Number(0x08C41E, 2));
        for (int i = 0; i < 9; i++)
        {
            Assert.Equal(System.Math.Max(0, 56 - 8 * i), rom.Number(0x06D38D + i * 2, 2));
            Assert.Equal(i == 8 ? 0 : 7 + 8 * i, rom.Number(0x06D39F + i * 2, 2));
        }
        int address = 0x08C530;
        foreach (int target in new[] { 0x04DD5A, 0x04CA30, 0x04BF72 })
        {
            Assert.Equal(0x22, rom.Number(address, 1));
            Assert.Equal(target, rom.Number(address + 1, 3));
            address += 4;
        }
        Floor();
        var (body, _, _, shaft) = StartDrillWaying();
        StepDrillWaying(body, 25);
        for (int index = 0; index < 9; index++)
        {
            StepDrillWaying(body, 4);
            int descriptor = 0x060000 | rom.Number(0x06D2EF + index * 2, 2);
            var box = shaft.Hitbox;
            Assert.Equal(new Vector((sbyte)rom.Number(descriptor, 1), (sbyte)rom.Number(descriptor + 1, 1)),
                box.Center - shaft.Origin);
            Assert.Equal(2 * rom.Number(descriptor + 2, 1), box.Width.Floor());
            Assert.Equal(2 * rom.Number(descriptor + 3, 1), box.Height.Floor());
        }
        Assert.Equal(0, rom.Number(0x06D301, 2));
    }

    [Fact]
    public void DrillWayingReprobesWallIndependentlyOfShaftFacing()
    {
        Floor();
        var (body, _, _, shaft) = StartDrillWaying();
        body.Direction = Direction.RIGHT;
        var player = CreateShaftTarget();
        player.Origin = (91, 96);
        StepGansekiCarrier(shaft);
        Assert.Equal(new Vector(87, 96), player.Origin);
        Assert.Equal(new PlayerSolidContact(Direction.LEFT, Direction.RIGHT), shaft.GetPlayerSolidContact(player));
    }

    private X3ContactTarget CreateShaftTarget()
    {
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        return player;
    }

    [Theory]
    [InlineData(100, 73, 0, 0, Direction.NONE, Direction.NONE)]
    [InlineData(100, 74, 0, 0, Direction.DOWN, Direction.RIGHT)]
    [InlineData(94, 78, 0, -4, Direction.DOWN, Direction.RIGHT)]
    [InlineData(93, 78, 0, 0, Direction.NONE, Direction.RIGHT)]
    [InlineData(93, 79, -4, 0, Direction.RIGHT, Direction.RIGHT)]
    [InlineData(106, 83, 4, -4, Direction.DOWN | Direction.UP, Direction.LEFT)]
    [InlineData(87, 96, 0, 0, Direction.RIGHT, Direction.RIGHT)]
    [InlineData(114, 96, 0, 0, Direction.NONE, Direction.NONE)]
    [InlineData(96, 113, -4, 0, Direction.UP | Direction.RIGHT, Direction.RIGHT)]
    [InlineData(96, 114, -4, 5, Direction.UP | Direction.RIGHT, Direction.NONE)]
    public void DrillWayingSeparatesXThenRechecksTheWall(int x, int y, int dx, int dy, Direction blocked, Direction wall)
    {
        Floor();
        var (body, _, _, shaft) = StartDrillWaying();
        body.Direction = Direction.LEFT;
        var player = CreateShaftTarget();
        player.Origin = (x + 0.25, y + 0.75);
        StepGansekiCarrier(shaft);
        Assert.Equal(new Vector(x + dx + 0.25, y + dy + 0.75), player.Origin);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(shaft);
        Assert.Equal(new PlayerSolidContact(blocked, wall), source.GetPlayerSolidContact(player));
        var resolved = new EntitySet<Sprite>();
        source.AddResolvedSolids(player, resolved);
        Assert.Same(shaft, Assert.Single(resolved));
        Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(ChimeraState.Suspended, 100, 95, 0, 0)]
    [InlineData(ChimeraState.Empty, 100, 56, 0, -1)]
    [InlineData(ChimeraState.Empty, 84, 62, -6, 0)]
    [InlineData(ChimeraState.Falling, 116, 62, 6, 0)]
    [InlineData(ChimeraState.Exploding, 116, 62, 0, 0)]
    public void DrillWayingUsesArmorTerrainBoxInsteadOfBoardingSensor(ChimeraState state, int x, int y, int dx, int dy)
    {
        Floor();
        var shaft = StartDrillWaying().Shaft;
        PrepareRideArmor();
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Spawn();
        armor.CreateResources();
        armor.NotifySpawn();
        armor.PostSpawn();
        typeof(ChimeraRideArmor).GetProperty(nameof(armor.Phase))!.SetValue(armor, state);
        typeof(Sprite).GetProperty(nameof(armor.CheckCollisionWithSolidSprites))!.SetValue(armor, true);
        armor.Origin = (x + 0.25, y + 0.75);
        StepGansekiCarrier(shaft);
        Assert.Equal(new Vector(x + dx + 0.25, y + dy + 0.75), armor.Origin);
        if (state == ChimeraState.Empty && dy < 0)
        {
            Assert.True(armor.Landed);
            armor.PostThink();
            Assert.False(armor.Landed);
        }
    }

    [Fact]
    public void DrillWayingUsesPreviousExtentAndReleasesXOnCollapse()
    {
        Floor();
        var (body, hub, _, shaft) = StartDrillWaying();
        var player = CreateShaftTarget();
        player.Origin = (100, 56);
        StepDrillWaying(body, 33);
        Assert.Equal(new Vector(100, 56), player.Origin);
        StepGansekiCarrier(shaft);
        Assert.Equal(new Vector(100, 55), player.Origin);
        var source = Assert.IsAssignableFrom<IPlayerSolidContactSource>(shaft);
        Assert.Equal(Direction.DOWN, source.GetPlayerSolidContact(player).BlockingSides);
        player.NoClip = true;
        StepGansekiCarrier(shaft);
        Assert.Equal(default, source.GetPlayerSolidContact(player));
        player.NoClip = false;
        StepGansekiCarrier(shaft);
        hub.Break();
        StepDrillWaying(body);
        Assert.Equal(default, source.GetPlayerSolidContact(player));
        var resolved = new EntitySet<Sprite>();
        source.AddResolvedSolids(player, resolved);
        Assert.Empty(resolved);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrillWayingHubObservesReleaseInItsOwnSlot(bool fragmented)
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 64), CollisionData.SOLID);
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots(4);
        var body = (DrillWaying)Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        if (fragmented) pool.Release(2000, (0.5, 0.25));
        StepDrillWaying(body, 2);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        Assert.Equal(fragmented, bit.ControllerPriority < hub.ControllerPriority);
        Assert.True(hub.ControllerPriority < shaft.ControllerPriority);
        StepDrillWaying(body, (fragmented ? 1 : 0) + 33 + 47);
        Assert.True(bit.Visible);
        Assert.Equal(Vector.NULL_VECTOR, hub.Velocity);
        StepDrillWaying(body);
        Assert.False(bit.Visible);
        Assert.False(bit.MarkedToRemove);
        Assert.Equal(FixedSingle.FromSubpixels(fragmented ? 96 : 0), hub.Velocity.Y);
        StepDrillWaying(body);
        Assert.True(bit.MarkedToRemove);
        Assert.Equal(FixedSingle.FromSubpixels(96), hub.Velocity.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrillWayingRollsBothBurstAxesBeforeCheckingEffectSlots(bool full)
    {
        Floor();
        PrepareVictoroidEffects();
        var player = Target();
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        var (body, hub, _, shaft) = StartDrillWaying();
        StepDrillWaying(body, 29);
        hub.Break();
        StepDrillWaying(body);
        engine.RNG.UpdateSeed(0x0D37);
        player.AlignX3LogicClock(8);
        StepDrillWaying(body);
        Assert.Equal(0x76D4, engine.RNG.Value);
        var effects = engine.Entities.OfType<X3SmallExplosionEffect>();
        if (full) Assert.Empty(effects);
        else Assert.Equal(shaft.PixelOrigin + (16, 48 + 20), Assert.Single(effects).Origin);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void DrillWayingRequestsSmokeAndCeilingMarkIndependently(int free)
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 64), CollisionData.SOLID);
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        var (body, _, bit, _) = StartDrillWaying();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        StepDrillWaying(body, 23);
        Assert.Empty(engine.Entities.OfType<SpriteEffect>());
        StepDrillWaying(body);
        Assert.Equal(free == 0 ? 0 : 1, sounds.Count);
        if (free > 0) Assert.Equal(0x13, sounds[0].Command);
        StepDrillWaying(body, 2);
        CompleteSpawns();
        Assert.Equal(75, bit.PixelOrigin.Y.Floor());
        Assert.Equal(free, engine.Entities.OfType<SpriteEffect>().Count());
        Assert.Equal(0, pool.FreeCount);
        if (free == 0) return;
        var smoke = Assert.Single(engine.Entities.OfType<SpriteEffect>(), e => e.Origin == new Vector(100, 99));
        Assert.False(smoke.Visible);
        Assert.Equal(5, smoke.CurrentAnimation.CurrentFrame);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        for (int tick = 1; tick <= 16; tick++)
        {
            StepGansekiCarrier(smoke);
            Assert.True(smoke.Visible);
            Assert.Equal(new Vector(100, 99), smoke.Origin);
            Assert.Equal(5 + tick / 2, smoke.CurrentAnimation.CurrentFrame);
            Assert.False(smoke.MarkedToRemove);
        }
        StepGansekiCarrier(smoke);
        Assert.True(smoke.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        if (free < 2) return;
        var ceiling = Assert.Single(engine.Entities.OfType<SpriteEffect>(), e => e.Origin == new Vector(100, 63));
        StepGansekiCarrier(ceiling, 48);
        Assert.True(ceiling.Visible);
        Assert.Equal(28, ceiling.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100, 63), ceiling.Origin);
        body.Kill();
        StepGansekiCarrier(ceiling);
        Assert.True(ceiling.MarkedToRemove);
        Assert.Equal(2, pool.FreeCount);
    }

    [DrillWayingRomFact]
    public void DrillWayingAtlasMatchesEverySourceFrameIncludingBothEffects()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        const int actor = 0x86E360, palette = 0xEE;
        Assert.Equal(actor, rom.Profile.Sprites + (0x2B - 1) * 5);
        var frames = SpriteExtractor.Frames(rom, rom.Number(actor)).Frames;
        int descriptor = rom.Profile.Graphics + rom.Number(actor + 1) * 5;
        var tiles = GraphicsDecoder.Tiles4Bpp(GraphicsDecoder.Decompress(rom.Data.ToArray(),
            rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor + 5, 2), "x3").Bytes);
        var colors = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, palette).Raw);
        var sheet = DrillWaying.Data.Art;
        using var png = typeof(DrillWaying).Assembly.GetManifestResourceStream("XSharp.Enemies.X3.Assets.Enemies.DrillWaying.png")!;
        var (width, height, pixels) = CommonEnemyArtTests.ReadPng(png);
        Assert.Equal(frames.Count, sheet.Frames.Length);
        foreach (var frame in frames)
        {
            var source = SpriteExtractor.Compose(frame, tiles, colors);
            Assert.Empty(source.MissingTiles);
            var actual = sheet.Frames[frame.Index];
            Assert.Equal((source.Width, source.Height, source.Origin[0], source.Origin[1]),
                (actual.Width, actual.Height, actual.OriginX, actual.OriginY));
            Assert.InRange(actual.Left, 0, width - actual.Width);
            Assert.InRange(actual.Top, 0, height - actual.Height);
            for (int y = 0; y < actual.Height; y++)
            {
                var expected = source.Pixels.AsSpan(y * source.Width * 4, source.Width * 4);
                var stored = pixels.AsSpan(((actual.Top + y) * width + actual.Left) * 4, actual.Width * 4);
                Assert.True(expected.SequenceEqual(stored), $"Drill Waying frame {frame.Index}, row {y}.");
            }
        }
    }

    [DrillWayingRomFact]
    public void DrillWayingUsesExistingEffectFramesSelectedByTheSourceScripts()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x02F6F6, rom.Number(0x00F61E, 3));
        Assert.Equal(0x02F873, rom.Number(0x00F650, 3));
        const int table = 0x3F9CA4;
        int smoke = table + rom.Number(table + 5 * 2, 2);
        for (int frame = 0; frame < 9; frame++)
        {
            Assert.Equal(2, rom.Number(smoke + frame * 3, 1));
            Assert.Equal(frame == 8 ? 128 : 0, rom.Number(smoke + frame * 3 + 1, 1));
            Assert.Equal(frame + 5, rom.Number(smoke + frame * 3 + 2, 1));
        }
        int mark = table + rom.Number(table + 8 * 2, 2);
        Assert.Equal(28, rom.Number(mark + 2, 1));
    }

    [Fact]
    public void DrillWayingBlinksAfterTheProjectilePassAndReleasesSlotsInOrder()
    {
        Floor();
        PrepareVictoroidEffects();
        var player = Target();
        Prepare(typeof(DrillWaying));
        var pool = EnableX3ProjectileSlots();
        var body = (DrillWaying)Spawn(typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = ActivateDrillPart(DrillWayingPart.Kind.Hub);
        StepDrillWaying(body, 2);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        hub.Break();
        StepDrillWaying(body);
        Assert.False(bit.MarkedToRemove);
        Assert.False(bit.Visible);
        Assert.Equal(0, body.ContactDamage.Floor());
        Assert.Equal(CollisionData.NONE, shaft.CollisionData);
        Assert.Equal(5, pool.FreeCount);
        bool previous = false;
        for (int tick = 0; tick < 96; tick++)
        {
            player.AlignX3LogicClock((byte)tick);
            StepDrillWaying(body);
            Assert.True(bit.MarkedToRemove);
            Assert.Equal(previous, hub.Visible);
            Assert.Equal(previous, shaft.Visible);
            int count = 96 - tick;
            previous = count % (count >= 32 ? 2 : count >= 16 ? 4 : 8) == 0;
            Assert.Equal(previous, body.Visible);
            Assert.Equal(tick == 95, body.MarkedToRemove);
            Assert.Equal(6, pool.FreeCount);
        }
        Assert.True(body.KilledOnOffscreen);
        Assert.Equal(12, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        player.AlignX3LogicClock(96);
        StepDrillWaying(body);
        Assert.True(hub.MarkedToRemove);
        Assert.False(shaft.MarkedToRemove);
        Assert.Equal(7, pool.FreeCount);
        Assert.Equal(7, sounds.Count);
        Assert.All(sounds, s => Assert.Equal(0x23, s.Command));
        var effects = engine.Entities.OfType<X3SmallExplosionEffect>().ToList();
        Assert.Equal(13, effects.Count);
        Assert.All(effects, e => Assert.Equal(new Vector(100, 92), e.Origin));
        StepDrillWaying(body);
        Assert.True(shaft.MarkedToRemove);
        Assert.Equal(8, pool.FreeCount);
        Assert.Equal(7, sounds.Count);
    }
}
