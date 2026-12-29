using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

// Reuse the device-free production player/input fixture, without a vehicle content dependency.
public sealed partial class LadderGapPhysicsTests
{
    public sealed class VehicleProbe : Sprite, IPlayerVehicle
    {
        protected override Box GetHitbox() => new((0, 3), (-15, -32), (15, 32));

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

    private VehicleProbe NewVehicle()
    {
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(VehicleProbe).AssemblyQualifiedName!] = new PrecacheAction(typeof(VehicleProbe)) { Called = true };
        VehicleProbe vehicle = engine.Entities.Create<VehicleProbe>();
        vehicle.Alive = true;
        return vehicle;
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void BoardingCancelsX1ChargeWithoutSpendingTheCountdown(bool strict, bool charged)
    {
        PrepareNativeChargeResources();
        engine.PlayerBuster = BusterProfile.X1Strict;
        var player = StandingPlayer(strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var idle = new X1BusterChargeControl.State(101, 0, 0, 0, 2, false);
        player.RestoreX1BusterCharge(charged ? new(101, 4, 3, 1, 2, true) : idle);
        Assert.True(player.MountVehicle(NewVehicle()));
        Assert.NotEqual(PlayerState.RIDE_ARMOR, player.State);
        Assert.Equal(strict ? idle : default, player.X1BusterChargeState);
        player.DismountVehicle(Vector.NULL_VECTOR);
        Assert.Equal(strict ? idle : default, player.X1BusterChargeState);
    }

    private (Probe Player, VehicleProbe Vehicle) EjectPlayer(PlayerPhysicsProfile profile, int speed)
    {
        var vehicle = NewVehicle();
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
    public void MountedPlayerResistsX3FieldUntilEjection()
    {
        var (player, vehicle) = EjectPlayer(PlayerPhysicsProfile.FromName("x3"), 0x178);
        var pull = typeof(XSharp.Bosses.X3.GravityBeetleProjectile)
            .GetMethod("Pull", BindingFlags.Static | BindingFlags.NonPublic)!.CreateDelegate<Action<Player>>();
        var launch = player.Velocity;
        vehicle.Origin = player.Origin;
        Assert.True(player.MountVehicle(vehicle));
        var origin = player.Origin;
        var velocity = player.Velocity;
        pull(player);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(origin, vehicle.Origin);
        Assert.Equal(velocity, player.Velocity);

        player.DismountVehicle(launch);
        origin = player.Origin;
        pull(player);
        Assert.Equal(origin - new Vector(0, FixedSingle.FromSubpixels(32)), player.Origin);
        Assert.Equal(launch, player.Velocity);
    }

    [Fact]
    public void MountedPlayerResistsX3CurrentUntilEjection()
    {
        var (player, vehicle) = EjectPlayer(PlayerPhysicsProfile.FromName("x3"), 0x178);
        var current = OutputEntity<TriggerPush>("current");
        current.Hitbox = new Box(224, 224, 64, 64);
        current.Push = (-2, 0);
        current.OnlyMoving = true;

        void Step()
        {
            player.CheckTouchingEntities = true;
            player.Origin = (256, 256);
            player.Velocity = (0, 1);
            player.UpdatePartition(true);
            current.PreThink();
            current.DoFrame();
            Assert.Equal(new Vector(0, 1), player.Velocity);
        }

        Assert.True(player.MountVehicle(vehicle));
        Step();
        Assert.Equal(Vector.NULL_VECTOR, player.ExternalVelocity);
        player.DismountVehicle((0, 1));
        Step();
        Assert.Equal(current.Push, player.ExternalVelocity);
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
    [InlineData(false)]
    [InlineData(true)]
    public void MountedPlayerCrossesCameraLockWithoutEnablingCombatContacts(bool startInMenu)
    {
        var (player, vehicle) = EjectPlayer(PlayerPhysicsProfile.FromName("x1"), 0x178);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("cameraConstraints", new List<Vector>());
        var type = typeof(XSharp.Engine.Entities.Triggers.CameraLockTrigger);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        engine.CameraConstraintsBox = new Box(0, 256, 768, 512);
        var gate = engine.AddCameraLockTrigger(new Box(256, 208, 31, 160), []).Target;
        gate.MinimumY = 32;
        gate.NotifySpawn();
        gate.PostSpawn();
        Assert.True(player.MountVehicle(vehicle));
        Assert.False(player.CheckTouchingEntities);
        player.Origin = (252, 256);
        gate.DoFrame();
        Assert.Equal((FixedSingle)256, engine.CameraConstraintsBox.Top);
        player.Origin = (260, 256);
        if (startInMenu)
        {
            var menu = engine.Stage.CreateLayout("settings");
            menu.Attach(gate);
            gate.DoFrame();
            Assert.Equal((FixedSingle)256, engine.CameraConstraintsBox.Top);
            menu.Detach(gate);
        }
        gate.DoFrame();
        Assert.Equal((FixedSingle)32, engine.CameraConstraintsBox.Top);
    }

    public sealed class MountedDropProbe : XSharp.Engine.Entities.Items.SmallHealthRecover
    {
        public bool Touches(Player player) => CheckTouching(player);
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-4, -4), (4, 4));
    }

    [Fact]
    public void RecoveryItemUsesTheMountedBodyOnlyWhileOccupied()
    {
        var (player, vehicle) = EjectPlayer(PlayerPhysicsProfile.FromName("x1"), 0x178);
        vehicle.Origin = player.Origin;
        var drop = new MountedDropProbe { Origin = player.Origin + (0, 31) };
        Assert.False(drop.Touches(player));
        Assert.True(player.MountVehicle(vehicle));
        Assert.True(drop.Touches(player));
        drop.Origin += (0, 12);
        Assert.False(drop.Touches(player));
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
