using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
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
        StepDrillWaying(body);
        var bit = ActivateDrillPart(DrillWayingPart.Kind.Bit);
        var shaft = ActivateDrillPart(DrillWayingPart.Kind.Shaft);
        Assert.Equal(new Vector(100.5, 95.125), bit.Origin);
        Assert.Equal(new Vector(100.875, 36.5), shaft.Origin);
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
        StepDrillWaying(body);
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

    private static void StepDrillWaying(DrillWaying body, int ticks = 1)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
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
        StepDrillWaying(body);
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
        Assert.Equal(16, shaft.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 47);
        Assert.False(bit.MarkedToRemove);
        Assert.Equal(79, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.True(bit.MarkedToRemove);
        StepDrillWaying(body);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(96)), hub.Velocity);
        StepDrillWaying(body, 47);
        Assert.Equal(new Vector(100, 79), hub.Origin);
        StepDrillWaying(body);
        Assert.Equal((FixedSingle) 79 + FixedSingle.FromSubpixels(96), hub.Origin.Y);
        StepDrillWaying(body, 41);
        Assert.Equal(94, hub.Origin.Y.Floor());
        StepDrillWaying(body);
        Assert.Equal(new Vector(100, 95), hub.Origin);
        Assert.Equal(1, hub.CurrentAnimation.CurrentFrame);
        StepDrillWaying(body, 12);
        Assert.Equal(new Vector(100, 95), hub.Origin);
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
    public void DrillWayingMatchesShaftDescriptorsAndContactOrderInTheSourceImage()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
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
            StepGansekiCarrier(shaft);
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
        StepGansekiCarrier(shaft);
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

    [Fact]
    public void DrillWayingBrokenHubStartsTimedFlickerAndRemovesAllParts()
    {
        var (body, hub, bit, shaft) = StartDrillWaying();
        hub.Break();
        StepDrillWaying(body);
        Assert.True(bit.MarkedToRemove);
        Assert.Equal(0, body.ContactDamage.Floor());
        StepDrillWaying(body);
        Assert.True(body.Visible);
        StepDrillWaying(body);
        Assert.False(body.Visible);
        Assert.False(hub.Visible);
        Assert.False(shaft.Visible);
        StepDrillWaying(body, 93);
        Assert.False(body.MarkedToRemove);
        StepDrillWaying(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(hub.MarkedToRemove);
        Assert.True(shaft.MarkedToRemove);
    }
}
