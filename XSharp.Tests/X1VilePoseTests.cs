using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0, 2, 0, 14, -40)]
    [InlineData(12, 1, 2, 0, 14, -42)]
    [InlineData(3, 8, 2, 0, 14, -41)]
    [InlineData(42, 0, 2, 0, 14, -40)]
    [InlineData(43, 0, 3, 3, 16, -40)]
    [InlineData(44, 0, 4, 3, 17, -40)]
    [InlineData(9, 17, 4, 1, 12, -40)]
    [InlineData(33, 23, -4, 2, 7, -36)]
    [InlineData(32, 24, 0, 2, 11, -40)]
    [InlineData(40, 25, 0, 2, 11, -40)]
    [InlineData(34, 26, 1, 1, 12, -40)]
    public void VilePosesKeepThePilotAndFlashAlignedInBothDirections(
        int image, int cell, int adjustment, int pilot, int x, int y)
    {
        var armor = PrepareIntroArmorTarget();
        var position = armor.Origin;
        var arrival = new RoadAttackerArrival(position) { Image = image, ImageTime = 2 };
        foreach (int sign in new[] { 1, -1 })
        {
            armor.Direction = sign > 0 ? Direction.LEFT : Direction.RIGHT;
            armor.Sync(arrival);
            Assert.Equal(position, armor.Origin);
            Assert.Equal(image, armor.PoseImage);
            Assert.Equal(2, armor.PoseTicks);
            Assert.Equal(cell, armor.CurrentAnimation.CurrentFrame);
            Assert.Equal(new Vector(sign * adjustment, -1), armor.CurrentAnimation.Offset);
            Assert.Equal(pilot, armor.PilotCell);
            Assert.True(armor.GetAnimation(1).Visible);
            Assert.Equal(new Vector(sign * x, y), armor.GetAnimation(1).Offset);
            Assert.Equal(image == 42, armor.MuzzleActive);
            Assert.Equal(pilot is 0 or 3, armor.GetAnimation(3).Visible);
            Assert.Equal(pilot == 3 ? 1 : 0, armor.GetAnimation(3).CurrentFrame);
            Assert.Equal(armor.GetAnimation(1).Offset, armor.GetAnimation(3).Offset);
            Assert.False(armor.Animating);
        }
    }
}
