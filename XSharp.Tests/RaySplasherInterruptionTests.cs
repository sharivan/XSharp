using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void InterruptRaySplasher(Probe player, bool boardVehicle)
    {
        if (boardVehicle)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
                .GetField("precacheActions", flags)!.GetValue(engine)!;
            var type = typeof(VehicleProbe);
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
            var vehicle = engine.Entities.Create<VehicleProbe>().Target;
            vehicle.Alive = true;
            Assert.True(player.MountVehicle(vehicle));
            Assert.Same(vehicle, player.MountedVehicle);
        }
        else
        {
            var owner = Captor();
            player.BeginEncounterHold(owner);
            Assert.True(player.IsEncounterHeldBy(owner));
        }

        player.Tick(Keys.NONE);
        Assert.True(player.InputLocked);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void RaySplasherInterruptionEndsTheCastAndKeepsOnlyAReleasedOrb(bool boardVehicle, bool released)
    {
        var (player, orb) = StartRayForTeleport(true);
        var pool = engine.X3WeaponPool().Pool;
        // The airborne throw releases at tick 25. Recovery still owns the pose on that tick.
        for (int i = 0; i < (released ? 25 : 24); i++) AdvanceSpecialSlot(orb);
        Assert.True(orb.Casting);
        Assert.NotNull(player.RayCastImage);
        Assert.Equal(released, orb.Visible && orb.Damage > 0);
        Assert.True(pool.TryGetOwnedSlot(orb.Index, out _));
        Assert.Equal(7168 - 640, engine.GetWeaponEnergy(BaseEngine.RaySplasherWeaponId));
        var origin = orb.Origin;

        InterruptRaySplasher(player, boardVehicle);
        AdvanceSpecialSlot(orb);

        Assert.Null(player.RayCastImage);
        Assert.False(orb.Casting);
        Assert.Equal(!released, orb.MarkedToRemove);
        Assert.Equal(released, pool.TryGetOwnedSlot(orb.Index, out _));
        Assert.Equal(released ? 0 : 1, pool.FreeCount);
        Assert.Equal(7168 - 640, engine.GetWeaponEnergy(BaseEngine.RaySplasherWeaponId));
        if (released)
        {
            Assert.Same(orb, Assert.Single(engine.ActivePlayerWeapons(player)));
            Assert.True(orb.Visible && orb.Damage > 0);
            Assert.True(orb.Origin.Y < origin.Y);
        }
        else
        {
            Assert.Empty(engine.ActivePlayerWeapons(player));
            Assert.Equal(origin, orb.Origin);
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void RaySplasherInterruptionStopsTheArmBurstAndKeepsAnEmittedRay(bool boardVehicle, bool emitted)
    {
        var (player, emitter) = StartRayForTeleport(false);
        var pool = engine.X3WeaponPool().Pool;
        // Spawn counts as tick 1. The first ray reserves its own slot at tick 8.
        for (int i = 0; i < (emitted ? 7 : 6); i++) AdvanceSpecialSlot(emitter);
        Assert.True(engine.HasPlayerFiringPoseSource(player));
        Assert.True(pool.TryGetOwnedSlot(emitter.Index, out _));
        Assert.Equal(7168 - 256, engine.GetWeaponEnergy(BaseEngine.RaySplasherWeaponId));
        var ray = engine.ActivePlayerWeapons(player).OfType<X3RaySplasherWeapon>().SingleOrDefault(w => w.IsRay);
        Assert.Equal(emitted, ray != null);
        if (ray != null) Assert.True(pool.TryGetOwnedSlot(ray.Index, out _));

        InterruptRaySplasher(player, boardVehicle);
        AdvanceSpecialSlot(emitter);

        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.True(emitter.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(emitter.Index, out _));
        Assert.Equal(emitted ? 1 : 2, pool.FreeCount);
        Assert.Equal(7168 - 256, engine.GetWeaponEnergy(BaseEngine.RaySplasherWeaponId));
        if (ray != null)
        {
            Assert.Same(ray, Assert.Single(engine.ActivePlayerWeapons(player)));
            Assert.True(pool.TryGetOwnedSlot(ray.Index, out _));
        }
        else
            Assert.Empty(engine.ActivePlayerWeapons(player));
    }
}
