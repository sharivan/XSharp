using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Serialization;
using XSharp.Tools.Enemies;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void X2SpeedBurnerLaunchUsesPlayerTileWaterBeforeMotion(bool charged, bool wetBefore)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded: false);
        engine.World.ForegroundLayout.AddMap((wetBefore ? 64 : 112, 96), CollisionData.WATER);
        player.Origin = (64, 100);
        player.SetFiringPose(PlayerState.WALK, Direction.RIGHT, 0);
        Assert.Equal(wetBefore, player.WorldCollider.Underwater);
        var cues = new List<int>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        player.Origin = (112, 103);
        Assert.Equal(!wetBefore, player.WorldCollider.Underwater);
        CompleteX2LaunchMotion(player, shot);

        if (charged)
        {
            Assert.Equal(!wetBefore, shot.Visible);
            return;
        }
        Assert.False(((IX2SpeedBurnerTerrain)shot).IsWater(shot.Origin));
        Assert.Equal(wetBefore, shot.OrdinaryState.Water);
        Assert.Equal(wetBefore ? 14 : 2, shot.OrdinaryState.Routine);
        Assert.Contains(wetBefore ? 0x39 : 0x38, cues);
        if (!wetBefore)
        {
            // The next primary dispatch ignores the now-wet player.
            AdvanceSpecialSlot(shot);
            Assert.False(shot.OrdinaryState.Water);
        }
    }

    [Theory]
    [InlineData(0x0D, true)]
    [InlineData(0x4D, true)]
    [InlineData(0x4E, true)]
    [InlineData(0x8E, true)]
    [InlineData(0xCD, true)]
    [InlineData(0xCE, true)]
    [InlineData(0x4C, false)]
    [InlineData(0x4F, false)]
    [InlineData(0x81, false)]
    public void X2SpeedBurnerMasksOnlyTheWaterProbe(int code, bool wet)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded: false);
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((160, 96), (CollisionData)code);
        layout.AddMap((160, 128), (CollisionData)code);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        shot.NotifySpawn();
        shot.PostSpawn();
        IX2SpeedBurnerTerrain terrain = shot;
        Assert.Equal(wet, terrain.IsWater((168, 104)));
        Assert.Equal((byte)code, terrain.MaterialBelow((168, 104)));
    }

    [Theory]
    [InlineData(115.75, true)]
    [InlineData(116.0, false)]
    public void X2SpeedBurnerAuraChecksTheMovingLineOnlyAfterInitialization(double y, bool visible)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded: false);
        PrepareCrabWater();
        engine.Camera.LeftTop = (0, 0);
        player.Origin = (136, y);
        Assert.False(player.WorldCollider.Underwater);
        Assert.Equal(!visible, player.Underwater);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 0L);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.Visible);
        AdvanceSpecialSlot(shot);
        Assert.Equal(visible, shot.Visible);
    }

    [Theory]
    [InlineData(false, false, 1, true)]
    [InlineData(true, true, 1, true)]
    [InlineData(true, true, 0, false)]
    [InlineData(true, false, 2, true)]
    [InlineData(true, false, 1, false)]
    public void OptionalEffectAdmissionReservesOnlyMissingEntities(bool slots, bool cached, int free, bool admitted)
    {
        engine.UseOriginalObjectSlots = slots;
        var existing = cached ? SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool : null;
        while (engine.Entities.Count < Consts.MAX_ENTITIES - free)
            engine.Entities.Create<LogicalTimer>();
        int count = engine.Entities.Count;

        Assert.Equal(admitted, SnesObjectPoolController.TryGetEffectPool(engine, 0x1818, 32, 40, out var pool));
        Assert.Equal(count + (admitted && slots && !cached ? 1 : 0), engine.Entities.Count);
        if (admitted && cached)
            Assert.Same(existing, pool);
        Assert.Equal(admitted && slots, pool != null);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstVaporRequestNeedsRoomForBothPoolAndEffect(bool scatter)
    {
        ConsoleForTest();
        engine.UseOriginalObjectSlots = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x7926));
        while (engine.Entities.Count < Consts.MAX_ENTITIES - 1)
            engine.Entities.Create<LogicalTimer>();
        int count = engine.Entities.Count;
        var seed = engine.RNG.Value;

        engine.EmitX2WaterVapor((23, 42), Direction.LEFT, 0, scatter);

        Assert.Equal(count, engine.Entities.Count);
        Assert.DoesNotContain(engine.Entities, e => e is X2WaterVaporEffect);
        Assert.Equal(seed, engine.RNG.Value);
    }
}

