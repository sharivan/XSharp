using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // X3 USA, 0a765fea:tools/parity/test_x3_banks01_03.py,
    // test_vehicle_destruction_offsets_clock_and_terminal_camera_bypass.
    [Theory]
    [InlineData(true, Direction.LEFT, -13)]
    [InlineData(true, Direction.RIGHT, -13)]
    [InlineData(false, Direction.LEFT, 0)]
    [InlineData(false, Direction.RIGHT, -26)]
    public void RideArmorBurstsSampleOccupancyBeforeReleaseAndBypassTheLastCameraGate(
        bool occupied, Direction facing, int basis)
    {
        var (armor, pool) = EjectRideArmor(RideArmorModels.Chimera, facing, occupied, new byte[8192]);
        var dispatch = typeof(ChimeraRideArmor).GetMethod("UpdateVehicle", EjectionFlags)!;
        void Visit(int frame)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)frame);
            engine.RNG.UpdateSeed(0x1234);
            dispatch.Invoke(armor, null);
        }
        Visit(1);
        Assert.Equal(0x1234, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        Visit(8);
        Assert.Equal(0xA30D, engine.RNG.Value);
        var blast = Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(new Vector(112 + basis + 10, 80 + 13), blast.Origin);
        Assert.True(pool.TryGetOwnedSlot(blast.Index, out var slot));
        Assert.Equal(0x18F8, slot.Address);
        Visit(16);
        Assert.Equal(0xE9F6, engine.RNG.Value);
        Assert.Equal(31, pool.FreeCount);

        // Inside the vehicle window, exactly outside the smaller effect window.
        armor.Origin = (320, 80);
        for (int age = 4; age <= 29; age++)
        {
            Visit(age * 16);
            Assert.Equal(0x1234, engine.RNG.Value);
            Assert.Equal(31, pool.FreeCount);
        }
        Visit(480);
        Assert.Equal(0x1234, engine.RNG.Value);
        Assert.Equal(30, pool.FreeCount);
        Assert.Equal(armor.Origin, engine.Entities.OfType<X3SmallExplosionEffect>().Last().Origin);
        Assert.False(armor.MarkedToRemove);
        Visit(481);
        Assert.True(armor.MarkedToRemove || !armor.Alive);
    }

    [Fact]
    public void RideArmorBurstsConsumePositionDrawsBeforeCapacityAndStillRetireWhenFull()
    {
        var memory = new byte[8192];
        for (int i = 7; i < 40; i++) memory[0x1819 + 32 * i] = 1;
        var (armor, pool) = EjectRideArmor(RideArmorModels.Kangaroo, Direction.RIGHT, false, memory);
        Assert.Equal(0, pool.FreeCount);
        var dispatch = typeof(ChimeraRideArmor).GetMethod("UpdateVehicle", EjectionFlags)!;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 16L);
        dispatch.Invoke(armor, null);
        Assert.Equal(0xE9F6, engine.RNG.Value);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 17L);
        for (int age = 2; age <= 31; age++) dispatch.Invoke(armor, null);
        Assert.Equal(0xE9F6, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.True(armor.MarkedToRemove || !armor.Alive);
    }
}
