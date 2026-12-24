using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void TransferWeaponControl(Probe player, bool boardVehicle)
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
    public void GravityWellControlTransferCancelsOnlyTheUnreleasedAirCast(bool boardVehicle, bool released)
        => CheckGravityWellRelease(released, player => TransferWeaponControl(player, boardVehicle));

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 24)]
    [InlineData(true, 24)]
    [InlineData(false, 83)]
    [InlineData(true, 83)]
    [InlineData(false, 84)]
    [InlineData(true, 84)]
    public void TriadThunderControlTransferEndsTheFieldAndKeepsOnlyReleasedArcs(bool boardVehicle, int ticks)
        => CheckTriadRelease(ticks, player => TransferWeaponControl(player, boardVehicle));
}