public sealed class X2SpeedBurnerWaterTests
{
    private sealed class SpeedBurnerRomFactAttribute : FactAttribute
    {
        public SpeedBurnerRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Requires the X2 USA reference image.";
        }
    }

    [SpeedBurnerRomFact]
    public void X2SpeedBurnerWaterChecksMatchPlayerCollisionAndWeaponDispatch()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        foreach (int id in new[] { 0x0D, 0x0E })
        {
            Assert.Equal(0xD0F1, rom.Number(0x88D044 + id * 2, 2));
            Assert.Equal(0xD4EB, rom.Number(0x88D1AA + id * 2, 2));
        }
        foreach (int address in new[] { 0x88D0CB, 0x88D231, 0x88D0F8, 0x88D4F2 })
        {
            Assert.Equal(1, rom.Number(address - 1));
            Assert.Equal(address is 0x88D0CB or 0x88D231 ? 0x1C : 0x0C, rom.Number(address));
            Assert.Equal(0x0A48, rom.Number(address + 1, 2));
        }
        Assert.Equal(0xB018, rom.Number(0x82AE39, 2));
        Assert.Equal(0xB01D, rom.Number(0x82AE66, 2));
        foreach (int address in new[] { 0x82B018, 0x82B0A7, 0x82B0E1 })
            Assert.Equal(0x0A48, rom.Number(address + 1, 2));
        Assert.Equal(0x3F29, rom.Number(0x82B023, 2));
        Assert.Equal(0x33C9, rom.Number(0x82AF8A, 2));
        Assert.Equal(0x1F40, rom.Number(0x82B030, 2));
        Assert.Equal(0x1F40, rom.Number(0x82B0E9, 2));
    }

    [Fact]
    public void RecordedNativePlumesAndVaporMatchEveryAdmittedCoordinateVelocityQueueAndImage()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "SpeedBurner", "native-water.json")));
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", source.RootElement.GetProperty("romSha1").GetString());
        int plumeUpdates = 0, vaporUpdates = 0;
        foreach (var actor in source.RootElement.GetProperty("plumes").EnumerateArray())
        {
            var plume = new X2SpeedBurnerPlumeControl();
            plume.Begin(new(FixedSingle.FromSubpixels(actor.GetProperty("x").GetInt32()),
                FixedSingle.FromSubpixels(actor.GetProperty("y").GetInt32())), actor.GetProperty("lower").GetBoolean());
            foreach (var update in actor.GetProperty("updates").EnumerateArray())
            {
                plume.Step(update.GetProperty("ownerAlive").GetBoolean(), update.GetProperty("ownerDelta").GetInt32(),
                    update.GetProperty("frame").GetInt64(), 0, 784);
                Assert.True(plume.Alive);
                Assert.Equal(update.GetProperty("x").GetInt32(), plume.Origin.X.RawValue >> 8);
                Assert.Equal(update.GetProperty("y").GetInt32(), plume.Origin.Y.RawValue >> 8);
                Assert.Equal(update.GetProperty("vx").GetInt32(), plume.Velocity.X.RawValue >> 8);
                Assert.Equal(update.GetProperty("vy").GetInt32(), -(plume.Velocity.Y.RawValue >> 8));
                Assert.Equal(update.GetProperty("queue").GetInt32(), plume.DrawQueue);
                Assert.Equal(update.GetProperty("image").GetInt32(), plume.Image);
                Assert.Equal(update.GetProperty("frame").GetInt64() % 4 == 0, plume.BubbleRequested);
                plumeUpdates++;
            }
        }
        foreach (var actor in source.RootElement.GetProperty("vapor").EnumerateArray())
        {
            var vapor = new X2WaterVaporControl();
            vapor.Begin(new(FixedSingle.FromSubpixels(actor.GetProperty("x").GetInt32()),
                FixedSingle.FromSubpixels(actor.GetProperty("y").GetInt32())), actor.GetProperty("compact").GetBoolean());
            bool first = true;
            foreach (var update in actor.GetProperty("updates").EnumerateArray())
            {
                if (!first) vapor.Step(0, 784);
                first = false;
                Assert.True(vapor.Alive);
                Assert.Equal(update.GetProperty("x").GetInt32(), vapor.Origin.X.RawValue >> 8);
                Assert.Equal(update.GetProperty("y").GetInt32(), vapor.Origin.Y.RawValue >> 8);
                Assert.Equal(update.GetProperty("vx").GetInt32(), vapor.Velocity.X.RawValue >> 8);
                Assert.Equal(update.GetProperty("vy").GetInt32(), -(vapor.Velocity.Y.RawValue >> 8));
                Assert.Equal(update.GetProperty("image").GetInt32(), vapor.Image);
                vaporUpdates++;
            }
        }
        Assert.Equal(60, plumeUpdates); Assert.Equal(400, vaporUpdates);
    }

    [Theory]
    [InlineData(true, 128, 128, 4)]
    [InlineData(false, -128, -128, 0)]
    public void OppositePlumesStartThreePixelsApartFromTheCenterAndFollowIntegerOwnerMotion(
        bool lower, int vx, int vy, int queue)
    {
        var plume = new X2SpeedBurnerPlumeControl();
        plume.Begin((100, 100), lower);
        plume.Step(true, 5, 4, 0, 0);
        Assert.True(plume.Alive); Assert.True(plume.Visible); Assert.True(plume.BubbleRequested);
        Assert.Equal(105 * 256 + vx, plume.Origin.X.RawValue >> 8);
        Assert.Equal((lower ? 103 : 97) * 256 + vy, plume.Origin.Y.RawValue >> 8);
        Assert.Equal(queue, plume.DrawQueue); Assert.Equal(6, plume.Image);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheSixteenUpdateOrbitClosesAndNeverAdvancesTheLaunchAnimation(bool lower)
    {
        var plume = new X2SpeedBurnerPlumeControl();
        plume.Begin(new(FixedSingle.FromSubpixels(100 * 256 + 77), FixedSingle.FromSubpixels(100 * 256 + 91)), lower);
        var initial = plume.Origin;
        for (int frame = 1; frame <= 16; frame++)
        {
            plume.Step(true, 5, frame, 0, 0);
            Assert.Equal(frame % 4 == 0, plume.BubbleRequested);
            Assert.Equal(6, plume.Image);
        }
        Assert.Equal(initial + (80, 0), plume.Origin);
    }

    [Fact]
    public void ParentRemovalAndThePreviousDrawWindowRetireThePlumeBeforeItCanEmitAgain()
    {
        var plume = new X2SpeedBurnerPlumeControl();
        plume.Begin((100, 100), true); plume.Step(false, 5, 4, 0, 0);
        Assert.False(plume.Alive); Assert.False(plume.BubbleRequested);
        plume.Begin((1000, 100), false); plume.Step(true, 5, 1, 0, 0);
        Assert.True(plume.Alive); Assert.False(plume.Visible);
        plume.Step(true, 5, 4, 0, 0); Assert.False(plume.Alive); Assert.False(plume.BubbleRequested);
    }

    [Theory]
    [InlineData(false, 24, 16, 3)]
    [InlineData(true, 7, 8, 0)]
    public void VaporInitializationDoesNotMoveOrDrawAndOldTerminalMarkersEndItsLifetime(
        bool compact, int moves, int acceleration, int firstImage)
    {
        var vapor = new X2WaterVaporControl(); vapor.Begin((100, 100), compact);
        Assert.True(vapor.Alive); Assert.False(vapor.Draw); Assert.Equal(firstImage, vapor.Image);
        for (int step = 1; step <= moves; step++)
        {
            vapor.Step(0, 0); Assert.True(vapor.Alive); Assert.True(vapor.Draw);
            Assert.Equal(-acceleration * step, vapor.Velocity.Y.RawValue >> 8);
            Assert.Equal(100 * 256 - acceleration * step * (step + 1) / 2, vapor.Origin.Y.RawValue >> 8);
            Assert.Equal(100, vapor.Origin.X.Floor());
        }
        Assert.Equal(compact ? 2 : 31, vapor.Image);
        var before = vapor.Origin; vapor.Step(0, 0);
        Assert.False(vapor.Alive); Assert.False(vapor.Draw); Assert.Equal(before, vapor.Origin);
    }

    [Fact]
    public void OffscreenVaporStillAdvancesAndRetiresThroughItsOwnScript()
    {
        var vapor = new X2WaterVaporControl(); vapor.Begin((1000, 100));
        for (int i = 0; i < 24; i++) { vapor.Step(0, 0); Assert.True(vapor.Alive); Assert.False(vapor.Draw); }
        vapor.Step(0, 0); Assert.False(vapor.Alive);
    }

    [Fact]
    public void SnapshotRetainsBothIndependentScriptAndOrbitClocks()
    {
        var plume = new X2SpeedBurnerPlumeControl(); plume.Begin((100, 100), false);
        var vapor = new X2WaterVaporControl(); vapor.Begin((120, 100));
        for (int i = 0; i < 9; i++) { plume.Step(true, 3, i, 0, 0); vapor.Step(0, 0); }
        using var bytes = new MemoryStream(); using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(plume); serializer.WriteObject(vapor); bytes.Position = 0;
        var copiedPlume = (X2SpeedBurnerPlumeControl)serializer.ReadObject();
        var copiedVapor = (X2WaterVaporControl)serializer.ReadObject();
        for (int i = 9; i < 40; i++)
        {
            plume.Step(i < 24, 3, i, 0, 0); copiedPlume.Step(i < 24, 3, i, 0, 0);
            vapor.Step(0, 0); copiedVapor.Step(0, 0);
            Assert.Equal((plume.Alive, plume.Visible, plume.Origin, plume.Velocity, plume.DrawQueue, plume.BubbleRequested),
                (copiedPlume.Alive, copiedPlume.Visible, copiedPlume.Origin, copiedPlume.Velocity, copiedPlume.DrawQueue, copiedPlume.BubbleRequested));
            Assert.Equal((vapor.Alive, vapor.Draw, vapor.Origin, vapor.Velocity, vapor.Image),
                (copiedVapor.Alive, copiedVapor.Draw, copiedVapor.Origin, copiedVapor.Velocity, copiedVapor.Image));
        }
    }
}
