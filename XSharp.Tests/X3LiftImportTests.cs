using System.Buffers.Binary;
using Moq;
using Moq.Protected;
using XSharp.Engine.World;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private VerticalLift PrepareLiftImport(bool bounded, Vector? origin = null, int travel = 280)
    {
        PrepareTerrainGroup(bounded, 0);
        PrepareFacingSprite<VerticalLift>(nameof(VerticalLift), "Wide", 4);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        sheet.AddFrameSquence("Narrow").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var lift = engine.Entities.Create<VerticalLift>(new
        {
            Origin = origin ?? new Vector(1224, 2736), Travel = travel, RequiresProgress = true, KillOnOffscreen = false
        }).Target;
        lift.Place();
        return lift;
    }

    [Theory]
    [InlineData(280, 1, 3, 0, 2)]
    [InlineData(-280, 0, 2, 1, 3)]
    public void LiftDeckSelectsTheDirectionAndMotionPose(int travel, int idle, int outgoing, int waiting, int returning)
    {
        var lift = PrepareLiftImport(false, travel: travel);
        lift.Spawn();
        FinishSpawn(lift);
        Assert.Equal(travel, lift.Travel);
        Assert.Equal(idle, lift.CurrentAnimation.CurrentFrame);
        lift.RestoreTrip(true, false, 0, false, false);
        Assert.Equal(outgoing, lift.CurrentAnimation.CurrentFrame);
        lift.RestoreTrip(false, true, 144, false, false);
        Assert.Equal(waiting, lift.CurrentAnimation.CurrentFrame);
        lift.RestoreTrip(true, true, 0, false, false);
        Assert.Equal(returning, lift.CurrentAnimation.CurrentFrame);
        Assert.False(lift.Animating);
        Assert.Equal(64, lift.Hitbox.Width.Floor());
    }

    [Theory]
    [InlineData(0, 1104, 1696, 1152, false)]
    [InlineData(0, 1104, 1696, 1152, true)]
    [InlineData(1, 3664, 1184, 3712, true)]
    public void VileLiftChecksPowerBoardingAndUpperStop(int shaft, int x, int y, int center, bool powered)
    {
        PrepareTerrainGroup(false, 0);
        PrepareFacingSprite<VileShaftRock>("X3CrawfishFloorFragment", "Original", 6);
        PrepareFacingSprite<VileLift>(nameof(VileLift), "Original", 4);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)9);
        var route = powered ? XSharp.Engine.Levels.StageVariant.CatfishDefeated : XSharp.Engine.Levels.StageVariant.Original;
        typeof(BaseEngine).GetProperty("CurrentLevelDefinition")!.SetValue(engine, XSharp.Engine.Levels.LevelDefinition.FromFile("09.xlevel", route));
        var lift = Assert.IsType<VileLift>(engine.AddObjectEvent(0x31, (ushort)shaft, new Vector(x, y)));
        lift.Spawn();
        FinishSpawn(lift);
        Assert.Equal(center, lift.Origin.X.Floor());
        Assert.False(lift.KillOnOffscreen);
        if (!powered)
        {
            for (int i = 0; i < 200; i++) lift.Advance(true);
            Assert.Equal(VileLift.Phase.Unpowered, lift.State);
            Assert.Equal(0, lift.Image);
            Assert.Equal(y, lift.Origin.Y.Floor());
            return;
        }
        lift.Advance(true);
        for (int i = 0; i < 10; i++) lift.Advance(true);
        Assert.Equal(1, lift.Image);
        lift.Advance(false);
        Assert.Equal(VileLift.Phase.Waiting, lift.State);
        lift.Advance(true);
        for (int i = 0; i < 95; i++) lift.Advance(true);
        Assert.Equal(VileLift.Phase.Starting, lift.State);
        lift.Advance(true);
        Assert.Equal(VileLift.Phase.Rising, lift.State);
        Assert.Equal(y, lift.Origin.Y.Floor());
        for (int i = 0; i < 551; i++) lift.Advance(false);
        Assert.Equal(y - 827, lift.Origin.Y.Floor());
        lift.Advance(false);
        Assert.Equal(VileLift.Phase.Stopped, lift.State);
        Assert.Equal(0, lift.Image);
    }

    [Theory]
    [InlineData(0, 3976, 5, 8)]
    [InlineData(1, 4200, 10, 10)]
    [InlineData(2, 4504, 14, 8)]
    public void FortressFloorChecksTheHalfOpenRangeAndPatchSequence(int section, int x, int radius, int count)
    {
        PrepareTerrainGroup(false, 0);
        PrepareFacingSprite<VileFloor>(nameof(VileFloor), "Original", 1);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)9);
        var block = Assert.IsType<VileFloor>(engine.AddObjectEvent(0x39, (ushort)section, new Vector(x, 424)));
        block.Spawn();
        FinishSpawn(block);
        Assert.Equal((x, 423), (block.Origin.X.Floor(), block.Origin.Y.Floor()));
        Assert.False(block.Visible);
        Assert.False(block.InRange(-radius - 1));
        Assert.True(block.InRange(-radius));
        Assert.True(block.InRange(radius - 1));
        Assert.False(block.InRange(radius));
        Assert.Equal(count, block.BlockCount);
        int[] expected = section == 0 ? [73, 73, 72, 73, 73, 73, 72, 73] : new int[count];
        Assert.Equal(expected, Enumerable.Range(0, count).Select(block.Replacement));
    }

    private static byte[] LiftRam()
    {
        // Catfish opening, sample 542. The other lift at X=1224 is 1272 pixels higher.
        var ram = new byte[8192];
        var row = ram.AsSpan(0xD58, 64);
        row[0] = 1;
        row[1] = row[2] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(row[5..], 1224);
        row[7] = 240;
        BinaryPrimitives.WriteUInt16LittleEndian(row[8..], 2736);
        row[10] = 0x26;
        row[11] = 0x84;
        row[0x2C] = 0x81;
        row[0x35] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(row[0x37..], 2736);
        ram[0xA04] = 4;
        return ram;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3LiftImportResumesMotionAndSupportWithoutReboarding(bool bounded)
    {
        var lift = PrepareLiftImport(bounded);
        var other = engine.Entities.Create<VerticalLift>(new { Origin = new Vector(1224, 1464), Travel = -656 }).Target;
        other.Place();
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(other));
        other.Spawn();
        FinishSpawn(other);
        var ram = LiftRam();
        engine.RestoreX3Terrain(ram);
        Assert.False(other.Alive || other.Spawning);
        Assert.True(lift.Alive && lift.InTransit && !lift.Returning);
        Assert.Equal(bounded ? 0xD58 : 0, lift.CameraEventSlotAddress);
        Assert.Equal(new Vector(1224, 2736.9375), lift.Origin);
        Assert.Equal(Direction.DOWN, lift.GetPlayerSolidContact(null).BlockingSides);
        lift.PreThink();
        lift.DoFrame();
        Assert.Equal(new Vector(1224, 2737.875), lift.Origin);
        if (bounded) Assert.Equal(14, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3LiftImportRestoresTheRecordedLifetime(bool bounded)
    {
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X3_OPENING") is not { Length: > 0 } folder) return;
        var scene = File.ReadAllBytes(Path.Combine(folder, "scene-memory.bin"));
        var lift = PrepareLiftImport(bounded);
        for (int i = 495; i <= 603; i++)
        {
            var ram = scene.AsSpan(8192 * i, 8192);
            engine.RestoreX3Terrain(ram);
            Assert.Equal(i == 495, lift.Spawning);
            Assert.Equal(i is >= 496 and <= 602, lift.Alive);
            if (lift.Alive) Assert.Equal(ram[0xD6F] & 127, lift.CurrentAnimation.CurrentFrame);
            Assert.Equal(bounded && i < 603 ? 0xD58 : 0, lift.CameraEventSlotAddress);
            if (i == 603) continue;
            Assert.Equal((ram[0xD66] & 0x80) != 0, lift.Visible);
            Assert.Equal(i is >= 541 and <= 601, lift.InTransit);
            Assert.False(lift.Returning);
            Assert.Equal(0, lift.Delay);
            Assert.Equal(i is >= 541 and <= 545 ? Direction.DOWN : Direction.NONE,
                lift.GetPlayerSolidContact(null).BlockingSides);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(ram[0xD60..]);
            Assert.Equal(new Vector(1224, y + ram[0xD5F] / 256.0), lift.Origin);
            if (i == 602)
            {
                lift.PreThink();
                lift.DoFrame();
                Assert.True(lift.MarkedToRemove);
            }
        }
    }

    [Fact]
    public void X3LiftSubmitsAfterInitializationAndCanReappearBeforeRetirement()
    {
        var lift = PrepareLiftImport(false);
        var corner = new Vector(engine.Camera.Left.Floor(), engine.Camera.Top.Floor());
        lift.Spawn();
        Assert.False(lift.Visible);
        FinishSpawn(lift);
        lift.KillOnOffscreen = true;
        void Check(int y, bool visible)
        {
            lift.Origin = corner + (200, y);
            lift.PreThink();
            lift.DoFrame();
            Assert.True(lift.Alive && !lift.MarkedToRemove);
            Assert.Equal(visible, lift.Visible);
        }
        Check(152, false);
        Check(152, true);
        Check(255, true);
        Check(257, false);
        Check(287, false);
        Check(255, true);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0x81)]
    public void X3LiftImportRestoresSubmissionAndRefreshesItOnTheNextDispatch(byte flags)
    {
        var lift = PrepareLiftImport(true);
        var ram = LiftRam();
        ram[0xD66] = flags;
        engine.RestoreX3Terrain(ram);
        Assert.Equal(flags != 0, lift.Visible);
        lift.Origin = new Vector(engine.Camera.Left.Floor() + 200, engine.Camera.Top.Floor() + 152);
        lift.PreThink();
        lift.DoFrame();
        Assert.True(lift.Visible);
    }

    [Fact]
    public void X3LiftImportDoesNotReuseAnUninitializedSlotsCooldown()
    {
        var lift = PrepareLiftImport(true);
        var ram = LiftRam();
        var row = ram.AsSpan(0xD58, 64);
        row[1] = 0;
        row[0x36] = 145;
        row[0x37] = 99;
        engine.RestoreX3Terrain(ram);
        Assert.True(lift.Spawning);
        Assert.False(lift.Alive || lift.InTransit || lift.Returning);
        Assert.Equal(0, lift.Delay);
        Assert.Equal(Direction.NONE, lift.GetPlayerSolidContact(null).BlockingSides);
        engine.RestoreX3Terrain(LiftRam());
        Assert.True(lift.InTransit && lift.Alive && !lift.Spawning);
        Assert.Equal(14, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Fact]
    public void X3LiftImportKeepsAnOffscreenSlotUntilTheNextDispatch()
    {
        var lift = PrepareLiftImport(true);
        engine.RestoreX3Terrain(LiftRam());
        lift.KillOnOffscreen = true;
        lift.PreThink();
        lift.DoFrame();
        Assert.False(lift.Visible || lift.MarkedToRemove);
        Assert.Equal(14, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
        lift.PreThink();
        lift.DoFrame();
        Assert.True(lift.MarkedToRemove);
        Assert.Equal(15, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Fact]
    public void X3LiftImportRestoresEndpointAndDiscardsStaleSupport()
    {
        var lift = PrepareLiftImport(true);
        var ram = LiftRam();
        var row = ram.AsSpan(0xD58, 64);
        row[2] = 4;
        row[0x35] = 0;
        row[0x36] = 123;
        ram[0xA04] = 0;
        BinaryPrimitives.WriteUInt16LittleEndian(row[8..], 3017);
        engine.RestoreX3Terrain(ram);
        Assert.True(lift.Alive && lift.Returning && !lift.InTransit);
        Assert.Equal(new Vector(1224, 3017.9375), lift.Origin);
        Assert.Equal(123, lift.Delay);
        Assert.Equal(Direction.NONE, lift.GetPlayerSolidContact(null).BlockingSides);
        lift.PreThink();
        lift.DoFrame();
        Assert.Equal(122, lift.Delay);
        engine.RestoreX3Terrain(new byte[8192]);
        Assert.False(lift.Alive || lift.Spawning);
        Assert.Equal(15, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(0, false, 1152, 1696)]
    [InlineData(0, true, 1152, 1696)]
    [InlineData(1, false, 3712, 1184)]
    [InlineData(1, true, 3712, 1184)]
    public void VileShaftAllocatesTheGeneratorBeforePowerIsChecked(int shaft, bool powered, int center, int home)
    {
        PrepareTerrainGroup(true, 0);
        PrepareFacingSprite<VileShaftRock>("X3CrawfishFloorFragment", "Original", 6);
        PrepareFacingSprite<VileLift>(nameof(VileLift), "Original", 4);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)9);
        var route = powered ? XSharp.Engine.Levels.StageVariant.CatfishDefeated : XSharp.Engine.Levels.StageVariant.Original;
        typeof(BaseEngine).GetProperty("CurrentLevelDefinition")!.SetValue(engine, XSharp.Engine.Levels.LevelDefinition.FromFile("09.xlevel", route));
        var lift = Assert.IsType<VileLift>(engine.AddObjectEvent(0x31, (ushort)shaft, new Vector(center - 48, home)));
        lift.Spawn();
        FinishSpawn(lift);
        var generator = Assert.IsAssignableFrom<Sprite>(Assert.Single(engine.Entities.OfType<INativeProjectileContact>()
            .Where(shot => shot.NativeProjectileId == 0x16)));
        Assert.Equal(0x1318, generator.CameraEventSlotAddress);
        Assert.Equal(new Vector(center, home), generator.Origin);
        Assert.Equal(7, SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.FreeCount);
    }

    private (VileLift Lift, VileShaftRock Source) PrepareRockShaft(int reserved = 0, bool bounded = true)
    {
        PrepareTerrainGroup(bounded, 0);
        PrepareVictoroidEffects();
        var fragments = typeof(XSharp.Engine.Entities.Effects.X3WeaponFragment);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[fragments.AssemblyQualifiedName!] =
            new(fragments) { Called = true };
        PrepareFacingSprite<VileShaftRock>("X3CrawfishFloorFragment", "Original", 6);
        PrepareFacingSprite<VileLift>(nameof(VileLift), "Original", 4);
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)9);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine);
        for (int i = 0; i < reserved; i++)
            Assert.True(pool.Pool.TryAllocate(3000 + i, out _));
        engine.Camera.SetOrigin(1152, 1464, false);
        Assert.Equal(new Vector(1024, 1336), engine.WorldCameraLeftTop);
        var lift = Assert.IsType<VileLift>(engine.AddObjectEvent(0x31, 0, new Vector(1104, 1696)));
        lift.Spawn();
        FinishSpawn(lift);
        engine.RNG.UpdateSeed(0x1234);
        var source = engine.Entities.OfType<VileShaftRock>().SingleOrDefault();
        if (source != null)
        {
            FinishSpawn(source);
            VisitRock(source);
            Assert.False(source.Visible || source.CheckTouchingEntities);
            Assert.True(source.ExcludeFromShieldScan);
            Assert.Equal(1, source.Delay);
        }
        return (lift, source);
    }

    private static void VisitRock(VileShaftRock rock)
    {
        rock.PreThink();
        rock.DoFrame();
    }

    private VileShaftRock FirstRock(VileShaftRock source)
    {
        VisitRock(source);
        Assert.Equal(90, source.Delay);
        Assert.Equal(0xA30D, engine.RNG.Value);
        var rock = Assert.Single(engine.Entities.OfType<VileShaftRock>().Where(r => !r.Generator));
        Assert.Equal(new Vector(1130, 1366), rock.Origin);
        FinishSpawn(rock);
        return rock;
    }

    [Theory]
    [InlineData(-81, 96, false)]
    [InlineData(-80, 96, true)]
    [InlineData(79, 671, true)]
    [InlineData(80, 671, false)]
    [InlineData(0, 95, false)]
    [InlineData(0, 672, false)]
    public void VileShaftUsesStationaryHalfOpenWindow(int dx, int height, bool launch)
    {
        var (lift, source) = PrepareRockShaft();
        var player = Target();
        player.Origin = (1152 + dx, 1696 - height);
        lift.Origin -= (0, 96);
        VisitRock(source);
        Assert.Equal(new Vector(1152, 1696), source.Origin);
        Assert.Equal(launch ? 90 : 1, source.Delay);
        Assert.Equal(launch ? 0xA30D : 0x1234, engine.RNG.Value);
        var rocks = engine.Entities.OfType<VileShaftRock>().Where(r => !r.Generator);
        if (launch) Assert.Equal(new Vector(1130, 1568 - height), Assert.Single(rocks).Origin);
        else Assert.Empty(rocks);
    }

    [Fact]
    public void VileShaftFullGeneratorRequestDoesNotRetry()
    {
        var (lift, source) = PrepareRockShaft(8);
        Assert.Null(source);
        SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.Release(3000, default);
        for (int i = 0; i < 4; i++)
        {
            lift.PreThink();
            lift.DoFrame();
        }
        Assert.Empty(engine.Entities.OfType<VileShaftRock>());
        Assert.Equal(0x1234, engine.RNG.Value);
    }

    [Fact]
    public void VileShaftFullRockRequestStillDrawsDelayOnly()
    {
        var (_, source) = PrepareRockShaft(7);
        Target().Origin = (1152, 1494);
        VisitRock(source);
        Assert.Equal(60, source.Delay);
        Assert.Equal(0x366A, engine.RNG.Value);
        Assert.Single(engine.Entities.OfType<VileShaftRock>());
    }

    [Fact]
    public void VileShaftEarlierRecordWaitsForItsNextVisitAndRetainsFractions()
    {
        var (_, source) = PrepareRockShaft(1);
        Target().Origin = (1152, 1494);
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        pool.Release(3000, new Vector(10.25, 10.5));
        VisitRock(source);
        var rock = Assert.Single(engine.Entities.OfType<VileShaftRock>().Where(r => !r.Generator));
        Assert.False(rock.InitializeInCurrentUpdate);
        Assert.Equal(0x1318, rock.CameraEventSlotAddress);
        FinishSpawn(rock);
        Assert.Equal(0xA30D, engine.RNG.Value);
        VisitRock(rock);
        Assert.Equal(5, rock.Image);
        Assert.Equal(0xE9F6, engine.RNG.Value);
        Assert.Equal(new Vector(1130.25, 1366.5), rock.Origin);
        VisitRock(rock);
        Assert.Equal(new Vector(1130.25, 1370.5), rock.Origin);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VileShaftFallDrawsOnceAndRetiresQuietlyOnTheNextVisit(bool bounded)
    {
        var (_, source) = PrepareRockShaft(bounded: bounded);
        Target().Origin = (1152, 1494);
        var rock = FirstRock(source);
        Assert.True(rock.InitializeInCurrentUpdate);
        Assert.Equal(bounded ? 0x1358 : 0, rock.CameraEventSlotAddress);
        Assert.False(rock.Visible);
        Assert.Equal(0xE9F6, engine.RNG.Value);
        Assert.Equal(5, rock.Image);
        Assert.Equal((byte?)4, rock.OriginalObjectPalette);
        Assert.Equal((byte?)4, rock.ReleasedQueue);
        Assert.Equal(16, rock.Hitbox.Width.Floor());
        Assert.Equal(new Vector(0, 4), rock.Velocity);
        for (int i = 1; i <= 57; i++)
        {
            VisitRock(rock);
            Assert.True(rock.Visible && rock.CheckTouchingEntities);
            Assert.Equal(new Vector(1130, 1366 + 4 * i), rock.Origin);
            Assert.Equal(5, rock.Image);
            Assert.Equal(new Vector(0, 4), rock.Velocity);
        }
        VisitRock(rock);
        Assert.False(rock.Visible || rock.CheckTouchingEntities || rock.MarkedToRemove);
        Assert.Equal(new Vector(1130, 1594), rock.Origin);
        VisitRock(rock);
        Assert.True(rock.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<VileRockFragment>());
        if (bounded) Assert.Equal(7, SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.FreeCount);
        for (int i = 1; i < 90; i++)
        {
            VisitRock(source);
            Assert.Equal(90 - i, source.Delay);
            Assert.Equal(0xE9F6, engine.RNG.Value);
        }
        VisitRock(source);
        Assert.Equal(45, source.Delay);
        Assert.Equal(0x39EC, engine.RNG.Value);
        Assert.Equal(new Vector(1143, 1366), Assert.Single(engine.Entities.OfType<VileShaftRock>()
            .Where(r => !r.Generator && !r.MarkedToRemove)).Origin);
    }

    [Theory]
    [InlineData(-47, -2, true)]
    [InlineData(47, 2, true)]
    [InlineData(-48, 0, false)]
    [InlineData(48, 0, false)]
    [InlineData(0, -3, false)]
    [InlineData(0, 3, false)]
    public void VileShaftBreaksAtMovingRoofOnlyAfterMotion(int dx, int dy, bool hit)
    {
        var (lift, source) = PrepareRockShaft();
        Target().Origin = (1152, 1494);
        var rock = FirstRock(source);
        lift.Origin = (1130 + dx, 1370 + 48 + dy);
        VisitRock(rock);
        Assert.Equal(new Vector(1130, 1370), rock.Origin);
        Assert.Equal(!hit, rock.CheckTouchingEntities);
        Assert.True(rock.Visible);
        Assert.Empty(engine.Entities.OfType<VileRockFragment>());
        if (!hit) return;

        VisitRock(rock);
        Assert.True(rock.MarkedToRemove);
        var pieces = engine.Entities.OfType<VileRockFragment>().OrderBy(p => p.NativeSlot.Address).ToArray();
        Assert.Equal(new byte[] { 2, 3, 6, 7 }, pieces.Select(p => p.Selector));
        Assert.Equal(0xE9F6, engine.RNG.Value);
        foreach (var piece in pieces)
        {
            Assert.Equal(rock.Origin, piece.Origin);
            Assert.Equal((byte?)2, piece.ReleasedQueue);
            FinishSpawn(piece);
            Assert.Equal(piece.Selector < 4 ? piece.Selector + 2 : piece.Selector - 4, piece.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VileShaftAcceptedPlayerDamageBreaksTheRockAndRejectedDamageLetsItFall(bool accept)
    {
        var (_, source) = PrepareRockShaft();
        var player = CreateX3ContactTarget();
        player.AcceptContact = accept;
        player.Origin = (1152, 1494);
        var rock = FirstRock(source);
        player.Origin = (1130, 1370);
        VisitRock(rock);
        Assert.Equal(1, Assert.Single(player.Contacts));
        Assert.Equal(accept ? 31 : 32, player.Health.Floor());
        Assert.Equal(!accept, rock.CheckTouchingEntities);
        player.Origin = (1100, 1400);
        VisitRock(rock);
        Assert.Equal(accept, rock.MarkedToRemove);
        Assert.Equal(accept ? 4 : 0, engine.Entities.OfType<VileRockFragment>().Count());
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3SmallExplosionEffect>());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(14, 1)]
    public void VileShaftWeaponHitAddsTheFifthEffectEvenWithOneHpLeft(byte column, int hp)
    {
        var (_, source) = PrepareRockShaft();
        Target().Origin = (1152, 1494);
        var rock = FirstRock(source);
        VisitRock(rock);
        var attack = new GansekiMineAttack(XSharp.Engine.Content.OriginalGame.X3, column) { Alive = true };
        attack.Hurt(rock, 1);
        Assert.True(attack.HitNotified);
        Assert.Equal(hp, rock.Health.Floor());
        Assert.False(rock.CheckTouchingEntities || rock.MarkedToRemove);
        VisitRock(rock);
        Assert.True(rock.MarkedToRemove);
        Assert.Equal(4, engine.Entities.OfType<VileRockFragment>().Count());
        Assert.Equal(rock.Origin, Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.Effects.X3SmallExplosionEffect>()).Origin);
    }

    [Fact]
    public void VileShaftFloorResponseCorrectsYBeforeSpawningThePieces()
    {
        var (_, source) = PrepareRockShaft();
        Target().Origin = (1152, 1494);
        var rock = FirstRock(source);
        // Translate the factory fixture by whole pages into the test room.
        engine.Camera.SetOrigin(128, 184, false);
        rock.Origin = (158, 86);
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        engine.World.ForegroundLayout.AddMap((160, 208), XSharp.Engine.Collision.CollisionData.SOLID);
        for (int i = 1; i <= 27; i++)
        {
            VisitRock(rock);
            Assert.True(rock.CheckTouchingEntities);
            Assert.Equal(86 + 4 * i, rock.Origin.Y.Floor());
        }
        VisitRock(rock);
        Assert.False(rock.CheckTouchingEntities);
        Assert.Equal(new Vector(158, 199), rock.Origin);
        VisitRock(rock);
        Assert.Equal(4, engine.Entities.OfType<VileRockFragment>().Count());
        Assert.All(engine.Entities.OfType<VileRockFragment>(), piece => Assert.Equal(rock.Origin, piece.Origin));
    }
}
