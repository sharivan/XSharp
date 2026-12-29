using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ArmorCaptureGateTests
{
    private static IntroArmorCombat Actor(int phase) =>
        new(new RoadAttackerArrival((400, 414))) { Phase = phase, Right = true };

    private static byte Floor(X1TerrainSample p) => p.Y >= 448 ? (byte)CollisionData.SOLID : (byte)0;

    [Theory]
    [InlineData(20, 3, 1)]
    [InlineData(20, 16, 0)]
    [InlineData(31, 16, 1)]
    [InlineData(160, 3, 1)]
    [InlineData(160, 16, 0)]
    public void DecisionChecksCaptureAfterChoosingAnAction(int dx, int health, int roll)
    {
        var body = Actor(4);
        int draws = 0;
        body.Advance(400 + dx, health, true, () => { draws++; return roll; }, Floor, null);
        Assert.Equal((26, 0), (body.Phase, body.Step));
        Assert.Equal(dx == 160 && roll == 0 ? 2 : 1, draws);
    }

    [Theory]
    [InlineData(6, 32, 8, 401)]
    [InlineData(6, 33, 26, 401)]
    [InlineData(12, 31, 8, 400)]
    [InlineData(14, 31, 8, 400)]
    [InlineData(12, 32, 26, 404)]
    [InlineData(14, 32, 26, 404)]
    public void EarlyPunchSelectionSkipsTheMovingGate(int phase, int dx, int expected, int x)
    {
        var body = Actor(phase);
        body.Advance(400 + dx, 16, true, () => 1, Floor, null);
        Assert.Equal((expected, 0, x), (body.Phase, body.Step, body.Position.X.Floor()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    public void PunchWaitExpiryAndTerminalMarkerSkipTheGate(int delay)
    {
        var body = Actor(8);
        for (int t = 1; t <= 15 + delay; t++)
        {
            body.Advance(496, 16, true, () => delay, Floor, null);
            Assert.Equal((8, t < 15 + delay ? 2 : 4), (body.Phase, body.Step));
        }
        body.Advance(496, 16, true, () => delay, Floor, null);
        Assert.Equal((26, 0), (body.Phase, body.Step));

        body = Actor(8);
        for (int t = 0; t < 15 + delay + 24; t++)
            body.Advance(496, 16, false, () => delay, Floor, null);
        Assert.Equal((8, 4), (body.Phase, body.Step));
        body.Advance(496, 16, true, () => delay, Floor, null);
        Assert.Equal((4, 0), (body.Phase, body.Step));
    }

    [Fact]
    public void ComboWindupDoesNotCheckCaptureUntilItsFirstMove()
    {
        var body = Actor(38);
        for (int t = 1; t <= 61; t++)
        {
            body.Advance(700, 16, true, () => 1, Floor, null);
            Assert.Equal((38, t < 61 ? 2 : 4, 400), (body.Phase, body.Step, body.Position.X.Floor()));
        }
        body.Advance(700, 16, true, () => 1, Floor, null);
        Assert.Equal((26, 0, 404), (body.Phase, body.Step, body.Position.X.Floor()));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void IntroRetreatChecksOnTheNextDecision(int direction)
    {
        var body = Actor(4);
        int attempts = 0;
        for (int t = 1; t <= 55; t++)
        {
            body.Advance(400 + direction * 24, 3, t >= 54, () => 1, Floor, (_, right) =>
            {
                attempts++;
                Assert.Equal((54, direction > 0), (t, right));
            });
            Assert.Equal(t < 54 ? 24 : t == 54 ? 4 : 26, body.Phase);
        }
        Assert.Equal(1, attempts);
    }
}
