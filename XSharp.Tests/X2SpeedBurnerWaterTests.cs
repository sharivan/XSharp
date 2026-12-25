using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Serialization;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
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
