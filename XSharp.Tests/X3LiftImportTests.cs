using System.Buffers.Binary;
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
}
