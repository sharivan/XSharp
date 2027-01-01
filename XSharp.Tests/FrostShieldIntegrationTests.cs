using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public sealed class ShieldProjectileProbe : Enemy, INativeProjectileContact
    {
        public OriginalGame ProjectileGame => OriginalGame.X3;
        public byte NativeProjectileId { get; set; }
        public int Slot { get; set; }
        public override int ControllerPriority => -100 + Slot;
        public Box Bounds { get; set; }
        public bool ExcludeFromShieldScan { get; set; }
        protected override Box GetHitbox() => Bounds;
    }

    [Fact]
    public void FullX3EffectPoolDropsVaporAndImpactWithoutAllocatingActors()
    {
        PrepareFrostShield();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(SnesObjectPoolController).AssemblyQualifiedName!] = new(typeof(SnesObjectPoolController)) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        int count = engine.Entities.Count;
        Assert.Null(engine.CreateX3SmallEffect<X3HawkVapor>((100, 80)));
        Assert.Null(engine.CreateX3SmallEffect<X3SmallExplosionEffect>((100, 80)));
        engine.EmitX3WeaponImpact((100, 80), 0);
        Assert.Equal(count, engine.Entities.Count);
        Assert.False(pool.HasFree);
    }

    private static void FormDryShield(X3FrostShieldWeapon shield, Action advance, bool firstInterception)
    {
        // +$30 starts at zero in these slots and increments at allocation.
        // Phase four keeps it until $01:BC27 in the first late scan.
        for (int i = 0; i < 43; i++) advance();
        Assert.Equal(4, shield.TraceController!.Value.Phase);
        Assert.Equal(360, shield.TraceController!.Value.Timer);
        Assert.Equal((byte)1, shield.DryReceiverLock);
        Assert.True(shield.Damage == 0);
        if (!firstInterception) return;

        advance();
        Assert.Equal(4, shield.TraceController!.Value.Phase);
        Assert.Equal(359, shield.TraceController!.Value.Timer);
        Assert.Equal((byte)0, shield.DryReceiverLock);
        Assert.True(shield.Damage > 0);
    }

    private (X3FrostShieldWeapon shield, Action advance) FormShield(bool right)
    {
        var player = PrepareFrostShield();
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shield = Assert.Single(FrostShots());
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3FrostShieldWeapon).GetField("initializedFrame", flags)!.SetValue(shield, -1L);
        var think = typeof(X3FrostShieldWeapon).GetMethod("OnThink", flags)!;
        void Advance() => think.Invoke(shield, null);
        FormDryShield(shield, Advance, firstInterception: false);
        return (shield, Advance);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReflectedFrostShieldEmitsOneImpactAtSavedContact(bool charged)
    {
        var player = PrepareFrostShield();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FrostShots());
        Assert.Equal(charged, shot.DelaysWeaponPassUntilAfterItems);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3FrostShieldWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3FrostShieldWeapon).GetMethod("OnThink", flags)!;
        void Advance() => think.Invoke(shot, null);
        if (charged) FormDryShield(shot, Advance, firstInterception: true);
        else
            for (int i = 0; i < 4; i++) Advance();
        Assert.True(shot.Damage > 0);
        shot.Origin = (115.75, 91.5);
        // Drive the receiver latch directly. This host has no audio output.
        var controller = typeof(X3FrostShieldWeapon).GetField(charged ? "charge" : "normal", flags)!.GetValue(shot);
        if (controller is X3ChargedFrostShieldControl held) held.Reflect(shot.Origin);
        else ((X3FrostShieldControl)controller!).Reflect(shot.Origin);
        shot.Origin = (140, 120);
        Assert.Empty(engine.Entities.OfType<SpriteEffect>());
        Advance();
        var impact = Assert.Single(engine.Entities.OfType<SpriteEffect>());
        Assert.Equal(new Vector(115, 91), impact.Origin);
        Assert.Equal(shot.Layer, impact.Layer);
        Advance();
        Assert.Same(impact, Assert.Single(engine.Entities.OfType<SpriteEffect>()));
    }

    private ShieldProjectileProbe Incoming(Vector origin, int slot, int damage, int w = 2, int h = 2)
    {
        var shot = engine.Entities.Create<ShieldProjectileProbe>().Target;
        shot.Slot = slot;
        shot.Alive = true;
        shot.Origin = origin;
        shot.Bounds = new(Vector.NULL_VECTOR, (-w, -h), (w, h));
        shot.ContactDamage = damage;
        shot.HitResponse = HitResponse.IGNORE;
        return shot;
    }

    [Theory]
    [InlineData(2969)]
    [InlineData(2970)]
    [InlineData(2971)]
    [InlineData(2972)]
    [InlineData(2973)]
    [InlineData(3134)]
    [InlineData(3135)]
    [InlineData(3136)]
    [InlineData(3137)]
    public void FrostShieldScansRecordedProjectileSlots(int frame)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "shield-scan.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == frame).ToArray();
        Assert.NotEmpty(rows);
        var (shield, advance) = FormShield(rows[0][1] != 0);
        var shots = rows.Reverse().Select(row =>
        {
            var shot = Incoming(shield.Origin.RoundToFloor() + new Vector(row[6], row[7]), row[2], row[4], row[8], row[9]);
            shot.NativeProjectileId = (byte)row[3];
            shot.ExcludeFromShieldScan = row[5] != 0;
            return (shot, cleared: row[10] != 0);
        }).ToArray();
        advance();
        foreach (var (shot, cleared) in shots)
            Assert.Equal(cleared, shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, false, -1)]
    [InlineData(13, false, 5)]
    [InlineData(3, true, 5)]
    [InlineData(3, false, 1)]
    public void FrostShieldUsesSlotOrderAndContactResponse(int damage, bool exclude, int removed)
    {
        var (shield, advance) = FormShield(true);
        var later = Incoming(shield.Origin, 5, 1);
        var earlier = Incoming(shield.Origin, 1, damage);
        earlier.ExcludeFromShieldScan = exclude;
        Assert.False(shield.CanHit(earlier));
        Assert.False(shield.CanHit(later));
        advance();
        Assert.True(shield.Damage > 0);
        Assert.Equal(removed == 1, earlier.MarkedToRemove);
        Assert.Equal(removed == 5, later.MarkedToRemove);
    }

    [Fact]
    public void FrostShieldChecksOnlyTheFirstEightSlotsEvenWhenCreatedOutOfOrder()
    {
        var (shield, advance) = FormShield(true);
        var ninth = Incoming(shield.Origin, 8, 1);
        for (int i = 7; i > 0; --i)
            Incoming(shield.Origin, i, 13);
        var first = Incoming(shield.Origin, 0, 1);
        advance();
        Assert.True(first.MarkedToRemove);
        Assert.False(ninth.MarkedToRemove);
        advance();
        Assert.True(ninth.MarkedToRemove);
    }

    [Fact]
    public void CommonShotsParticipateWithoutClaimingNativeProjectileIdentity()
    {
        var (shield, advance) = FormShield(true);
        var shot = engine.Entities.Create<XSharp.Enemies.Common.EnemyShot>().Target;
        shot.Origin = shield.Origin;
        shot.Alive = true;
        shot.ContactDamage = 1;
        shot.HitResponse = HitResponse.IGNORE;
        typeof(XSharp.Enemies.Common.EnemyShot).GetField("hitbox", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(shot, new Box(-2, -2, 4, 4));
        Assert.IsNotAssignableFrom<INativeProjectileContact>(shot);
        advance();
        Assert.True(shot.MarkedToRemove);
    }

    public static IEnumerable<object[]> FrostLaunches()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-launches.csv");
        var rows = File.ReadLines(path).Skip(1).Select(s => s.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(15, rows.Length);
        return rows.Select(row => new object[] { row });
    }

    [Theory]
    [MemberData(nameof(FrostLaunches))]
    public void FrostShieldLaunchUsesX3PoseAndRetainedSlotBytes(int[] row)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareFrostShield();
        ImportX3WeaponSlots([row]);
        var offset = new Vector((row[4] >> 8) - 256, (row[5] >> 8) - 256);
        // The minimal physics sheet only includes four walking ticks.
        if (row[2] is 17 or 22)
            player.SpriteSheet.GetFrameSequence("Walking").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 21, false);
        PositionX3FiringPlayer(player, row, offset);
        Assert.True(engine.TryFireSelectedWeapon(player, row[10] == 22));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(row[10], shot.NativeWeaponIndex);
        Assert.Equal(row[3] == 1, shot.Direction == Direction.RIGHT);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]),
            FixedSingle.FromSubpixels(row[9])), shot.Origin + offset);
    }

    [Theory]
    [InlineData(12)] // Recorded Crablaster.
    [InlineData(15)] // Exact damage, still lethal.
    [InlineData(16)] // A surviving receiver selects a different weapon routine.
    public void OrdinaryFrostShieldReplaysCrablasterAndCatfishFloor(int health)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareCrablasterHost();
        RegisterFrostShield();
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3");
        new JsonLevelLoader(LevelPackage.Read(Path.Combine(root, "Catfish.xlevel"))).ApplyGeometry(engine);
        engine.Camera.Size = (256, 224);
        IEnumerable<int[]> Rows(string file) => File.ReadLines(Path.Combine(root, file))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray());

        var launch = Rows("frost-launches.csv").Single(row => row[0] == 168);
        var flight = Rows("projectiles.csv").Where(row => row[0] == 168).ToArray();
        Assert.Equal(174, flight.Length);
        ImportX3WeaponSlots([launch]);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void SetFrame(int frame, int cameraX)
        {
            clock.SetValue(engine, (long)frame + 13); // $09CC = 181 at launch.
            engine.Camera.LeftTop = (cameraX, 1024);
        }

        SetFrame(168, flight[0][14]);
        PositionX3FiringPlayer(player, launch, Vector.NULL_VECTOR);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var control = (X3FrostShieldControl)typeof(X3FrostShieldWeapon)
            .GetField("normal", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(shot)!;
        void AdvanceShot()
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }

        // Supply the stream boundary and slot origin only. The body's own
        // weapon pass must find the shot on its first volley, after motion.
        Crablaster body = null;
        foreach (var row in flight)
        {
            int frame = row[2];
            SetFrame(frame, row[14]);
            AdvanceShot();
            if (frame == 242)
            {
                body = SpawnCrablaster(new Vector(FixedSingle.FromSubpixels(499943), FixedSingle.FromSubpixels(299031)));
                Assert.Equal(12, body.Health.Floor());
                body.Health = health;
            }
            if (frame is >= 243 and <= 290)
            {
                body.PreThink();
                body.DoFrame();
                body.PostThink();
                Assert.Equal(frame == 290 ? 48 : 290 - frame, body.AttackTicks);
                Assert.Equal(frame == 290 ? System.Math.Max(0, health - 15) : health, body.Health.Floor());
            }
            var state = control.Snapshot;
            if (frame == 290)
            {
                Assert.Equal(2, engine.Entities.OfType<CrablasterShot>().Count());
                Assert.Equal(health <= 15, shot.Damage > 0);
                Assert.Equal(new Vector(1930, 1163), control.ReflectionOrigin); // +33/+35
                if (health > 15)
                {
                    Assert.Equal((8, 0, 1), ((int)state.Routine, (int)state.Phase, (int)state.Disabled));
                    Assert.False(control.CanDamage);
                    Assert.Empty(engine.Entities.OfType<X3WeaponImpact>());
                    SetFrame(291, row[14]);
                    AdvanceShot();
                    Assert.Equal(10, control.Snapshot.Routine);
                    Assert.Equal(8, control.Snapshot.Disabled);
                    var impact = Assert.Single(engine.Entities.OfType<X3WeaponImpact>());
                    Assert.Equal(new Vector(1930, 1163), impact.Origin);
                    Assert.Equal(shot.Layer, impact.Layer);
                    Assert.Empty(engine.Entities.OfType<X3FrostFragment>());
                    SetFrame(292, row[14]);
                    AdvanceShot();
                    Assert.True(shot.MarkedToRemove);
                    Assert.False(control.Alive);
                    Assert.Same(impact, Assert.Single(engine.Entities.OfType<X3WeaponImpact>()));
                    return;
                }
            }
            int[] actual = [state.X, state.Y, state.Vx, state.NativeVy, state.Phase,
                shot.CurrentAnimation.CurrentFrame, state.Disabled, shot.Visible ? 1 : 0, state.Routine];
            int[] expected = [.. row[7..14], row[16], row[17]];
            Assert.True(actual.SequenceEqual(expected),
                $"Frost Shield at {frame} expected {string.Join(',', expected)}, got {string.Join(',', actual)}");
        }
        Assert.Equal(4, engine.Entities.OfType<X3FrostFragment>().Count());

        // First Catfish floor contact at 342. The stationary actor keeps
        // both fractions and its stored velocities through the size change.
        var recovery = Rows("health-recovery.csv").Where(row => row[0] == 349)
            .ToDictionary(row => row[1], row => row[5]);
        for (int frame = 342; frame <= 502; frame++)
        {
            // Use a fixed in-range camera until the recorded culling boundary.
            SetFrame(frame, frame switch { 501 => 1580, 502 => 1576, _ => 1787 });
            if (recovery.GetValueOrDefault(frame - 1) == 0) AdvanceShot();
            var state = control.Snapshot;
            Assert.Equal((frame, 478172, 301760, -212, -864),
                (frame, state.X, state.Y, (int)state.Vx, (int)state.NativeVy));
            Assert.Equal(frame < 363 ? 6 : frame < 417 ? 8 : 10, state.Phase);
            if (frame is 342 or 343 or 362 or 363 or 416 or 417)
            {
                var pose = frame switch
                {
                    342 => (24, 4), 343 => (24, 3), 362 => (26, 1),
                    363 => (35, 2), 416 => (38, 1), _ => (40, 2)
                };
                Assert.Equal(pose, (shot.CurrentAnimation.CurrentFrame, (int)state.Remaining));
            }
            if (frame >= 417) Assert.Equal(240 - (frame - 417), state.Timer);
            Assert.Equal(frame < 502, shot.Visible);
            Assert.Equal(frame == 502 ? 10 : 2, state.Routine);
        }
        SetFrame(503, 1573);
        AdvanceShot();
        Assert.True(shot.MarkedToRemove);
        Assert.False(control.Alive);
    }

    [Fact]
    public void FrostShieldSharesTheDrillPoolWithoutClaimingX1EnemyOrBusterSlots()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareFrostShield();
        ImportX3WeaponSlots(DrillLaunches().Take(1).ToArray());
        var enemies = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        var lemons = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool;
        for (int i = 0; i < 9; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        int initial = engine.GetWeaponEnergy("frost_shield");
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(initial, engine.GetWeaponEnergy("frost_shield"));
        Assert.Empty(FrostShots());
        pool.Release(1000, player.Origin);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.False(pool.HasFree);
        shot.Kill();
        Assert.True(pool.HasFree);
        Assert.True(enemies.TryAllocate(1000, out var enemy));
        Assert.True(lemons.TryAllocate(1000, out var lemon));
        Assert.Equal(0x0E68, enemy.Address);
        Assert.Equal(0x1228, lemon.Address);
        Assert.Throws<InvalidOperationException>(() => SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 7));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FrostShieldRewritesSlotFieldsOnlyWhenItsStateSetsThem(bool charged)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareFrostShield();
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, 0, 0]]);
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryAllocate(1000, out _));
        // Frost Shield.bk2, before the launches at 168 and 2760.
        pool.WriteRetainedWord(1000, 0x20, (ushort)(charged ? 0xBA08 : 0xBAEE));
        pool.WriteRetainedByte(1000, 0x3A, (byte)(charged ? 0 : 32));
        pool.Release(1000, charged ? new Vector(0.09375, 0.625) : new Vector(0.34375, 0));
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(charged ? 104 : 32, pool.ReadRetainedByte(shot.Index, 0x3A));
        Assert.Equal(charged ? 360 : 32, shot.TraceController!.Value.Timer);
        if (!charged)
        {
            Assert.Equal(0xB9EA, pool.ReadRetainedWord(shot.Index, 0x20));
            return;
        }
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3FrostShieldWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3FrostShieldWeapon).GetMethod("OnThink", flags)!;
        for (int age = 0; age < 10; age++)
        {
            Assert.Equal(0xBA08, pool.ReadRetainedWord(shot.Index, 0x20));
            think.Invoke(shot, null);
        }
        Assert.Equal(0xBACA, pool.ReadRetainedWord(shot.Index, 0x20));
        Assert.Equal(104, pool.ReadRetainedByte(shot.Index, 0x3A));
    }

    [Fact]
    public void DetachedFrostShieldCopiesParentPixelsButRetainsChildFractions()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareFrostShield();
        ImportX3WeaponSlots(DrillLaunches().Take(1).ToArray());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool;
        Assert.True(pool.TryAllocate(1000, out _));
        pool.Release(1000, (121.25, 105.75));
        Assert.True(engine.SpawnFrostShield(player, true, true, Direction.LEFT, (90.875, 110.125)));
        var child = Assert.Single(FrostShots());
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        Assert.True(child.Detached);
        Assert.Equal(new Vector(90.25, 110.75), child.Origin);
        Assert.Equal(0xBAD8, pool.ReadRetainedWord(child.Index, 0x20));
        Assert.Equal(180, pool.ReadRetainedByte(child.Index, 0x3A));
        Assert.Equal(BaseEngine.FrostShieldWeaponId, child.InventoryFamily);
        child.Kill();
        Assert.True(pool.TryAllocate(1001, out var reused));
        Assert.Equal(0x10D8, reused.Address);
        Assert.Equal(64, reused.FractionX);
        Assert.Equal(192, reused.FractionY);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void FrostTrailLinksOnlyAnAdmittedNativeWeapon(bool ownerSlot, bool trailSlot)
    {
        var player = PrepareFrostShield();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X3FrostTrail), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = ownerSlot;
        if (ownerSlot) Assert.True(engine.X3WeaponPool().Pool.TryAllocate(1000, out _));
        Assert.True(engine.SpawnFrostShield(player, true, true, Direction.RIGHT, (100, 100)));
        var child = Assert.Single(FrostShots());
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();

        engine.UseOriginalObjectSlots = true;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var memory = new byte[8192];
        for (int address = 0x1818; address < 0x1D18; address += 32) memory[address] = 1;
        if (trailSlot) memory[0x18D8] = 0;
        memory[0x18EA] = 6; // Selector retained from an older effect.
        memory[0x18E4] = 0x34;
        memory[0x18E5] = 0x12;
        effects.ImportInitialState(memory);
        engine.EmitFrostTrail(child);
        if (!trailSlot)
        {
            Assert.Empty(engine.Entities.OfType<X3FrostTrail>());
            Assert.Equal(0, effects.FreeCount);
            return;
        }

        var trail = Assert.Single(engine.Entities.OfType<X3FrostTrail>());
        Assert.Equal(0x18D8, trail.NativeSlot.Address);
        Assert.Equal((byte?)0, trail.ReleasedQueue);
        Assert.Equal(0, effects.ReadRetainedByte(trail.Index, 0x12));
        if (ownerSlot)
        {
            Assert.Equal(0, trail.GetSpawnPriority([child]));
            Assert.Equal(-1, child.GetSpawnPriority([trail]));
        }
        Assert.Equal(ownerSlot ? 0x1118 : 0x1234, effects.ReadRetainedWord(trail.Index, 0x0C));
        Assert.Equal(0, effects.FreeCount);
    }

    [Theory]
    [InlineData(false, 0)] [InlineData(true, 0)]
    [InlineData(false, 255)] [InlineData(true, 255)]
    [InlineData(false, 256)] [InlineData(true, 256)]
    [InlineData(false, 257)] [InlineData(true, 257)]
    public void WeaponFragmentsReadTheReusedSlotLimitBeforeGravity(bool ray, ushort limit)
    {
        PrepareFrostShield();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X3FrostFragment), typeof(X3RayFragment), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        names[BaseEngine.RaySplasherSheet] = names[BaseEngine.FrostShieldSheet];
        engine.UseOriginalObjectSlots = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (128, 128);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.TryAllocate(1000, out _));
        pool.WriteRetainedWord(1000, 0x0C, limit);
        pool.Release(1000, (87.25, 88.75));
        if (ray) engine.EmitWeaponFragments<X3RayFragment>((256, 256), Direction.RIGHT, 0, 8, 1);
        else engine.EmitWeaponFragments<X3FrostFragment>((256, 256), Direction.RIGHT, 0, 4, 1);
        var piece = Assert.Single(engine.Entities.OfType<X3WeaponFragment>());
        piece.CreateResources();
        piece.NotifySpawn();
        piece.PostSpawn();
        Assert.Equal(0x1818, piece.NativeSlot.Address);
        Assert.Equal(new Vector(256.25, 256.75), piece.Origin);
        Assert.Equal(limit, pool.ReadRetainedWord(piece.Index, 0x0C));
        int vy = -(piece.Velocity.Y.RawValue >> 8);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int y = 256 * 256 + 192;
        for (int i = 1; i <= 2; i++)
        {
            if (limit != 0 && limit < (y >> 8))
            {
                y = limit * 256 + (y & 255);
                limit = 0;
                vy = unchecked((ushort)(-vy)) >> 1;
            }
            vy -= 48;
            y -= vy;
            frame.SetValue(engine, (long)i);
            piece.PreThink();
            piece.DoFrame();
            piece.PostThink();
            Assert.Equal(limit, pool.ReadRetainedWord(piece.Index, 0x0C));
            Assert.Equal(y, piece.Origin.Y.RawValue >> 8);
            Assert.Equal(vy, -(piece.Velocity.Y.RawValue >> 8));
        }
    }

    [Theory]
    [InlineData(291, 6, 0xE7C3, 277)]
    [InlineData(3166, 1, 0x1503, 267)]
    public void FrostFragmentsReplayToRetirement(int start, int priorDraws, int afterDraws, int count)
    {
        PrepareFrostShield();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-fragments.csv"))
            .Skip(1).Select(s => s.Split(',').Select(int.Parse).ToArray()).Where(r => r[0] == start).ToArray();
        Assert.Equal(count, rows.Length);
        var first = rows[0];
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X3FrostFragment), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var memory = new byte[8192];
        for (int i = 0; i < first[1]; i++) memory[0x1818 + i * 32] = 1;
        foreach (var row in rows.Where(r => r[2] == 0))
        {
            int address = 0x1818 + row[1] * 32;
            memory[address + 4] = (byte)row[11];
            memory[address + 7] = (byte)row[12];
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        pool.ImportInitialState(memory);
        var rng = new RNG((ushort)first[10]);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, rng);
        for (int i = 0; i < priorDraws; i++) rng.NextValue();
        engine.Camera.Size = (256, 224);
        var offset = new Vector(first[13] - 256, first[14] - 256);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, (long)start);
        engine.Camera.LeftTop = new Vector(first[16], first[17]) - offset;
        engine.EmitFrostFragments((256, 256), first[15] == 1 ? Direction.RIGHT : Direction.LEFT, 0, (byte)first[3]);
        var pieces = engine.Entities.OfType<X3FrostFragment>().ToArray();
        Assert.Equal(4, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.CreateResources();
            piece.NotifySpawn();
            piece.PostSpawn();
        }
        foreach (var piece in pieces)
        {
            var track = rows.Where(r => 0x1818 + r[1] * 32 == piece.NativeSlot.Address).ToArray();
            Assert.NotEmpty(track);
            foreach (var row in track)
            {
                engine.Camera.LeftTop = new Vector(row[16], row[17]) - offset;
                if (row[2] != 0)
                {
                    clock.SetValue(engine, (long)start + row[2]);
                    piece.PreThink();
                    piece.DoFrame();
                    piece.PostThink();
                }
                Assert.False(piece.MarkedToRemove);
                Assert.Equal(row[4], piece.CurrentAnimation.CurrentFrame);
                Assert.Equal(row[18] == 1, piece.Direction == Direction.RIGHT);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[6]), FixedSingle.FromSubpixels(row[7])), piece.Origin + offset);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(-row[9])), piece.Velocity);
                Assert.True((row[5] == 1) == piece.Visible, $"Visibility at {start + row[2]} in slot {row[1]}");
            }
            clock.SetValue(engine, (long)start + track.Length);
            piece.PreThink();
            piece.DoFrame();
            piece.PostThink();
            Assert.True(piece.MarkedToRemove || !piece.Alive);
        }
        Assert.Equal(afterDraws, rng.Value);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 5)]
    [InlineData(true, 0)]
    [InlineData(true, 2)]
    public void DetachedFrostShieldResolvesCatfishCeilingAndFloorFromTiles(bool mirror, int offsetTicks)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareFrostShield();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-trail.csv"))
            .Skip(1).Select(s => s.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(56, rows.Length);
        var offset = mirror ? new Vector(1792, 1024) : Vector.NULL_VECTOR;
        Vector Position(int[] row, int i)
        {
            var p = new Vector(FixedSingle.FromSubpixels(row[i]), FixedSingle.FromSubpixels(row[i + 1])) - offset;
            // Mirror the pixel index only. Fractions belong to the allocated slot.
            return mirror ? p + (255 - 2 * p.X.Floor(), 0) : p;
        }
        engine.Camera.Size = (256, 224);
        var layout = engine.World.ForegroundLayout;
        if (mirror)
        {
            layout.AddMap((192, 96), CollisionData.SOLID);
            for (int x = 96; x < 160; x += 16) layout.AddMap((x, 160), CollisionData.SOLID);
        }
        else
        {
            var level = LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "Catfish.xlevel"));
            Assert.Equal(OriginalGame.X3, level.Game);
            Assert.Equal(5, level.Stage);
            new JsonLevelLoader(level).ApplyGeometry(engine);
        }
        engine.Camera.LeftTop = new Vector(1792, 1024) - offset;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(X3FrostTrail), typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        // Imported gameplay time ($09CC) may differ from the host tick.
        clock.SetValue(engine, (long)rows[0][1] + offsetTicks);
        player.AlignX3LogicClock((byte)rows[0][1]);
        Assert.True(engine.SpawnFrostShield(player, true, true, mirror ? Direction.LEFT : Direction.RIGHT, Position(rows[0], 3)));
        var child = Assert.Single(FrostShots());
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        engine.UseOriginalObjectSlots = true;
        var memory = new byte[8192];
        for (int address = 0x1818; address < 0x18D8; address += 32) memory[address] = 1;
        memory[0x18DC] = 64;
        SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.ImportInitialState(memory);
        X3FrostTrail trail = null;
        foreach (var row in rows.Skip(1))
        {
            clock.SetValue(engine, (long)row[1] + offsetTicks);
            child.PreThink();
            child.DoFrame();
            child.PostThink();
            Assert.True(Position(row, 3) == child.Origin, $"Frame {row[0]} expected {Position(row, 3)}, got {child.Origin}");
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(mirror ? -row[5] : row[5]), FixedSingle.FromSubpixels(-row[6])), child.Velocity);
            if (trail == null)
            {
                trail = engine.Entities.OfType<X3FrostTrail>().SingleOrDefault();
                if (trail != null)
                {
                    trail.CreateResources();
                    trail.NotifySpawn();
                    trail.PostSpawn();
                }
            }
            else
            {
                trail.PreThink();
                trail.DoFrame();
                trail.PostThink();
            }
            Assert.Equal(row[7] != 0, trail is { Alive: true, MarkedToRemove: false });
            if (row[7] == 0) continue;
            Assert.Equal(row[8] != 0, trail.Visible);
            Assert.Equal(row[9], trail.CurrentAnimation.CurrentFrame);
            Assert.Equal(Position(row, 11), trail.Origin);
        }
    }

    [Theory]
    [InlineData(1, 100, true)]
    [InlineData(2, 92, true)]
    [InlineData(3, 100, true)]
    [InlineData(4, 92, true)]
    [InlineData(5, 97, false)]
    [InlineData(6, 98, true)]
    [InlineData(7, 94, true)]
    [InlineData(8, 90, true)]
    [InlineData(9, 97, false)]
    [InlineData(10, 98, true)]
    [InlineData(11, 94, true)]
    [InlineData(12, 90, true)]
    [InlineData(8, 97, false, 96)]
    [InlineData(8, 97, false, 128)]
    public void DetachedFrostShieldSamplesSlopeAtItsCenter(int material, int expectedY, bool landed, int tileX = 112)
    {
        var player = PrepareFrostShield();
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        engine.World.ForegroundLayout.AddMap((tileX, 96), (CollisionData)material);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, 0L);
        Assert.True(engine.SpawnFrostShield(player, true, true, Direction.RIGHT, (102.25, 128.9375)));
        var child = Assert.Single(FrostShots());
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        for (int frame = 1; frame <= 17; frame++)
        {
            clock.SetValue(engine, (long)frame);
            child.PreThink();
            child.DoFrame();
            child.PostThink();
            Assert.False(child.MarkedToRemove);
            if (frame == 16) Assert.Equal(new Vector(118.25, 97.9375), child.Origin);
        }
        // The Y word first repeats at tick 17. The center probe reaches
        // (119, 108), with local X=7 and one-based sample byte 8.
        Assert.Equal(new Vector(119.25, expectedY + 0.0625), child.Origin);
        Assert.Equal(landed ? 0 : -0.875, (double)child.Velocity.Y);
    }

    [Theory]
    [InlineData(Direction.LEFT, false)]
    [InlineData(Direction.RIGHT, false)]
    [InlineData(Direction.LEFT, true)]
    [InlineData(Direction.RIGHT, true)]
    public void X3ShieldDashLosesTheGunOnTheThirdVerticalTick(Direction facing, bool formed)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ClearFloorContact();
        player.Fall();
        player.Direction = facing;
        player.Origin = (128.875, 160.75);
        player.Velocity = (1, -3);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(X3FrostFragment).AssemblyQualifiedName!] = new(typeof(X3FrostFragment)) { Called = true };
        var (shot, advance) = StartHeldShield(player);
        var charge = (X3ChargedFrostShieldControl)typeof(X3FrostShieldWeapon).GetField("charge", flags)!.GetValue(shot)!;
        if (formed)
        {
            for (int i = 0; i < 120 && charge.Phase != 4; ++i) advance();
            Assert.Equal(4, charge.Phase);
        }
        bool previous = false;
        var start = player.Origin;
        for (int i = 1; i <= 3; ++i)
        {
            player.Tick(Keys.UP | Keys.DASH);
            Assert.Equal(start - new Vector(0, FixedSingle.FromSubpixels(i * 120)), player.Origin);
            Assert.True(player.TryGetNativeArmorPose(out var pose));
            byte image = (byte)(i < 3 ? 22 : 23);
            Assert.Equal(new NativeArmorPose(OriginalGame.X3, true, image), pose);
            Assert.Equal(image, player.FrostShieldGunPose(ref previous));
            advance();
            if (i == 3) break;
            Assert.True(shot.HoldsFiringPose(player));
            Assert.Equal(player.RequestedPhysicsOrigin.RoundToFloor() +
                new Vector(facing == Direction.RIGHT ? 26 : -26, -5) + new Vector(0.5, 0.25), shot.Origin);
        }
        Assert.Equal(10, charge.Routine);
        Assert.False(shot.HoldsFiringPose(player));
        Assert.False(charge.CanDamage);
        Assert.False(charge.Visible);
        Assert.False(charge.ChildRequested);
        Assert.Equal(formed ? 4 : 0, engine.Entities.OfType<X3FrostFragment>().Count());
    }

    [Theory]
    [InlineData(1, 27)]
    [InlineData(3, 27)]
    [InlineData(6, 26)]
    [InlineData(8, 40)]
    public void X3ShieldDashRecoveryKeepsTheOutgoingImageOnExit(int exitTick, int expected)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 160);
        bool previous = false;
        player.Tick(Keys.UP | Keys.DASH);
        player.Tick(Keys.NONE);
        Assert.Equal(22, player.FrostShieldGunPose(ref previous));
        for (int i = 1; i <= exitTick; ++i)
        {
            bool exit = i == exitTick;
            player.Tick(exit && i < 8 ? Keys.RIGHT : Keys.NONE);
            Assert.Equal(exit ? expected : i < 3 ? 27 : i < 6 ? 26 : 40, player.FrostShieldGunPose(ref previous));
            Assert.Equal(!exit, player.RecoveringAirDash);
        }
    }

    [ContactSourceFact]
    public void X3ShieldDashUsesVerticalScriptsAndOnlyTheEntryGunSocket()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        void CheckRow(int selector, byte[] row)
        {
            const int table = 0x3FD09E;
            var offset = rom.Read(table + 2 * selector, 2);
            Assert.Equal(row, rom.Read(table + offset[0] + 256 * offset[1], row.Length));
        }
        CheckRow(0x20, [3, 0, 22, 3, 1, 23, 3, 2, 24, 8, 3, 25, 2, 0x44, 26, 2, 5, 27, 2, 0x86, 28, 0xFD, 0xFF]);
        CheckRow(0x21, [3, 0, 27, 3, 0, 26, 3, 0x80, 40, 0xFD, 0xFF]);
        Assert.Equal(new byte[] { 20, 0, 0, 0, 0, 0, 0 }, rom.Read(0x399000 + 22, 7));
        Assert.Equal(0, rom.Read(0x399000 + 40, 1)[0]);
    }

    private (X3FrostShieldWeapon Shield, Action Advance) StartHeldShield(Probe player)
    {
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shield = Assert.Single(FrostShots());
        shield.CreateResources();
        shield.NotifySpawn();
        shield.PostSpawn();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        return (shield, () =>
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            shield.PreThink();
            shield.DoFrame();
            shield.PostThink();
        });
    }

    [Theory]
    [InlineData(PlayerState.PRE_LADDER_CLIMB)]
    [InlineData(PlayerState.TOP_LADDER_CLIMB)]
    [InlineData(PlayerState.TOP_LADDER_DESCEND)]
    [InlineData(PlayerState.LADDER)]
    public void X3HeldShieldChecksTheLadderSocketOnEntryAndEveryUpdate(PlayerState state)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        var (shield, advance) = StartHeldShield(player);
        Assert.True(shield.HoldsFiringPose(player));
        player.SetFiringPose(state, Direction.LEFT, 0);
        advance();
        Assert.Equal(state == PlayerState.LADDER, shield.HoldsFiringPose(player));
        if (state == PlayerState.LADDER)
            Assert.Equal(player.Origin.RoundToFloor() + new Vector(-13.5, -8.75), shield.Origin);
        else
            Assert.False(shield.Visible);
    }

    [Theory]
    [InlineData(false, Direction.LEFT)]
    [InlineData(false, Direction.RIGHT)]
    [InlineData(true, Direction.LEFT)]
    [InlineData(true, Direction.RIGHT)]
    public void X3HeldShieldTracksTheFiringScriptThroughAscentAndFall(bool jump, Direction direction)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        engine.Camera.LeftTop = (0, 128);
        if (jump)
        {
            player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
            Set("player", engine.Entities.GetReferenceTo<Player>(player));
            player.PushKeys(Keys.NONE);
            player.PushKeys(Keys.NONE);
            player.Tick(Keys.NONE, true);
            Assert.True(player.Standing);
        }
        else
        {
            player.Origin = (72, 210);
            player.ClearFloorContact();
            player.Fall();
        }
        player.Direction = direction;
        var (shield, advance) = StartHeldShield(player);
        if (jump)
        {
            player.Tick(Keys.JUMP, true);
            advance();
            Assert.Null(player.AirPresentation);
        }
        for (int age = 1; age <= 12; age++)
        {
            player.Tick(jump ? Keys.JUMP : Keys.NONE, true);
            advance();
            int image = (jump ? 32 : 34) + (age < 4 ? 0 : age < 8 ? 1 : 2);
            Assert.Equal((byte)image, player.AirPresentation?.Image);
            Assert.True(shield.HoldsFiringPose(player));
            var (dx, dy) = image switch
            {
                32 => (29, -7), 33 => (23, -9), 34 => (22, -9), 35 => (23, -8), _ => (23, -7)
            };
            Assert.Equal(direction, shield.Direction);
            Assert.Equal(player.RequestedPhysicsOrigin.RoundToFloor() +
                new Vector(direction == Direction.RIGHT ? dx : -dx, dy) + new Vector(0.5, 0.25), shield.Origin);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3HeldShieldTracksTheWallTurnAndKickWithoutTheDrillRemap(bool left)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        engine.Camera.LeftTop = (80, 128);
        for (int y = 128; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 240, y), CollisionData.SOLID);
        var effects = new Sheet();
        effects.AddFrameSquence("WallSlideEffect").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        effects.AddFrameSquence("WallKickEffect").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        names["X Effects"] = sheets.Count;
        sheets.Add(effects);
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.Origin = (left ? 214 : 233, 250);
        player.Slide(wall);
        player.ClearFloorContact();
        player.ResolvedWallContact = wall;
        player.PushKeys(toward);
        player.PushKeys(toward);
        var (shield, advance) = StartHeldShield(player);
        for (int i = 1; i <= 18; i++)
        {
            player.Tick(toward | (i > 12 ? Keys.JUMP : Keys.NONE));
            advance();
            var (image, dx, dy) = i switch
            {
                < 6 => (44, 23, -7), < 12 => (45, 20, -4), < 14 => (46, 18, -2),
                < 17 => (47, 20, -6), _ => (48, 23, -9)
            };
            var facing = image is 45 or 46 ? wall.Oposite() : wall;
            Assert.Equal(image, player.X3ArmGunPose);
            Assert.True(shield.HoldsFiringPose(player));
            Assert.Equal(facing, shield.Direction);
            Assert.Equal(player.RequestedPhysicsOrigin.RoundToFloor() +
                new Vector(facing == Direction.RIGHT ? dx : -dx, dy) + new Vector(0.5, 0.25), shield.Origin);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3HeldShieldWalkingKeepsTheScriptCountdownAndAllTenGunOffsets(bool left)
    {
        PrepareX3WeaponLaunch(BaseEngine.FrostShieldWeaponId);
        UsePlayerAnimationTable();
        engine.Camera.LeftTop = (0, 128);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Origin = (left ? 145 : 48, 303);
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        // Frost Shield.bk2 3818 has just reached plain walking phase 9.
        for (int i = 0; i < 23; i++) player.Tick(toward, true);
        var (shield, advance) = StartHeldShield(player);
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "charged-shield.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[1] is >= 3819 and <= 3850).ToArray();
        Assert.Equal(32, rows.Length);
        int[] atlas = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
        foreach (var row in rows)
        {
            player.Tick(toward, true);
            advance();
            Assert.True(player.WalkingOnly);
            Assert.True(player.Shooting);
            Assert.Equal(row[3], player.X3ArmGunPose);
            Assert.Equal(atlas[row[3] - 13], player.WalkingPresentationIndex);
            int dx = row[14] - row[12], dy = row[15] - row[13];
            Assert.Equal(player.RequestedPhysicsOrigin.RoundToFloor() +
                new Vector(left ? -dx : dx, dy) + new Vector(0.5, 0.25), shield.Origin);
        }
    }

    [ContactSourceFact]
    public void X3WalkingNormalAndFiringRowsSharePhasesWithDifferentDurations()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        void Check(int selector, int first, byte[] durations)
        {
            const int table = 0x3FCB64;
            var offset = rom.Read(table + 2 * selector, 2);
            var row = rom.Read(table + offset[0] + 256 * offset[1], 32);
            for (int i = 0; i < 10; i++)
            {
                Assert.Equal(durations[i], row[3 * i]);
                Assert.Equal(i == 9 ? 0x89 : i, row[3 * i + 1]);
                Assert.Equal(first + i, row[3 * i + 2]);
            }
            Assert.Equal(new byte[] { 0xE2, 0xFF }, row[30..]);
        }
        Check(0x5C, 3, [2, 2, 3, 3, 3, 2, 2, 3, 3, 3]);
        Check(0x0C, 13, [3, 3, 3, 2, 3, 3, 3, 3, 2, 3]);
    }

    private Probe PrepareFrostShield()
    {
        var player=PrepareNativeChargeHost();player.Origin=(100,100);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("fang",new LevelDefinition("test",()=>new MemoryStream())));
        RegisterFrostShield();
        return player;
    }

    private void RegisterFrostShield()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        foreach(var (name,count) in new[]{(BaseEngine.FrostShieldSheet,63)})
        {
            var sheet=new Sheet();var sequence=sheet.AddFrameSquence("Original");
            for(int i=0;i<count;i++)sequence.AddFrame(new Box(0,0,32,32),Box.EMPTY_BOX,1,i==0);
            names[name]=sheets.Count;sheets.Add(sheet);
        }
        // Sprite.Spawn resolves the Impact sequence synchronously for both
        // a surviving receiver and an explicitly reflected shot.
        var effects = new Sheet();
        effects.AddFrameSquence("Impact").AddFrame(new Box(0, 0, 12, 12), Box.EMPTY_BOX, 1, false);
        names[BaseEngine.X3WeaponEffects] = sheets.Count;
        sheets.Add(effects);

        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(Enemy).AssemblyQualifiedName!] = new PrecacheAction(typeof(Enemy)) { Called = true };
        actions[typeof(XSharp.Enemies.Common.EnemyShot).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(XSharp.Enemies.Common.EnemyShot)) { Called = true };
        actions[typeof(ShieldProjectileProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(ShieldProjectileProbe)) { Called = true };
        actions[typeof(X3FrostShieldWeapon).AssemblyQualifiedName!]=new PrecacheAction(typeof(X3FrostShieldWeapon)){Called=true};
        actions[typeof(X3FrostFragment).AssemblyQualifiedName!] = new(typeof(X3FrostFragment)) { Called = true };
        actions[typeof(X3WeaponImpact).AssemblyQualifiedName!] = new(typeof(X3WeaponImpact)) { Called = true };
        engine.RegisterSpecialWeapon(new("frost_shield","Frost Shield",7168,256)
        {SourceGame=OriginalGame.X3,ChargeGame=OriginalGame.X3,ChargedShotCost=768,MinimumShotEnergy=256,EnergyUnitsPerPoint=256,NativeEnergyCosts=true},
            new(p=>Fire(p,false)){ChargedFire=p=>Fire(p,true)});
        engine.TryUnlockWeapon("frost_shield");engine.TrySelectWeapon("frost_shield");
        bool Fire(Player p,bool charged)=>(bool)typeof(BaseEngine).GetMethod("FireFrostShield",flags)!.Invoke(engine,[p,charged])!;
    }
    private X3FrostShieldWeapon[] FrostShots()=>engine.Entities.OfType<X3FrostShieldWeapon>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
    [Fact]
    public void AttachedFrostShieldFollowsLatePlayerMotionExactlyOnce()
    {
        var player = PrepareFrostShield();
        player.Origin = (100.875, 100.75);
        player.Fall();
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FrostShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var initial = shot.Origin;
        var initialImage = shot.CurrentAnimation.CurrentFrame;
        var before = player.Origin.RoundToFloor();
        player.Velocity = (0, 4);
        player.Tick(Keys.NONE);
        var delta = player.RequestedPhysicsOrigin.RoundToFloor() - before;
        Assert.True(delta.Y >= 4);
        var move = typeof(X3FrostShieldWeapon).GetMethod("DoPhysics",
            BindingFlags.NonPublic | BindingFlags.Instance, null, Type.EmptyTypes, null)!;
        move.Invoke(shot, null);
        Assert.Equal(initial + delta, shot.Origin);
        move.Invoke(shot, null);
        Assert.Equal(initial + delta, shot.Origin);
        Assert.Equal(initialImage, shot.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 1)]
    public void FrostShieldLosesItsGunOnFirstFallUpdateAfterAirDash(bool steering, int recovery)
    {
        var player = PrepareFrostShield();
        player.Origin = (100, 100);
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 16, 0,
            Vector.NULL_VECTOR, Vector.NULL_VECTOR, OriginalGame.X3));
        bool previous = false;
        // $54 counts through zero, then underflows into $56 on tick 17.
        for (int i = 0; i < 17; i++)
        {
            player.Tick(Keys.DASH);
            Assert.Equal(i == 0 ? 57 : i < 3 ? 58 : 59, player.FrostShieldGunPose(ref previous));
        }
        for (int i = 0; i < recovery; i++)
        {
            player.Tick(steering ? Keys.RIGHT : Keys.NONE);
            Assert.Equal(57, player.FrostShieldGunPose(ref previous));
        }
        Assert.False(player.RecoveringAirDash);
        player.Tick(Keys.NONE);
        var pose = player.FrostShieldGunPose(ref previous);
        Assert.Equal(27, pose);
        Assert.False(X3BusterControl.TryGunOrigin(player.Origin, pose, true, out _));
    }

    [Theory]
    [InlineData(false, 0x0D, 6912)]
    [InlineData(true, 0x16, 6400)]
    public void FrostShieldLimitsOrdinaryPairsAndExclusiveChargedShotsWithoutExtraDebit(bool charged, int actor, int remaining)
    {
        var player = PrepareFrostShield();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FrostShots());
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
        if (!charged)
        {
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            Assert.Equal(2, FrostShots().Length);
            remaining -= 256;
        }
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(actor, shot.NativeWeaponIndex);
        Assert.Equal(5, shot.BaseDamage.Floor());
        Assert.Equal(OriginalGame.X3, shot.WeaponGame);
        Assert.Equal("frost_shield", shot.InventoryFamily);
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
        Assert.Equal(charged, shot.HoldsFiringPose(player));
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(remaining, engine.GetWeaponEnergy("frost_shield"));
    }
}
