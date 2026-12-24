using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, 48, true)]
    [InlineData(false, 52, false)]
    [InlineData(true, 48, true)]
    [InlineData(true, 52, false)]
    public void VileLongDashTestsPunchAtThePreviousPosition(bool right, int distance, bool hit)
    {
        var actor = PrepareIntroArmorTarget();
        PrepareEnemyExplosion();
        var player = PrepareRoadRider(true, true);
        actor.Combat.Phase = 0x26;
        actor.Combat.Right = right;
        static byte Floor(X1TerrainSample p) => p.Y >= 178 ? (byte)XSharp.Engine.Collision.CollisionData.SOLID : (byte)0;
        for (int i = 0; i < 62; i++)
            actor.Combat.Advance(0, 32, false, () => 0, Floor, (_, _) => Assert.Fail("Unexpected shot"));
        // The extended fist reaches 44 px and the target half-width is 6.
        var before = actor.Combat.Position;
        player.Origin = before.RoundToFloor() + (right ? distance : -distance, 0);
        player.AlignX1LogicClock(1);
        var hp = player.Health;
        actor.AdvanceCombat(new RoadAttackerCarrier(), player, Floor);
        Assert.Equal(1, actor.Combat.Fist);
        Assert.Equal(before + (right ? 4 : -4, 0), actor.Origin);
        Assert.Equal(hit, player.Health < hp);
    }

    [Theory]
    [InlineData(0, 0, 2, 0, 14, -40)]
    [InlineData(12, 1, 2, 0, 14, -42)]
    [InlineData(13, 2, 2, 0, 14, -39)]
    [InlineData(14, 3, 2, 0, 14, -38)]
    [InlineData(15, 4, 2, 0, 14, -37)]
    [InlineData(16, 5, 2, 0, 14, -42)]
    [InlineData(23, 20, 2, 1, 7, -36)]
    [InlineData(24, 21, 2, 2, 7, -36)]
    [InlineData(25, 22, 2, 2, 6, -36)]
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
