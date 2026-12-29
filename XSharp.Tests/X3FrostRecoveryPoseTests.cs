using XSharp.Engine.Games;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, 1, 13)]
    [InlineData(false, 8, 14)]
    public void X3FrostShieldKeepsTheGenericRecoveryRowAfterLosingItsSocket(bool steer, int recovery, int visits)
    {
        var player = PrepareFrostShield();
        engine.PlayerProfile = PlayerProfile.X3;
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (128, 96);
        player.ClearFloorContact();
        player.Fall();
        player.RestoreArmorAirDash(new(ArmorAirDashPhase.Dash, true, true, 16, 0,
            Vector.NULL_VECTOR, Vector.NULL_VECTOR, OriginalGame.X3));
        bool previous = false;
        for (int i = 0; i < 17; i++)
        {
            player.Tick(Keys.DASH);
            _ = player.FrostShieldGunPose(ref previous);
        }
        for (int i = 0; i < recovery; i++)
        {
            player.Tick(steer ? Keys.RIGHT : Keys.NONE);
            Assert.Equal(57, player.FrostShieldGunPose(ref previous));
        }
        Assert.False(player.RecoveringAirDash);
        SetX3FiringTimer(player, 32);
        for (int visit = 1; visit <= visits; visit++)
        {
            player.Tick(Keys.NONE);
            Assert.True(player.Shooting);
            Assert.NotNull(engine.SelectedSpecialWeapon);
            Assert.Equal(OriginalGame.X3, player.NativeChargeGame);
            if (visit == 1)
            {
                byte image = player.FrostShieldGunPose(ref previous);
                Assert.Equal(27, image);
                Assert.False(X3BusterControl.TryGunOrigin(player.Origin, image, true, out _));
            }
            var air = player.AirPresentation!.Value;
            Assert.Equal(27, air.Image);
            Assert.Equal(("Falling", 4), (air.Sequence, (int)air.Index));
            Assert.Equal(4 - (visit & 3), air.Ticks);
        }
    }

    [Fact]
    public void X3FrostShieldStillUsesTheShootingRowWithoutAPrecedingDash()
    {
        var player = PrepareFrostShield();
        engine.PlayerProfile = PlayerProfile.X3;
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (128, 96);
        player.ClearFloorContact();
        player.Fall();
        SetX3FiringTimer(player, 32);
        for (int visit = 1; visit <= 8; visit++)
        {
            player.Tick(Keys.NONE);
            Assert.NotNull(engine.SelectedSpecialWeapon);
            var air = player.AirPresentation!.Value;
            Assert.Equal(visit < 4 ? "ShootGoingUp" : "ShootFalling", air.Sequence);
            Assert.Equal(visit < 4 ? 34 : visit < 8 ? 35 : 36, air.Image);
        }
    }
}
