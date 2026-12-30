using System.Reflection;
using XSharp.Enemies.X3;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void PlayerPrecacheDoesNotRequireOptionalWeaponPackages()
    {
        var pending = new Stack<Type>();
        var seen = new HashSet<Type>();
        pending.Push(typeof(Player));
        while (pending.TryPop(out var type))
        {
            if (!seen.Add(type)) continue;
            foreach (var dependency in EntityAssetDependencies.For(type))
                pending.Push(dependency);
        }
        Assert.DoesNotContain(typeof(X3TornadoFangWeapon), seen);
        Assert.DoesNotContain(typeof(X3FrostShieldWeapon), seen);
        Assert.DoesNotContain(typeof(X2CrystalHunterWeapon), seen);
    }

    [Fact]
    public void CrablasterDrillStunKeepsTheWiderHurtWindowWhileRefreshingSubmission()
    {
        var (actor, shot) = PrepareCrablasterContact(false);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        shot.Hit(actor);
        var health = engine.Player.Health;
        foreach (int distance in new[] { 32, 33, 64, 32, 65 })
        {
            engine.Camera.Top = actor.Origin.Y + distance;
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.Equal(distance == 32, ((IX3WeaponTarget)actor).Submitted);
            Assert.False(((IX3WeaponTarget)actor).ActiveForTargeting);
            Assert.Equal(distance <= 64, actor.DrillTicks > 0);
            Assert.Equal(health, engine.Player.Health);
        }
    }

    [Theory]
    [InlineData(false, 10)]
    [InlineData(true, 6)]
    public void CrablasterAcceptsTornadoFangThroughTheShell(bool charged, int remaining)
    {
        var (actor, shot) = PrepareCrablasterContact(charged);
        Assert.True(shot.CanHit(actor));
        shot.Hit(actor);
        Assert.Equal(remaining, actor.Health.Floor());
        Assert.Equal(actor.Origin + (0, 2), actor.Hitbox.Center);
        Assert.Equal(46, actor.Hitbox.Width.Floor());
        Assert.Equal(28, actor.Hitbox.Height.Floor());
    }

    [Theory]
    [InlineData(false, 104, 0xBA32, 60)]
    [InlineData(true, 168, 0xBAEE, 0)]
    public void TornadoFangPreservesLaunchFractionsAndPublishesItsSlot(bool charged, int fraction, int address, int timer)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareTornadoFang();
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, fraction, 0]]);
        var pool = engine.X3WeaponPool().Pool;
        player.PushKeys(Keys.SHOT);
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var residual = new Vector(FixedSingle.FromSubpixels(fraction), 0);
        Assert.Equal(residual, shot.Origin - shot.PixelOrigin);
        Assert.Equal(address, pool.ReadRetainedWord(shot.Index, 0x20));
        Assert.Equal(timer, pool.ReadRetainedByte(shot.Index, 0x3A));
        if (!charged) return;
        // Tornado Fang.bk2, 784-785. Moving the gun writes only the integer words.
        player.Origin += new Vector(3, -1);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3TornadoFangWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        typeof(X3TornadoFangWeapon).GetMethod("OnThink", flags)!.Invoke(shot, null);
        Assert.True(shot.ChargedState.Attached);
        Assert.Equal(residual, shot.Origin - shot.PixelOrigin);
        Assert.Equal(1, pool.ReadRetainedByte(shot.Index, 0x3A));
    }

    private static int[][] DrillLaunches() => File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "drill-launches.csv"))
        .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();

    private void ImportX3WeaponSlots(int[][] launches)
    {
        engine.UseOriginalObjectSlots = true;
        var type = typeof(SnesObjectPoolController);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var memory = new byte[8192];
        for (int i = 0; i < launches[0][1]; i++) memory[0x10D8 + i * 64] = 1;
        foreach (var row in launches)
        {
            int slot = 0x10D8 + row[1] * 64;
            memory[slot + 4] = (byte)row[6];
            memory[slot + 7] = (byte)row[7];
        }
        SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool.ImportInitialState(memory);
    }

    private static void PositionX3FiringPlayer(Probe player, int[] row, Vector offset)
    {
        var (state, frame) = row[2] switch
        {
            57 => (PlayerState.PRE_DASH, 0),
            33 => (PlayerState.JUMP, 3),
            22 => (PlayerState.WALK, 22),
            17 => (PlayerState.WALK, 9),
            37 => (PlayerState.LAND, 0),
            49 => (PlayerState.STAND, 0),
            14 => (PlayerState.WALK, 1),
            58 => (PlayerState.PRE_DASH, 1),
            59 => (PlayerState.DASH, 0),
            34 => (PlayerState.GOING_UP, 0),
            _ => throw new InvalidDataException()
        };
        player.SetFiringPose(state, row[3] == 1 ? Direction.RIGHT : Direction.LEFT, frame);
        Assert.Equal(row[2], player.X3ArmGunPose);
        player.Origin = new Vector(FixedSingle.FromSubpixels(row[4]), FixedSingle.FromSubpixels(row[5])) - offset;
    }

    [Theory]
    [InlineData(276)]
    [InlineData(457)]
    [InlineData(643)]
    [InlineData(1679)]
    public void TornadoFangLaunchesUseThePlayerPoseAndRetainedSlotFractions(int first)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareTornadoFang();
        var launches = DrillLaunches().Where(r => r[0] == first || first == 457 && r[0] == 467).ToArray();
        Assert.Equal(first == 457 ? 3 : 1, launches.Length);
        ImportX3WeaponSlots(launches);
        var offset = new Vector((launches[0][4] >> 8) - 256, (launches[0][5] >> 8) - 256);
        foreach (var group in launches.GroupBy(r => r[0]))
        {
            PositionX3FiringPlayer(player, group.First(), offset);
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            var shots = FangShots().Where(s => s.Spawning).OrderBy(s => s.LowerDrill).ToArray();
            Assert.Equal(group.Count(), shots.Length);
            foreach (var (shot, row) in shots.Zip(group))
            {
                shot.NotifySpawn();
                shot.PostSpawn();
                Assert.Equal(row[10] != 0, shot.SplitVolley);
                Assert.Equal(row[10] == 129, shot.LowerDrill);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])), shot.Origin + offset);
            }
        }
    }

    [Theory]
    [InlineData(1300, 215)]
    [InlineData(1365, 174)]
    public void CrablasterReplaysDrillContactsAndShellTransition(int start, int count)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareCrablasterHost();
        var body = SpawnCrablaster((256, 256));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        body.KillOnOffscreen = false;
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "crablaster.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == start).ToArray();
        Assert.Equal(count, rows.Length);
        var offset = new Vector(rows[0][12], rows[0][13]) - body.Origin;
        int[] launches = start == 1300 ? [1343] : [1420, 1508];
        var poses = DrillLaunches().Where(r => launches.Contains(r[0])).ToArray();
        ImportX3WeaponSlots(poses);
        var records = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "projectiles.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(r => launches.Contains(r[0])).ToDictionary(r => (r[0], r[2]));
        var drills = new Dictionary<int, X3TornadoFangWeapon>();
        int contacts = 0;
        CrablasterShot ring = null;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        foreach (var row in rows)
        {
            clock.SetValue(engine, (long)rows[0][16] + row[1] - start);
            Assert.Equal(row[16], engine.FrameCounter & 255);
            int frame = row[1];
            if (launches.Contains(frame))
            {
                PositionX3FiringPlayer(player, poses.Single(r => r[0] == frame), offset);
                Assert.True(engine.TryFireSelectedWeapon(player, false));
                var drill = Assert.Single(FangShots(), s => s.Spawning);
                drill.NotifySpawn();
                drill.PostSpawn();
                drills.Add(frame, drill);
                player.Origin = (100, 100);
            }
            var previousHealth = body.Health;
            var previousRingHealth = ring?.Health;
            foreach (var drill in drills.Values)
            {
                drill.PreThink();
                drill.DoFrame();
                drill.PostThink();
            }
            if (row[1] > start)
            {
                body.PreThink();
                body.DoFrame();
                body.PostThink();
                if (ring is { Alive: true })
                {
                    ring.PreThink();
                    ring.DoFrame();
                    ring.PostThink();
                    Assert.Equal(body.Origin, ring.Origin);
                }
                if (ring is { Spawning: true })
                {
                    ring.KillOnOffscreen = false;
                    ring.CreateResources();
                    ring.NotifySpawn();
                    ring.PostSpawn();
                }
                ring ??= engine.Entities.OfType<CrablasterShot>().SingleOrDefault(s => s.Side == 0);
            }
            foreach (var (launch, drill) in drills)
            {
                var expected = records[(launch, frame)];
                var state = drill.OrdinaryState;
                int[] actual = [state.X + (offset.X.Floor() << 8), state.Y + (offset.Y.Floor() << 8),
                    state.Vx, state.NativeVy, state.Phase, state.Image, state.Disabled];
                Assert.True(actual.SequenceEqual(expected[7..14]),
                    $"Drill {launch} at {frame}: expected {string.Join(',', expected[7..14])}, got {string.Join(',', actual)}");
            }
            bool hit = body.Health < previousHealth || ring != null && previousRingHealth.HasValue && ring.Health < previousRingHealth.Value;
            if (hit) contacts++;
            Assert.Equal(row[2] != 0, hit);
            if (ring is { Alive: true })
            {
                Assert.Equal(row[17], ring.CurrentAnimation.CurrentFrame);
                Assert.True(row[18] == ring.AnimationTicks, $"Ring tick {row[1]} expected {row[18]}, got {ring.AnimationTicks}, age {ring.ControllerAge}, clock {engine.FrameCounter}");
            }
            Assert.Equal(row[3], body.Health.Floor());
            Assert.Equal(row[4], body.DrillTicks);
            Assert.Equal(row[5] != 0, body.ShellBroken);
            Assert.Equal(row[6] != 0, body.IgnoreShots);
            Assert.Equal(row[7], body.CurrentAnimation.CurrentFrame);
            Assert.Equal(row[8], body.AnimationTicks);
            Assert.Equal(row[9], body.AttackTicks);
            if (row[3] > 0) Assert.Equal(row[10], body.ActionCode);
            Assert.Equal(row[11], ring is { Alive: true } ? ring.Health.Floor() : 0);
            Assert.Equal(new Vector(row[12], row[13]) - offset, body.Origin);
            Assert.Equal(new Vector(XSharp.Math.Fixed.FixedSingle.FromSubpixels(row[14]),
                XSharp.Math.Fixed.FixedSingle.FromSubpixels(-row[15])), body.Velocity);
        }
        Assert.Equal(6, contacts);
    }

    [Theory]
    [InlineData(false, Direction.LEFT, CollisionData.NONE, CollisionData.SOLID, true)]
    [InlineData(false, Direction.RIGHT, CollisionData.NONE, CollisionData.SOLID, true)]
    [InlineData(true, Direction.LEFT, CollisionData.NONE, CollisionData.SOLID, true)]
    [InlineData(true, Direction.RIGHT, CollisionData.NONE, CollisionData.SOLID, true)]
    [InlineData(false, Direction.LEFT, CollisionData.SOLID2, CollisionData.SOLID, true)]
    [InlineData(false, Direction.RIGHT, CollisionData.SOLID2, CollisionData.SOLID, true)]
    [InlineData(true, Direction.LEFT, CollisionData.NONE, CollisionData.RIGHT_CONVEYOR, false)]
    [InlineData(true, Direction.RIGHT, CollisionData.NONE, CollisionData.RIGHT_CONVEYOR, false)]
    [InlineData(false, Direction.LEFT, CollisionData.SOLID, CollisionData.SOLID, false)]
    [InlineData(false, Direction.RIGHT, CollisionData.SOLID, CollisionData.SOLID, false)]
    [InlineData(true, Direction.LEFT, CollisionData.NONE, CollisionData.NONE, false)]
    [InlineData(true, Direction.RIGHT, CollisionData.NONE, CollisionData.NONE, false)]
    public void CrablasterProbesTerrainBeforeStartingItsStride(
        bool ceiling, Direction facing, CollisionData near, CollisionData far, bool walk)
    {
        PrepareCrablasterHost();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        // $07:B8C4 and both forward probes use a negative shift when
        // bit 6 is set. The integer addition leaves the X fraction intact.
        var origin = new Vector(160.8046875, ceiling ? 111 : 96);
        var body = SpawnCrablaster(origin, ceiling);
        body.Direction = facing;
        int dx = facing == Direction.LEFT ? 1 : -1;
        int tileX = dx > 0 ? 176 : 128;
        if (near != CollisionData.NONE) engine.World.ForegroundLayout.AddMap((tileX, 96), near);
        if (far != CollisionData.NONE) engine.World.ForegroundLayout.AddMap((tileX, ceiling ? 80 : 112), far);
        for (int tick = 1; tick <= 146; tick++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            if (tick == 96) Assert.Equal(0, body.ActionCode);
            if (tick is >= 97 and < 106) Assert.Equal(2, body.ActionCode);
            if (tick == 106)
            {
                Assert.Equal(walk ? 0 : 4, body.ActionCode);
                Assert.Equal(walk ? facing : facing.Oposite(), body.Direction);
                if (!walk) return;
            }
            int distance = tick < 126 ? 0 : tick < 131 ? 2 : 4;
            Assert.Equal(origin + (dx * distance, 0), body.Origin);
        }
        Assert.Equal(2, body.ActionCode);
    }

    [Theory]
    [InlineData(CollisionData.WATER, 1)]
    [InlineData(CollisionData.SOLID, 1)]
    [InlineData(CollisionData.NONE, 144)]
    public void CrablasterSparkUsesLowNibbleAndFinalBlinkCountdown(CollisionData tile, int lifetime)
    {
        PrepareCrablasterHost();
        var body = SpawnCrablaster((80, 100));
        var spark = engine.Entities.Create<CrablasterShot>().Target;
        spark.Owner = engine.Entities.GetReferenceTo(body);
        spark.Side = 1;
        spark.Origin = (24, 218);
        if (tile != CollisionData.NONE) engine.World.ForegroundLayout.AddMap((16, 208), tile);
        spark.Spawn();
        spark.CreateResources();
        spark.NotifySpawn();
        spark.PostSpawn();
        spark.KillOnOffscreen = false;
        Assert.True(spark.IgnoreShots);
        Assert.False(spark.ExcludeFromShieldScan);
        for (int tick = 1; tick <= lifetime; tick++)
        {
            spark.PreThink();
            spark.DoFrame();
            spark.PostThink();
            Assert.True((tick == lifetime) == (spark.MarkedToRemove || !spark.Alive), $"Spark lifetime at tick {tick}, position {spark.Origin}");
            if (tick >= 97 && tick < lifetime)
            {
                int left = 144 - tick;
                Assert.Equal(left % (left >= 32 ? 2 : left >= 16 ? 4 : 8) == 0, spark.Visible);
            }
        }
    }

    [Theory]
    [InlineData(1435, 178)]
    [InlineData(1510, 222)]
    [InlineData(1539, 257)]
    public void CrablasterShellMatchesMovieUntilEachPieceRetires(int start, int samples)
    {
        var (body, drill) = PrepareCrablasterContact(false);
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "crablaster-shell.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(r => r[0] == start).ToArray();
        Assert.Equal(samples, rows.Length);
        var first = rows[0];
        var slots = rows.Where(r => r[2] == 0).ToArray();
        Assert.Equal(4, slots.Length);
        var memory = new byte[8192];
        for (int slot = 0; slot <= slots[^1][1]; slot++)
            memory[0x1818 + slot * 32] = 1;
        foreach (var row in slots)
        {
            int address = 0x1818 + row[1] * 32;
            memory[address] = 0;
            memory[address + 4] = (byte)row[5];
            memory[address + 7] = (byte)row[6];
        }
        ImportX3WeaponSlots(DrillLaunches().Take(1).ToArray());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        pool.ImportInitialState(memory);
        body.Origin = (256, 256);
        var offset = new Vector(first[7], first[8]) - body.Origin;
        bool lethal = start == 1539;
        body.Direction = Direction.LEFT;
        body.Health = lethal ? 2 : 6;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        drill.Hurt(body, 2);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        for (int i = 0; i < (lethal ? 1 : 2); i++)
        {
            engine.RNG.UpdateSeed((ushort)first[3]);
            engine.RNG.NextValue(); // One step before effect processing in each capture.
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        if (lethal)
        {
            Assert.True(body.MarkedToRemove || !body.Alive);
            Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        }
        else Assert.True(body.ShellBroken);
        engine.Camera.Width = 256;
        engine.Camera.Height = 224;
        var pieces = engine.Entities.OfType<CrablasterShellPiece>().Where(s => s.Spawning).ToArray();
        Assert.Equal(4, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.CreateResources();
            piece.NotifySpawn();
            piece.PostSpawn();
        }
        Assert.Equal(first[4], engine.RNG.Value);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        foreach (var (piece, initial) in pieces.Zip(slots))
        {
            var track = rows.Where(r => r[1] == initial[1]).ToArray();
            foreach (var row in track)
            {
                engine.Camera.LeftTop = new Vector(row[9], row[10]) - offset;
                if (row[2] > 0)
                {
                    clock.SetValue(engine, (long)start + row[2]);
                    piece.PreThink();
                    piece.DoFrame();
                    piece.PostThink();
                }
                Assert.False(piece.MarkedToRemove);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[11]), FixedSingle.FromSubpixels(row[12])), piece.Origin + offset);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[13]), FixedSingle.FromSubpixels(-row[14])), piece.Velocity);
                Assert.Equal(row[15], piece.CurrentAnimation.CurrentFrame);
                Assert.Equal(row[16] != 0, piece.Visible);
                Assert.Equal(row[17] != 0, piece.Direction == Direction.RIGHT);
                Assert.Equal(row[18] != 0, piece.UpsideDown);
            }
            clock.SetValue(engine, (long)start + track.Length);
            piece.PreThink();
            piece.DoFrame();
            piece.PostThink();
            Assert.True(piece.MarkedToRemove || !piece.Alive);
        }
        Assert.Equal(first[4], engine.RNG.Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrablasterRepeatsSevenStepPatrolAndRestartsTwinShots(bool ceiling)
    {
        PrepareCrablasterHost();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        for (int x = 64; x <= 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, ceiling ? 80 : 112), CollisionData.SOLID);
        var body = SpawnCrablaster((160, ceiling ? 111 : 96), ceiling);
        body.Direction = Direction.LEFT;
        for (int tick = 1; tick <= 1107; tick++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            int turns = tick < 400 ? 0 : 1 + (tick - 400) / 353;
            Assert.Equal(turns % 2 == 0 ? Direction.LEFT : Direction.RIGHT, body.Direction);
            if (tick is 400 or 753 or 1106)
            {
                Assert.Equal(4, body.ActionCode);
                Assert.Equal(1, body.AttackTicks);
                Assert.Equal(tick == 753 ? 160 : 184, body.Origin.X.Floor());
            }
            if (tick is 48 or 401 or 754 or 1107)
                Assert.Equal(2 * (turns + 1), engine.Entities.OfType<CrablasterShot>().Count());
        }
    }

    public sealed class CrablasterFinisher : Sprite, INativeWeaponAttack
    {
        public byte NativeWeaponIndex { get; set; }
        public OriginalGame WeaponGame => OriginalGame.X3;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(14, 320, 177, null)]
    [InlineData(14, 321, 178, typeof(SmallAmmoRecover))]
    [InlineData(14, 687, 225, typeof(SmallAmmoRecover))]
    [InlineData(14, 688, 226, typeof(BigAmmoRecover))]
    [InlineData(13, 275, 127, typeof(SmallHealthRecover))]
    [InlineData(22, 276, 128, typeof(BigHealthRecover))]
    [InlineData(33, 424, 255, typeof(BigHealthRecover))]
    [InlineData(7, 275, 127, typeof(SmallAmmoRecover))]
    [InlineData(16, 276, 128, typeof(BigAmmoRecover))]
    public void CrablasterDropUsesFinishingWeaponAfterFourOrientationDraws(byte column, ushort seed, int roll, Type expected)
    {
        PrepareCrablasterHost();
        var body = SpawnCrablaster((180, 100));
        body.Health = 1;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        if (expected != null)
        {
            var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
            actions[expected.AssemblyQualifiedName!] = new(expected) { Called = true };
            var sheet = new Sheet();
            foreach (string name in new[] { "SmallHealthRecoverDropping", "SmallHealthRecoverIdle", "BigHealthRecoverDropping", "BigHealthRecoverIdle", "SmallAmmoRecover", "BigAmmoRecover" })
                sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
            var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
            var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
            names["X Weapons"] = sheets.Count;
            sheets.Add(sheet);
        }
        var hit = engine.Entities.Create<CrablasterFinisher>().Target;
        hit.NativeWeaponIndex = column;
        hit.Spawn();
        hit.NotifySpawn();
        hit.PostSpawn();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(seed));
        hit.Hurt(body, 1);
        Assert.Equal(seed, engine.RNG.Value);
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        Assert.Equal(roll, engine.RNG.Value & 255);
        var item = engine.Entities.OfType<Item>().SingleOrDefault();
        Assert.Equal(expected, item?.GetType());
        if (item != null) Assert.Equal(body.Origin, item.Origin);
    }

    [Fact]
    public void CrablasterDefersBodyExposureUntilTheDestroyedRingCounterUnderflows()
    {
        var (body, drill) = PrepareCrablasterContact(false);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        body.Origin = (180, 100);
        body.Health = 6;
        drill.Hurt(body, 2);
        void Step()
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        for (int i = 0; i < 35; i++) Step();
        var ring = Assert.Single(engine.Entities.OfType<CrablasterShot>());
        Assert.Equal(0, ring.Side);
        ring.NotifySpawn();
        ring.PostSpawn();
        Assert.True(body.IgnoreShots);
        ring.Break();
        for (int i = 0; i < 48; i++)
        {
            Step();
            Assert.True(body.IgnoreShots);
        }
        Step();
        Assert.True(body.AcceptShots);
        Assert.Equal(2, body.ContactDamage.Floor());
    }

    [Theory]
    [InlineData(false, 16)]
    [InlineData(true, 12)]
    public void GunnerSkipsAttackAndWeaponDispatchForSixteenDrillUpdates(bool charged, int expectedHealth)
    {
        var player = PrepareDrillReceiver(typeof(HeadGunner), HeadGunner.Data, typeof(HeadGunnerShot));
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var gunner = engine.Entities.Create<HeadGunner>(new { Origin = new Vector(180, 100) }).Target;
        gunner.Spawn();
        gunner.CreateResources();
        gunner.NotifySpawn();
        gunner.PostSpawn();
        gunner.SpawnOnCameraColumn = true;
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (0, 0);
        void Step()
        {
            gunner.PreThink();
            gunner.DoFrame();
            gunner.PostThink();
        }
        Step();
        Assert.Equal(48, gunner.AttackTicks);
        Step();
        Assert.Equal(47, gunner.AttackTicks);
        shot.Hit(gunner);
        Assert.Equal(expectedHealth, gunner.Health.Floor());
        Assert.Equal(16, gunner.DrillTicks);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int tick = 1; tick <= 17; tick++)
        {
            clock.SetValue(engine, (long)tick);
            engine.Camera.Top = gunner.Origin.Y + (tick == 2 ? 33 : 32);
            Step();
            Assert.Equal(tick != 2, ((IX3WeaponTarget)gunner).Submitted);
            if (tick < 16) Assert.False(((IX3WeaponTarget)gunner).ActiveForTargeting);
            if (charged && tick == 8) shot.Hit(gunner);
            Assert.Equal(expectedHealth, gunner.Health.Floor());
            Assert.Equal(System.Math.Max(0, 16 - tick), gunner.DrillTicks);
            Assert.Equal(tick == 17 ? 46 : 47, gunner.AttackTicks);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HeadGunnerTestsAllUpperShotsBeforeTheLowerRegion(bool upperContact)
    {
        var player = PrepareDrillReceiver(typeof(HeadGunner), HeadGunner.Data, typeof(HeadGunnerShot));
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var gunner = engine.Entities.Create<HeadGunner>(new { Origin = new Vector(180, 100) }).Target;
        gunner.Spawn();
        gunner.CreateResources();
        gunner.NotifySpawn();
        gunner.PostSpawn();
        Assert.True(gunner.OwnsWeaponCollisionPass);

        X3TornadoFangWeapon Drill(int y)
        {
            var shot = engine.Entities.Create<X3TornadoFangWeapon>(new
            {
                PlayerOwner = player, InitialDirection = Direction.RIGHT, Origin = gunner.Origin + (-5, y)
            }).Target;
            shot.Spawn();
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            return shot;
        }

        engine.Camera.Top = gunner.Origin.Y + 32;
        gunner.PreThink();
        gunner.DoFrame();
        gunner.PostThink();
        Assert.True(((IX3WeaponTarget)gunner).ActiveForTargeting);
        var lower = Drill(18);
        var upper = Drill(upperContact ? -10 : -35);
        // $07:C4FE submits at -32. $07:C502 keeps the actor alive out to -64.
        engine.Camera.Top = gunner.Origin.Y + 33;
        gunner.PreThink();
        gunner.DoFrame();
        gunner.PostThink();
        Assert.False(((IX3WeaponTarget)gunner).ActiveForTargeting);
        Assert.Equal(18, gunner.Health.Floor());
        Assert.False(gunner.MarkedToRemove);
        engine.Camera.Top = gunner.Origin.Y + 32;
        gunner.PreThink();
        gunner.DoFrame();
        gunner.PostThink();
        Assert.Equal(16, gunner.Health.Floor());
        Assert.Equal(16, gunner.DrillTicks);
        Assert.False(((IX3WeaponTarget)gunner).ActiveForTargeting);
        Assert.Equal(upperContact, upper.OrdinaryState.Disabled == 1);
        Assert.Equal(!upperContact, lower.OrdinaryState.Disabled == 1);
        Assert.Equal(2, gunner.HitboxPartCount);
    }

    private Probe PrepareCrablasterHost() => PrepareDrillReceiver(typeof(Crablaster), Crablaster.Data,
        typeof(CrablasterShot), typeof(CrablasterShellPiece), typeof(ExplosionEffect));

    // SoundChannel creates its stream in the base constructor. Install the
    // fake before constructing each channel. Per-channel volume remains a
    // logical control, with no playback device even if a test changes it.
    private static SoundChannel SilentDrillChannel()
    {
        var channel = new Mock<SoundChannel>(MockBehavior.Loose, 0f);
        channel.SetupProperty(c => c.Volume, 0f);
        channel.SetupGet(c => c.MasterVolume).Returns(0f);
        channel.SetupGet(c => c.ConsoleMuted).Returns(true);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        return channel.Object;
    }

    private Probe PrepareDrillReceiver(Type type, XSharp.Enemies.Common.EnemyDefinition data, params Type[] dependencies)
    {
        var player = PrepareTornadoFang();
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var dependency in dependencies)
            Field<Dictionary<string, PrecacheAction>>("precacheActions")[dependency.AssemblyQualifiedName!] = new(dependency) { Called = true };
        var sheet = new Sheet();
        XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, data);
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        Field<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
        sheets.Add(sheet);
        var explosion = new Sheet();
        explosion.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
        Field<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        typeof(BaseEngine).GetField("precachedPalettes", flags)!.SetValue(engine, new List<Palette> { null! });
        Field<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
        void SetField(string name, object value) => typeof(BaseEngine).GetField(name, flags)!.SetValue(engine, value);
        SetField("soundChannels", Enumerable.Range(0, 8).Select(_ => SilentDrillChannel()).ToList());
        SetField("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
        SetField("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0, ["Enemy Helmet Hit"] = 0, ["X Hurt"] = 0 });

        return player;
    }

    private (Crablaster, X3TornadoFangWeapon) PrepareCrablasterContact(bool charged)
    {
        var player = PrepareCrablasterHost();
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        return (SpawnCrablaster(shot.Origin), shot);
    }

    [Theory]
    [InlineData(true, 48)]
    [InlineData(false, 47)]
    public void CrablasterInitializesStreamedPlacementBeforeAdvancingVolley(bool streamed, int firstTimer)
    {
        PrepareCrablasterHost();
        var actor = SpawnCrablaster((160, 96));
        actor.SpawnOnCameraColumn = streamed;
        for (int i = 0; i < 2; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.Equal(firstTimer - i, actor.AttackTicks);
        }
    }

    private Crablaster SpawnCrablaster(Vector origin, bool ceiling = false)
    {
        var actor = engine.Entities.Create<Crablaster>(new { Origin = origin, CeilingMounted = ceiling }).Target;
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    private Probe PrepareTornadoFang()
    {
        var player=PrepareNativeChargeHost();player.Origin=(100,100);
        var flags=BindingFlags.Instance|BindingFlags.NonPublic;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("fang",new LevelDefinition("test",()=>new MemoryStream())));
        var sheets=(List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",flags)!.GetValue(engine)!;
        var names=(Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",flags)!.GetValue(engine)!;
        foreach(var (name,count) in new[]{(BaseEngine.TornadoFangSheet,42),(BaseEngine.TornadoFangChargeSheet,48)})
        {
            var sheet=new Sheet();var sequence=sheet.AddFrameSquence("Original");
            for(int i=0;i<count;i++)sequence.AddFrame(new Box(0,0,32,32),Box.EMPTY_BOX,1,i==0);
            names[name]=sheets.Count;sheets.Add(sheet);
        }
        var effects = new Sheet();
        effects.AddFrameSquence("WallSlideEffect").AddFrame(new Box(0,0,8,8), Box.EMPTY_BOX, 1, false);
        effects.AddFrameSquence("WallKickEffect").AddFrame(new Box(0,0,8,8), Box.EMPTY_BOX, 1, false);
        names["X Effects"] = sheets.Count;
        sheets.Add(effects);
        var actions=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        actions[typeof(X3DrillDebris).AssemblyQualifiedName!] = new PrecacheAction(typeof(X3DrillDebris)) { Called = true };
        actions[typeof(X3TornadoFangWeapon).AssemblyQualifiedName!]=new PrecacheAction(typeof(X3TornadoFangWeapon)){Called=true};
        engine.RegisterSpecialWeapon(new("tornado_fang","Tornado Fang",7168,256)
        {SourceGame=OriginalGame.X3,ChargeGame=OriginalGame.X3,ChargedShotCost=768,MinimumShotEnergy=256,EnergyUnitsPerPoint=256,NativeEnergyCosts=true},
            new(p=>Fire(p,false)){ChargedFire=p=>Fire(p,true),ShotCost=engine.TornadoFangActivationCost});
        engine.TryUnlockWeapon("tornado_fang");engine.TrySelectWeapon("tornado_fang");
        return player;
        bool Fire(Player p,bool charged)=>(bool)typeof(BaseEngine).GetMethod("FireTornadoFang",flags)!.Invoke(engine,[p,charged])!;
    }
    private X3TornadoFangWeapon[] FangShots()=>engine.Entities.OfType<X3TornadoFangWeapon>().Where(w=>!w.MarkedToRemove&&(w.Alive||w.Spawning)).ToArray();
    [Theory]
    [InlineData(Direction.LEFT, -5)]
    [InlineData(Direction.RIGHT, 5)]
    public void TornadoFangContactCenterFollowsTheDrillTip(Direction direction, int offset)
    {
        var player = PrepareTornadoFang();
        player.Direction = direction;
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(direction, shot.Direction);
        Assert.Equal(shot.Origin + (offset, 0), shot.Hitbox.Center);
        Assert.Equal(18, shot.Hitbox.Width.Floor());
        Assert.Equal(14, shot.Hitbox.Height.Floor());
    }

    [Fact]
    public void TornadoFangRejectsFullPoolWithoutDebitAndReleasesSlotOnDeath()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareTornadoFang();
        ImportX3WeaponSlots(DrillLaunches().Take(1).ToArray());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool;
        for (int i = 0; i < 9; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        int before = engine.GetWeaponEnergy("tornado_fang");
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        Assert.Equal(before, engine.GetWeaponEnergy("tornado_fang"));
        Assert.Empty(FangShots());
        pool.Release(1000, player.Origin);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.False(pool.HasFree);
        shot.Kill();
        Assert.True(pool.HasFree);
    }

    [Fact]
    public void FangFirstAndSplitRequestsUseThreeActorsButOnlyTwoEnergyDebits()
    {
        var player=PrepareTornadoFang();
        Assert.True(engine.TryFireSelectedWeapon(player,false));
        var first=Assert.Single(FangShots());Assert.True(first.AdmissionMarker);
        first.CreateResources();first.NotifySpawn();first.PostSpawn();
        Assert.True(engine.TryFireSelectedWeapon(player,false));
        var shots=FangShots();Assert.Equal(3,shots.Length);
        Assert.Equal(2,shots.Count(w=>w.SplitVolley));Assert.Single(shots,w=>w.LowerDrill);
        Assert.Equal(6656,engine.GetWeaponEnergy("tornado_fang"));
        Assert.False(engine.TryFireSelectedWeapon(player,false));Assert.Equal(6656,engine.GetWeaponEnergy("tornado_fang"));
    }
    [Theory]
    [InlineData("release")]
    [InlineData("empty")]
    [InlineData("upward")]
    [InlineData("recovery")]
    [InlineData("lock")]
    [InlineData("ladder-mount")]
    public void X3DrillLifetimeStopsContactBeforeReleasingTheSlot(string reason)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool;
        player.PushKeys(Keys.SHOT);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var before = shot.ChargedState;
        var origin = shot.Origin;
        Assert.True(before.Attached);
        if (reason == "empty") engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, 0);
        if (reason == "release") player.PushKeys(Keys.NONE);
        if (reason == "lock") player.InputLocked = true;
        if (reason == "ladder-mount") player.StartLadderMount();
        if (reason is "upward" or "recovery")
            player.RestoreArmorAirDash(new(reason == "upward" ? ArmorAirDashPhase.Dash : ArmorAirDashPhase.Recovery,
                true, false, 8, 0, default, default, OriginalGame.X3, Upward: true));
        player.Origin += new Vector(3, -4);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3TornadoFangWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3TornadoFangWeapon).GetMethod("OnThink", flags)!;
        think.Invoke(shot, null);
        Assert.False(shot.ChargedState.Attached);
        Assert.False(shot.Visible);
        Assert.False(shot.HoldsFiringPose(player));
        Assert.Equal(0, shot.Damage.Floor());
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(before.GraphicsClock, shot.ChargedState.GraphicsClock);
        Assert.True(pool.TryGetOwnedSlot(shot.Index, out _));
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        think.Invoke(shot, null);
        Assert.True(shot.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(shot.Index, out _));
    }

    [Theory]
    [InlineData(ArmorAirDashPhase.Dash, true)]
    [InlineData(ArmorAirDashPhase.Recovery, true)]
    [InlineData(ArmorAirDashPhase.Dash, false)]
    public void ChargedFangConsumesStockEvenWhenAllNineSlotsAreReserved(ArmorAirDashPhase phase, bool upward)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ClearFloorContact();
        player.Fall();
        player.SetAirSpeed(ArmorAirDashControl.Speed);
        player.RestoreArmorAirDash(new(phase, true, false, 8, 0, default, default, OriginalGame.X3, Upward: upward));
        player.Velocity = upward ? new Vector(0, -5) : new Vector(5, 0);
        var origin = player.Origin;
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 9; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, 256));
        player.RestoreNativeBusterCharge(new(141, 8, 1, 1, 12, 1, 1));
        var held = Keys.SHOT | Keys.DASH | (upward ? Keys.UP : Keys.RIGHT);
        player.PushKeys(held);
        player.Tick(held);

        Assert.Equal(new SnesBusterChargeControl.State(0, 2, 0, 0, 12), player.NativeBusterChargeState);
        Assert.False(player.Shooting);
        Assert.Empty(FangShots());
        Assert.False(pool.HasFree);
        Assert.Equal(256, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
        if (upward)
        {
            Assert.Equal(ArmorAirDashPhase.Inactive, player.ArmorAirDashState.Phase);
            Assert.True(player.Falling);
            Assert.Equal(new Vector(0, player.Physics.Gravity), player.Velocity);
            Assert.Equal(origin + player.Velocity, player.Origin);
        }
        else
            Assert.Equal(ArmorAirDashPhase.Dash, player.ArmorAirDashState.Phase);

        pool.Release(1004, origin);
        player.Tick(held);
        Assert.True(pool.HasFree);
        Assert.Empty(FangShots());
        Assert.Equal(new SnesBusterChargeControl.State(1, 2, 0, 0, 12), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(false, 12)]
    [InlineData(true, 14)]
    public void ChargedFangAttemptsDeploymentBeforeSamplingRelease(bool full, byte selector)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        var pool = engine.X3WeaponPool().Pool;
        if (full)
            for (int i = 0; i < 9; i++)
                Assert.True(pool.TryAllocate(1000 + i, out _));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, selector, 1, 1));
        player.PushKeys(Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.NONE);

        if (full)
            Assert.Empty(FangShots());
        else
            Assert.True(Assert.Single(FangShots()).Charged);
        Assert.Equal(new SnesBusterChargeControl.State(0, 0, 0, 0, selector), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(false, 12)]
    [InlineData(true, 14)]
    public void ChargedFangGatesTheRearmedClockThroughCleanup(bool dry, byte selector)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        player.RestoreNativeBusterCharge(new(140, 8, 1, 1, selector, 1, 1));
        player.PushKeys(Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.SHOT);
        var rearmed = new SnesBusterChargeControl.State(0, 2, 0, 0, selector);
        Assert.Equal(rearmed, player.NativeBusterChargeState);
        var shot = Assert.Single(FangShots());
        Assert.True(shot.Charged);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.ChargedState.Attached);

        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(X3TornadoFangWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3TornadoFangWeapon).GetMethod("OnThink", flags)!;
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(rearmed, player.NativeBusterChargeState);
        if (dry)
            Assert.True(engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, 0));
        var input = dry ? Keys.SHOT : Keys.NONE;
        TickOnlyWeaponInput(player, input);
        think.Invoke(shot, null);
        Assert.False(shot.ChargedState.Attached);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(rearmed, player.NativeBusterChargeState);

        // Player precedes the $0A cleanup visit. Only the next player pass
        // sees +$7D clear, after the attachment and firing pose have ended.
        TickOnlyWeaponInput(player, input);
        Assert.Equal(rearmed, player.NativeBusterChargeState);
        think.Invoke(shot, null);
        Assert.True(shot.MarkedToRemove);
        TickOnlyWeaponInput(player, input);
        Assert.Equal(dry ? rearmed with { Counter = 1 } : rearmed with { Phase = 0 }, player.NativeBusterChargeState);
        Assert.Empty(FangShots());
    }

    [Theory]
    [InlineData(255, 1, false)]
    [InlineData(256, 0, false)]
    [InlineData(256, 2, false)]
    [InlineData(256, 1, true)]
    public void ChargedFangDoesNotClearStockBeforeAdmission(int energy, byte level, bool active)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        if (active) Assert.True(engine.TryFireSelectedWeapon(player, false));
        Assert.True(engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, energy));
        player.RestoreNativeBusterCharge(new(141, 8, level, 1, 12, 1, 1));
        player.PushKeys(Keys.SHOT);
        player.Tick(Keys.SHOT);
        Assert.Equal(8, player.NativeBusterChargeState.Phase);
        Assert.Equal(1, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(1, player.NativeBusterChargeState.SecondStored);
        Assert.DoesNotContain(FangShots(), shot => shot.Charged);
        Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DrillLifetimeDeployingDuringVerticalDashRequestsFall(bool recovery)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ClearFloorContact();
        player.Fall();
        player.SetAirSpeed(ArmorAirDashControl.Speed);
        player.RestoreArmorAirDash(new(recovery ? ArmorAirDashPhase.Recovery : ArmorAirDashPhase.Dash,
            true, false, 8, 0, default, default, OriginalGame.X3, Upward: true));
        player.Velocity = (0, -5);
        var origin = player.Origin;
        player.RestoreNativeBusterCharge(new(141, 8, 1, 1, 4, 0, 0));
        player.PushKeys(Keys.SHOT | Keys.UP | Keys.DASH);
        player.Tick(Keys.SHOT | Keys.UP | Keys.DASH);
        var shot = Assert.Single(FangShots());
        Assert.True(shot.Charged);
        Assert.Equal(ArmorAirDashPhase.Inactive, player.ArmorAirDashState.Phase);
        Assert.True(player.Falling);
        Assert.True(player.Shooting);
        Assert.Equal(new Vector(0, player.Physics.Gravity), player.Velocity);
        Assert.Equal(origin + player.Velocity, player.Origin);
        Assert.Equal(34, player.X3DrillGunPose);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.ChargedState.Attached);
        Assert.Equal(1, shot.ChargedState.Age);
        Assert.Equal(player.Origin.RoundToFloor() + new Vector(23.5, -7.75), shot.Origin);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DrillLifetimeChecksTheLadderImageAtDispatch(bool mounting)
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        player.PushKeys(Keys.SHOT);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FangShots());
        if (mounting) player.StartLadderMount();
        else player.ClingToLadder();
        player.Direction = Direction.RIGHT;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(!mounting, shot.ChargedState.Attached);
        Assert.Equal(!mounting, shot.Visible);
        if (mounting)
            Assert.Equal(0, shot.Damage.Floor());
        else
            Assert.Equal(player.Origin.RoundToFloor() + new Vector(15.5, -5.75), shot.Origin);
    }

    [Fact]
    public void ChargedFangInitializesWithoutDevicesRetainsFiringPoseAndKeepsItsSourceIdentity()
    {
        var player=PrepareTornadoFang();var requests=new List<NativeSoundRequest>();engine.NativeSoundRequested+=requests.Add;
        Assert.True(engine.TryFireSelectedWeapon(player,true));var shot=Assert.Single(FangShots());
        shot.CreateResources();shot.NotifySpawn();shot.PostSpawn();
        Assert.True(shot.ChargedState.Attached);Assert.True(shot.HoldsFiringPose(player));
        Assert.Equal((byte)0x17,shot.NativeWeaponIndex);Assert.Equal(OriginalGame.X3,shot.WeaponGame);
        Assert.Equal(new WeaponAttackIdentity("tornado_fang","charged"),shot.AttackIdentity);
        Assert.Equal(7168,engine.GetWeaponEnergy("tornado_fang"));
        Assert.Equal(1,shot.ChargedState.Age);
        Assert.Contains(requests,r=>r.Game==OriginalGame.X3&&r.Command==0x44);
        Assert.False(engine.TryFireSelectedWeapon(player,false));
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChargedFangStopsWallDescentOnlyAfterDrillContact(bool full)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareTornadoFang();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((224, y), XSharp.Engine.Collision.CollisionData.SOLID);
        // Tornado Fang 852, translated by (-1408,-912) to the fixture wall.
        // Retain +5C and the fractional position before the first side hit.
        player.Origin = (FixedSingle.FromSubpixels(55079), FixedSingle.FromSubpixels(51809));
        player.Fall();
        player.ClearFloorContact();
        player.SetAirSpeed(player.Physics.DashSpeed);
        const Keys toward = Keys.RIGHT | Keys.SHOT;
        const Keys approach = toward | Keys.JUMP | Keys.DASH;
        player.PushKeys(approach);
        player.PushKeys(approach);
        player.Velocity = (player.Physics.DashSpeed, FixedSingle.FromSubpixels(128));
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var think = typeof(X3TornadoFangWeapon).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var launchFrame = typeof(X3TornadoFangWeapon).GetField("initializedFrame", BindingFlags.NonPublic | BindingFlags.Instance)!;
        launchFrame.SetValue(shot, -1L);
        player.Tick(approach);
        Assert.True(player.Falling);
        Assert.Equal(Direction.RIGHT, player.ResolvedWallContact);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(55708), FixedSingle.FromSubpixels(52001)), player.Origin);
        think.Invoke(shot, null);
        player.Tick(approach);
        Assert.True(player.WallSliding);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(55569), FixedSingle.FromSubpixels(52257)), player.Origin);
        Assert.Equal(new Vector(player.Physics.DashSpeed, 1), player.Velocity);
        think.Invoke(shot, null);
        var start = player.Origin.Y;
        if (full)
        {
            engine.UseOriginalObjectSlots = true;
            var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
                .GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
            actions[typeof(SnesObjectPoolController).AssemblyQualifiedName!] = new PrecacheAction(typeof(SnesObjectPoolController)) { Called = true };
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        }
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int i = 1; i <= 27; i++)
        {
            player.Tick(toward);
            Assert.True(player.WallSliding);
            think.Invoke(shot, null);
            Assert.Equal(i <= 5 ? 12 : i <= 11 ? 13 : 15, shot.ChargedState.Image);
            // $01:BEE6 changes the visible player image after contact
            // selection. Keep the firing row available to other sockets.
            Assert.Equal(i <= 5 ? 44 : i <= 11 ? 45 : 46, player.X3ContactShot!.Value.Image);
            var shown = Assert.IsType<Player.X1RequestPose>(player.WallSlidePresentation);
            Assert.Equal(i <= 5 ? 44 : i <= 11 ? 40 : 41, shown.Image);
            Assert.Equal(i <= 5 ? "ShootWallSliding" : "WallSliding", shown.Sequence);
            Assert.Equal(i <= 5 ? 0 : i <= 11 ? 5 : 11, shown.Index);
            Assert.Equal(6 - i % 6, player.X3WallSlideTicks!.Value);
            if (i == 6)
            {
                // Initialization skips the sustain-only $09EF rewrite.
                launchFrame.SetValue(shot, engine.FrameCounter);
                Assert.True(player.WallSlidePresentation is { Image: 45, Sequence: "ShootWallSliding" });
                Assert.Equal(6, player.X3WallSlideTicks!.Value);
                launchFrame.SetValue(shot, -1L);
                Assert.Equal(shown, player.WallSlidePresentation);
            }
            Assert.True(X3ChargedTornadoFangControl.TryAttachment(player.RequestedPhysicsOrigin,
                (byte)(i <= 5 ? 44 : i <= 11 ? 40 : 41), i <= 5, out var expectedGun, out _));
            Assert.Equal(expectedGun, shot.Origin);
            Assert.Equal(start + System.Math.Clamp(i - 8, 0, 4) * player.Physics.WallSlideSpeed, player.Origin.Y);
        }
        if (full)
        {
            Assert.DoesNotContain(cues, cue => cue.Command == 0x45);
            Assert.Empty(engine.Entities.OfType<X3DrillDebris>());
        }
        else
        {
            Assert.Single(cues, cue => cue.Game == OriginalGame.X3 && cue.Command == 0x45);
            var effect = Assert.Single(engine.Entities.OfType<X3DrillDebris>());
            Assert.Equal(Direction.RIGHT, effect.InitialDirection);
            Assert.Equal(shot.Origin.RoundToFloor() + (4, -4), effect.Origin);
        }
        shot.Kill();
        player.Tick(toward);
        Assert.True(player.WallSlidePresentation is { Image: 46, Sequence: "ShootWallSliding" });
        Assert.Equal(player.Physics.WallSlideSpeed, player.Velocity.Y);
    }

    [Fact]
    public void DrillDebrisMatchesAllMovieImagesAndRetiresBeforeLooping()
    {
        PrepareTornadoFang();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/drill-debris.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).GroupBy(r => r[0]).ToArray();
        Assert.Equal(24, rows.Length);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        foreach (var burst in rows)
        {
            Assert.Equal(15, burst.Count());
            var first = burst.First();
            clock.SetValue(engine, (long)burst.Key);
            X3DrillDebris effect = engine.Entities.Create<X3DrillDebris>();
            effect.Origin = (first[3], first[4]);
            effect.InitialDirection = first[5] == 0 ? Direction.LEFT : Direction.RIGHT;
            effect.Spawn();
            effect.CreateResources();
            effect.NotifySpawn();
            effect.PostSpawn();
            foreach (var row in burst)
            {
                clock.SetValue(engine, (long)burst.Key + row[2]);
                effect.PreThink();
                effect.DoFrame();
                Assert.True(effect.Visible);
                Assert.Equal(new Vector(row[3], row[4]), effect.Origin.RoundToFloor());
                Assert.Equal(row[5] == 0 ? Direction.LEFT : Direction.RIGHT, effect.Direction);
                Assert.Equal(row[6], effect.CurrentAnimation.CurrentFrame);
            }
            clock.SetValue(engine, (long)burst.Key + burst.Count());
            effect.PreThink();
            effect.DoFrame();
            Assert.False(effect.Visible);
        }
    }

    [Fact]
    public void FangProjectileDoesNotDeclareAnotherGamesAssetDependency()
    {
        var dependencies=EntityAssetDependencies.For(typeof(X3TornadoFangWeapon));
        Assert.DoesNotContain(dependencies,t=>t==typeof(X2CrystalHunterWeapon));
    }
    [Theory]
    [InlineData(false,false,768)] [InlineData(true,false,512)] [InlineData(false,true,768)] [InlineData(true,true,384)]
    public void FangSustainRepeatsTheChargedRequestWithSeparateNativeArmorDiscounts(bool helmet,bool body,int price)
    {
        PrepareTornadoFang();
        if(helmet)engine.EquipArmor(ArmorParts.Helmet,new(OriginalGame.X3));
        if(body)engine.EquipArmor(ArmorParts.Body,new(OriginalGame.X3));
        engine.DebitTornadoFang();Assert.Equal(7168-price,engine.GetWeaponEnergy("tornado_fang"));
        engine.TrySetWeaponEnergy("tornado_fang",1);engine.DebitTornadoFang();
        Assert.Equal(0,engine.GetWeaponEnergy("tornado_fang"));
    }
}
