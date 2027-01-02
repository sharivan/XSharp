using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, Sprite Vehicle) ChaserArena(int entry = 15)
    {
        var file = LevelReaderTests.ImportedResourceLevels().Select(row => (string)row[0])
            .Single(path => path.EndsWith(Path.Combine("X2", "07.xlevel")));
        var package = LevelPackage.Read(file);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 8192), 32, 32));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        engine.Content.RegisterModule(new X2ObjectsModule());
        engine.UseOriginalObjectSlots = true;
        var row = package.Entries["events/native.json"][entry];
        Assert.Equal(0x35, row.GetProperty("id").GetInt32());
        var origin = new Vector(row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin(origin, false);
        T Field<T>(string name) => (T) typeof(BaseEngine)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var sheet = new Sheet();
        foreach (var (name, count) in new[] { ("Original", 22), ("Shot", 9), ("Trail", 5) })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < count; i++)
                sequence.AddFrame(new Box(0, 0, 64, 64), Box.EMPTY_BOX, 1, i == 0);
        }
        Field<Dictionary<string, int>>("spriteSheetsByName")["X2 Cheval"] = sheets.Count;
        sheets.Add(sheet);
        Field<Dictionary<string, int>>("precachedPalettesByName")["X2 Cheval"] = 0;
        Set("precachedPalettes", new List<Palette> { null! });
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(CameraEventSpawner), typeof(SnesObjectPoolController), typeof(Weapon),
            typeof(RideChaserRequest), typeof(RideChaser), typeof(RideChaserAttack),
            typeof(Enemy), typeof(RabbitTarget), typeof(OstrichRamp), typeof(X2SandMachine), typeof(X2ActorDispatcher), typeof(X2EnemyDebris) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = engine.Entities.Create<Probe>(new { Origin = origin }).Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Visible = true;
        player.EnableVehicleCollisions();
        player.Origin = origin + (.5, .25);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Assert.True(engine.Content.TryCreateEntity("vehicle_ride_chaser", engine, origin, out var marker));
        marker.Spawn();
        marker.NotifySpawn();
        marker.PostSpawn();
        marker.PreThink();
        marker.DoFrame();
        marker.PostThink();
        var vehicle = Assert.IsAssignableFrom<Sprite>(Assert.Single(engine.Entities.OfType<IPlayerVehicle>()));
        vehicle.NotifySpawn();
        vehicle.PostSpawn();
        return (player, vehicle);
    }

    private void VisitChaser(Sprite vehicle, Probe player, int tick, Keys held = Keys.NONE, Keys pressed = Keys.NONE)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
        vehicle.PreThink();
        if (player.MountedVehicle == vehicle) ((IPlayerVehicle)vehicle).ReadRiderInput(player, held, pressed);
        vehicle.DoFrame();
        vehicle.PostThink();
    }

    [Theory]
    [InlineData(15)]
    [InlineData(68)]
    public void X2RideChaserHullTakesTheHitOnlyAfterStartupAndBlinksAfterTheNextVisit(int placement)
    {
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var (player, vehicle) = ChaserArena(placement);
        var enemy = engine.Entities.Create<RabbitTarget>().Target;
        enemy.Alive = true;
        enemy.ContactDamage = 2;
        var hp = player.Health;
        for (int tick = 0; tick <= 20; tick++)
        {
            enemy.Origin = vehicle.Origin;
            VisitChaser(vehicle, player, tick);
            Assert.Equal(tick == 20 ? 8 : 10, vehicle.Health.Floor());
            Assert.Equal(hp, player.Health);
        }
        Assert.Same(vehicle, player.MountedVehicle);
        Assert.Equal(new byte[] { 0x75, 3 }, cues.Select(c => c.Command).ToArray());
        for (int tick = 21; tick <= 25; tick++)
        {
            enemy.Origin = vehicle.Origin;
            VisitChaser(vehicle, player, tick);
            Assert.Equal(8, vehicle.Health.Floor());
            Assert.Equal((tick & 1) == 1, vehicle.Visible);
            Assert.Equal(tick == 21 ? "X2 Cheval Flash" : "X2 Cheval", vehicle.PaletteName);
            Assert.Equal(tick == 21 ? 0 : 7, (int)vehicle.OriginalObjectPalette!.Value);
        }
        Assert.Single(cues, c => c.Command == 0x0D);
    }

    [Fact]
    public void X2RideChaserWarningFlashesOnAcknowledgementAndThirtyPulses()
    {
        var (player, vehicle) = ChaserArena();
        for (int t = 0; t <= 20; t++) VisitChaser(vehicle, player, t);
        var enemy = engine.Entities.Create<RabbitTarget>().Target;
        enemy.Alive = true;
        enemy.Origin = vehicle.Origin;
        enemy.Hurt(vehicle, 10);
        Assert.Equal(0, vehicle.Health.Floor());
        var flashes = new List<int>();
        for (int u = 1; u <= 494; u++)
        {
            // Hold the terrain sample fixed to isolate the full sequence from wall impacts.
            vehicle.Origin = enemy.Origin;
            VisitChaser(vehicle, player, u + 20);
            Assert.True(vehicle.Visible);
            if (vehicle.OriginalObjectPalette == 0)
            {
                Assert.Equal("X2 Cheval Flash", vehicle.PaletteName);
                flashes.Add(u);
            }
            else
            {
                Assert.Equal("X2 Cheval", vehicle.PaletteName);
            }
        }
        Assert.Equal(new[] { 1, 30, 60, 89, 117, 144, 170, 195, 219, 242, 264, 285, 305, 324,
            342, 359, 375, 390, 404, 417, 429, 440, 450, 459, 467, 474, 480, 485, 489, 492, 494 }, flashes);
    }

    [Fact]
    public void X2RideChaserWarningReloadsBeforeDescendingAndOnlyExpiresOnce()
    {
        int tick = 30, period = 30;
        for (int t = 1; t <= 494; t++)
        {
            Assert.Equal(t == 494, RideChaserDrive.AdvanceWarning(ref tick, ref period));
            if (t == 30) Assert.Equal((30, 29), (tick, period));
        }
        Assert.Equal((1, 0), (tick, period));
    }

    [Fact]
    public void X2RideChaserBoardingAndTurningHaveDifferentSoundSequences()
    {
        var (player, vehicle) = ChaserArena();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int t = 0; t < 24; t++)
        {
            cues.Clear();
            VisitChaser(vehicle, player, t, t >= 21 ? Keys.LEFT : Keys.NONE, t == 21 ? Keys.LEFT : Keys.NONE);
            byte[] expected = t switch { 2 => [0x75, 3], 23 => [0x75], _ => [] };
            Assert.Equal(expected, cues.Select(c => c.Command).ToArray());
            foreach (var cue in cues)
            {
                Assert.Equal(cue.Command == 3 ? "Common" : "Song-17", cue.Context);
                Assert.Equal(t == 2 && cue.Command == 0x75 ? (byte?)3 : null, cue.SupersededBy);
            }
        }
    }

    [Fact]
    public void X2RideChaserLethalDamageLeavesTimeToJumpOff()
    {
        var (player, vehicle) = ChaserArena();
        for (int tick = 0; tick <= 20; tick++) VisitChaser(vehicle, player, tick);
        var enemy = engine.Entities.Create<RabbitTarget>().Target;
        enemy.Alive = true;
        enemy.Origin = vehicle.Origin;
        enemy.Hurt(vehicle, 12);
        Assert.Equal(0, vehicle.Health.Floor());
        VisitChaser(vehicle, player, 21);
        Assert.Same(vehicle, player.MountedVehicle);
        Assert.False(vehicle.MarkedToRemove);
        VisitChaser(vehicle, player, 22, Keys.UP, Keys.JUMP);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
    }

    [Theory]
    [InlineData(15, 824, 5520)]
    [InlineData(68, 3544, 4944)]
    public void X2RideChaserMotionWaitsForTheSecondIdleVisitAndKeepsTheRiderSubpixels(int index, int x, int y)
    {
        var (player, vehicle) = ChaserArena(index);
        for (int tick = 0; tick < 4; tick++)
        {
            VisitChaser(vehicle, player, tick);
            Assert.Equal(new Vector(x, y + 3), vehicle.Origin);
            Assert.Equal(new Vector(x + .5, y + .25 + (tick >= 2 ? 3 : 0)), player.Origin);
            Assert.Equal(tick >= 2, player.MountedVehicle == vehicle);
            Assert.Equal(tick >= 2, player.InputLocked);
            Assert.Equal(tick < 2, player.Visible);
        }
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(10, vehicle.Health.Floor());
        Assert.Equal(26, player.Hitbox.Width.Floor());
        Assert.Equal(22, player.Hitbox.Height.Floor());
    }

    [Fact]
    public void X2RideChaserMotionLandingReadsThePrecedingFloorAndIntegratesBeforeTheFallLimit()
    {
        var (player, vehicle) = ChaserArena();
        var samples = new Dictionary<int, (int X, int Y, int Up)>
        {
            [22] = (217024, 1412502, 0x56A),
            [44] = (230400, 1398202, -22),
            [65] = (243168, 1413448, -0x556),
            [66] = (243776, 1414878, -0x580),
            [69] = (245600, 1418014, -0x580),
            [70] = (246176, 1418270, 0)
        };
        for (int tick = 0; tick <= 70; tick++)
        {
            VisitChaser(vehicle, player, tick, pressed: tick == 22 ? Keys.JUMP : Keys.NONE);
            if (!samples.TryGetValue(tick, out var row)) continue;
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(row.X), FixedSingle.FromSubpixels(row.Y)), vehicle.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(-row.Up), vehicle.Velocity.Y);
            Assert.Same(vehicle, player.MountedVehicle);
        }
        Assert.Equal(FixedSingle.FromSubpixels(0x240), vehicle.Velocity.X);
    }

    [Fact]
    public void X2RideChaserMotionTurnsThePilotBeforeTheHullAndBrakesAfterDisplacement()
    {
        var (player, vehicle) = ChaserArena();
        for (int tick = 0; tick <= 71; tick++)
        {
            VisitChaser(vehicle, player, tick, tick >= 20 ? Keys.LEFT : Keys.NONE);
            if (tick < 22) continue;
            Assert.Equal(tick < 46 ? Direction.RIGHT : Direction.LEFT, player.Direction);
            Assert.Equal(tick < 70 ? Direction.RIGHT : Direction.LEFT, vehicle.Direction);
            if (tick < 69) continue;
            int x = tick switch { 69 => 231872, 70 => 232016, _ => 231984 };
            int speed = tick switch { 69 => 136, 70 => 0, _ => -32 };
            Assert.Equal(FixedSingle.FromSubpixels(x), vehicle.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(speed), vehicle.Velocity.X);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RideChaserMotionReleaseLaunchesBothActorsEvenWhenAllNineWeaponSlotsAreBusy(bool full)
    {
        var (player, vehicle) = ChaserArena();
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        var pool = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        if (full)
            for (int i = 0; i < 9; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        VisitChaser(vehicle, player, 22, Keys.UP, Keys.JUMP);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
        Assert.False(player.InputLocked);
        Assert.Equal(845, player.Origin.X.Floor());
        Assert.Equal(847, vehicle.Origin.X.Floor());
        Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(-0x56A), vehicle.Velocity.Y);
        var shots = engine.Entities.OfType<Weapon>().ToArray();
        if (full)
        {
            Assert.Empty(shots);
            return;
        }
        var shot = Assert.Single(shots);
        Assert.Equal(0x25, Assert.IsAssignableFrom<INativeWeaponAttack>(shot).NativeWeaponIndex);
        Assert.Same(player, shot.Shooter);
        Assert.True(SnesObjectPoolController.HasX2PlayerWeaponSlot(shot));
    }

    [Fact]
    public void X2RideChaserMotionFireInheritsTheHullThroughTheAnimationTransition()
    {
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var (player, vehicle) = ChaserArena();
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        var previous = vehicle.PixelOrigin;
        VisitChaser(vehicle, player, 22, Keys.SHOT, Keys.SHOT);
        Assert.Contains(cues, c => c is { Command: 0x75, Context: "Song-17" });
        Assert.Single(cues, c => c is { Command: 0x7A, Context: "Song-17" });
        var shot = Assert.Single(engine.Entities.OfType<Weapon>());
        Assert.Equal(0x24, Assert.IsAssignableFrom<INativeWeaponAttack>(shot).NativeWeaponIndex);
        Assert.Same(player, shot.Shooter);
        Assert.True(SnesObjectPoolController.HasX2PlayerWeaponSlot(shot));
        shot.NotifySpawn();
        shot.PostSpawn();
        var position = previous + (31, -3);
        for (int age = 0; age <= 11; age++)
        {
            if (age != 0)
            {
                previous = vehicle.PixelOrigin;
                VisitChaser(vehicle, player, 22 + age, Keys.SHOT);
                position += age <= 9 ? vehicle.PixelOrigin - previous : new Vector(8, 0);
            }
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(position, shot.Origin);
            Assert.Single(engine.Entities.OfType<Weapon>());
        }
    }

    [Theory]
    [InlineData(15, 0, 32, 48, 64, 80, 96, 112)]
    [InlineData(68, 0, 32, 48, 64, 80, 96)]
    [InlineData(15, 5, 27, 43, 75, 91, 107)]
    [InlineData(68, 5, 27, 43, 59, 75, 91, 107)]
    [InlineData(15, 12, 36, 52, 68, 84, 100)]
    [InlineData(68, 12, 36, 52, 68, 84, 100)]
    [InlineData(15, 250, 22, 38, 54, 70, 86, 102)]
    [InlineData(68, 250, 22, 38, 54, 70, 86, 102)]
    public void X2RideChaserMotorFollowsGroundAcrossDashReleaseAndClockWrap(int placement, int phase, params int[] pulses)
    {
        // test_x2_ride_chaser_gear.py runs the vehicle, player and CX4 with this same pad.
        var (player, vehicle) = ChaserArena(placement);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int t = 0; t < 116; ++t)
        {
            engine.Camera.SetOrigin(vehicle.Origin, false);
            VisitChaser(vehicle, player, t + phase, t is >= 35 and < 74 ? Keys.DASH : Keys.NONE);
        }
        Assert.Equal(new byte[] { 0x75, 3 }, cues.Take(2).Select(c => c.Command));
        Assert.Equal(pulses.Select(t => (long)t), cues.Skip(2).Select(c => c.Frame - phase));
        Assert.All(cues.Skip(2), c =>
        {
            Assert.Equal(c.Frame - phase is >= 35 and < 74 ? 0x77 : 0x76, c.Command);
            Assert.Equal("Song-17", c.Context);
            Assert.False(c.Loop);
        });
        Assert.Equal(placement == 15 ? 1279 : 4001, vehicle.Origin.X.Floor());
    }

    [Theory]
    [InlineData(Keys.NONE, 0x76)]
    [InlineData(Keys.DASH, 0x77)]
    public void X2RideChaserMotorUsesTheStageBankOnEachGroundPulse(Keys held, byte command)
    {
        var (player, vehicle) = ChaserArena();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int tick = 0; tick <= 32; tick++)
            VisitChaser(vehicle, player, tick, held);
        Assert.Equal(new byte[] { 0x75, 3, command }, cues.Select(c => c.Command).ToArray());
        Assert.Equal(32, cues[^1].Frame);
        Assert.Equal("Song-17", cues[^1].Context);
        Assert.All(cues.Where(c => c.Command is 0x76 or 0x77), c =>
        {
            Assert.Equal(0, c.Frame & 15);
            Assert.False(c.Loop);
        });
    }

    [Fact]
    public void X2RideChaserMotionSideContactIsConsumedBeforeTerminalEjection()
    {
        var (player, vehicle) = ChaserArena();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(7));
        X2EnemyFactories.EnsureDispatcher(engine);
        engine.World.ForegroundLayout.AddMap((864, 5520), CollisionData.SOLID);
        for (int tick = 0; tick <= 24; tick++) VisitChaser(vehicle, player, tick);
        Assert.Equal(851, vehicle.Origin.X.Floor());
        Assert.Same(vehicle, player.MountedVehicle);
        VisitChaser(vehicle, player, 25);
        Assert.Same(vehicle, player.MountedVehicle);
        VisitChaser(vehicle, player, 26);
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible);
        Assert.True(vehicle.Alive);
        var parts = engine.Entities.OfType<X2EnemyDebris>().ToArray();
        Assert.Equal(19, parts.Length);
        Assert.All(parts, part => Assert.InRange(part.FragmentSubtype, (byte)0xA0, (byte)0xA4));
        var attack = Assert.Single(engine.Entities.OfType<Weapon>());
        Assert.Equal(0x25, Assert.IsAssignableFrom<INativeWeaponAttack>(attack).NativeWeaponIndex);
        attack.NotifySpawn();
        attack.PostSpawn();
        attack.PreThink();
        attack.DoFrame();
        attack.PostThink();
        Assert.Equal(vehicle.PixelOrigin, attack.PixelOrigin);
        Assert.False(attack.Visible);
        Assert.Equal(38, attack.Hitbox.Width.Floor());
        Assert.Equal(28, attack.Hitbox.Height.Floor());
    }

    [Theory]
    [InlineData(21, true)]
    [InlineData(22, false)]
    public void X2RideChaserMotionIntactWallSignalsOnlyOnInclusiveOverlap(int dx, bool contact)
    {
        var (player, vehicle) = ChaserArena();
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        var wall = engine.Entities.Create<OstrichRamp>(new { Origin = vehicle.PixelOrigin + (16 + dx, 32) }).Target;
        wall.Spawn();
        wall.NotifySpawn();
        wall.PostSpawn();
        for (int i = 0; i < 2; i++)
        {
            wall.PreThink();
            wall.DoFrame();
            wall.PostThink();
        }
        VisitChaser(vehicle, player, 22);
        Assert.Same(vehicle, player.MountedVehicle);
        VisitChaser(vehicle, player, 23);
        Assert.Equal(contact, player.MountedVehicle == null);
    }

    [Fact]
    public void X2RideChaserMotionSandMachineTerrainForcesReleaseAndReceivesTheNumberedHull()
    {
        var (player, vehicle) = ChaserArena(68);
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        // Resume on the last stretch of flat ground before the six-column receiver.
        vehicle.Origin = (4080, 5075);
        player.Origin = vehicle.Origin;
        engine.Camera.SetOrigin((4128, 5008), false);
        var machine = engine.Entities.Create<X2SandMachine>(new { Origin = new Vector(4176, 5056) }).Target;
        machine.Spawn();
        machine.NotifySpawn();
        machine.PostSpawn();
        for (int tick = 22; tick < 52 && player.MountedVehicle != null; tick++)
        {
            VisitChaser(vehicle, player, tick);
            if (player.MountedVehicle == null) break;
            machine.PreThink();
            machine.DoFrame();
            machine.PostThink();
            Assert.Equal(10, machine.Health.Floor());
        }
        Assert.Null(player.MountedVehicle);
        Assert.Equal(4115, vehicle.PixelOrigin.X.Floor());
        var attack = Assert.Single(engine.Entities.OfType<Weapon>());
        attack.NotifySpawn();
        attack.PostSpawn();
        attack.PreThink();
        attack.DoFrame();
        attack.PostThink();
        machine.PreThink();
        machine.DoFrame();
        machine.PostThink();
        Assert.Equal(0, machine.Health.Floor());
        Assert.True(machine.Alive);
        Assert.False(attack.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, false, 1)]
    [InlineData(0, true, 2)]
    [InlineData(39, true, 1)]
    [InlineData(40, true, 0)]
    public void X2RideChaserMotionTrailUsesTheGroundClockAndIndependentSmallSlots(int busy, bool boost, int count)
    {
        var (player, vehicle) = ChaserArena();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < busy; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        for (int tick = 0; tick < 24; tick++) VisitChaser(vehicle, player, tick);
        IEnumerable<Sprite> Trails() => engine.Entities.OfType<Sprite>()
            .Where(s => s.UpdateAfterCamera && s.ControllerPriority is >= 200 and < 240);
        Assert.Empty(Trails());
        var origin = vehicle.PixelOrigin;
        VisitChaser(vehicle, player, 24, boost ? Keys.DASH : Keys.NONE);
        var effects = Trails().OrderBy(e => e.ControllerPriority).ToArray();
        Assert.Equal(count, effects.Length);
        Assert.Equal(FixedSingle.FromSubpixels(boost ? 800 : 672), vehicle.Velocity.X);
        foreach (var effect in effects)
        {
            Assert.Equal(origin, effect.Origin);
            effect.NotifySpawn();
            effect.PostSpawn();
            effect.PreThink();
            // Match BaseEngine.InitializeLateSpawns, then finish the late pass.
            effect.PostThink();
            Assert.False(effect.Visible);
        }
        var start = vehicle.PixelOrigin;
        for (int age = 1; age <= 9; age++)
        {
            VisitChaser(vehicle, player, 24 + age);
            for (int i = 0; i < effects.Length; i++)
            {
                var effect = effects[i];
                if (effect.MarkedToRemove) continue;
                effect.PreThink();
                effect.DoFrame();
                effect.PostThink();
                Assert.Equal(age == (i == 0 ? 7 : 9), effect.MarkedToRemove);
                if (effect.MarkedToRemove) continue;
                Assert.True(effect.Visible);
                Assert.Equal(origin + vehicle.PixelOrigin - start, effect.Origin);
                Assert.Equal(i == 0 ? System.Math.Min(age / 2, 2) : 3 + System.Math.Min(age / 2, 3) % 2,
                    effect.CurrentAnimation.CurrentFrame);
            }
        }
    }

    [Fact]
    public void X2RideChaserMotionCameraClampsOnlyTheHullAfterRiderSynchronization()
    {
        var (player, vehicle) = ChaserArena();
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        engine.Camera.NoConstraints = engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new Box(480, 5300, 382, 360);
        VisitChaser(vehicle, player, 22);
        Assert.Equal(new Vector(847.5, 5523.25), player.Origin);
        Assert.Equal(new Vector(846.75, 5523), vehicle.Origin);
    }

    [Fact]
    public void X2RideChaserMotionTraceReportsTheInvisibleReleaseWithoutClaimingMoreSlots()
    {
        var (player, vehicle) = ChaserArena();
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        JsonElement Observe(Entity actor) => JsonSerializer.SerializeToElement(
            MovieSceneActors.Describe(OriginalGame.X2, actor, [dispatcher]), JsonSerializerOptions.Web);
        for (int tick = 0; tick < 22; tick++) VisitChaser(vehicle, player, tick);
        var before = engine.Entities.Count;
        Assert.Equal(JsonValueKind.Object, Observe(vehicle).ValueKind);
        Assert.Equal(0x0CC8, Observe(vehicle).GetProperty("ownedSlots")[0].GetInt32());
        Assert.True(Observe(vehicle).GetProperty("controller").GetProperty("mounted").GetBoolean());
        Assert.Equal(before, engine.Entities.Count);
        VisitChaser(vehicle, player, 22, Keys.UP, Keys.JUMP);
        var attack = Assert.Single(engine.Entities.OfType<Weapon>());
        attack.NotifySpawn();
        attack.PostSpawn();
        attack.PreThink();
        attack.DoFrame();
        attack.PostThink();
        Assert.False(attack.Visible);
        Assert.False(Observe(vehicle).GetProperty("controller").GetProperty("mounted").GetBoolean());
        Assert.Equal(0x25, Observe(attack).GetProperty("dispatch").GetInt32());
        Assert.Equal(0x10D8, Observe(attack).GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(0x0CC8, Observe(attack).GetProperty("controller").GetProperty("owner").GetInt32());
    }
}
