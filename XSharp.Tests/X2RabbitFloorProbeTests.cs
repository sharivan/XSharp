using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // $08:CE12/CE2F/CE46 try center, left and right. In the open shape
    // $06:B2BA the 17-pixel spacing can skip a whole 16-pixel block.
    [Theory]
    [InlineData(158, true)]  // Right foot at 175.
    [InlineData(159, false)] // Block lies strictly between center and right.
    [InlineData(160, true)]  // Center at 160.
    [InlineData(175, true)]  // Center at 175.
    [InlineData(176, false)] // Block lies strictly between left and center.
    [InlineData(177, true)]  // Left foot at 160.
    public void X2RabbitNeedsSupportAtAFootOrCenterBeforeBoarding(int x, bool supported)
    {
        engine.World.ForegroundLayout.AddMap((160, 320), CollisionData.SOLID);
        var origin = new Vector(x + 0.75, 292.5);
        var (player, armor) = RabbitArena(marker: false, placement: origin);
        player.Origin = origin;
        AdvanceRabbit(armor);
        Assert.Equal(RabbitRideArmorState.Idle, armor.Phase);
        Assert.Null(armor.Rider);
        Assert.Equal(supported, armor.Landed);

        // $03:813E checks the prior support bit before trying the pilot.
        AdvanceRabbit(armor);
        Assert.Equal(supported ? RabbitRideArmorState.Mounting : RabbitRideArmorState.Falling, armor.Phase);
        Assert.Equal(supported, player.MountedVehicle == armor);
        Assert.Equal(supported, armor.Rider == player);
        Assert.Equal(origin, armor.Origin);
    }

    [Theory]
    [InlineData(159)]
    [InlineData(176)]
    public void X2RabbitFallDoesNotStopOnAnUnsampledBlock(int x)
    {
        engine.World.ForegroundLayout.AddMap((160, 320), CollisionData.SOLID);
        var (_, armor) = RabbitArena(marker: false, placement: new Vector(x + 0.75, 287));
        for (int i = 0; i < 9; i++)
            AdvanceRabbit(armor);

        // Seven falling updates integrate +$0040 through +$01C0.
        Assert.Equal(new Vector(x + 0.75, 294), armor.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(0x1C0), armor.Velocity.Y);
        Assert.False(armor.Landed);
        AdvanceRabbit(armor);
        Assert.Equal(RabbitRideArmorState.Falling, armor.Phase);
        Assert.Equal(new Vector(x + 0.75, 296), armor.Origin);
    }

    // $08:CE19 clears the center marker before both feet. The ramp guard
    // at $08:D26A rejects them even though they could stand on a flat.
    [Theory]
    [InlineData(151, false)] // Only the right foot touches the ramp at 168.
    [InlineData(168, true)]  // At X=168 material $01 has height 12.
    [InlineData(185, false)] // Only the left foot touches it.
    public void X2RabbitAcceptsARampOnlyAtTheCenter(int x, bool supported)
    {
        engine.World.ForegroundLayout.AddMap((160, 320), CollisionData.SLOPE_16_8);
        var (_, armor) = RabbitArena(marker: false, placement: new Vector(x + 0.75, 304.5));
        Assert.Equal(supported, armor.Landed);
        Assert.Equal(supported, armor.LandedOnSlope);
    }

    [Fact]
    public void X2RabbitTestsTheCenterRampBeforeAFlatSideBlock()
    {
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((144, 320), CollisionData.SOLID);
        layout.AddMap((160, 320), CollisionData.SLOPE_16_8);
        var (_, armor) = RabbitArena(marker: false, placement: new Vector(168.75, 304.5));
        Assert.True(armor.LandedOnSlope);
        Assert.False(armor.WorldCollider.LandedOnBlock);
    }

    [Fact]
    public void X2RabbitKeepsContinuousSupportOnSolidSprites()
    {
        var (_, armor) = RabbitArena(marker: false, placement: new Vector(160, 292));
        var hull = armor.Hitbox.RoundOriginToFloor();
        var support = engine.Entities.Create<RabbitTarget>().Target;
        support.Alive = true;
        support.CollisionData = CollisionData.SOLID;
        // Six pixels wide and strictly between the left edge and the center.
        support.Origin = (hull.Left + 8, hull.Bottom + 3);
        support.CheckTouchingEntities = true;
        support.UpdatePartition(true);
        Assert.False(armor.WorldCollider.Landed);
        Assert.True(armor.SpriteCollider.Landed);
        Assert.True(armor.Landed);

        support.Origin += (0, 1);
        support.UpdatePartition(true);
        Assert.False(armor.Landed);
    }

    [Theory]
    [InlineData(159)]
    [InlineData(176)]
    public void X2RabbitClosedFootAndRegularInclusiveMasksKeepTheirOwnCoverage(int x)
    {
        engine.World.ForegroundLayout.AddMap((160, 320), CollisionData.SOLID);
        var (player, armor) = RabbitArena(marker: false, placement: new Vector(160, 292));
        var target = new Vector(x + 0.75, 292.5);
        armor.Origin = target;
        // A player with the same sized mask still uses a continuous span.
        var regular = new SpriteCollider(player, armor.CollisionBox, 10, 10);
        Assert.True(regular.Landed);
        Assert.False(armor.Landed);

        armor.Origin = player.Origin = (160, 292);
        AdvanceRabbit(armor);
        AdvanceRabbit(armor);
        Assert.Same(player, armor.Rider);
        armor.Origin = target;
        Assert.True(armor.Landed); // $06:B2B0 has a 15-pixel radius.
    }
}
