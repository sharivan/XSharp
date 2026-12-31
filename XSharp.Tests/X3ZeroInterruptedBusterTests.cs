using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 1, 2, 1)]
    [InlineData(false, 2, 8, 3)]
    [InlineData(true, 1, 8, 3)]
    [InlineData(true, 2, 8, 3)]
    public void X3ZeroInterruptedShotUsesTheQueuedSizeWithoutAnArmUpgrade(bool second, byte tier, byte request, byte id)
    {
        var player = PrepareX3InterruptedArm(second, tier, nearWall: second);
        var arm = player.NativeArmFiringState;
        var charge = player.NativeBusterChargeState;
        var origin = player.Origin;
        engine.EquipArmor(ArmorParts.Arms, null);
        typeof(Player).GetProperty(nameof(Player.PlayingX3Zero))!.SetValue(player, true);
        player.RestoreNativeArmFiring(arm);
        player.RestoreNativeBusterCharge(charge);
        Assert.False(player.HasX3ArmUpgrade);
        var held = second ? Keys.LEFT | Keys.SHOT | Keys.JUMP | Keys.DASH : Keys.LEFT;
        player.Tick(held);
        Assert.Equal(request, player.PendingX3ArmRequest);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        player.Tick(held);
        var shot = Assert.Single(engine.Entities.OfType<NativeX3Buster>());
        Assert.Equal(id, shot.WeaponId);
        Assert.False(shot.ZeroFollowup);
        Assert.Equal(second ? Direction.RIGHT : Direction.LEFT, shot.InitialDirection);
        Assert.Equal(origin + (second ? new Vector(22, -3) : new Vector(-29, -1)), shot.Origin);
        Assert.Equal(0, player.PendingX3ArmRequest);
    }
}
