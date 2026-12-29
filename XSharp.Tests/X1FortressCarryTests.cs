using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X1FortressCarryTests
{
    private static byte Room(X1TerrainSample p) => p.Y >= 1456 ? (byte)CollisionData.SOLID : (byte)0;

    private static FortressArmorControl Stunned(int playerX, int actorX)
    {
        var armor = new FortressArmorControl();
        armor.Initialize(new Vector(FixedSingle.FromSubpixels(actorX * 256 + 101),
            FixedSingle.FromSubpixels(1422 * 256 + 13)), 1);
        _ = armor.Approach(2688, 2688, 1, false);
        Assert.True(armor.Approach(2688, 2688, 1, false).ReleasePlayer);
        armor.Fight(playerX, 16, true, () => 0, Room, null, null);
        Assert.Equal(22, armor.Action);
        Assert.Equal(0, armor.Step);
        return armor;
    }

    [Theory]
    [InlineData(2735, 2863, 12, 376)]
    [InlineData(2735, 2864, 12, -376)]
    [InlineData(2736, 2864, 2, -376)]
    [InlineData(2831, 2864, 2, -376)]
    [InlineData(2832, 2864, 2, 376)]
    public void CaptureReadinessDoesNotLeaveTheArmorInAStationaryDispatch(int x, int body, int step, int speed)
    {
        var armor = Stunned(x, body);
        armor.Fight(x, 16, true, () => throw new InvalidOperationException(), Room, null, null);
        Assert.Equal(step, armor.Step);
        Assert.Equal(speed, armor.Combat.Horizontal);
        Assert.Equal(body * 256 + 101, armor.Combat.Position.X.RawValue >> 8);
        Assert.Equal(step == 12 ? 1 : 0, armor.Combat.Image);
        Assert.Equal(step == 12 ? 6 : 8, armor.Combat.ImageTime);
    }
}
