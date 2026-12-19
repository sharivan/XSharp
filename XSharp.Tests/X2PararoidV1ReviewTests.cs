using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PararoidV1ReviewTests
{
    [Theory]
    [InlineData(0, 131, true)]
    [InlineData(0, 132, false)]
    [InlineData(1, 132, true)]
    [InlineData(1, 133, false)]
    public void TurnUsesSignedDirectionAndUnsignedCarryForTheChargeGate(int x, int playerY, bool charge)
    {
        var motion = new PararoidV1Motion((x, 100), startFacingRight: false);
        // First move is left by half a pixel. The turn subtracts FFFF or 0000 from the player word.
        motion.Advance((x, playerY));

        Assert.Equal(new Vector(x - 0.5, 102), motion.Origin);
        Assert.Equal(Direction.RIGHT, motion.Facing);
        Assert.Equal(new Vector(0.5, 2), motion.Velocity);
        Assert.Equal(charge ? 4 : 2, motion.State);
        Assert.Equal(10, motion.AttackTimer);

        motion.Advance((500, 500));
        Assert.Equal(charge ? new Vector(x + 4.5, 102) : new Vector(x, 103.5), motion.Origin);
        Assert.Equal(charge ? new Vector(5, 2) : new Vector(0.5, 1.5), motion.Velocity);
        Assert.Equal(charge ? 24 : 9, motion.AttackTimer);
        // Selector 12 advances past its first one-tick frame. Selector 11 remains on its opening frame.
        Assert.Equal(charge ? 43 : 40, motion.Animation.Frame);
        Assert.Equal(charge ? 1 : 14, motion.Animation.Remaining);
    }

    [Theory]
    [InlineData(8, 28, true)]
    [InlineData(8, 29, false)]
    [InlineData(9, 30, true)]
    [InlineData(9, 31, false)]
    public void DescendingArcKeepsTheSignedPhaseTestSeparateFromTheGateCarry(int anchor, int playerY, bool charge)
    {
        var motion = new PararoidV1Motion((100, anchor), startFacingRight: true);
        for (int i = 0; i < 40; i++)
            motion.Advance((500, 500));

        Assert.Equal(1, motion.AttackTimer);
        Assert.Equal(3, motion.TurnTimer);
        // The final arc compares the anchor against Y = -0.25 or 0.75 before the next turn.
        motion.Advance((130, playerY), entryCarry: true);
        Assert.Equal(new Vector(120.5, anchor - 8.25), motion.Origin);
        Assert.Equal(new Vector(0.5, 3.625), motion.Velocity);
        Assert.Equal(6, motion.Phase);
        Assert.Equal(charge ? 4 : 2, motion.State);
    }
}
