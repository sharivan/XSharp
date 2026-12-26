using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1HotarionReviewTests
{
    [Theory]
    [InlineData(0, -6, 124, 255, 112, 255)]
    [InlineData(200, 6, 0, 76, 0, 88)]
    public void LethalHitBeforeLightActivationPublishesTheFreshlyContractedRows(
        int playerX, int dx, byte firstLeft, byte firstRight, byte nextLeft, byte nextRight)
    {
        var body = new X1HotarionControl();
        body.Prepare((100, 100));
        body.Advance(playerX, 0, 0, 0);
        Assert.Equal(2, body.LightPhase);
        Assert.False(body.LightingActive);
        Assert.True(body.BufferBank);
        Assert.Equal(49, body.ContourHeight);
        Assert.Equal(firstLeft, body.Left[76]);
        Assert.Equal(firstRight, body.RightEdge[76]);

        body.BeginCollapse();
        body.Advance(playerX, 0, 0, 0);
        Assert.True(body.LightingActive);
        Assert.False(body.BufferBank);
        CheckStrip(1, 80, 122, firstLeft, firstRight);
        body.Advance(playerX, 0, 0, 0);
        Assert.True(body.BufferBank);
        CheckStrip(2, 82, 118, nextLeft, nextRight);

        void CheckStrip(int step, int first, int last, byte left, byte right)
        {
            Assert.Equal(new Vector(100 + step * dx, 100), body.Origin);
            Assert.Equal(new Vector(dx, 0), body.Velocity);
            Assert.Equal(4, body.LightPhase);
            Assert.Equal(last - first + 1, body.ContourHeight);
            for (int row = 0; row < 224; row++)
            {
                bool lit = row >= first && row <= last;
                Assert.Equal(lit ? left : 255, body.Left[row]);
                Assert.Equal(lit ? right : 0, body.RightEdge[row]);
            }
        }
    }

    [Theory]
    [InlineData(287, false)]
    [InlineData(288, true)]
    public void VerticalRetirementRunsTheEntryPassBeforeShrinkingTheWindow(int y, bool outside)
    {
        var body = new X1HotarionControl();
        body.Prepare((100, y));
        var step = body.Advance(200, 0, 0, 0);

        Assert.Equal(outside, body.Closing);
        Assert.Equal(!outside, body.BufferBank);
        Assert.Equal(outside ? 4 : 2, (int)body.LightPhase);
        Assert.Equal(outside ? 43 : 49, body.ContourHeight);
        Assert.Equal(0, body.ClosingInset);
        Assert.True(step.LampSound);
        Assert.False(step.RepeatLampSound);
        Assert.False(step.Trail);
        Assert.Equal(new Vector(100, y), body.Origin);
    }

    [Theory]
    [InlineData(313, true, false)]
    [InlineData(314, true, true)]
    [InlineData(314, false, false)]
    public void FailedEntryRepeatsTheLampCommandOnlyOnTheRetirementEdge(int x, bool retire, bool outside)
    {
        var body = new X1HotarionControl();
        body.Prepare((x, 100));
        var first = body.Advance(400, 0, 0, 0, retire);
        Assert.True(first.LampSound);
        Assert.False(first.RepeatLampSound);
        Assert.True(body.BufferBank);

        var edge = body.Advance(400, 0, 0, 0, retire);
        Assert.Equal(outside, body.Closing);
        Assert.Equal(outside, body.BufferBank);
        Assert.True(edge.LampSound);
        Assert.Equal(outside, edge.RepeatLampSound);
        Assert.Equal(0, body.LightPhase);
        Assert.Equal(outside ? 24 : 0, body.ClosingInset);
        Assert.Equal(new Vector(x + 6, 100), body.Origin);
        Assert.Equal(2, body.TrailWait);

        if (!outside) return;
        var closing = body.Advance(400, 0, 0, 0, retire);
        Assert.True(closing.LampSound);
        Assert.False(closing.RepeatLampSound);
        Assert.False(body.BufferBank);
        Assert.Equal(48, body.ClosingInset);
        Assert.Equal(new Vector(x + 12, 100), body.Origin);
    }

    [Fact]
    public void ActiveWindowUsesTheCurrentCameraBeforeTheFirstRetirementInset()
    {
        var body = new X1HotarionControl();
        body.Prepare((100, 100));
        for (int i = 0; i <= 36; i++) body.Advance(200, 0, 0, 0);
        Assert.Equal(new Vector(316, 100), body.Origin);
        Assert.True(body.BufferBank);
        Assert.False(body.Closing);
        Assert.True(body.LightingActive);

        var edge = body.Advance(200, 0, 6, 6);
        Assert.True(body.Closing);
        Assert.True(body.BufferBank);
        Assert.Equal(new Vector(322, 100), body.Origin);
        Assert.Equal(new Vector(6, 0), body.Velocity);
        Assert.False(edge.Trail);
        Assert.False(edge.LampSound);
        Assert.Equal(43, body.ContourHeight);
        // Top = 100 - 6 - 24 + 3. The rasterizer blanks pairs through row 73.
        Assert.Equal(0, body.RightEdge[73]);
        Assert.Equal(255, body.RightEdge[74]);

        body.Advance(200, 0, 6, 0);
        Assert.False(body.BufferBank);
        Assert.Equal(37, body.ContourHeight);
        Assert.Equal(0, body.RightEdge[75]);
        Assert.Equal(255, body.RightEdge[76]);
    }
}
