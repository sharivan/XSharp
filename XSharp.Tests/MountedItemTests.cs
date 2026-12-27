using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // PlacedTankItem and the recovery scripts explicitly sample the pickup
    // before touch dispatch. Count that path without playing a collection cue.
    private sealed class MountedHeartProbe : HeartTank
    {
        public int Awards { get; private set; }
        public void Sample() => CheckRecoveryContact();
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-6, -8), (6, 8));
        protected override bool RemoveAfterCollection => false;
        protected override void OnCollecting(Player player) => Awards++;
    }

    private sealed class MountedSubTankProbe : SubTankItem
    {
        public bool Touches(Player player) => CheckTouching(player);
        protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-6, -8), (6, 8));
    }

    [Theory]
    [InlineData(typeof(HeartTank))]
    [InlineData(typeof(SubTankItem))]
    [InlineData(typeof(RideArmorModule))]
    [InlineData(typeof(LifeUp))]
    [InlineData(typeof(SmallHealthRecover))]
    [InlineData(typeof(BigHealthRecover))]
    [InlineData(typeof(SmallAmmoRecover))]
    [InlineData(typeof(BigAmmoRecover))]
    public void MountedItemScanIncludesAllPickupKinds(Type type)
    {
        var scan = type.GetProperty("TracksMountedPlayer", BindingFlags.NonPublic | BindingFlags.Instance)!;
        Assert.True((bool)scan.GetValue(Activator.CreateInstance(type))!, type.Name);
    }

    private void CheckMountedItems(Player pilot, Sprite armor, Box bounds)
    {
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.Same(pilot, engine.Player);
        Assert.False(pilot.CheckTouchingEntities);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, null);
        var bottom = new Vector(bounds.Origin.X, bounds.Bottom.Floor());
        var tank = new MountedSubTankProbe { Origin = bottom + (0, 9) };
        Assert.False(tank.Touches(pilot));
        tank.Origin -= (0, 1);
        Assert.True(tank.Touches(pilot));

        var heart = new MountedHeartProbe { Origin = bottom + (0, 9) };
        heart.Sample();
        Assert.False(heart.Collected);
        heart.Origin -= (0, 1);
        heart.Sample();
        heart.Sample();
        Assert.True(heart.Collected);
        Assert.Equal(1, heart.Awards);
        Assert.Same(armor, pilot.MountedVehicle);
        Assert.False(pilot.CheckTouchingEntities);
    }

    [Fact]
    public void MountedItemsReachTheFeetOfTheOccupiedX1RideArmor()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (pilot, armor) = ImportOccupiedRide(ram);
        CheckMountedItems(pilot, armor, armor.Hitbox);
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Hawk)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Frog)]
    public void MountedItemsReachTheFeetOfEachX3RideArmor(RideArmorModels model)
    {
        var (pilot, armor, _) = PrepareRideArmorExit(model);
        CheckMountedItems(pilot, armor, armor.Hitbox);
    }

    [Fact]
    public void MountedItemsUseTheX2RabbitPilotAtTheSnailHeartTankEdge()
    {
        var (pilot, armor) = BoardRabbit();
        CheckMountedItems(pilot, armor, pilot.Hitbox);
        // $03:8739 installs a 17 by 32 half-extent on the hidden pilot.
        // At dx = 23 and dy = 40 the tank only reaches that descriptor.
        var tank = new MountedSubTankProbe();
        var drop = new MountedDropProbe();
        foreach (int sign in new[] { -1, 1 })
        {
            tank.Origin = pilot.Origin + (sign * 23, 41);
            drop.Origin = pilot.Origin + (sign * 21, 37);
            Assert.True(tank.Touches(pilot));
            Assert.True(drop.Touches(pilot));
            tank.Origin += (sign, 0);
            drop.Origin += (0, 1);
            Assert.False(tank.Touches(pilot));
            Assert.False(drop.Touches(pilot));
        }
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void MountedItemsStopFollowingAnEmptyVehicle(string profile)
    {
        var (pilot, armor) = EjectPlayer(PlayerPhysicsProfile.FromName(profile), 0x178);
        armor.Origin = pilot.Origin;
        var tank = new MountedSubTankProbe { Origin = armor.Origin + (0, 32) };
        Assert.False(tank.Touches(pilot));
        Assert.True(pilot.MountVehicle(armor));
        Assert.True(tank.Touches(pilot));
        pilot.DismountVehicle((0, -4));
        Assert.False(tank.Touches(pilot));
    }
}
