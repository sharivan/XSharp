using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Slidame Body, LadderGapPhysicsTests.Probe Player, int Frame) StandInClosedShaft(
        int index, int rise, int dx, int dy)
    {
        var (body, player) = LoadSlidamePlacement(index);
        var marker = body.PixelOrigin;
        int frame = index == 40 ? 115 : 51;
        for (int t = 0; t < rise + 215; t++)
        {
            SetSlidameFrame(frame++);
            AdvanceSlidameEncounter(body);
        }
        Assert.True(body.Alive && !body.Visible);
        engine.Camera.LeftTop = marker - (128, 112);
        FallAtX2Encounter(player, marker + (dx, dy), dx > 0 ? Direction.RIGHT : Direction.LEFT);
        return (body, player, frame);
    }

    [Theory]
    [InlineData(55, 154, 0, 0, 0)]
    [InlineData(40, 175, 0, 0, 0)]
    [InlineData(21, 175, 0, 0, 0)]
    [InlineData(82, 212, -7, -147, -3)]
    [InlineData(82, 212, -8, -147, -2)]
    [InlineData(82, 212, -9, -147, -1)]
    public void SlidameClosedShaftCeilingEndsTheKickBeforeItsFirstTravelStep(
        int marker, int rise, int dx, int dy, int correction)
    {
        var (body, player, frame) = StandInClosedShaft(marker, rise, dx, dy);
        var origin = player.Origin + (correction, 0);
        StepSlidamePlayer(body, player, frame++, Keys.NONE);
        for (int t = 1; t <= 6; t++)
        {
            StepSlidamePlayer(body, player, frame++, Keys.JUMP);
            Assert.True(player.WallJumping);
            Assert.Equal(origin + (0, 0.25), player.Origin);
        }
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.Falling && !player.WallJumping);
        Assert.Equal(origin + (0, 0.25), player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.Equal(origin + (0, 0.5), player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(64), player.Velocity.Y);
    }

    [Fact]
    public void SlidameClosedShaftLeavesAClearLowerOpeningInFreeFall()
    {
        var (body, player, frame) = StandInClosedShaft(82, 212, 0, 0);
        var origin = player.Origin;
        for (int step = 1; step <= 13; step++)
        {
            StepSlidamePlayer(body, player, frame++, step == 1 ? Keys.NONE : Keys.JUMP);
            Assert.True(player.Falling && !player.WallJumping);
            Assert.Equal(origin + (0, FixedSingle.FromSubpixels(step * (step + 1) * 32)), player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(step * 64), player.Velocity.Y);
        }
    }

    [Fact]
    public void SlidameIntroChecksTheIntegratedHeadOnlyAfterBothFieldsHavePushed()
    {
        var (body, player, frame) = StandInClosedShaft(56, 105, 0, 0);
        Keys input = Keys.NONE;
        foreach (var (x, y, fraction, upward) in new[]
        {
            (6528, 680, 64, -64), (6528, 672, 64, 1363), (6528, 659, 45, 1299),
            (6528, 646, 90, 1235), (6532, 642, 199, 1171), (6532, 642, 199, 1171)
        })
        {
            StepSlidamePlayer(body, player, frame++, input);
            input = Keys.JUMP;
            Assert.Equal(new Vector(x, FixedSingle.FromSubpixels(y * 256 + fraction)), player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(-upward), player.Velocity.Y);
        }
        Assert.True(player.Falling);
        var stopped = player.Origin;
        for (int t = 0; t < 4; t++)
        {
            StepSlidamePlayer(body, player, frame++, Keys.JUMP);
            Assert.Equal(stopped, player.Origin);
            Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
            Assert.True(t < 3 ? player.Landing : player.Standing);
        }
    }

    [Theory]
    [InlineData(56, 105, 2, 6524, 642, 45, 1299, -4, 0)]
    [InlineData(40, 175, 3, 896, 2866, 90, 1235, 0, 0)]
    [InlineData(21, 175, 4, 640, 1829, 199, 1171, 0, -4)]
    public void SlidameClosedShaftRechecksTheMapOnASuppressedJumpStep(
        int marker, int rise, int jumpSteps, int x, int y, int fraction, int speed, int pushX, int pushY)
    {
        var (body, player, frame) = StandInClosedShaft(marker, rise, 0, -24);
        StepSlidamePlayer(body, player, frame++, Keys.NONE);
        for (int t = 0; t < jumpSteps; t++)
            StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        var contact = new Vector(x, FixedSingle.FromSubpixels(y * 256 + fraction));
        Assert.Equal(contact, player.Origin);
        Assert.True(player.NormalJumping || player.GoingUp);
        Assert.Equal(FixedSingle.FromSubpixels(-speed), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.Falling);
        Assert.Equal(contact + (pushX, pushY), player.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-speed), player.Velocity.Y);
        StepSlidamePlayer(body, player, frame++, Keys.JUMP);
        Assert.True(player.Landing);
        Assert.Equal(contact + (pushX, 2 * pushY), player.Origin);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
    }
}
