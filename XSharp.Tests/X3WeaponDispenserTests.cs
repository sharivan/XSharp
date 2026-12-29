using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3WeaponDispenserTests
{
    [Fact]
    public void WeaponDispenserUsesAnEnemySlotAndBothObjectPalettes()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.Equal(typeof(WeaponDispenser), registry.GetDefaultActorType(OriginalGame.X3, 0x65));

        using var bank = typeof(WeaponDispenser).Assembly.GetManifestResourceStream("Objects/X3/WeaponDispenser.bin");
        Assert.NotNull(bank);
        using var reader = new BinaryReader(bank);
        var normal = NativeObjectArt.ReadColors(reader);
        var hit = NativeObjectArt.ReadColors(reader);
        Assert.NotEqual(normal, hit);
        var tiles = reader.ReadBytes(20 * 32);
        Assert.Equal(new byte[0xC0], tiles[0x140..0x200]);
        var pose = Assert.Single(NativeObjectArt.ReadGroup(reader, "Original", 1, tiles, normal,
            maxHeight: 64, maxWidth: 32).Frames);
        Assert.Equal((32, 64), (pose.Width, pose.Height));
        Assert.Contains(pose.Pixels, color => color != 0);
        Assert.Equal(bank.Length, bank.Position);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(1, 0, true)]
    [InlineData(-1, 0, false)]
    [InlineData(0, -1, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 7, true)]
    [InlineData(1, 8, false)]
    [InlineData(-1, -7, false)]
    [InlineData(-1, -8, true)]
    [InlineData(255, 1, true)]
    [InlineData(256, 1, false)]
    [InlineData(120, 220, false)]
    public void LaunchComparesTheWideResultOfTheOriginalDirectionRoutine(int dx, int dy, bool right) =>
        Assert.Equal(right, WeaponDispenser.LaunchRight(dx, dy));
}

public partial class CommonEnemyIntegrationTests
{
    private sealed class DispenserShot : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage => true;
        public bool Reflected { get; private set; }
        public bool Notified { get; private set; }
        public void Arm(Player owner, byte column)
        {
            Shooter = owner;
            Alive = true;
            Damage = 1;
            NativeWeaponIndex = column;
            Reflected = Notified = false;
        }

