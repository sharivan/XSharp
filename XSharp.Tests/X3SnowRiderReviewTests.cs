using XSharp.Bosses.X3;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnowRider StartSnowRider(int playerX = 150)
    {
        Prepare(typeof(SnowRider));
        Floor();
        Target().Origin = (playerX, 100);
        return (SnowRider) Spawn(typeof(SnowRider));
    }

    [Theory]
    [InlineData(OriginalGame.X3, 0, true, 3)]
    [InlineData(OriginalGame.X3, 1, true, 5)]
    [InlineData(OriginalGame.X3, 3, true, 9)]
    [InlineData(OriginalGame.X3, 6, true, 5)]
    [InlineData(OriginalGame.X3, 8, true, 2)]
    [InlineData(OriginalGame.X3, 12, true, 0)]
    [InlineData(OriginalGame.X3, 31, true, 18)]
    [InlineData(OriginalGame.X3, 38, true, 7)]
    [InlineData(OriginalGame.X3, 3, false, 7)]
    [InlineData(OriginalGame.X2, 3, true, 7)]
    public void SnowRiderBothFormsUseTheSameWeaponRow(OriginalGame game, byte column, bool native, int damage)
    {
        var rider = StartSnowRider();
        Prepare(typeof(SnowRiderPilot));
        var pilot = Spawn(typeof(SnowRiderPilot));
        var shot = new Receiver02Shot(game, column, native);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(shot, true);
        foreach (var actor in new Enemy[] { rider, pilot })
        {
            Assert.Equal((FixedSingle) damage, actor.ResolvePersistentWeaponDamage(shot, 7));
            Assert.Equal((FixedSingle) 0, actor.ResolvePersistentWeaponDamage(shot, 0));
            if (damage >= 9) continue;
            shot.Hurt(actor, 7);
            Assert.Equal((FixedSingle) (9 - damage), actor.Health);
        }
    }

    [Fact]
    public void SnowRiderChargedShotEjectsPilotWhoAcceptsTheNextShotOnlyOnDescent()
    {
        Prepare(typeof(SnowRiderPilot));
        var rider = StartSnowRider();
        PrepareEnemyExplosion();
        rider.SmallHealthDropOdd = rider.SmallAmmoDropOdd = 0;
        rider.NothingDropOdd = 100;
        var charged = new Receiver02Shot(OriginalGame.X3, 3, true);
        var normal = new Receiver02Shot(OriginalGame.X3, 0, true);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(charged, true);
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(normal, true);
        charged.Hurt(rider, 8);
        var pilot = Assert.Single(engine.Entities.OfType<SnowRiderPilot>());
        pilot.CreateResources();
        pilot.NotifySpawn();
        pilot.PostSpawn();
        StepSnowRiderPilot(pilot, 21);
        normal.Hurt(pilot, 1);
        Assert.Equal((FixedSingle) 9, pilot.Health);
        StepSnowRiderPilot(pilot, 1);
        normal.Hurt(pilot, 1);
        Assert.Equal((FixedSingle) 6, pilot.Health);
    }

    [Fact]
    public void SnowRiderAndPilotShareTheLastProjectileSlotAndDoNotRetryAMissedPose()
    {
        PrepareTerrainGroup(true, 0);
        Prepare(typeof(SnowRiderPilot));
        var rider = StartSnowRider();
        var pilot = Spawn(typeof(SnowRiderPilot));
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        pool.Release(2007, (0.25, 0.75));

        var boss = new GravityBeetleProjectiles();
        Assert.False(boss.Prepare(default).ProjectilePoolFull);
        StepSnowRider(rider, 48);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        Assert.True(boss.Prepare(default).ProjectilePoolFull);
        Assert.True(pool.TryGetOwnedSlot(pellet.Index, out var rear));
        Assert.Equal(0x14D8, rear.Address);
        Assert.Equal(-93, pellet.ControllerPriority);
        Assert.Equal(new Vector(70.25, 92.75), pellet.Origin);
        Assert.Equal<byte?>(2, ((IEnemyProjectile)pellet).ShieldResponse);
        pellet.NotifySpawn();
        pellet.PostSpawn();
        StepSnowRiderPilot(pilot, 77);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        TouchRiderPellet(pellet);
        pellet.Origin += (0.25, 0.75);
        StepSnowRider(pellet, 2);
        Assert.Equal(engine.Player.Origin.RoundToFloor() + new Vector(0.25, -0.25), pellet.Origin);
        pellet.Kill();
        Assert.Equal(1, pool.FreeCount);
        Assert.False(boss.Prepare(default).ProjectilePoolFull);
        StepSnowRiderPilot(pilot, 100); // poses 77 and 178
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        StepSnowRiderPilot(pilot, 1);
        var bullet = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.True(pool.TryGetOwnedSlot(bullet.Index, out var front));
        Assert.Equal(rear.Address, front.Address);
        Assert.Equal(-93, bullet.ControllerPriority);
        Assert.Equal(new Vector(122.25, 96.75), bullet.Origin);
        bullet.NotifySpawn();
        bullet.PostSpawn();
        Assert.Equal(new Vector(122.25, 96.75), bullet.Origin);
        bullet.Kill();
        Assert.Equal(1, pool.FreeCount);
    }

    [Fact]
    public void SnowRiderMissedRearShotStillConsumesTheFullCountdown()
    {
        PrepareTerrainGroup(true, 0);
        var rider = StartSnowRider();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        for (int i = 0; i < 8; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        StepSnowRider(rider, 48);
        Assert.Empty(engine.Entities.OfType<SnowRiderPellet>());
        pool.Release(2000, (0, 0));
        StepSnowRider(rider, 47);
        Assert.Empty(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        Assert.Equal(-100, pellet.ControllerPriority);
        Assert.Equal(0, pool.FreeCount);
    }

    [Theory]
    [InlineData("camera")]
    [InlineData("terrain")]
    [InlineData("shatter")]
    public void SnowRiderPelletKeepsItsSlotThroughTheTerminalUpdate(string exit)
    {
        PrepareTerrainGroup(true, 0);
        var pellet = StartRiderPellet();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        Assert.Equal(7, pool.FreeCount);
        if (exit == "shatter")
        {
            TouchRiderPellet(pellet);
            engine.Player.EndEncounterHold(pellet);
            StepSnowRider(pellet);
            Assert.Empty(engine.Entities.OfType<SnowRiderFragment>());
        }
        else if (exit == "terrain")
        {
            engine.World.ForegroundLayout.AddMap((96, 112), CollisionData.SOLID);
            pellet.Origin = (100, 104);
            pellet.Velocity = (0, 1);
            StepSnowRider(pellet);
        }
        else
            pellet.Origin = (engine.Camera.Left + 288, 100);

        var position = pellet.Origin;
        StepSnowRider(pellet);
        Assert.False(pellet.MarkedToRemove);
        Assert.False(pellet.Visible);
        Assert.False(pellet.CheckTouchingEntities);
        Assert.Equal(position, pellet.Origin);
        Assert.Equal(exit == "shatter" ? 3 : 0, engine.Entities.OfType<SnowRiderFragment>().Count());
        Assert.Equal(7, pool.FreeCount);
        Assert.True(pool.TryGetOwnedSlot(pellet.Index, out _));
        StepSnowRider(pellet);
        Assert.True(pellet.MarkedToRemove);
        Assert.Equal(8, pool.FreeCount);
        Assert.Equal(exit == "shatter" ? 3 : 0, engine.Entities.OfType<SnowRiderFragment>().Count());
    }

    [Fact]
    public void SnowRiderPilotBulletMovesBeforeContactAndSurvivesAnImmunePlayer()
    {
        Prepare(typeof(SnowRiderPilot));
        var target = Target();
        var pilot = Spawn(typeof(SnowRiderPilot));
        StepSnowRiderPilot(pilot, 77);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        target.Invincible = target.CheckTouchingEntities = true;
        target.Origin = shot.Origin;
        target.UpdatePartition(true);
        Vector? contact = null;
        shot.StartTouchEvent += (_, other) => { if (other == target) contact = shot.Origin; };
        StepSnowRiderPilot(shot, 1);
        Assert.Equal(new Vector(125, 96), contact);
        StepSnowRiderPilot(shot, 1);
        Assert.Equal(new Vector(128, 96), shot.Origin);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(32, target.Health.Floor());
    }

    [Fact]
    public void SnowRiderPilotBulletSkipsMove66AndReleasesItsSlotOnTheNextDispatch()
    {
        PrepareTerrainGroup(true, 0);
        Prepare(typeof(SnowRiderPilot));
        Target();
        var pilot = Spawn(typeof(SnowRiderPilot));
        StepSnowRiderPilot(pilot, 77);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        StepSnowRiderPilot(shot, 65);
        Assert.Equal(new Vector(317, 96), shot.Origin);
        Assert.True(shot.Visible);
        Assert.False(shot.MarkedToRemove);
        StepSnowRiderPilot(shot, 1);
        Assert.False(shot.MarkedToRemove);
        Assert.False(shot.Visible);
        Assert.False(shot.CheckTouchingEntities);
        Assert.Equal(new Vector(317, 96), shot.Origin);
        Assert.Equal(7, pool.FreeCount);
        StepSnowRiderPilot(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(8, pool.FreeCount);
    }

    private SnowRiderPellet StartRiderPellet()
    {
        var rider = StartSnowRider();
        StepSnowRider(rider, 48);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        return pellet;
    }

    [Theory]
    [InlineData(104, 1, CollisionData.SOLID, true)]  // center + 3 + 4 reaches 112
    [InlineData(103, 1, CollisionData.SOLID, false)]
    [InlineData(104, 0, CollisionData.SOLID, false)]
    [InlineData(105, 0, CollisionData.SOLID, true)] // fractional descent still samples the floor
    [InlineData(109, -1, CollisionData.SOLID, false)] // moving away
    [InlineData(104, 1, CollisionData.TOP_LADDER, true)]
    [InlineData(104, 1, CollisionData.WATER, false)]
    [InlineData(105, 1, CollisionData.SLOPE_0_8, false)] // X=100 samples height 2
    [InlineData(106, 1, CollisionData.SLOPE_0_8, true)]
    [InlineData(106, 1, CollisionData.SLIPPERY_FLOOR, true)]
    public void SnowRiderPelletUsesThePreviousIntegerStepForFloorContact(
        int start, int speed, CollisionData material, bool hit)
    {
        var pellet = StartRiderPellet();
        engine.World.ForegroundLayout.AddMap((96, 112), material);
        pellet.Origin = (100, start);
        pellet.Velocity = (0, speed);
        StepSnowRider(pellet);
        Assert.False(pellet.MarkedToRemove);
        Assert.Equal(new Vector(100, start + speed + 0.25), pellet.Origin);
        StepSnowRider(pellet);
        Assert.Equal(hit, pellet.MarkedToRemove);
    }

    [Theory]
    [InlineData(110, CollisionData.SLOPE_0_8, false)] // only the right corner overlaps the slope
    [InlineData(110, CollisionData.SOLID, true)]
    [InlineData(113, CollisionData.SLOPE_0_8, true)]
    public void SnowRiderPelletOnlySamplesSlopesAtTheCenter(int x, CollisionData material, bool hit)
    {
        var pellet = StartRiderPellet();
        engine.World.ForegroundLayout.AddMap((112, 112), material);
        pellet.Origin = (x, 106);
        pellet.Velocity = (0, 1);
        StepSnowRider(pellet, 2);
        Assert.Equal(hit, pellet.MarkedToRemove);
    }

    [Theory]
    [InlineData(80, CollisionData.SOLID, true)] // top edge reaches 95
    [InlineData(80, CollisionData.SLOPE_0_8, false)]
    [InlineData(80, CollisionData.TOP_LADDER, false)]
    [InlineData(96, CollisionData.SOLID, false)] // ignore floor while rising
    public void SnowRiderPelletUsesUpwardSpeedWhenTheIntegerHeightRepeats(int tileY, CollisionData material, bool hit)
    {
        var pellet = StartRiderPellet();
        engine.World.ForegroundLayout.AddMap((96, tileY), material);
        pellet.Origin = (100, 98.75);
        pellet.Velocity = (0, -0.5);
        StepSnowRider(pellet);
        Assert.Equal(new Vector(100, 98.5), pellet.Origin);
        StepSnowRider(pellet);
        Assert.Equal(hit, pellet.MarkedToRemove);
    }

    [Theory]
    [InlineData(2, 107, 112)]
    [InlineData(-2, 100, 80)]
    public void SnowRiderPelletChecksLeadingCornerBeforeFreezingThePlayer(int speed, int start, int tile)
    {
        var pellet = StartRiderPellet();
        engine.World.ForegroundLayout.AddMap((tile, 112), CollisionData.SOLID);
        pellet.Origin = (start, 109);
        pellet.Velocity = (speed, -0.25);
        StepSnowRider(pellet);
        Assert.False(pellet.MarkedToRemove);
        Assert.Equal(new Vector(start + speed, 109), pellet.Origin);
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        player.Origin = pellet.Origin;
        player.UpdatePartition(true);
        StepSnowRider(pellet);
        Assert.True(pellet.MarkedToRemove);
        Assert.False(player.EncounterHeld);
    }

    private void TouchRiderPellet(SnowRiderPellet pellet, string callback = "OnStartTouch")
    {
        pellet.Origin = engine.Player.Origin;
        typeof(SnowRiderPellet).GetMethod(callback, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(pellet, [engine.Player]);
    }

    [Theory]
    [InlineData("OnStartTouch")]
    [InlineData("OnTouching")]
    public void SnowRiderIceHoldsWithoutDamageAndCountsTheLastPress(string callback)
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        player.Origin = (147.75, 100.75);
        TouchRiderPellet(pellet, callback);
        Assert.True(player.EncounterHeld);
        Assert.False(pellet.MarkedToRemove);
        Assert.Equal(32, player.Health.Floor());
        Assert.Equal(Vector.NULL_VECTOR, pellet.Velocity);
        // The impact update only arms selector 2. The next turn starts the count.
        StepSnowRider(pellet);
        for (int i = 1; i <= 30; i++)
        {
            player.PushKeys(i % 4 == 2 ? Keys.JUMP | Keys.SHOT : Keys.NONE);
            StepSnowRider(pellet);
            if (i == 30) break;
            Assert.True(player.EncounterHeld);
            Assert.Equal(new Vector(147, 99), pellet.Origin);
            Assert.Equal(i < 2 ? 3 : i < 5 ? 4 : i < 9 ? 5 : 6, pellet.CurrentAnimation.CurrentFrame);
        }
        Assert.False(player.EncounterHeld);
        Assert.Null(pellet.Launcher.Target.ActiveIce);
        Assert.False(pellet.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<SnowRiderFragment>());
        StepSnowRider(pellet);
        Assert.True(pellet.MarkedToRemove);
        var fragments = engine.Entities.OfType<SnowRiderFragment>().ToArray();
        Assert.Equal(3, fragments.Length);
        foreach (var piece in fragments)
        {
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(7, piece.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(147, 99), piece.Origin);
        }
        Assert.Equal(32, player.Health.Floor());
    }

    [Fact]
    public void SnowRiderIceResetsFailedWindowsAndReleasesOnlyItsOwnHold()
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        TouchRiderPellet(pellet);
        StepSnowRider(pellet);
        for (int i = 0; i < 60; i++)
        {
            // Seven simultaneous button edges in the first window, one held chord in the second.
            player.PushKeys(i < 14 && i % 2 == 0 || i >= 30 ? Keys.JUMP | Keys.SHOT : Keys.NONE);
            StepSnowRider(pellet);
        }
        Assert.True(player.EncounterHeld);
        player.EndEncounterHold(pellet);
        var other = engine.Entities.OfType<SnowRider>().Single();
        player.BeginEncounterHold(other);
        StepSnowRider(pellet);
        Assert.Null(other.ActiveIce);
        Assert.False(pellet.MarkedToRemove);
        StepSnowRider(pellet);
        Assert.True(pellet.MarkedToRemove);
        Assert.Equal(3, engine.Entities.OfType<SnowRiderFragment>().Count());
        Assert.True(player.EncounterHeld);
        player.EndEncounterHold(other);
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SnowRiderIceRespectsCheatsBeforeAndDuringContact(bool god)
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        if (god) player.GodMode = true;
        else player.NoClip = true;
        TouchRiderPellet(pellet);
        Assert.False(player.EncounterHeld);
        Assert.False(pellet.MarkedToRemove);
        if (god) player.GodMode = false;
        else player.NoClip = false;
        TouchRiderPellet(pellet, "OnTouching");
        Assert.True(player.EncounterHeld);
        if (god) player.GodMode = true;
        else player.NoClip = true;
        StepSnowRider(pellet);
        Assert.False(player.EncounterHeld);
        Assert.True(pellet.MarkedToRemove);
    }

    [Fact]
    public void RemovingSnowRiderIceReleasesXWithoutClearingASeparateInputLock()
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        TouchRiderPellet(pellet);
        Assert.True(player.EncounterHeld);
        player.InputLocked = true;
        pellet.Kill();
        Assert.False(player.EncounterHeld);
        Assert.True(player.InputLocked);
        Assert.Null(pellet.Launcher.Target.ActiveIce);
        Assert.Empty(engine.Entities.OfType<SnowRiderFragment>());
    }

    [Fact]
    public void SnowRiderLauncherLatchPreventsASecondCaptureUntilTheFirstPelletReleases()
    {
        var first = StartRiderPellet();
        var rider = first.Launcher.Target;
        TouchRiderPellet(first);
        Assert.Same(first, rider.ActiveIce.Target);
        StepSnowRider(rider, 48);
        var second = engine.Entities.OfType<SnowRiderPellet>().Single(p => p != first);
        second.NotifySpawn();
        second.PostSpawn();
        engine.Player.EndEncounterHold(first);
        TouchRiderPellet(second);
        Assert.False(engine.Player.EncounterHeld);
        StepSnowRider(first);
        TouchRiderPellet(second, "OnTouching");
        Assert.True(engine.Player.IsEncounterHeldBy(second));
        StepSnowRider(first);
        Assert.True(first.MarkedToRemove);
        Assert.Same(second, rider.ActiveIce.Target);
        Assert.True(engine.Player.IsEncounterHeldBy(second));
    }

    [Fact]
    public void SnowRiderIceRechecksRealContactWhenImmunityEnds()
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        player.UpdatePartition(true);
        player.Invincible = true;
        pellet.Origin = player.Origin;
        StepSnowRider(pellet);
        Assert.False(player.EncounterHeld);
        Assert.False(pellet.MarkedToRemove);
        Assert.NotEqual(player.Origin, pellet.Origin);
        player.Invincible = false;
        StepSnowRider(pellet);
        Assert.True(player.IsEncounterHeldBy(pellet));
        Assert.Equal(30, pellet.IceTimer);
        Assert.Equal(3, pellet.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void SnowRiderIceRestoresThePendingEscapeAndAnimationFromAnEntitySnapshot()
    {
        var pellet = StartRiderPellet();
        TouchRiderPellet(pellet);
        StepSnowRider(pellet);
        for (int i = 0; i < 29; i++)
        {
            engine.Player.PushKeys(i < 14 && i % 2 == 0 ? Keys.LEFT : Keys.NONE);
            StepSnowRider(pellet);
        }
        Assert.Equal((1, 7), (pellet.IceTimer, pellet.IcePresses));
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
        {
            writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }
        using var copy = new MemoryStream(saved.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        var restored = engine.Entities.OfType<SnowRiderPellet>().Single();
        var player = engine.Entities.OfType<Player>().Single();
        Set("player", engine.Entities.GetReferenceTo(player));
        Assert.True(player.IsEncounterHeldBy(restored));
        Assert.Same(restored, restored.Launcher.Target.ActiveIce.Target);
        Assert.Equal(6, restored.CurrentAnimation.CurrentFrame);
        Assert.Equal((1, 7), (restored.IceTimer, restored.IcePresses));
        player.PushKeys(Keys.RIGHT);
        StepSnowRider(restored);
        Assert.False(player.EncounterHeld);
        Assert.Null(restored.Launcher.Target.ActiveIce);
        StepSnowRider(restored);
        Assert.True(restored.MarkedToRemove);
        Assert.Equal(3, engine.Entities.OfType<SnowRiderFragment>().Count());
    }

    private static void StepSnowRider(Sprite sprite, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Theory]
    [InlineData(100, 1, 0, false)]
    [InlineData(150, 0, 2, true)]
    [InlineData(150, 3, 3, false)]
    [InlineData(150, 0, 0, false)]
    [InlineData(50, 3, 0, false)]
    [InlineData(50, 0, 1, true)]
    [InlineData(50, 2, 1, false)]
    [InlineData(50, 0, 0, false)]
    public void X3SnowRiderChecksBothForwardCellsAfterMoving(int playerX, int upper, int lower, bool rides)
    {
        var rider = StartSnowRider(playerX);
        int sign = playerX < 100 ? -1 : 1;
        int mapX = sign < 0 ? 64 : 112;
        engine.World.ForegroundLayout.AddMap((mapX, 96), (CollisionData) upper);
        engine.World.ForegroundLayout.AddMap((mapX, 112), (CollisionData) lower);
        if (sign < 0)
            engine.World.ForegroundLayout.AddMap((mapX - 16, 112), (CollisionData) lower);
        Assert.False(rider.UsesGenericController);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
        for (int tick = 1; tick <= 4; tick++)
        {
            StepSnowRider(rider);
            int moves = rides ? tick : 1;
            Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(sign * 0x280 * moves), 100), rider.Origin);
            Assert.Equal((tick >> 1) & 1, rider.CurrentAnimation.CurrentFrame);
            Assert.Equal(16 - moves, rider.TrailDelay);
        }
    }

    [Fact]
    public void X3SnowRiderWaitsForSignedUnderflowThenIntegratesBeforeAccelerating()
    {
        var rider = StartSnowRider();
        // Both probes miss even though the lower cell has bit 2 set.
        engine.World.ForegroundLayout.AddMap((112, 112), (CollisionData) 4);
        StepSnowRider(rider);
        Vector edge = new(102.5, 100);
        Assert.Equal(edge, rider.Origin);
        StepSnowRider(rider, 128);
        Assert.Equal(edge, rider.Origin);
        Assert.Equal(Direction.RIGHT, rider.Direction);
        Assert.Equal(new Vector(2.5, 0), rider.Velocity);
        StepSnowRider(rider);
        Assert.Equal(Direction.LEFT, rider.Direction);
        Assert.Equal(Vector.NULL_VECTOR, rider.Velocity);
        StepSnowRider(rider);
        Assert.Equal(edge, rider.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-16), 0), rider.Velocity);
        StepSnowRider(rider, 39);
        Assert.Equal(new Vector(53.75, 100), rider.Origin);
        Assert.Equal(new Vector(-2.5, 0), rider.Velocity);
        // Full speed gets one final acceleration-state move before the two probes resume.
        StepSnowRider(rider, 3);
        Assert.Equal(new Vector(48.75, 100), rider.Origin);
        Assert.Equal(173, rider.ControllerAge);
    }

    [Theory]
    [InlineData(150, 70, -2)]
    [InlineData(50, 129, 2)]
    public void X3SnowRiderFiresBackwardsEvery48TicksIncludingDuringTheStop(int targetX, int muzzle, int dx)
    {
        var rider = StartSnowRider(targetX);
        StepSnowRider(rider, 47);
        Assert.Empty(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        Assert.Equal(new Vector(muzzle, 92), pellet.Origin);
        Assert.Equal(new Vector(dx, -4), pellet.Velocity);
        Assert.Equal(2, pellet.CurrentAnimation.CurrentFrame);
        StepSnowRider(pellet);
        Assert.Equal(new Vector(muzzle + dx, 88.25), pellet.Origin);
        Assert.Equal(new Vector(dx, -3.75), pellet.Velocity);
        StepSnowRider(rider, 47);
        Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        Assert.Equal(2, engine.Entities.OfType<SnowRiderPellet>().Count());
    }

    [Theory]
    [InlineData(335, false)]
    [InlineData(336, true)]
    public void X3SnowRiderChecksPlayerRangeBeyondTheCameraWithoutEjecting(int separation, bool retired)
    {
        var rider = StartSnowRider();
        rider.Origin = (150 + separation, 100);
        StepSnowRider(rider);
        Assert.Equal(retired, rider.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<SnowRiderPilot>());
        Assert.Empty(engine.Entities.OfType<SnowRiderFragment>());
    }

    [Theory]
    [InlineData(287, false)]
    [InlineData(288, true)]
    public void X3SnowRiderPelletRetiresAtTheOuterCameraBoundary(int x, bool retired)
    {
        var rider = StartSnowRider();
        StepSnowRider(rider, 48);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        pellet.Origin = (engine.Camera.Left + x, 100);
        StepSnowRider(pellet);
        Assert.Equal(retired, pellet.MarkedToRemove);
        Assert.Equal(0, pellet.ContactDamage.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SnowRiderBreakUsesSeparateVehicleAndPilotFragments(bool pilot)
    {
        Prepare(typeof(SnowRiderPilot));
        PrepareEnemyExplosion();
        var body = pilot ? Spawn(typeof(SnowRiderPilot)) : StartSnowRider();
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        body.Origin = (111.5, 98.75);
        body.Break();
        var pieces = engine.Entities.OfType<SnowRiderFragment>().ToArray();
        Assert.Equal(4, pieces.Length);
        foreach (var piece in pieces)
        {
            Assert.Equal(body.SpriteSheetName, piece.SpriteSheetName);
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(new Vector(111, 98), piece.Origin);
            Assert.Equal(body.Direction, piece.Direction);
            Assert.False(piece.Visible);
            Assert.False(piece.Animating);
        }
        Assert.Equal(pilot ? new[] { 19, 20, 21, 22 } : new[] { 15, 16, 17, 18 },
            pieces.Select(p => p.CurrentAnimation.CurrentFrame).Order().ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void SnowRiderIceShatterRespectsRemainingEffectSlotsAndRetainsTheirSubpixels(int available)
    {
        var pellet = StartRiderPellet();
        TouchRiderPellet(pellet);
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        for (int i = 0; i < available; i++) pool.Release(1000 + i, (0.5, 0.75));

        engine.Player.EndEncounterHold(pellet);
        StepSnowRider(pellet, 2);
        Assert.False(engine.Player.InputLocked);
        Assert.True(pellet.MarkedToRemove);
        Assert.Equal(0, pool.FreeCount);
        var pieces = engine.Entities.OfType<SnowRiderFragment>().ToArray();
        Assert.Equal(available, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(pellet.Origin.RoundToFloor() + new Vector(0.5, 0.75), piece.Origin);
            piece.Kill();
        }
        Assert.Equal(available, pool.FreeCount);
    }

    [Theory]
    [InlineData(150, 1)]
    [InlineData(50, -1)]
    public void SnowRiderTrailCountsMovingUpdatesAcrossTheStop(int targetX, int sign)
    {
        var rider = StartSnowRider(targetX);
        // The first move misses both terrain probes. Stop for 129 updates,
        // then the acceleration phase resumes the same 16-move clock.
        StepSnowRider(rider, 129 + 15);
        Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        Assert.Equal(1, rider.TrailDelay);
        StepSnowRider(rider);
        Assert.Equal(16, rider.TrailDelay);
        var puff = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
        var start = rider.Origin.RoundToFloor() + (28 * sign, 16);
        Assert.Equal(start, puff.Origin);
        puff.NotifySpawn();
        puff.PostSpawn();
        Assert.False(puff.Visible);
        for (int i = 1; i <= 24; i++)
        {
            StepSnowRider(puff);
            Assert.True(puff.Visible);
            Assert.True(puff.CurrentAnimation.Mirrored);
            Assert.Equal(i < 6 ? 0 : i < 11 ? 4 : i < 16 ? 9 : i < 19 ? 14 : i < 22 ? 17 : 20,
                puff.CurrentAnimation.CurrentFrame);
            Assert.Equal(i switch
            {
                >= 6 and < 11 => new Vector(0, 0.5),
                >= 11 and < 16 => new Vector(-0.5, 0.5),
                >= 22 => new Vector(0, -4),
                _ => Vector.NULL_VECTOR
            }, puff.CurrentAnimation.Offset);
            Assert.Equal(start + new Vector(0, -0.75 * i), puff.Origin);
            Assert.False(puff.MarkedToRemove);
        }
        StepSnowRider(puff);
        Assert.True(puff.MarkedToRemove);
    }

    [Fact]
    public void SnowRiderTrailRestartsItsClockWhenAllSmallSlotsAreBusy()
    {
        var rider = StartSnowRider();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        StepSnowRider(rider, 129 + 16);
        Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        Assert.Equal(16, rider.TrailDelay);
        pool.Release(1000, (0.25, 0.5));
        StepSnowRider(rider, 15);
        Assert.Empty(engine.Entities.OfType<X3MovementTrail>());
        StepSnowRider(rider);
        var trail = Assert.Single(engine.Entities.OfType<X3MovementTrail>());
        Assert.Equal(rider.Origin.RoundToFloor() + new Vector(28.25, 16.5), trail.Origin);
        trail.NotifySpawn();
        trail.PostSpawn();
        Assert.Equal(0, pool.FreeCount);
        StepSnowRider(trail, 25);
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SnowRiderEjectionKeepsTheCameraPlacementAndExactSlotUntilPilotDeath(bool full)
    {
        PrepareTerrainGroup(true, 0);
        Prepare(typeof(SnowRiderPilot));
        PrepareEnemyExplosion();
        var rider = StartSnowRider();
        rider.SpawnOnNear = rider.SpawnOnCameraColumn = true;
        rider.SmallHealthDropOdd = rider.SmallAmmoDropOdd = 0;
        rider.NothingDropOdd = 100;
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        for (int i = 0; i < 14; i++) Assert.True(pool.TryAllocate(2000 + i, out _));
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(rider));
        Assert.Equal(0x1098, rider.CameraEventSlotAddress);
        if (!full) pool.Release(2000, (0, 0));
        pool.WriteRetainedByte(rider.Index, 0x3B, 1);
        rider.Origin = (101.25, 100.75);
        rider.Break();

        var pilot = Assert.Single(engine.Entities.OfType<SnowRiderPilot>());
        Assert.Equal(0, rider.CameraEventSlotAddress);
        Assert.Equal(0x1098, pilot.CameraEventSlotAddress);
        Assert.False(pool.TryGetOwnedSlot(rider.Index, out _));
        Assert.True(pool.TryGetOwnedSlot(pilot.Index, out var slot));
        Assert.Equal(0x1098, slot.Address);
        Assert.Equal(1, pool.ReadRetainedByte(pilot.Index, 0x3B));
        Assert.Equal(full ? 0 : 1, pool.FreeCount);
        Assert.False(rider.CanSpawnFromProximity());
        pilot.NotifySpawn();
        pilot.PostSpawn();
        Assert.Equal(new Vector(101.25, 100.75), pilot.Origin);
        Assert.False(rider.CanSpawnFromProximity());
        StepSnowRiderPilot(pilot, 1);
        var position = pilot.Origin;
        pilot.Kill();
        Assert.Equal(0, pilot.CameraEventSlotAddress);
        Assert.True(rider.CanSpawnFromProximity());
        Assert.Equal(full ? 1 : 2, pool.FreeCount);
        Assert.True(pool.TryAllocateAt(3000, 14, out var recycled));
        Assert.Equal(position, recycled.ApplyFractions(position.RoundToFloor()));
    }

    [Fact]
    public void X3SnowRiderEjectsOnlyOnePilotAtVehicleBreak()
    {
        Prepare(typeof(SnowRiderPilot));
        PrepareEnemyExplosion();
        var rider = StartSnowRider();
        rider.SmallHealthDropOdd = rider.SmallAmmoDropOdd = 0;
        rider.NothingDropOdd = 100;
        StepSnowRider(rider);
        Vector position = rider.Origin;
        rider.Break();
        var pilot = Assert.Single(engine.Entities.OfType<SnowRiderPilot>());
        Assert.True(pilot.Ejected);
        Assert.Equal(position, pilot.Origin);
        Assert.True(rider.MarkedToRemove);
    }
}

public partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void SnowRiderFormsShareTheEventReceiverAndPilotBulletBounds()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var record = rom.Read(0x06E338, 5);
        foreach (var profile in new[] { SnowRider.Data.Profile, SnowRiderPilot.Data.Profile })
        {
            Assert.Equal((int) record[2], (int) profile.Damage);
            Assert.Equal((int) record[3], (int) profile.Health);
        }
        Assert.Equal(2, record[4]);
        var row = 0x06E4A5 + BitConverter.ToUInt16(rom.Read(0x06E4A5 + 2 * record[4], 2));
        Assert.Equal(0x06E55D, row);
        Assert.Equal(new byte[] { 0, 0, 6, 4, 0 }, rom.Read(0x06D109, 5).ToArray());
    }

    [ContactSourceFact]
    public void SnowRiderIceUsesSeparateStartupButSharesTheBeamEscapeWindow()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        void Check(int address, int length, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(rom.Read(address, length))));

        Check(0x07DE93, 54, "27D0B22B349366F788E591FCB8B5DE57D1AB96C0930CB2ADA5F131AE924C56D1");
        Check(0x07E10A, 94, "595A1E8DBC2B41BB2C98B18508AA6F21F5967105D8E69FAFA1408F446B210AF0");
        Check(0x02D8DE, 31, "3B81D2B460CF68FDB9E01EC46AAE9CF303CBC406B3875E515B270A28A41673C8");
        Check(0x08BC6B, 17, "023F7EFBB74290187E50A429C9B99E73758208296496077074F0C1CC82DA40FE");
        Check(0x08BCFD, 34, "8633562678C94C28344276B34B861C8BBFDB58CD69321031FE8FD843DBE6FD72");
        Check(0x02D933, 13, "D500562E2FD0BAA71D04CAA7212E787FDFDA1B4FE656A8F9B41A0DF65CCDF3A0");
        Check(0x02D636, 41, "1C5A0CE581DBCF8C2BDF28A009DAB6D5F16C1D8E3092DEDF42C7B68519890648");
        Check(0x02D7F3, 30, "3C2672748C66388C14D6CF85342612C189ECB708646E6F45E0BB060F0BED42CB");
        Check(0x04CB31, 57, "63AB801D460D92C984F9B364742C17B0852B354A0B624A29DDCB95313E78D82A");
        Check(0x04CD6A, 210, "F5F1FB65ACC6BCB02A8814061A4674D793B0A767DD0A6F2026A71F58A04D89BB");
        Check(0x08BC7C, 107, "C8412367EF8F1DFB22D14AB53B5DC517E8A74A904BF563D396E405041A8CE24A");
        Check(0x08BDDF, 20, "83FE41594A583D36B2F51F7F0270D8AC951F660C25A6FDE8A8131E47AFEEAFFB");
        Check(0x04C0F7, 37, "792887F9C4423A186D3138362EEEF8817AF51A895E2607D130968259D62B7EAF");
        Check(0x04C126, 184, "0574E30916AAF2D417AE37D62EF83297B0977C331BCED542F1A9B61A5D317343");
        Check(0x04C1E5, 92, "02559049A5BA8AE8764C4733A26F5B66BBCAC4818F9BFA2488EC1B34E9F4450E");
        Check(0x04C4F7, 92, "D6DCE784F000B40A8475E60B712F25BA8540DFF2BCE73A83D519007D661BD464");
        Check(0x08BD1F, 47, "829A4785114DB76019544DDC26D108689FBE0E70E41B9528B46D7276F6813993");
        Check(0x06D0FF, 10, "BD3DCF97AFF1C6FE36D10DB5C835D4A6CB117A24F20FC8EEAF9920E3424FB4F5");
        Check(0x08BD45, 48, "1B90FF02049EFF303FB6FC8FB90E5865221B2EFA11E8B2752EADE76D73ECB9ED");
        Check(0x08BD75, 71, "0B55E64D75FD5B3BE3B4460B3280A401E0CDBD5AEE51385BBDB59CE9E58628FE");
        Check(0x07DFD4, 111, "9884A4400AE71B7AECE612A64C7017307BCA88C0D4503DB4E0CD0F574211AAA0");
        Check(0x07E168, 42, "2650EE485B25C04D0C9090421705F1DBAFC7EC8AC15A9A4A5ECA54CBC6B1EC84");
        Check(0x02DF8A, 112, "C18CFCA326EDAF912DA5FAAD46E4557C3174CB6C5851E5A06B4E18ABA3EAF088");
        Check(0x02F35B, 34, "5CF30047555505F0573EEDFF56F7AE403FF759B2D23B183445A5759FEE7A6949");
        Check(0x3FA98E, 21, "76FBA217F93E30FD7F55C8E858699292CF0B04159924EE893E6948C827D6305E");
        Check(0x07DF91, 67, "F0A35BDDC47B66AA9F2C2F657BEAAC8EDFE202098E17E158ECADEC92C5E46367");
        Check(0x07E0B6, 38, "7C6D04FE33397823B57C46F95D700CC48997BBCFD01BE4B01EF888C7A3FACC77");
        Check(0x08BDBC, 35, "254C6D2C2FB297C6DD9EBFFA939D40425B80B26A470EF56E4BC47AF582A4AB71");
        Check(0x08BE04, 15, "F59447CFDFF43C2854AF69B2AEF9CAA28AC04E59CC93862A567AD2B388DC5DA8");
        Check(0x3F917F, 158, "1B6E56CD81532BAF6C9969BC27C55C0B09682DB2D0329BA9B934B45C2DE37B20");
        Check(0x02FD2B, 200, "45063428623A5ACD28D07C1B212687B083C4B4DA2159B7CFB7FB95E6FB8B6EA2");
        Check(0x06DAE6, 32, "9EF262759E3406DC29CBC3FE1827094E9FE601358DF4567C57BF9551C94C767C");
        Check(0x08BE57, 31, "490F5E7DB6BD2747029910C61224F28EE1B11D0FCE64F972FC86AE2C6929BE38");
        Check(0x3F91AE, 14, "003AC60E96252E24C875A827307A3D28B032AE4CA260568D61FE9D5FEFB32333");
        Assert.Equal(X3IceEscape.Window, rom.Read(0x08BD63, 1)[0]);
        Assert.Equal(X3IceEscape.Window, rom.Read(0x01D151, 1)[0]);
        Assert.Equal(8, rom.Read(0x08BE68, 1)[0]);
        Assert.Equal(8, rom.Read(0x01D143, 1)[0]);
    }
}
