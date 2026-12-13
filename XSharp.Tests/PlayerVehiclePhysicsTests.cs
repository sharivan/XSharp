using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

// Reuse the device-free production player/input fixture, without a vehicle content dependency.
public sealed partial class LadderGapPhysicsTests
{
    public sealed class VehicleProbe : Sprite, IPlayerVehicle
    {
        public int Detachments
        {
            get; private set;
        }
        public void ReadRiderInput(Player player, Keys held, Keys pressed)
        {
        }
        public void RiderDetached(Player player)
        {
            Detachments++;
        }
    }

    private (Probe Player, VehicleProbe Vehicle) EjectPlayer(PlayerPhysicsProfile profile, int speed)
    {
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(VehicleProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(VehicleProbe)) { Called = true };
        VehicleProbe vehicle = engine.Entities.Create<VehicleProbe>();
        vehicle.Alive = true;
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(256, 256)
        });
        player.Prepare(profile);
        player.Origin = (256, 256);
        // A real ejection follows an already-held direction and the accepted
        // jump edge; populate profiles that retain horizontal input latency.
        for (int i = 0; i < Consts.KEY_BUFFER_COUNT; i++)
            player.PushKeys(Keys.RIGHT | Keys.JUMP);
        Assert.True(player.MountVehicle(vehicle));
        player.DismountVehicle((FixedSingle.FromSubpixels(speed), -FixedSingle.FromSubpixels(0x553)));
        Assert.Null(player.MountedVehicle);
        Assert.False(player.InputLocked);
        Assert.True(player.Visible);
        Assert.Equal(1, vehicle.Detachments);
        return (player, vehicle);
    }

    [Fact]
    public void BoardingDuringPreDashReleasesTheAttachedSpark()
    {
        var (player, vehicle) = EjectPlayer(PlayerPhysicsProfile.FromName("x1"), 0x178);
        var spark = engine.StartDashSparkEffect(player);
        typeof(Player).GetField("dashSparkEffect", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, spark);
        Assert.NotNull(player.DashSparkEffect);
        Assert.True(player.MountVehicle(vehicle));
        Assert.Null(player.DashSparkEffect);
    }

    [Theory]
    [InlineData("legacy", 0x178)]
    [InlineData("x1", 0x178)]
    [InlineData("x2", 0x178)]
    [InlineData("x3", 0x178)]
    [InlineData("x1", 0x375)]
    public void VehicleEjectionReleaseCutsAscentButHoldingPreservesTheExistingImpulse(string profile, int speed)
    {
        var physics = PlayerPhysicsProfile.FromName(profile);
        var (held, _) = EjectPlayer(physics, speed);
        held.Tick(Keys.JUMP | Keys.RIGHT);
        Assert.Equal(FixedSingle.FromSubpixels(-0x553) + physics.Gravity, held.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(speed), held.Velocity.X);
        held.Tick(Keys.JUMP | Keys.RIGHT);
        Assert.True(held.Velocity.Y < 0);
        FixedSingle heldY = held.Origin.Y;

        var (released, vehicle) = EjectPlayer(physics, speed);
        released.Tick(Keys.RIGHT);
        Assert.True(released.Velocity.Y >= 0, "Releasing jump must cut the upward ejection immediately.");
        Assert.True(released.Origin.Y > heldY);
        released.DismountVehicle((0, -10));
        Assert.Equal(1, vehicle.Detachments); // Repeated detach must not relaunch an unmounted player.
    }
}