        public override void Reflect() => Reflected = true;
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Notified = true;
        protected override Box GetHitbox() => new(-4, -4, 8, 8);
    }

    private static readonly Lazy<XSharp.Engine.IO.LevelPackage> DispenserStage = new(() => PalettePackage("X3", 12));

    private (WeaponDispenser Body, DispenserShot Shot, ContentObjectSlotPool Pool) PlaceDispenser(byte column,
        bool complete = false)
    {
        var objects = PrepareX3EnemyAmmo(out var player, 0);
        EncounterTerrain(DispenserStage.Value, new Box(752, 1024, 256, 240));
        engine.Camera.LeftTop = (752, 1039);
        player.Origin = (920, 1170);
        engine.DopplerCompletionMask = complete ? (byte)255 : (byte)127;
        foreach (var t in new[] { typeof(DispenserShot), typeof(WeaponDispenser), typeof(LifeUp),
                     typeof(BossDefeatSmoke), typeof(X3SmallExplosionEffect) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[t.AssemblyQualifiedName!] = new(t) { Called = true };
        PrepareFacingSprite<WeaponDispenser>(nameof(WeaponDispenser), "Original", 1);
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareFacingSprite<X3SmallExplosionEffect>("Explosion", "Explosion", 22);
        var palettes = Get<Dictionary<string, int>>("precachedPalettesByName");
        palettes["SmokePalette"] = 0;
        palettes[nameof(WeaponDispenser)] = palettes["WeaponDispenserHit"] = 0;
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.True(registry.TryCreate(OriginalGame.X3, 0x65, engine, 0, (800.5, 1240.25), out var created));
        var body = Assert.IsType<WeaponDispenser>(created);
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(body));
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        var shot = engine.Entities.Create<DispenserShot>().Target;
        shot.Arm(player, column);
        shot.Origin = (880, 1151);
        SetDispenserClock(1);
        StepDispenser(body);
        Assert.Equal((880, 1151), (body.Origin.X.Floor(), body.Origin.Y.Floor()));
        Assert.False(shot.Notified);
        Assert.Equal(!complete, ((IX3RoomDoorLock)body).BlocksRoomDoor);
        return (body, shot, objects.Pool);
    }

    private void SetDispenserClock(int clock) =>
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)clock);

    private static void StepDispenser(WeaponDispenser body, int count = 1)
    {
        while (count-- > 0) TickRecoveryActor(body);
    }

    [Fact]
    public void X3DispenserRejectsUnknownSubtypesAndOtherStages()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.True(registry.TryCreate(OriginalGame.X3, 0x65, engine, 0, (800, 1240), out var other));
        Assert.Null(other);
        EncounterTerrain(DispenserStage.Value, new Box(752, 1024, 256, 240));
        Assert.True(registry.TryCreate(OriginalGame.X3, 0x65, engine, 1, (800, 1240), out var variant));
        Assert.Null(variant);
    }

    [Theory]
    [InlineData(0, 0, typeof(SmallAmmoRecover), 1)]
    [InlineData(1, 2, typeof(SmallAmmoRecover), 1)]
    [InlineData(6, 3, typeof(SmallHealthRecover), 2)]
    [InlineData(10, 7, typeof(SmallHealthRecover), 2)]
    [InlineData(0, 8, typeof(BigAmmoRecover), 0)]
    [InlineData(1, 11, typeof(BigAmmoRecover), 0)]
    [InlineData(6, 12, typeof(BigHealthRecover), 0)]
    [InlineData(10, 15, typeof(BigHealthRecover), 0)]
    [InlineData(3, 11, typeof(BigHealthRecover), 0)]
    [InlineData(13, 12, typeof(BigAmmoRecover), 0)]
    [InlineData(2, 0, typeof(LifeUp), 0)]
    [InlineData(4, 0, typeof(LifeUp), 0)]
    [InlineData(5, 0, typeof(LifeUp), 0)]
    public void X3DispenserHonorsBothTablesAndTheRetainedStageSlot(byte column, ushort seed, Type reward, byte subtype)
    {
        var (body, shot, pool) = PlaceDispenser(column, true);
        engine.RNG.UpdateSeed(seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        StepDispenser(body);
        Assert.True(shot.Notified);
        Assert.Equal((FixedSingle)(64 - X3EnemyDamageData.Receiver02[column]), body.Health);
        Assert.Equal(reward == typeof(LifeUp) ? 0 : 1, draws);
        var item = Assert.Single(engine.Entities.OfType<Item>());
        Assert.IsType(reward, item);
        Assert.Equal(0x1518, item.CameraEventSlotAddress);
        Assert.Equal(new Vector(880, 1119.765625), item.Origin);
        Assert.Equal(new Vector(0.5, 1), item.Velocity);
        Assert.Equal(subtype, pool.ReadRetainedByte(item.Index, 0x0B));
        Assert.Equal(0x40, pool.ReadRetainedByte(item.Index, 0x1E));
        Assert.Equal((byte)0, body.OriginalObjectPalette);
    }

    [Theory]
    [InlineData(12)]
    [InlineData(21)]
    public void X3DispenserSkipsGravityWellWithoutAnItemOrDraw(byte column)
    {
        var (body, shot, _) = PlaceDispenser(column);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        StepDispenser(body);
        Assert.False(shot.Notified);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Equal(0, draws);
        Assert.Equal((FixedSingle)64, body.Health);
    }

    [Theory]
    [InlineData(4, 69)]
    [InlineData(14, 17)]
    [InlineData(23, 17)]
    public void X3DispenserStunPausesBothCountdownsThroughTheRecoveryVisit(byte column, int duration)
    {
        var (body, shot, _) = PlaceDispenser(column);
        StepDispenser(body);
        Assert.Single(engine.Entities.OfType<Item>());
        shot.Arm(engine.Player, 0);
        StepDispenser(body, duration);
        Assert.False(shot.Notified);
        if (column == 4)
        {
            StepDispenser(body, 40);
            Assert.False(body.MarkedToRemove);
            StepDispenser(body);
            Assert.True(body.MarkedToRemove);
        }
        else
        {
            StepDispenser(body, 119);
            Assert.Single(engine.Entities.OfType<Item>());
            StepDispenser(body);
            Assert.Equal(2, engine.Entities.OfType<Item>().Count());
        }
    }

    [Fact]
    public void X3DispenserRestrictedDrillContactOwnsTheNextSeventeenVisits()
    {
        var (body, shot, _) = PlaceDispenser(0);
        StepDispenser(body);
        shot.Arm(engine.Player, 14);
        StepDispenser(body);
        Assert.True(shot.Notified);
        shot.Arm(engine.Player, 0);
        StepDispenser(body, 17);
        Assert.False(shot.Notified);
        StepDispenser(body);
        Assert.True(shot.Notified);
        Assert.Equal((FixedSingle)61, body.Health);
        Assert.Single(engine.Entities.OfType<Item>());
    }

    [Fact]
    public void X3DispenserLethalDamageDoesNotExhaustTheReservesOrPatchTheWall()
    {
        var (body, shot, _) = PlaceDispenser(37);
        StepDispenser(body);
        Assert.True(shot.Notified);
        Assert.Equal((FixedSingle)0, body.Health);
        Assert.Single(engine.Entities.OfType<Item>());
        shot.Arm(engine.Player, 0);
        StepDispenser(body, 120);
        Assert.False(shot.Notified || body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<Item>());
    }

    [Fact]
    public void X3DispenserCannotDispenseOffscreen()
    {
        var (body, shot, _) = PlaceDispenser(3);
        engine.Camera.LeftTop = (0, 1039);
        StepDispenser(body);
        Assert.False(shot.Notified);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Equal((FixedSingle)64, body.Health);
    }

    [Fact]
    public void X3DispenserUsesReceiverOneBeforeTheNextEligibleVisit()
    {
        var (body, shot, _) = PlaceDispenser(3);
        StepDispenser(body);
        Assert.Single(engine.Entities.OfType<Item>());
        shot.Arm(engine.Player, 4);
        StepDispenser(body);
        Assert.True(shot.Reflected);
        Assert.Equal((byte)6, body.OriginalObjectPalette);
        shot.Arm(engine.Player, 0);
        StepDispenser(body);
        Assert.True(shot.Notified);
        Assert.Equal((byte)0, body.OriginalObjectPalette);
        StepDispenser(body, 117);
        Assert.Equal((FixedSingle)55, body.Health);
        Assert.Single(engine.Entities.OfType<Item>());
        shot.Arm(engine.Player, 3);
        StepDispenser(body);
        Assert.Equal((FixedSingle)46, body.Health);
        Assert.Equal(2, engine.Entities.OfType<Item>().Count());
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(0, 8)]
    public void X3DispenserExhaustsWithAFullStagePoolThenReleasesAfterTheFortiethVisit(byte column, int hits)
    {
        var (body, shot, pool) = PlaceDispenser(column);
        for (int i = 0; i < 16; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        engine.RNG.UpdateSeed(0);
        for (int i = 0; i < hits; i++)
        {
            if (i > 0) StepDispenser(body, 119);
            StepDispenser(body);
        }
        Assert.Empty(engine.Entities.OfType<Item>());
        int[] maps = [0x1E6, 0x1E7, 0x1F6, 0x1F7, 0x1E8, 0x1E9, 0x1F8, 0x1F9];
        for (int i = 0; i < maps.Length; i++)
        {
            var point = new Vector(872 + 16 * (i % 2), 1135 + 16 * (i / 2)) + Consts.WORLD_OFFSET;
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", maps[i]), engine.World.ForegroundLayout.GetMapFrom(point));
        }
        shot.Damage = 0;
        SetDispenserClock(8);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        StepDispenser(body);
        Assert.Equal(4, draws);
        Assert.Single(engine.Entities.OfType<BossDefeatSmoke>());
        Assert.Equal(2, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        SetDispenserClock(9);
        StepDispenser(body, 39);
        Assert.False(body.MarkedToRemove);
        StepDispenser(body);
        Assert.True(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, -0x2F5)]
    [InlineData(0x80, 0)]
    public void X3DispenserLeavesTheLifeSubtypeUntilItsOwnMotionSetup(byte retained, int velocity)
    {
        var objects = PrepareX3EnemyAmmo(out _, 0);
        var type = typeof(LifeUp);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var ram = new byte[8192];
        ram[0x1518 + 11] = retained;
        objects.Pool.RestoreVacantRecords(ram);
        var item = Assert.IsType<LifeUp>(Item.DispenseX3(engine, (144, 144), X3DispenserReward.Life, false));
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        Assert.Equal(new Vector(-0.5, 1), item.Velocity);
        TickRecoveryActor(item);
        Assert.True(item.X3LaunchedLife);
        Assert.False(item.X3LaunchedHealth);
        Assert.False(item.X3LaunchedAmmo);
        TickRecoveryActor(item);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(velocity)), item.Velocity);
        Assert.Equal(0x37, objects.Pool.ReadRetainedWord(item.Index, 0x1E));
    }
}
