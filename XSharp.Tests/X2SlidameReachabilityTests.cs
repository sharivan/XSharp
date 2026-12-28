using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 11, 128)]
    [InlineData(7, 8, 0)]
    [InlineData(11, 6, 64)]
    [InlineData(13, 5, 192)]
    [InlineData(14, 4, 128)]
    [InlineData(15, 3, 128)]
    public void SlidameClosedShaftWorldFloorAcceptsFreshJumpBeforeFieldHead(int dy, int visits, int fraction)
    {
        var (body, player, frame) = StandInClosedShaft(55, 154, 0, dy);
        for (int t = 0; t < visits; t++)
            StepSlidamePlayer(body, player, frame++, Keys.NONE);
        var ground = player.Origin;
        Assert.Equal(1408, ground.X.Floor());
        Assert.Equal(FixedSingle.FromSubpixels(3759 * 256 + fraction), ground.Y);
        Assert.True(player.Falling);
        Assert.Equal(FixedSingle.FromSubpixels(64 * visits), player.Velocity.Y);

        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.NormalJumping || player.GoingUp);
        Assert.Equal(ground, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.Falling);
        Assert.Equal(ground, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.Falling);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(3759 * 256 + ((fraction + 64) & 255)), player.Origin.Y);
    }

    [Fact]
    public void SlidameClosedShaftWorldFloorStillLandsWithoutFreshJump()
    {
        var (body, player, frame) = StandInClosedShaft(55, 154, 0, 0);
        for (int t = 0; t < 11; t++)
            StepSlidamePlayer(body, player, frame++, Keys.NONE);
        Assert.True(player.Falling);
        var ground = player.Origin;
        Assert.Equal(new Vector(1408, 3759.5), ground);
        for (int t = 0; t < 3; t++)
        {
            StepSlidamePlayer(body, player, frame++, Keys.NONE);
            Assert.True(player.Landing);
            Assert.Equal(ground, player.Origin);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(7)]
    public void SlidameDelayedJumpSamplesTheLandToIdleHandoff(int wait)
    {
        var (body, player, frame) = StandInClosedShaft(55, 154, 0, 0);
        for (int t = 0; t < 11 + wait; t++)
            StepSlidamePlayer(body, player, frame++, Keys.NONE);
        Assert.True(wait <= 3 ? player.Landing : player.Standing);
        var ground = new Vector(1408, 3759.5);
        Assert.Equal(ground, player.Origin);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.Equal(ground, player.Origin);
        if (wait == 3)
        {
            Assert.True(player.Standing);
            Assert.Equal(FixedSingle.FromSubpixels(704), player.Velocity.Y);
            StepSlidamePlayer(body, player, frame++, Keys.JUMP);
            Assert.True(player.Standing);
            Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
            Assert.Equal(ground, player.Origin);
            return;
        }
        Assert.True(player.NormalJumping || player.GoingUp);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.Falling);
        Assert.Equal(ground, player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
    }

    [Theory]
    [InlineData(22)]
    [InlineData(23)]
    [InlineData(24)]
    [InlineData(25)]
    public void SlidameNarrowOpenColumnLiftsXAndDoesNotBlockAscent(int dx)
    {
        var (body, player, frame) = StandInClosedShaft(40, 175, dx, -147);
        Keys input = Keys.NONE;
        foreach (var (y, fraction, upward) in new[]
        {
            (2777, 64, -64), (2773, 64, 1363), (2767, 45, 1299), (2762, 90, 1235)
        })
        {
            StepSlidamePlayer(body, player, frame++, input);
            Assert.Equal(new Vector(918, FixedSingle.FromSubpixels(y * 256 + fraction)), player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(-upward), player.Velocity.Y);
            Assert.True(input == Keys.NONE ? player.Falling : player.NormalJumping || player.GoingUp);
            input = Keys.JUMP;
        }
    }

    [Theory]
    [InlineData(56, 0, 63, 290)]
    [InlineData(55, -40, 15, 339)]
    [InlineData(40, -40, 31, 360)]
    public void SlidameNeutralApproachKeepsXOnTheFloorUntilThePairedCrush(int index, int dx, int dy, int last)
    {
        var (body, player) = LoadSlidamePlacement(index);
        var marker = body.PixelOrigin;
        engine.Camera.LeftTop = marker - (128, 112);
        FallAtX2Encounter(player, marker + (dx, dy), Direction.LEFT);
        int frame = index == 40 ? 115 : 51;
        player.Health = 16;
        for (int t = 0; t <= last; t++)
        {
            StepSlidamePlayer(body, player, frame++, Keys.NONE);
            Assert.Equal(marker.Y + dy, player.PixelOrigin.Y);
            Assert.Equal(t == last ? 0 : 16, (int) player.Health);
        }
        Assert.Equal(marker.X, player.PixelOrigin.X);
    }
}
