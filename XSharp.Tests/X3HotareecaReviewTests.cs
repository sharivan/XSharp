using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.IO;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void HotareecaFailedAttemptRetriesAfterThirtyAndDoesNotAdvanceTheBurst()
    {
        Target();
        var body = SpawnHotareeca();
        body.KillOnOffscreen = false;
        var pool = EnableX3ProjectileSlots(0);
        RunHotareeca(body, 91);
        Assert.Empty(engine.Entities.OfType<HotareecaProjectile>());
        pool.Release(2000, (0.25, 0.75));
        for (int i = 0; i < 3; i++)
        {
            RunHotareeca(body, 29);
            Assert.DoesNotContain(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
            RunHotareeca(body, 1);
            var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
            Assert.True(shot.Homing);
            CompleteSpawns();
            Assert.Equal(0, pool.FreeCount);
            Assert.Equal(-100, shot.ControllerPriority);
            var muzzle = body.PixelOrigin + (0.25, -55.25);
            RunHotareeca(shot, 1);
            Assert.False(shot.Visible);
            Assert.Equal(0, shot.ControllerAge);
            Assert.Equal(muzzle, shot.Origin);
            Assert.Equal(22, shot.CurrentAnimation.CurrentFrame);
            RunHotareeca(shot, 1);
            Assert.Equal(muzzle + (0, -2), shot.Origin);
            shot.Kill();
        }
        RunHotareeca(body, 61);
        var ballistic = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
        CompleteSpawns();
        Assert.False(ballistic.Homing);
        Assert.Equal(new Vector(2, -2), ballistic.Velocity);
        Assert.Equal(24, ballistic.CurrentAnimation.CurrentFrame);
        Assert.Equal(0, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HotareecaOnlyBallisticShotsRetireWhenTheyLeaveTheDrawMargin(bool guided)
    {
        var body = SpawnHotareeca();
        var pool = EnableX3ProjectileSlots(1);
        for (int i = 0; i < (guided ? 1 : 4); i++)
        {
            RunHotareeca(body, i switch { 0 => 91, 3 => 61, _ => 30 });
            CompleteSpawns();
            var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => !s.MarkedToRemove);
            if (shot.Homing != guided)
            {
                shot.Kill();
                continue;
            }
            RunHotareeca(shot, 1);
            var start = engine.WorldCameraLeftTop + (287, 100);
            shot.Origin = guided ? start + (2, 0) : start;
            RunHotareeca(shot, 1);
            Assert.False(shot.Visible);
            Assert.Equal(start + (2, guided ? -2 : -1.75), shot.Origin);
            Assert.Equal(0, pool.FreeCount);
            RunHotareeca(shot, 1);
            Assert.Equal(!guided, shot.MarkedToRemove);
            Assert.Equal(guided ? 0 : 1, pool.FreeCount);
            if (!guided) return;
            shot.Origin = engine.WorldCameraLeftTop + (120, 100);
            RunHotareeca(shot, 1);
            Assert.True(shot.Visible);
            body.Kill();
            RunHotareeca(shot, 1);
            Assert.Equal(0, pool.FreeCount);
            RunHotareeca(shot, 1);
            Assert.Equal(1, pool.FreeCount);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HotareecaNativeShotExplodesOnceBeforeReleaseOnDefeatOrLethalHit(bool defeat)
    {
        var body = SpawnHotareeca();
        var pool = EnableX3ProjectileSlots(1);
        PrepareEnemyExplosion();
        body.SmallAmmoDropOdd = body.SmallHealthDropOdd = 0;
        body.NothingDropOdd = 100;
        RunHotareeca(body, 91);
        CompleteSpawns();
        var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>());
        RunHotareeca(shot, 2);
        Assert.Equal((FixedSingle) 9, shot.ResolvePersistentWeaponDamage(new Receiver02Shot(
            XSharp.Engine.Content.OriginalGame.X3, 3, true), 1));
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        if (defeat)
        {
            body.Break();
            cues.Clear();
            // The owner reference may already be gone by the next shot scan.
            shot.Owner = null;
            RunHotareeca(shot, 1);
        }
        else
            body.Hurt(shot, 3);
        Assert.Equal(0x23, Assert.Single(cues).Command);
        Assert.False(shot.MarkedToRemove);
        Assert.False(shot.CheckTouchingEntities);
        Assert.Equal(0, pool.FreeCount);
        RunHotareeca(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.Single(cues);
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void HotareecaPlacementWaitsForTheRoomThenRisesBeforeTheCombatCountdown()
    {
        Floor();
        Prepare(typeof(Hotareeca));
        using var archive = OpenCameraPackage("04");
        var package = LevelPackage.ReadArchive(archive);
        var record = package.Entries["entities/entities.json"].EnumerateArray().Single(row =>
            row.GetProperty("ClassName").GetString() == "original_object" &&
            row.GetProperty("Properties").GetProperty("id").GetInt32() == 0x42);
        var origin = record.GetProperty("Properties").GetProperty("origin");
        // Translate the original room into the test scene.
        var anchor = new Vector(int.Parse(origin.GetProperty("x").GetString()!) - 4352,
            int.Parse(origin.GetProperty("y").GetString()!) - 1280);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x42, engine, 0, anchor, out var placed));
        var body = Assert.IsType<Hotareeca>(placed);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        RunHotareeca(body, 3);
        Assert.False(body.Visible);
        Assert.False(body.CheckTouchingEntities);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(8, 0, 0));
        RunHotareeca(body, 1);
        for (int load = 0; load < 11; load++)
        {
            RunHotareeca(body, 1);
            Assert.Equal(anchor, body.Origin);
            Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
            Assert.False(body.Visible);
        }
        RunHotareeca(body, 1);
        var start = engine.WorldCameraLeftTop.RoundToFloor() + (128, 256);
        Assert.Equal(start, body.Origin);
        Assert.False(body.Visible);
        int rise = (start.Y.Floor() - 112) / 2;
        RunHotareeca(body, rise - 1);
        Assert.True(body.Visible);
        Assert.Equal(new Vector(start.X, 114), body.Origin);
        Assert.Equal(new Vector(0, -2), body.Velocity);
        RunHotareeca(body, 31);
        Assert.Equal(new Vector(start.X, 112), body.Origin);
        Assert.False(body.CheckTouchingEntities);
        RunHotareeca(body, 1);
        Assert.True(body.CheckTouchingEntities);
        Assert.Equal(new Vector(-0.75, -0.75), body.Velocity);
        RunHotareeca(body, 1);
        Assert.Equal(new Vector(start.X - 0.75, 111.25), body.Origin);
    }

    // $06:C8E0 +6 is -8. After the first move $04:C1E5 samples
    // Y = 91, 51 and 131. The actor origin (Y = 99) is not probed.
    [Theory]
    [InlineData(96, false)]
    [InlineData(80, true)]
    [InlineData(48, true)]
    [InlineData(128, true)]
    public void HotareecaTerrainUsesTheOuterBoxButTheBodyHitsOnlyAfterMoving(int wallY, bool hit)
    {
        Floor();
        var player = CreateX3ContactTarget();
        var body = SpawnHotareeca();
        body.Origin = (104, 100);
        engine.World.ForegroundLayout.AddMap((48, wallY), CollisionData.SOLID);
        player.Origin = (104, 88);
        RunHotareeca(body, 31);
        Assert.Empty(player.Contacts);
        Assert.Equal(new Box(86, 52, 36, 72), body.Hitbox);
        Assert.Equal(new Box(64, 52, 80, 80), body.CollisionBox);
        RunHotareeca(body, 1);
        Assert.Equal(new Vector(hit ? 104.25 : 103.25, 99.25), body.Origin);
        // A side hit skips $3D:FA66. Otherwise the upward speed drops by $10.
        Assert.Equal(new Vector(hit ? 0.75 : -0.75, hit ? -0.75 : -0.6875), body.Velocity);
        Assert.Equal(new[] { 2 }, player.Contacts);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(2, 16)]
    [InlineData(3, 2)]
    [InlineData(4, 8)]
    [InlineData(14, 0)]
    [InlineData(23, 0)]
    [InlineData(30, 0)]
    [InlineData(31, 3)]
    public void HotareecaReceiver1AUsesItsOwnDamageAndTenUpdateHurtPose(byte column, int expected)
    {
        var player = Target();
        player.Origin = (180, 100);
        var body = SpawnHotareeca();
        var attack = new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true };
        attack.Hurt(body, 7);
        Assert.Equal(32, body.Health.Floor());
        RunHotareeca(body, 31);
        Assert.Equal(expected, body.ResolvePersistentWeaponDamage(attack, 7).Floor());
        attack.Hurt(body, 7);
        Assert.Equal(32 - expected, body.Health.Floor());
        if (expected == 0)
        {
            Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
            return;
        }
        RunHotareeca(body, 9);
        Assert.Equal(10, body.CurrentAnimation.CurrentFrame);
        RunHotareeca(body, 1);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(0, 96, 336)]
    [InlineData(1, 95, 339)]
    [InlineData(2, 94, 338)]
    [InlineData(3, 97, 337)]
    public void HotareecaLethalHitCancelsContactAndDefersTheDropUntilTheRoomSequenceEnds(
        int clockAtHit, int firstSmoke, int lastSmoke)
    {
        Floor();
        var player = CreateX3ContactTarget();
        var body = SpawnHotareeca();
        PrepareVictoroidEffects();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareDropSheet(typeof(SmallHealthRecover));
        RunHotareeca(body, 31);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.Origin = body.Origin;
        body.Health = 2;
        player.AlignX3LogicClock((byte)clockAtHit);
        var attack = ArmNotorProbe(body.Origin, 3);
        RunHotareeca(body, 1);
        Assert.Equal(1, attack.Hits);
        Assert.Empty(player.Contacts);
        Assert.False(body.CheckTouchingEntities);
        Assert.False(body.MarkedToRemove);
        var position = body.Origin;
        int pose = body.CurrentAnimation.CurrentFrame;
        Assert.InRange(pose, 10, 11);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        // X3 USA, test_x3_background_defeat.py. The lethal scan is t0.
        // Only the body runs here, so each allocated effect remains in the list.
        long hitFrame = engine.FrameCounter;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int visit = 0, smoke = 0;
        void AdvanceTo(int target)
        {
            while (visit < target)
            {
                visit++;
                clock.SetValue(engine, hitFrame + visit);
                RunHotareeca(body, 1);
                if (visit >= firstSmoke && visit <= lastSmoke && (visit - firstSmoke) % 4 == 0)
                    smoke++;
                Assert.Equal(smoke, engine.Entities.OfType<BossDefeatSmoke>().Count());
            }
        }

        var music = new List<(OriginalGame, byte)>();
        engine.NativeMusicRequested += (game, command) => music.Add((game, command));
        AdvanceTo(31);
        Assert.False(player.InputLocked);
        AdvanceTo(32);
        Assert.True(player.InputLocked);
        AdvanceTo(93);
        Assert.True(body.ControlsPlayer(player));
        Assert.Empty(cues);
        AdvanceTo(94);
        Assert.Contains((int)Assert.Single(cues).Command, new[] { 0x23, 0x26 });
        var blast = Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.InRange((blast.Origin.X - position.X.Floor()).Floor(), -7, 8);
        AdvanceTo(109);
        Assert.Single(cues);
        AdvanceTo(110);
        Assert.Equal(2, cues.Count);
        AdvanceTo(581);
        Assert.True(body.Visible);
        Assert.Equal(position, body.Origin);
        Assert.Equal(pose, body.CurrentAnimation.CurrentFrame);
        AdvanceTo(582);
        Assert.False(body.Visible);
        Assert.Equal(0x29, cues.Last().Command);
        // $02:E0F6 advances the selector at t674. $3D:FBC1 runs at t675.
        AdvanceTo(674);
        Assert.True(player.InputLocked);
        Assert.Empty(music);
        Assert.Equal(43, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        Assert.Equal(44, cues.Count);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.False(body.MarkedToRemove);
        engine.RNG.UpdateSeed(0);
        AdvanceTo(675);
        Assert.False(player.InputLocked);
        Assert.Equal((OriginalGame.X3, (byte)0x16), Assert.Single(music));
        Assert.True(body.MarkedToRemove);
        Assert.IsType<SmallHealthRecover>(Assert.Single(engine.Entities.OfType<Item>()));
    }

    [Theory]
    [InlineData(0, false, 0x97A8)]
    [InlineData(1, false, 0x53C1)]
    [InlineData(2, false, 0x53C1)]
    [InlineData(1, true, 0x97A8)]
    public void HotareecaReservesMovingSmokeBeforeTheBurstAndKeepsTheNativeDrift(int free, bool intro, int seed)
    {
        var player = Target();
        var body = SpawnHotareeca();
        PrepareVictoroidEffects();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        RunHotareeca(body, 31);
        body.Health = 1;
        new Receiver02Shot(OriginalGame.X3, 0, true) { Alive = true }.Hurt(body, 1);
        RunHotareeca(body, 93);

        // $3F:E249 skips smoke on stage zero. Else $3F:E2FC precedes $3F:E34A.
        if (intro)
        {
            using var archive = OpenCameraPackage("00");
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!
                .SetValue(engine, LevelPackage.ReadArchive(archive));
        }
        var type = typeof(SnesObjectPoolController);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = ReserveCarrierRecords(free, effects: true);
        player.AlignX3LogicClock(0);
        engine.RNG.UpdateSeed(0x8A95);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        RunHotareeca(body, 1);
        Assert.Equal(seed, (int)engine.RNG.Value);
        Assert.Equal(0x26, Assert.Single(cues).Command);
        Assert.Equal(0, pool.FreeCount);
        bool moving = free > 0 && !intro;
        Assert.Equal(free - (moving ? 1 : 0), engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        if (!moving)
        {
            Assert.Empty(engine.Entities.OfType<BossDefeatSmoke>());
            return;
        }

        var puff = Assert.Single(engine.Entities.OfType<BossDefeatSmoke>());
        Assert.Equal(OriginalGame.X3, puff.Game);
        var start = body.Origin.RoundToFloor() + (10.25, 0.75);
        Assert.Equal(start, puff.Origin);
        puff.NotifySpawn();
        puff.PostSpawn();
        Assert.Equal(start + (0.75, -2), puff.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(186), -2), puff.Velocity);
        RunHotareeca(puff, 31);
        Assert.False(puff.MarkedToRemove);
        Assert.Equal(start + (12.375, -64), puff.Origin);
        Assert.Equal(new Vector(0, -2), puff.Velocity);
        RunHotareeca(puff, 1);
        Assert.True(puff.MarkedToRemove);
        Assert.Equal(start + (12.375, -66), puff.Origin);
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void HotareecaShotsCheckPlayerAfterMovingUnlessAWeaponDestroyedThem(bool guided, bool lethalWeapon)
    {
        Floor();
        var player = CreateX3ContactTarget();
        var body = SpawnHotareeca();
        PrepareVictoroidEffects();
        EnableX3ProjectileSlots();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var shot = engine.Entities.Create<HotareecaProjectile>().Target;
        shot.Origin = (100, 100);
        SnesObjectPoolController.X3EnemyProjectiles(engine).ReserveX3Projectile(shot);
        shot.Owner = engine.Entities.GetReferenceTo(body);
        shot.Homing = guided;
        shot.LaunchVelocity = (0, -2);
        shot.Spawn();
        CompleteSpawns();
        RunHotareeca(shot, 1);
        player.Origin = (100, 98);
        var weapon = lethalWeapon ? ArmNotorProbe(player.Origin, 3) : null;
        RunHotareeca(shot, 1);
        Assert.Equal(new Vector(100, guided ? 98 : 98.25), shot.Origin);
        if (lethalWeapon)
        {
            Assert.Equal(1, weapon.Hits);
            Assert.Empty(player.Contacts);
        }
        else
        {
            Assert.Equal(guided ? 2 : 3, Assert.Single(player.Contacts));
            player.AcceptContact = true;
            RunHotareeca(shot, 1);
            Assert.Equal(2, player.Contacts.Count);
        }
        Assert.False(shot.CheckTouchingEntities);
        Assert.False(shot.MarkedToRemove);
        RunHotareeca(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    private Hotareeca SpawnHotareeca()
    {
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        Prepare(typeof(Hotareeca));
        var type = typeof(HotareecaProjectile);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        return (Hotareeca) Spawn(typeof(Hotareeca));
    }

    private static void RunHotareeca(Sprite sprite, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Fact]
    public void HotareecaStartsSwimmingOnlyAfterTheSignedCountdown()
    {
        var body = SpawnHotareeca();
        RunHotareeca(body, 30);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        RunHotareeca(body, 1);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(new Vector(-0.75, -0.75), body.Velocity);
        RunHotareeca(body, 1);
        Assert.Equal(new Vector(99.25, 99.25), body.Origin);
        Assert.Equal(new Vector(-0.75, -0.6875), body.Velocity);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        RunHotareeca(body, 3);
        Assert.Equal(23, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<HotareecaProjectile>());
    }

    [Fact]
    public void HotareecaWaitsForAllThreeHomingShotsBeforeSwitchingToBallisticFire()
    {
        Target();
        var body = SpawnHotareeca();
        body.KillOnOffscreen = false;
        RunHotareeca(body, 90);
        Assert.Empty(engine.Entities.OfType<HotareecaProjectile>());
        for (int i = 0; i < 3; i++)
        {
            RunHotareeca(body, 1);
            var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.True(shot.Homing);
            Assert.Equal(body.Origin + (0, -56), shot.Origin);
            Assert.Equal(new Vector(0, -2), shot.Velocity);
            Assert.Equal(22, shot.CurrentAnimation.CurrentFrame);
            RunHotareeca(body, 29);
            Assert.Equal(i + 1, engine.Entities.OfType<HotareecaProjectile>().Count());
        }
        var active = engine.Entities.OfType<HotareecaProjectile>().ToArray();
        active[0].Kill();
        active[1].Kill();
        RunHotareeca(body, 61);
        Assert.DoesNotContain(engine.Entities.OfType<HotareecaProjectile>(), s => !s.Homing);
        active[2].Kill();
        RunHotareeca(body, 59);
        Assert.DoesNotContain(engine.Entities.OfType<HotareecaProjectile>(), s => !s.Homing);
        foreach (double speed in new[] { 2.0, 1.5, 1.0, -1.0, -1.5, -2.0 })
        {
            RunHotareeca(body, 1);
            var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.False(shot.Homing);
            Assert.Equal(new Vector(speed, -2), shot.Velocity);
            Assert.Equal(24, shot.CurrentAnimation.CurrentFrame);
            RunHotareeca(body, 29);
        }
        RunHotareeca(body, 31);
        Assert.Equal(6, engine.Entities.OfType<HotareecaProjectile>().Count(s => !s.Homing));
    }

    [Fact]
    public void HotareecaSteersAfterMovingEveryOtherUpdateAndExpiresWithItsOwner()
    {
        var player = Target();
        var body = SpawnHotareeca();
        RunHotareeca(body, 91);
        var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector start = shot.Origin;
        player.Origin = start + (96, 0);
        RunHotareeca(shot, 1);
        Assert.Equal(start + (0, -2), shot.Origin);
        Assert.Equal(new Vector(0, -2), shot.Velocity);
        RunHotareeca(shot, 1);
        Assert.Equal(start + (0, -4), shot.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(124), FixedSingle.FromSubpixels(-496)), shot.Velocity);
        RunHotareeca(shot, 2);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(228), FixedSingle.FromSubpixels(-457)), shot.Velocity);
        Assert.Equal(20, shot.CurrentAnimation.CurrentFrame);
        body.Kill();
        RunHotareeca(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void HotareecaLocksOntoAnAlignedTargetThenDoublesSpeed()
    {
        var player = Target();
        var body = SpawnHotareeca();
        RunHotareeca(body, 91);
        var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector start = shot.Origin;
        player.Origin = start + (0, -32);
        RunHotareeca(shot, 2);
        Assert.Equal(start + (0, -4), shot.Origin);
        Assert.Equal(new Vector(0, -4), shot.Velocity);
        player.Origin = start + (64, 0);
        RunHotareeca(shot, 2);
        Assert.Equal(start + (0, -12), shot.Origin);
        Assert.Equal(new Vector(0, -4), shot.Velocity);
    }

    [Fact]
    public void HotareecaBallisticDragStartsAfterTheGravityStepCrossesTheTerminalThreshold()
    {
        var body = SpawnHotareeca();
        HotareecaProjectile shot = engine.Entities.Create<HotareecaProjectile>();
        shot.Owner = engine.Entities.GetReferenceTo(body);
        shot.Homing = false;
        shot.Origin = body.Origin + (0, -56);
        shot.LaunchVelocity = new Vector(2, -2);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        RunHotareeca(shot, 13);
        Assert.Equal(new Vector(2, 1.25), shot.Velocity);
        RunHotareeca(shot, 1);
        Assert.Equal(new Vector(1.9375, 1.5), shot.Velocity);
        RunHotareeca(shot, 1);
        Assert.Equal(new Vector(1.875, 1.5), shot.Velocity);
    }
}
