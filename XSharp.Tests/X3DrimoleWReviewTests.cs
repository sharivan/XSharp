using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void DrimoleWDeathReservesUpperThenLowerBeforeExplosion(int free)
    {
        var body = SpawnDrimole(50, 100);
        PrepareEnemyExplosion();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        var pool = EnableX3ProjectileSlots(free);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        body.Break();
        var shots = engine.Entities.OfType<DrimoleWShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(free, shots.Length);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(Enumerable.Repeat((byte) 0x13, free).Append((byte) 0x23), cues.Select(c => c.Command));
        if (free >= 1) Assert.Equal(new Vector(89.25, 89.75), shots[0].Origin);
        if (free == 2) Assert.Equal(new Vector(87.25, 98.75), shots[1].Origin);
    }

    [Fact]
    public void DrimoleWMissedUpperShotStillReloadsAndLowerShotMovesBeforeCulling()
    {
        var body = SpawnDrimole(200, 100);
        var pool = EnableX3ProjectileSlots(0);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceDrimole(body, 2);
        Assert.Equal(5, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(cues);
        Assert.Empty(engine.Entities.OfType<DrimoleWShot>());
        pool.Release(2000, (0.25, 0.75));
        AdvanceDrimole(body, 87);
        Assert.Equal(8, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(0x13, Assert.Single(cues).Command);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        Assert.Equal(-100, shot.ControllerPriority);
        AdvanceDrimole(shot);
        Assert.False(shot.Visible);
        Assert.Equal(0, shot.ControllerAge);
        Assert.Equal(new Vector(113.25, 98.75), shot.Origin);
        AdvanceDrimole(shot);
        Assert.True(shot.Visible);
        Assert.Equal(11, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(113.5625, 98.75), shot.Origin);
        shot.Origin = engine.WorldCameraLeftTop + (287.75, 100);
        AdvanceDrimole(shot);
        Assert.Equal(engine.WorldCameraLeftTop + (288.0625, 100), shot.Origin);
        Assert.False(shot.Visible);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(0, pool.FreeCount);
        AdvanceDrimole(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        Assert.Single(cues);
    }

    private DrimoleWShot FireDrimoleShot(bool lob, bool left = false)
    {
        Floor();
        var body = SpawnDrimole(left ? 50 : 210, 100, (ushort)(lob ? 1 : 2));
        PrepareEnemyExplosion();
        AdvanceDrimole(body, 2);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        Assert.Equal(lob, shot.Lobbed);
        if (!lob) AdvanceDrimole(shot, 16);
        return shot;
    }

    [Theory]
    [InlineData(false, 118.25, 128, 118.25)]
    [InlineData(true, 90.625, 64, 89.625)]
    public void DrimoleWDrillSnapsToWallBeforeBoring(bool left, double start, int wall, double corrected)
    {
        var shot = FireDrimoleShot(false, left);
        engine.World.ForegroundLayout.AddMap((wall, 96), CollisionData.SOLID2);
        shot.Origin = (start, 94.75);
        AdvanceDrimole(shot);
        var speed = FixedSingle.FromSubpixels(left ? -80 : 80);
        Assert.Equal(new Vector(corrected, 94.75), shot.Origin);
        Assert.Equal(new Vector(speed, 0), shot.Velocity);
        Assert.Equal(4, shot.Hitbox.Height.Floor());
        AdvanceDrimole(shot);
        Assert.Equal(new Vector(corrected, 94.75) + (speed, 0), shot.Origin);
    }

    [Theory]
    [InlineData(CollisionData.WATER)]
    [InlineData(CollisionData.LADDER)]
    [InlineData(CollisionData.SLOPE_16_8)]
    public void DrimoleWDrillIgnoresNonWalls(CollisionData material)
    {
        var shot = FireDrimoleShot(false);
        engine.World.ForegroundLayout.AddMap((128, 80), material);
        AdvanceDrimole(shot, 2);
        Assert.Equal(new Vector(120, 89), shot.Origin);
        Assert.Equal(new Vector(2, 0), shot.Velocity);
    }

    [Fact]
    public void DrimoleWLobKeepsFlyingThroughWaterThenSnapsAtTheFloorWithoutLookahead()
    {
        var shot = FireDrimoleShot(true);
        engine.World.ForegroundLayout.AddMap((96, 176), CollisionData.WATER);
        shot.Origin = (103.5, 185.25);
        shot.Velocity = (0, 1);
        AdvanceDrimole(shot);
        Assert.Equal(new Vector(103.5, 186.5), shot.Origin);
        Assert.Equal(1, shot.ContactDamage.Floor());
        AdvanceDrimole(shot);
        Assert.Equal(new Vector(103.5, 187), shot.Origin);
        Assert.Equal(0, shot.ContactDamage.Floor());
        Assert.False(shot.MarkedToRemove);
        AdvanceDrimole(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }

    [Fact]
    public void DrimoleWLobChecksTerrainBeforeThePlayer()
    {
        var shot = FireDrimoleShot(true);
        var target = CreateX3ContactTarget();
        target.Origin = shot.Origin = (102.25, 185.5);
        shot.Velocity = (0, 2.5);
        AdvanceDrimole(shot);
        Assert.Equal(new Vector(102.25, 187.25), shot.Origin);
        Assert.Empty(target.Contacts);
        AdvanceDrimole(shot);
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrimoleWLobChecksPlayerAfterMotionAndExplodesOnlyOnAcceptedContact(bool accept)
    {
        var shot = FireDrimoleShot(true);
        var target = CreateX3ContactTarget();
        target.AcceptContact = accept;
        target.Origin = (103.75 - target.Hitbox.Left + target.Origin.X + 4, 100);
        shot.Origin = (101.75, 100);
        shot.Velocity = (2, -0.25);
        AdvanceDrimole(shot);
        Assert.Equal(1, Assert.Single(target.Contacts));
        Assert.Equal(accept ? 0 : 1, shot.ContactDamage.Floor());
        AdvanceDrimole(shot);
        Assert.Equal(accept, shot.MarkedToRemove);
    }

    [Fact]
    public void DrimoleWDrillHitsPlayerBeforeTerrainCorrectionWithTheTallerContactBox()
    {
        var shot = FireDrimoleShot(false);
        var player = CreateX3ContactTarget();
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        player.Origin = (129 - player.Hitbox.Left + player.Origin.X, 96 - player.Hitbox.Top + player.Origin.Y);
        AdvanceDrimole(shot);
        Assert.Empty(player.Contacts);
        AdvanceDrimole(shot);
        Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.Equal(new Vector(118, 89), shot.Origin);
    }

    [Fact]
    public void DrimoleWBodyRetiresSilentlyAfterLosingItsDrawFlag()
    {
        var body = SpawnDrimole(200, 100);
        body.Origin = engine.WorldCameraLeftTop + (288, 100);
        AdvanceDrimole(body);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        AdvanceDrimole(body);
        Assert.True(body.MarkedToRemove && body.KilledOnOffscreen);
        Assert.Empty(engine.Entities.OfType<DrimoleWShot>());
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
    }

    [Fact]
    public void DrimoleWLobKeepsItsRecordThroughTerrainContact()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 80), XSharp.Engine.Collision.CollisionData.SOLID);
        var body = SpawnDrimole(210, 100, 1);
        PrepareEnemyExplosion();
        var pool = EnableX3ProjectileSlots(1);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        AdvanceDrimole(body, 2);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        AdvanceDrimole(shot);
        Assert.False(shot.Visible);
        Assert.Equal(new Vector(94.25, 89.75), shot.Origin);
        AdvanceDrimole(shot);
        // $04:C316 moves the leading edge from 100 to 95 before the ceiling test.
        Assert.Equal(new Vector(91.71875, 85), shot.Origin);
        Assert.Equal(17, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 0, shot.ContactDamage);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(0x42, Assert.Single(cues).Command);
        AdvanceDrimole(shot);
        Assert.Equal(1, pool.FreeCount);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(new byte[] { 0x42, 0x23 }, cues.Select(c => c.Command).ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void DrimoleWLobOnlyDetonatesAfterAcceptedPlayerDamage(int damage)
    {
        var body = SpawnDrimole(210, 100, 1);
        PrepareEnemyExplosion();
        var pool = EnableX3ProjectileSlots(1);
        AdvanceDrimole(body, 2);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        AdvanceDrimole(shot, 2);
        typeof(DrimoleWShot).GetMethod("OnHurt", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(shot, [engine.Player, (FixedSingle) damage]);
        Assert.Equal(0, pool.FreeCount);
        AdvanceDrimole(shot);
        Assert.Equal(damage == 1, shot.MarkedToRemove);
        Assert.Equal(damage, pool.FreeCount);
    }

    private sealed class DrimoleAttack(byte column) : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => true;
        public bool Reflected { get; private set; }
        public FixedSingle? ImpactDamage { get; private set; }
        public override void Reflect() => Reflected = true;
        protected override void OnHit(Enemy enemy, FixedSingle damage) => ImpactDamage = damage;
    }

    private sealed class VisitingBuster(OriginalGame game, byte column) : Weapon, IBusterAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => true;
        public bool Reflected { get; private set; }
        public override void Reflect() => Reflected = true;
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void DrimoleWDrillsReflectVisitingBustersWithoutLosingHealth(OriginalGame game)
    {
        var drill = FireDrimoleShot(false);
        for (byte column = 0; column <= 3; column++)
        {
            var buster = new VisitingBuster(game, column) { Alive = true };
            Assert.Equal((FixedSingle) 0, drill.ResolvePersistentWeaponDamage(buster, 4));
            buster.Hurt(drill, 4);
            Assert.True(buster.Reflected);
            Assert.Equal((FixedSingle) 8, drill.Health);
            Assert.False(drill.MarkedToRemove);
        }
    }

    [Fact]
    public void DrimoleWUsesReceiver02ForBodyAnd0DForDrills()
    {
        var body = SpawnDrimole(200, 100);
        AdvanceDrimole(body, 2);
        CompleteSpawns();
        var drill = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        Assert.Equal((FixedSingle) 32, body.Hitbox.Width);
        Assert.Equal((FixedSingle) 32, body.Hitbox.Height);
        Assert.Equal((FixedSingle) 9, body.ResolvePersistentWeaponDamage(new DrimoleAttack(3), 1));
        for (byte col = 0; col < 38; col++)
        {
            var attack = new DrimoleAttack(col);
            typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(attack, true);
            Assert.Equal((FixedSingle) 0, drill.ResolvePersistentWeaponDamage(attack, 1));
            attack.Hurt(drill, 1);
            if (col is 8 or 30) Assert.Equal((FixedSingle)0, attack.ImpactDamage);
            Assert.Equal(col is not (8 or 12 or 21 or 30), attack.Reflected);
            Assert.Equal((FixedSingle) 8, drill.Health);
        }
    }

    private DrimoleW SpawnDrimole(int playerX, int playerY, ushort seed = 2)
    {
        Prepare(typeof(DrimoleW));
        var shot = typeof(DrimoleWShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] = new(shot) { Called = true };
        engine.Camera.SetOrigin(new Vector(128, 112), false);
        Target().Origin = (playerX, playerY);
        var actor = (DrimoleW) Spawn(typeof(DrimoleW));
        engine.RNG.UpdateSeed(seed);
        return actor;
    }

    private static void AdvanceDrimole(ContentEnemy actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(-17, false)]
    [InlineData(-16, true)]
    [InlineData(15, true)]
    [InlineData(16, false)]
    public void DrimoleWChecksHeightBeforeRollingItsAttack(int dy, bool attacks)
    {
        var body = SpawnDrimole(210, 100 + dy);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        AdvanceDrimole(body);
        Assert.Equal(attacks ? 1 : 0, draws);
        Assert.Equal(attacks ? DrimoleW.Action.FireDrills : DrimoleW.Action.Patrol, body.CurrentAction);
        Assert.Empty(engine.Entities.OfType<DrimoleWShot>());
        AdvanceDrimole(body);
        Assert.Equal(attacks ? 1 : 0, engine.Entities.OfType<DrimoleWShot>().Count());
    }

    [Theory]
    [InlineData(150, 111, 113)]
    [InlineData(50, 89, 87)]
    public void DrimoleWDrillsUseSeparateMuzzlesAndWaitForTheReloadPose(int playerX, int upperX, int lowerX)
    {
        var body = SpawnDrimole(playerX, 100);
        AdvanceDrimole(body, 2);
        var upper = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        Assert.Equal(new Vector(upperX, 89), upper.Origin);
        Assert.Equal(5, body.CurrentAnimation.CurrentFrame);
        AdvanceDrimole(body, 32);
        Assert.Equal(32, body.AttackTimer);
        AdvanceDrimole(body, 8);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        AdvanceDrimole(body, 16);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(31, body.AttackTimer);
        AdvanceDrimole(body, 30);
        Assert.Equal(1, body.AttackTimer);
        Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        AdvanceDrimole(body);
        var lower = Assert.Single(engine.Entities.OfType<DrimoleWShot>(), shot => shot != upper);
        Assert.Equal(new Vector(lowerX, 98), lower.Origin);
        Assert.Equal(8, body.CurrentAnimation.CurrentFrame);
        AdvanceDrimole(body, 86);
        Assert.Equal(DrimoleW.Action.FireDrills, body.CurrentAction);
        AdvanceDrimole(body);
        Assert.Equal(DrimoleW.Action.Patrol, body.CurrentAction);
        Assert.Equal(2, engine.Entities.OfType<DrimoleWShot>().Count());
    }

    [Theory]
    [InlineData(210, 94, 632)]
    [InlineData(100, 94, 40)]
    [InlineData(0, 106, -520)]
    public void DrimoleWLobUsesAsymmetricClampAndAppliesGravityBeforeMoving(int target, int start, int vx)
    {
        var body = SpawnDrimole(target, 100, 1);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        AdvanceDrimole(body, 2);
        Assert.Equal(DrimoleW.Action.Lob, body.CurrentAction);
        Assert.Equal(0x42, Assert.Single(requests).Command);
        Assert.Equal(9, body.CurrentAnimation.CurrentFrame);
        var shot = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.Lobbed);
        Assert.Equal(17, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(start, 89), shot.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), -5), shot.Velocity);
        AdvanceDrimole(shot);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-1216)), shot.Velocity);
        Assert.Equal(new Vector(start, 89) + shot.Velocity, shot.Origin);
        AdvanceDrimole(body, 58);
        Assert.Equal(1, body.AttackTimer);
        AdvanceDrimole(body);
        Assert.Equal(DrimoleW.Action.Patrol, body.CurrentAction);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrimoleWLaunchCuesRequireAllocatedDrillsAndFlightUsesOnlyDrillPoses(bool exhausted)
    {
        var actor = SpawnDrimole(200, 100);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var slots = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (exhausted)
                slots.SetValue(engine.Entities, Consts.MAX_ENTITIES - 8);
            for (int i = 0; i < 3; i++)
                typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(200, 100)]);
            Assert.Equal(exhausted ? 0 : 3, requests.Count);
            Assert.Equal(exhausted ? 0 : 3, engine.Entities.OfType<DrimoleWShot>().Count());
            Assert.All(requests, request =>
            {
                Assert.Equal(OriginalGame.X3, request.Game);
                Assert.Equal(0x13, request.Command);
                Assert.Equal("Common", request.Context);
                Assert.Equal(typeof(DrimoleW).FullName, request.Source);
            });
            foreach (var child in engine.Entities.OfType<DrimoleWShot>())
            {
                child.NotifySpawn();
                child.PostSpawn();
                for (int tick = 0; tick < 18; tick++)
                {
                    Assert.Contains((int) child.CurrentAnimation.CurrentFrameBoundingBox.Width, new[] { 24, 31, 39 });
                    Assert.Equal(16, (int) child.CurrentAnimation.CurrentFrameBoundingBox.Height);
                    Assert.Equal(tick < 16 ? 11 + tick / 4 % 3 : 14 + (tick - 15) / 2, child.CurrentAnimation.CurrentFrame);
                    Assert.Equal(FixedSingle.FromSubpixels(tick < 16 ? 80 : 512), child.Velocity.X);
                    if (tick == 16) Assert.Equal((FixedSingle) 116, child.Origin.X);
                    AdvanceDrimole(child);
                }
            }
            Assert.Equal(exhausted ? 0 : 3, requests.Count);
        }
        finally { slots.SetValue(engine.Entities, previous); }
    }

    [Fact]
    public void DrimoleWPatrolMovesOnlyOnSupportedGroundAndReversesAfterFortySteps()
    {
        Floor();
        var body = SpawnDrimole(200, 100);
        body.Origin = (100, 175);
        AdvanceDrimole(body, 39);
        Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(39 * 288), 175), body.Origin);
        Assert.Equal(Direction.RIGHT, body.Direction);
        AdvanceDrimole(body);
        Assert.Equal(new Vector(145, 175), body.Origin);
        Assert.Equal(Direction.LEFT, body.Direction);
        AdvanceDrimole(body);
        Assert.Equal(new Vector(145 - FixedSingle.FromSubpixels(288), 175), body.Origin);
        body.Origin = (145, 100);
        engine.Player.Origin = (200, 200);
        AdvanceDrimole(body);
        Assert.Equal(new Vector(145, 100), body.Origin);
        Assert.Equal(Direction.RIGHT, body.Direction);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrimoleWDrillSlowsOnImpactThenExpiresAfterFortyEightUpdates(bool nativeSlots)
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((128, 80), XSharp.Engine.Collision.CollisionData.SOLID);
        var body = SpawnDrimole(200, 100);
        var pool = nativeSlots ? EnableX3ProjectileSlots(1) : null;
        AdvanceDrimole(body, 2);
        var drill = Assert.Single(engine.Entities.OfType<DrimoleWShot>());
        drill.NotifySpawn();
        drill.PostSpawn();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        AdvanceDrimole(drill, nativeSlots ? 18 : 17);
        Assert.Equal((FixedSingle) 2, drill.Velocity.X);
        AdvanceDrimole(drill);
        Assert.Equal(FixedSingle.FromSubpixels(80), drill.Velocity.X);
        Assert.Empty(requests);
        AdvanceDrimole(drill, 47);
        Assert.Equal(47, requests.Count);
        Assert.All(requests, cue => Assert.Equal(0x45, cue.Command));
        Assert.False(drill.MarkedToRemove);
        AdvanceDrimole(drill);
        Assert.Equal(47, requests.Count);
        if (nativeSlots)
        {
            Assert.Equal(0, pool.FreeCount);
            Assert.False(drill.MarkedToRemove);
            Assert.True(drill.Visible);
            Assert.False(drill.CheckTouchingEntities);
            AdvanceDrimole(drill);
            Assert.Equal(1, pool.FreeCount);
            Assert.Equal(47, requests.Count);
        }
        Assert.True(drill.MarkedToRemove);
    }

    private DrimoleWShot BoreIntoWall(bool left = false)
    {
        var shot = FireDrimoleShot(false, left);
        engine.World.ForegroundLayout.AddMap((left ? 64 : 128, 80), CollisionData.SOLID);
        shot.Origin = (left ? 90.625 : 118.25, 89.75);
        AdvanceDrimole(shot);
        CompleteSpawns();
        return shot;
    }

    private SpriteEffect[] DrillEffects(int frame) =>
        engine.Entities.OfType<SpriteEffect>().Where(effect => effect.SpriteSheetName == DrimoleW.Data.Key &&
            effect.Alive && !effect.MarkedToRemove && effect.CurrentAnimation.CurrentFrame == frame).ToArray();

    private void TickDrillEffect(SpriteEffect effect, long frame)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, frame);
        effect.PreThink();
        effect.DoFrame();
        effect.PostThink();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DrimoleWImpactIsFixedWhileFiveChipsLeaveTheAdvancingDrill(bool left)
    {
        var drill = BoreIntoWall(left);
        int side = left ? -1 : 1;
        var wall = Assert.Single(DrillEffects(23));
        Vector impact = drill.PixelOrigin + (side * 22, 0);
        Assert.Equal(impact, wall.Origin);
        Assert.False(wall.Visible);
        Assert.False(wall.CheckTouchingEntities);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        for (int tick = 1; tick <= 48; tick++)
        {
            AdvanceDrimole(drill);
            CompleteSpawns();
            TickDrillEffect(wall, tick);
            Assert.Equal(impact, wall.Origin);
            Assert.Equal(tick == 48, wall.MarkedToRemove);
            if (tick < 48) Assert.True(wall.Visible);
            var chips = DrillEffects(18);
            Assert.Equal(System.Math.Min(tick / 8, 5), chips.Length);
            Assert.Equal(chips.Length, draws);
            if (tick % 8 == 0 && tick < 48)
            {
                var chip = chips.MaxBy(e => e.Index)!;
                Assert.Equal(drill.PixelOrigin, chip.Origin);
                Assert.Equal((FixedSingle)(-side * 1.5), chip.Velocity.X);
                Assert.False(chip.Visible || chip.CheckTouchingEntities);
            }
        }
    }

    [Fact]
    public void DrimoleWChipUsesWideAccumulatorAndChecksDrawWindowOnlyOnEvenFrames()
    {
        var drill = BoreIntoWall();
        engine.RNG.UpdateSeed(1); // $04:BE35 returns 0301 in A, stores 0001.
        AdvanceDrimole(drill, 8);
        CompleteSpawns();
        var chip = Assert.Single(DrillEffects(18));
        Assert.Equal(new Vector(120, 89), chip.Origin);
        Assert.Equal(new Vector(-1.5, FixedSingle.FromSubpixels(-769)), chip.Velocity);
        TickDrillEffect(chip, 0);
        Assert.Equal(new Vector(120, 89), chip.Origin);
        TickDrillEffect(chip, 1);
        Assert.Equal(new Vector(118.5, 89 - FixedSingle.FromSubpixels(721)), chip.Origin);
        Assert.False(chip.Visible);
        TickDrillEffect(chip, 2);
        Assert.Equal(new Vector(117, 89 - FixedSingle.FromSubpixels(1394)), chip.Origin);
        Assert.True(chip.Visible);
        chip.Origin = engine.WorldCameraLeftTop + (-31, 96);
        TickDrillEffect(chip, 3);
        Assert.False(chip.Visible || chip.MarkedToRemove);
        TickDrillEffect(chip, 4);
        Assert.False(chip.Visible || chip.MarkedToRemove);
        TickDrillEffect(chip, 5);
        Assert.True(chip.MarkedToRemove);
    }

    [Fact]
    public void DrimoleWDrillingSkipsExhaustedEffectSlotsAndReusesFractions()
    {
        var drill = FireDrimoleShot(false);
        EnableX3ProjectileSlots();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        engine.World.ForegroundLayout.AddMap((128, 80), CollisionData.SOLID);
        AdvanceDrimole(drill, 10);
        CompleteSpawns();
        Assert.Empty(DrillEffects(23));
        Assert.Empty(DrillEffects(18));
        Assert.Equal(0, draws);
        pool.Release(5000, (0.25, 0.75));
        AdvanceDrimole(drill, 8);
        CompleteSpawns();
        var chip = Assert.Single(DrillEffects(18));
        Assert.Equal(drill.PixelOrigin + (0.25, 0.75), chip.Origin);
        Assert.Equal(1, draws);
        Assert.Equal(0, pool.FreeCount);
        chip.Origin = engine.WorldCameraLeftTop + (302, 96);
        TickDrillEffect(chip, 2);
        Assert.Equal(0, pool.FreeCount);
        TickDrillEffect(chip, 3);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void DrimoleWDestructionReleasesBothDrillsBeforeTheExplosion()
    {
        var body = SpawnDrimole(170, 100);
        var explosion = new MemorySheet();
        explosion.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        body.Break();
        Assert.True(body.MarkedToRemove);
        var drills = engine.Entities.OfType<DrimoleWShot>().ToArray();
        Assert.Equal(2, drills.Length);
        Assert.Contains(drills, shot => shot.Origin == new Vector(111, 89));
        Assert.Contains(drills, shot => shot.Origin == new Vector(113, 98));
        Assert.Equal(new byte[] { 0x13, 0x13, 0x23 }, requests.Select(cue => cue.Command).ToArray());
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(s => s.Index).ToArray();
        Assert.Equal(4, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.NotifySpawn();
            piece.PostSpawn();
        }
        Assert.Equal(new[] { 19, 20, 21, 22 }, pieces.Select(s => s.CurrentAnimation.CurrentFrame));
        Assert.All(pieces, s => Assert.Equal(body.Origin, s.Origin));
    }
}
