using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void HeadGunnerSmokeFollowsTheFifthMoveAndUsesItsOwnRisingSpeed(bool right, bool reinforced)
    {
        var gun = SpawnHeadGunner(right, !reinforced);
        EnableX3ProjectileSlots(1);
        StepHeadGunner(gun, 60);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(shot, 5);
        Assert.Equal(4, shot.FlightTicks);
        Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        StepHeadGunner(shot, 1);
        CompleteSpawns();
        var puff = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
        var start = shot.Origin.RoundToFloor() + (right ? -11 : 10, 0);
        Assert.Equal(start, puff.Origin);
        StepHeadGunner(puff, 1);
        Assert.Equal(start + (0, -0.3125), puff.Origin);
        StepHeadGunner(shot, 4);
        Assert.Single(engine.Entities.OfType<X3MovementTrail>());
        StepHeadGunner(shot, 1);
        Assert.Equal(2, engine.Entities.OfType<X3MovementTrail>().Count());
    }

    [Theory]
    [InlineData(false, 0, false)]
    [InlineData(true, 0, true)]
    [InlineData(true, 1, false)]
    [InlineData(false, 1, true)]
    public void HeadGunnerMortarSmokeIsIndependentOfProjectileSpace(bool custom, int free, bool fullEffects)
    {
        HeadGunnerBase gun = custom ? SpawnCustomGunner() : SpawnHeadGunner(true, false);
        gun.Direction = Direction.RIGHT;
        engine.Player.Origin = (150, 100);
        StepHeadGunner(gun, 255);
        var pool = EnableX3ProjectileSlots(free);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (fullEffects)
            for (int i = 0; i < 40; i++) Assert.True(effects.TryAllocate(3000 + i, out _));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        StepHeadGunner(gun, 1);
        CompleteSpawns();
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(2, gun.RemainingRounds);
        Assert.Equal(48, gun.AttackTicks);
        Assert.Equal(free, cues.Count);
        if (free > 0)
        {
            Assert.Equal(0x42, cues[0].Command);
            var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>(), s => s.IsBallistic);
            Assert.Equal(new Vector(104.25, 72.75), shot.Origin);
            StepHeadGunner(shot, 6);
        }
        if (fullEffects) Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        else
        {
            var puff = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
            StepHeadGunner(puff, 10);
            Assert.Equal(gun.Origin + (0, -17), puff.Origin);
        }
    }

    [Theory]
    [InlineData("exit")]
    [InlineData("terrain")]
    [InlineData("expire")]
    [InlineData("weapon")]
    public void HeadGunnerShotRetiresForOneDispatchAndExplodesExceptOnExit(string reason)
    {
        Floor();
        var gun = SpawnHeadGunner(true);
        var pool = EnableX3ProjectileSlots(1);
        PrepareEnemyExplosion();
        engine.Camera.SetOrigin((128, 112), false);
        StepHeadGunner(gun, 60);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        StepHeadGunner(shot, 1);
        Assert.False(shot.Visible);
        Assert.Equal(0, shot.FlightTicks);
        StepHeadGunner(shot, 1);
        Assert.True(shot.Visible);
        Assert.Equal((FixedSingle)9, shot.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, 3, true), 1));
        if (reason == "exit")
        {
            shot.Origin = new Vector(288, 84) - shot.Velocity;
            StepHeadGunner(shot, 1);
            Assert.Equal(new Vector(288, 84), shot.Origin);
        }
        else if (reason == "terrain")
        {
            engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
            StepHeadGunner(shot, 3);
            Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        }
        else if (reason == "weapon") gun.Hurt(shot, 1);
        else StepHeadGunner(shot, 47);
        Assert.Empty(cues);
        Assert.False(shot.CheckTouchingEntities);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(0, pool.FreeCount);
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        if (reason == "exit") Assert.Empty(cues);
        else Assert.Equal(0x23, Assert.Single(cues).Command);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    [InlineData(false, 3)]
    [InlineData(true, 4)]
    public void HeadGunnerDeathSamplesAllOrientationsBeforeRollingForADrop(bool custom, int free)
    {
        HeadGunnerBase gun = custom ? SpawnCustomGunner() : SpawnHeadGunner(true);
        EnableX3ProjectileSlots();
        PrepareEnemyExplosion();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++) Assert.True(effects.TryAllocate(3000 + i, out _));
        engine.RNG.UpdateSeed(1408); // 90, C1, 56, 16, then no item.
        var rolls = new List<ushort>();
        engine.RNG.Advanced += (_, value) => rolls.Add(value);
        gun.Break();
        Assert.Equal(5, rolls.Count);
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(s => s.Index).ToArray();
        Assert.Equal(free, pieces.Length);
        for (int i = 0; i < free; i++)
        {
            pieces[i].NotifySpawn();
            pieces[i].PostSpawn();
            Assert.Equal(22 + i, pieces[i].CurrentAnimation.CurrentFrame);
            Assert.Equal(gun.SpriteSheetName, pieces[i].SpriteSheetName);
            Assert.Equal((rolls[i] & 64) != 0 ? gun.Direction.Oposite() : gun.Direction, pieces[i].Direction);
            Assert.Equal((rolls[i] & 128) != 0, pieces[i].UpsideDown);
        }
    }

    [Theory]
    [InlineData(8, 0)]
    [InlineData(12, 0)]
    [InlineData(21, 0)]
    [InlineData(13, 15)]
    public void HeadGunnerUsesReceiver04WithoutDebitingTheSpecialResponse(byte column, int hp)
    {
        var gun = SpawnHeadGunner(true);
        Assert.Equal((FixedSingle)hp, gun.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X3, column, true), 1));
    }

    [Theory]
    [InlineData(0, 1036, 190, null)]
    [InlineData(0, 1037, 191, typeof(SmallHealthRecover))]
    [InlineData(0, 522, 230, typeof(SmallHealthRecover))]
    [InlineData(0, 523, 231, typeof(SmallAmmoRecover))]
    [InlineData(0, 423, 254, typeof(SmallAmmoRecover))]
    [InlineData(0, 424, 255, typeof(LifeUp))]
    [InlineData(13, 275, 127, typeof(SmallHealthRecover))]
    [InlineData(22, 276, 128, typeof(BigHealthRecover))]
    [InlineData(33, 276, 128, typeof(BigHealthRecover))]
    [InlineData(7, 275, 127, typeof(SmallAmmoRecover))]
    [InlineData(16, 276, 128, typeof(BigAmmoRecover))]
    public void HeadGunnerLethalWeaponSelectsTheFifthDrawBand(byte column, ushort seed, int roll, Type expected)
    {
        var gun = SpawnHeadGunner(true);
        EnableX3ProjectileSlots();
        PrepareEnemyExplosion();
        if (expected != null) PrepareDropSheet(expected);
        gun.Health = 1;
        engine.RNG.UpdateSeed(seed);
        var attacker = new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true };
        attacker.Hurt(gun, 1);
        Assert.Equal(0, gun.Health.Floor());
        Assert.Equal(seed, engine.RNG.Value);
        Assert.False(gun.MarkedToRemove);
        StepHeadGunner(gun, 1);
        Assert.True(gun.MarkedToRemove);
        Assert.Equal(roll, engine.RNG.Value & 255);
        var items = engine.Entities.OfType<Item>();
        if (expected == null) Assert.Empty(items);
        else
        {
            var item = Assert.Single(items);
            Assert.IsType(expected, item);
            Assert.Equal(gun.Origin, item.Origin);
            Assert.Equal(Consts.ITEM_DURATION_FRAMES, item.DurationFrames);
            Assert.True(SnesObjectPoolController.X3StageObjects(engine).Pool.TryGetOwnedSlot(item.Index, out _));
        }
    }

    [Fact]
    public void HeadGunnerMortarCorrectsCeilingContactWithoutExplodingAndStopsOnFloor()
    {
        Floor();
        var gun = SpawnCustomGunner();
        gun.Direction = Direction.RIGHT;
        EnableX3ProjectileSlots();
        engine.Camera.SetOrigin((128, 112), false);
        engine.World.ForegroundLayout.AddMap((96, 48), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((96, 80), CollisionData.SOLID);
        typeof(ContentEnemy).GetMethod("Fire", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(gun, [new Vector(105, 72)]);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(shot, 2);
        Assert.Equal(1, shot.FlightTicks);
        Assert.True(shot.Visible);
        Assert.Equal(FixedSingle.FromPixelsAndSubPixels(68, 90), shot.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(-1190), shot.Velocity.Y);
        for (int i = 0; i < 30 && shot.Visible; i++) StepHeadGunner(shot, 1);
        Assert.False(shot.Visible);
        Assert.Equal(75, shot.Origin.Y.Floor());
        Assert.True(shot.Velocity.Y > 0);
    }

    private HeadGunner SpawnHeadGunner(bool right, bool cleared = true)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new XSharp.Engine.Games.DemoGameManager("gunner", new("test", () => new MemoryStream())));
        engine.RegisterSpecialWeapon(new("parasitic_bomb", "Bomb", 28, 1) { SourceGame = OriginalGame.X3 }, _ => false);
        if (cleared) Assert.True(engine.TryUnlockWeapon("parasitic_bomb"));
        var shot = typeof(HeadGunnerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] = new(shot) { Called = true };
        Prepare(typeof(HeadGunner));
        Target().Origin = new Vector(right ? 150 : 50, 100);
        return (HeadGunner) Spawn(typeof(HeadGunner));
    }

    private static void StepHeadGunner(Sprite entity, int count)
    {
        for (int i = 0; i < count; i++)
        {
            entity.PreThink();
            entity.DoFrame();
            entity.PostThink();
        }
    }

    [Theory]
    [InlineData(false, 18, 6)]
    [InlineData(true, 12, 4)]
    public void HeadGunnerUsesBlastHornetProgressAtSpawn(bool cleared, int health, int contact)
    {
        var gunner = SpawnHeadGunner(false, cleared);
        Assert.Equal(health, gunner.Health.Floor());
        Assert.Equal(contact, gunner.ContactDamage.Floor());
        Assert.False(gunner.IsCustom);
        CheckGunnerRegions(gunner, !cleared);
    }

    [Fact]
    public void HeadGunnerBeforeHornetUsesReinforcedCycleWithItsOwnSheet()
    {
        var gunner = SpawnHeadGunner(true, cleared: false);
        StepHeadGunner(gunner, 48);
        Assert.Equal(3, gunner.AnimationSelector);
        Assert.Equal(64, gunner.AttackTicks);
        StepHeadGunner(gunner, 12);
        var first = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.Same(HeadGunner.Data, first.Definition);
        Assert.True(first.Reinforced);
        Assert.Equal(FixedSingle.FromSubpixels(0x370), first.LaunchVelocity.X);
        StepHeadGunner(gunner, 52);
        Assert.Equal(5, gunner.AnimationSelector);
        Assert.Equal(144, gunner.AttackTicks);
        StepHeadGunner(gunner, 144);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>(), shot => shot.IsBallistic);
    }

    private static void CheckGunnerRegions(HeadGunnerBase gunner, bool reinforced)
    {
        Assert.Equal(2, gunner.HitboxPartCount);
        int sign = gunner.Direction == Direction.RIGHT ? -1 : 1;
        var upper = gunner.GetHitboxPart(0);
        var lower = gunner.GetHitboxPart(1);
        Assert.Equal(gunner.Origin + (reinforced ? (sign * -3, -6) : (0, -10)), upper.Center);
        Assert.Equal(reinforced ? 24 : 32, upper.Width.Floor());
        Assert.Equal(reinforced ? 16 : 22, upper.Height.Floor());
        Assert.Equal(gunner.Origin + (sign * -4, 12), lower.Center);
        Assert.Equal(38, lower.Width.Floor());
        Assert.Equal(24, lower.Height.Floor());
        Assert.Equal((upper | lower).LeftTop, gunner.Hitbox.LeftTop);
        Assert.Equal((upper | lower).RightBottom, gunner.Hitbox.RightBottom);
        var corner = new Box(gunner.Origin + (-21 * sign, -10), 2, 2);
        Assert.True(gunner.Hitbox.IsOverlaping(corner));
        Assert.False(gunner.IntersectsHitbox(corner));
    }

    [Fact]
    public void HeadGunnerMirrorsBothRegionsAndCustomerKeepsReinforcedShape()
    {
        CheckGunnerRegions(SpawnHeadGunner(true, cleared: false), true);
        CheckGunnerRegions(SpawnCustomGunner(), true);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeadGunnerUsesBothMuzzlesOncePerMarkerAndHoldsItsPosition(bool right)
    {
        int side = right ? 1 : -1;
        var body = SpawnHeadGunner(right);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        Assert.False(body.UsesGenericController);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, body.Direction);
        Assert.Equal(new Vector(100, 92), body.Origin);
        Assert.Equal(1, body.AnimationSelector);
        StepHeadGunner(body, 47);
        Assert.Equal(1, body.AttackTicks);
        Assert.Equal(0, body.AnimationSelector);
        StepHeadGunner(body, 1);
        Assert.Equal(48, body.AttackTicks);
        Assert.Equal(2, body.AnimationSelector);
        Assert.Equal(3, body.AnimationTicks);
        StepHeadGunner(body, 11);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 1);
        var first = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.Equal(new Vector(100 + 12 * side, 84), first.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(side * 0x270), 0), first.LaunchVelocity);
        Assert.Equal(0x13, Assert.Single(sounds).Command);
        StepHeadGunner(body, 4);
        Assert.Equal(0, body.AnimationSelector);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 32);
        Assert.Equal(4, body.AnimationSelector);
        Assert.Equal(96, body.AttackTicks);
        StepHeadGunner(body, 11);
        Assert.Equal(12, body.CurrentAnimation.CurrentFrame);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 1);
        var second = Assert.Single(engine.Entities.OfType<HeadGunnerShot>(), s => s != first);
        Assert.Equal(new Vector(100 + 15 * side, 88), second.Origin);
        Assert.Equal(new byte[] { 0x13, 0x13 }, sounds.Select(s => s.Command));
        Assert.Equal(new Vector(100, 92), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void HeadGunnerPausesCountdownBehindItsBackButFinishesCommittedAttack()
    {
        var body = SpawnHeadGunner(true);
        engine.Player.Origin = (101, 80);
        StepHeadGunner(body, 47);
        engine.Player.Origin = (100, 80);
        StepHeadGunner(body, 2);
        Assert.Equal(1, body.AttackTicks);
        engine.Player.Origin = (101, 80);
        StepHeadGunner(body, 1);
        engine.Player.Origin = (99, 80);
        StepHeadGunner(body, 12);
        Assert.Equal(48, body.AttackTicks);
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        StepHeadGunner(body, 4);
        Assert.Equal(0, body.AnimationSelector);
        Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
    }

    [Fact]
    public void HeadGunnerHorizontalShotMovesBeforeAnimationAndExpiresOnUpdate48()
    {
        var body = SpawnHeadGunner(true);
        StepHeadGunner(body, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        // Isolate the 48-update projectile clock from the test camera's culling.
        shot.KillOnOffscreen = false;
        Assert.Equal(19, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(1, shot.Health.Floor());
        Assert.Equal(1, shot.ContactDamage.Floor());
        StepHeadGunner(shot, 1);
        Assert.Equal(new Vector(112 + FixedSingle.FromSubpixels(0x270), 84), shot.Origin);
        Assert.Equal(19, shot.CurrentAnimation.CurrentFrame);
        StepHeadGunner(shot, 1);
        Assert.Equal(20, shot.CurrentAnimation.CurrentFrame);
        StepHeadGunner(shot, 45);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(47, shot.FlightTicks);
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, HeadGunnerFacing.Player)]
    [InlineData(1, HeadGunnerFacing.Right)]
    [InlineData(2, HeadGunnerFacing.Left)]
    [InlineData(127, HeadGunnerFacing.Left)]
    public void HeadGunnerDecodesFacingAtPlacement(int placement, HeadGunnerFacing expected)
    {
        Prepare(typeof(HeadGunner));
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x18, engine, (ushort) placement, (100, 100), out var actor));
        var body = Assert.IsType<HeadGunner>(actor);
        Assert.Equal(expected, body.InitialFacing);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(new Vector(100, 100), body.Origin);
    }

    [Fact]
    public void HeadGunnerCustomSteeringStartsAfterTenMovesAndCannotReverse()
    {
        Prepare(typeof(HeadGunnerCustomer));
        var type = typeof(HeadGunnerShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = Target();
        var body = (HeadGunnerCustomer) Spawn(typeof(HeadGunnerCustomer));
        StepHeadGunner(body, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.IsCustom);
        Assert.False(shot.IsBallistic);
        var vx = FixedSingle.FromSubpixels(0x370);
        StepHeadGunner(shot, 9);
        Assert.Equal(new Vector(vx, 0), shot.Velocity);
        player.Origin = (166, 64); // After the tenth move the shot occupies (146, 84).
        StepHeadGunner(shot, 1);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(-361)), shot.Velocity);
        player.Origin = (170, 103);
        StepHeadGunner(shot, 1);
        Assert.Equal(new Vector(vx, FixedSingle.FromSubpixels(-361)), shot.Velocity);
    }

    [Fact]
    public void GunnerReservesTheLastX3SlotAndReturnsItAfterTheWallImpact()
    {
        Floor();
        PrepareEnemyExplosion();
        var gunner = SpawnHeadGunner(true);
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        byte[] ram = new byte[8192];
        for (int i = 0; i < 7; i++) ram[0x1318 + 64 * i] = 1;
        ram[0x14D8 + 4] = 117;
        ram[0x14D8 + 7] = 41;
        pool.ImportInitialState(ram);
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        StepHeadGunner(gunner, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        Assert.True(pool.TryGetOwnedSlot(shot.Index, out var slot));
        Assert.Equal(0x14D8, slot.Address);
        Assert.False(pool.HasFree);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        StepHeadGunner(shot, 1);
        Assert.Equal(slot.ApplyFractions((112, 84)), shot.Origin);
        Assert.Equal(0, shot.FlightTicks);
        StepHeadGunner(shot, 3);
        Assert.Equal(119, shot.Origin.X.Floor());
        Assert.True(shot.Visible);
        StepHeadGunner(shot, 1);
        Assert.False(shot.Visible);
        Assert.False(shot.CheckTouchingEntities);
        Assert.False(pool.HasFree);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(119, 53),
            FixedSingle.FromPixelsAndSubPixels(84, 41)), shot.Origin);
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.True(pool.TryAllocate(500, out var next));
        Assert.Equal(0x14D8, next.Address);
        Assert.Equal(53, next.FractionX);
        Assert.Equal(41, next.FractionY);
    }

    [Fact]
    public void HeadGunnerShotExpiresAtLeadingEdgeOnSolidTerrain()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        var body = SpawnHeadGunner(true);
        StepHeadGunner(body, 60);
        var shot = Assert.Single(engine.Entities.OfType<HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        StepHeadGunner(shot, 3);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(119, shot.Origin.X.Floor());
        StepHeadGunner(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }
}
