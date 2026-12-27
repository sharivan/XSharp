using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X3AirDashFiringTimerOutlivesTheDashRowAndANewShotRestoresTheFiringRow()
    {
        // Neons 205..213. Both recovery requests keep +$50 at 5.
        // $08/02 then selects a normal falling cell while +$50 expires.
        var player = PrepareEquippedX3Arms();
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        player.Origin = (128, 160);
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        const Keys move = Keys.RIGHT | Keys.DASH;
        for (int i = 0; i < 16; i++)
            player.Tick(move);
        Assert.True(player.AirDashing);

        SetX3FiringTimer(player, 5);
        player.RestoreNativeBusterCharge(new(5, 2, 0, 0, 2));
        const Keys held = move | Keys.SHOT;
        player.PushKeys(held);
        player.Tick(held);
        Assert.True(player.RecoveringAirDash);
        Assert.True(player.HorizontalDashPresentation?.Image == 0x3B);
        player.Tick(held);
        Assert.False(player.RecoveringAirDash);
        Assert.True(player.HorizontalDashPresentation?.Image == 0x39);
        for (int step = 1; step <= 6; step++)
        {
            player.Tick(Keys.RIGHT | Keys.SHOT);
            Assert.Equal(7 + step, player.NativeBusterChargeState.Counter);
            Assert.Equal(step <= 5, player.Shooting);
            var air = player.AirPresentation;
            Assert.True(air is { Image: 0x1B } && air.Value.Ticks == 4 - (step & 3));
        }

        player.Tick(Keys.RIGHT);
        player.Tick(Keys.RIGHT | Keys.SHOT);
        Assert.True(player.Shooting);
        Assert.True(player.AirPresentation is { Image: 0x24 });
    }
}
