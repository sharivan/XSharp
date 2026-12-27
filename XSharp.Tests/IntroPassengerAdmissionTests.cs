using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x0E68, 0x0EA8, 31, 4)]
    [InlineData(0x0EA8, 0x0E68, 16, 6)]
    public void IntroPassengerRunsInitializationOnlyWhenTheEnemySweepReachesItsOwnedSlot(
        int carrierAddress, int passengerAddress, int image, int timer)
    {
        var ram = CarrierRam(true);
        if (carrierAddress != 0x0E68)
        {
            Array.Copy(ram, 0x0E68, ram, carrierAddress, 64);
            Array.Clear(ram, 0x0E68, 64);
        }
        // The prior occupant leaves its image, timer, fractions and speeds.
        ram[passengerAddress + 4] = 244;
        ram[passengerAddress + 7] = 38;
        ram[passengerAddress + 0x13] = (byte)timer;
        ram[passengerAddress + 0x17] = (byte)(image | 128);
        ram[passengerAddress + 0x1B] = 1;
        ram[passengerAddress + 0x1D] = 2;
        ram[passengerAddress + 0x3C] = 6;
        var carrier = PrepareCarrierImport(true);
        PreparePassenger();
        PrepareSupport();
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        slots.Pool.RestoreVacantRecords(ram);
        engine.Player.AlignX1LogicClock(ram[0xB9C]);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, slots, ram, SpawnImportedActor));
        for (int i = 0; i < 240 && !engine.Entities.OfType<RoadAttackerPassenger>().Any(); i++)
            AdvanceImportedCarrier(carrier);

        var body = Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>());
        Assert.True(slots.Pool.TryGetOwnedSlot(body.Index, out var slot));
        Assert.Equal(passengerAddress, slot.Address);
        Assert.Equal(0, body.CameraEventSlotAddress);
        Assert.Equal(6, body.FlashCooldown);
        Assert.Equal(passengerAddress > carrierAddress, body.InitializeInCurrentUpdate);
        Assert.False(body.Visible);
        if (passengerAddress < carrierAddress)
            Assert.Equal(new Vector(1, -2), body.Velocity);
        var position = body.Origin;
        Assert.Equal(244, (position.X.RawValue >> 8) & 255);
        Assert.Equal(38, (position.Y.RawValue >> 8) & 255);

        engine.spawnedEntities.Remove(body);
        FinishSpawn(body);
        if (passengerAddress < carrierAddress)
            AdvanceImportedCarrier(carrier);
        Assert.True(body.Alive);
        Assert.False(body.Visible);
        Assert.Equal(127, body.Health.Floor());
        Assert.Equal(position, body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(image, body.PoseImage);
        Assert.Equal(timer, body.PoseTicks);
        Assert.Equal(6, body.FlashCooldown);

        AdvanceImportedCarrier(carrier);
        Assert.True(body.Visible);
        Assert.Equal(position + new Vector(0, 0.5), body.Origin);
        Assert.Equal(new Vector(0, 0.5), body.Velocity);
        Assert.Equal(0, body.PoseImage);
        Assert.Equal(8, body.PoseTicks);
        Assert.Equal(5, body.FlashCooldown);
        for (int step = 4; step >= 0; step--)
        {
            AdvanceImportedCarrier(carrier);
            Assert.Equal(step, body.FlashCooldown);
            Assert.Equal(step, slots.Pool.ReadRetainedByte(body.Index, 0x3C));
        }
    }
}
