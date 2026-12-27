using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1ElevatorRisingRiderCrossesTheUndersideWithoutASecondFloorProbe()
    {
        var (player, lift) = PrepareKuwangerElevator();
        var contact = Assert.IsAssignableFrom<IPlayerSolidContactSource>(lift);
        player.Origin = (1408, 4448);
        TickKuwangerElevator(lift);
        for (int i = 0; i < 60; i++)
        {
            Assert.False(contact.GetPlayerSolidContact(player).CarriesUp);
            TickKuwangerElevator(lift);
        }

        // Stage 7 immediately after protection ends. The player is already
        // through the two-cell roof, but the feet pass through it last.
        engine.World.ForegroundLayout.AddMap((1472, 3184), CollisionData.LETHAL_SPIKE);
        engine.World.ForegroundLayout.AddMap((1472, 3168), CollisionData.SOLID);
        engine.Camera.SetOrigin((1408, 3185), false);
        lift.Origin = (1408, FixedSingle.FromSubpixels(3217 * 256 + 128));
        var x = FixedSingle.FromSubpixels(1480 * 256 + 230);
        player.Origin = (x, FixedSingle.FromSubpixels(3185 * 256 + 250));
        player.ConfirmFloorContact();
        for (int i = 1; i <= 29; i++)
        {
            player.Tick(Keys.NONE, true);
            TickKuwangerElevator(lift);
            Assert.True(contact.GetPlayerSolidContact(player).CarriesUp);
            Assert.False(player.IsDamageImmune);
            Assert.Equal((FixedSingle)16, player.Health);
            Assert.True(player.Standing);
            Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);
            int y = i <= 9 ? 3185 - 2 * i : 3167 - (i - 9);
            Assert.Equal(new Vector(x, FixedSingle.FromSubpixels(y * 256 + 250)), player.Origin);
        }
    }
}
