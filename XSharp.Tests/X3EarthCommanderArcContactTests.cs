using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-1, false)]
    [InlineData(-1, true)]
    [InlineData(1, true)]
    public void EarthCommanderArcMirrorsTheSignedCenterBeforeTestingEachEdge(int playerSide, bool rotating)
    {
        var (_, pair, _) = StartEarthPair(playerSide, rotating);
        foreach (var arc in pair)
        {
            // $06:D17D, $06:D15F and $06:D173 all have positive X offsets.
            int halfWidth = rotating && arc.Mirrored ? 16 : 12;
            int halfHeight = rotating && !arc.Mirrored ? 12 : 6;
            int dx = arc.Direction == Direction.LEFT ? halfWidth : -halfWidth;
            int dy = rotating && !arc.Mirrored ? -12 : 0;
            var center = arc.PixelOrigin + (dx, dy);
            bool Intersects(int x, int y) => X3BusterControl.Intersects(
                arc.Hitbox, new Box(center + (x, y), (-4, -4), (4, 4)));
            foreach (int side in new[] { -1, 1 })
            {
                Assert.True(Intersects(side * (halfWidth + 4), 0));
                Assert.False(Intersects(side * (halfWidth + 5), 0));
                Assert.True(Intersects(0, side * (halfHeight + 4)));
                Assert.False(Intersects(0, side * (halfHeight + 5)));
            }
        }
    }

    [Fact]
    public void EarthCommanderUpperArcMeetsTheHeldShieldBeforeTheRetiringLowerArc()
    {
        var (body, pair, _) = StartEarthPair(-1, true);
        var lower = pair[0];
        var upper = pair[1];
        Assert.True(lower.Mirrored);
        Assert.False(upper.Mirrored);
        var shield = new X3ChargedFrostShieldControl();
        var input = new X3ChargedFrostShieldControl.Input((100, 100), 13, true, 0, 0, 0);
        static X3FrostShieldControl.Terrain Air(Vector requested, Box _) => new(requested, 0);
        shield.Begin((126.25, 94.5), true);
        for (int i = 0; i < 44; i++) shield.Step(input, Air);

        // At t2973 both arcs have the same integer position. The held
        // shield misses the first by five pixels, then overlaps the second.
        Assert.Equal(lower.PixelOrigin, upper.PixelOrigin);
        void PositionShield(int dx, int dy) => shield.TranslateAttachment(
            lower.PixelOrigin + (dx, dy) - shield.Origin - shield.Hitbox.Center);
        PositionShield(-15, 7);
        shield.Step(input, Air, [new(lower.Hitbox, 3), new(upper.Hitbox, 3)]);
        Assert.Equal(1, shield.InterceptedSlot);
        upper.Kill();

        // At t2974 the remaining slot has updated its facing before
        // checking its parent's exit. The shield still visits that slot.
        var strike = new EarthBodyStrike { Origin = body.Origin, Alive = true };
        strike.Hurt(body, 5);
        TickEarthCommander(lower);
        Assert.False(lower.Visible);
        Assert.False(lower.MarkedToRemove);
        PositionShield(-12, 5);
        shield.Step(input, Air, [new(lower.Hitbox, 3)]);
        Assert.Equal(0, shield.InterceptedSlot);
    }
}
