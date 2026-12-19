using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Helit CreateReviewHelit(ushort placement)
    {
        Prepare(typeof(Helit));
        Helit body = engine.Entities.Create<Helit>(Helit.Data.PlacementParameters(placement, (100, 100)));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        Assert.False(body.UsesGenericController);
        Assert.Equal((FixedSingle)5, body.Health);
        Assert.Equal((FixedSingle)2, body.ContactDamage);
        Assert.Equal((ushort)0, body.Subtype);
        Assert.Equal((placement & 128) != 0, body.HorizontalApproach);
        return body;
    }

    private static void AdvanceReviewHelit(ContentEnemy actor, int ticks = 1)
    {
        while (ticks-- > 0)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private ContentEnemy[] ReviewHelitShots() => engine.Entities.OfType<ContentEnemy>().Where(e => e is not Helit).ToArray();

    [Theory]
    [InlineData(112, false)]
    [InlineData(113, true)]
    [InlineData(114, true)]
    [InlineData(115, false)]
    public void HelitSamplesTheTwoIntegerRowsAfterMoving(int playerY, bool fires)
    {
        Target().Origin = (100, playerY);
        var body = CreateReviewHelit(0x40);
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(304)), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 100 + FixedSingle.FromSubpixels(304)), body.Origin);
        Assert.Equal(fires ? 1 : 0, ReviewHelitShots().Length);
        if (fires)
        {
            var missile = Assert.Single(ReviewHelitShots());
            Assert.Equal(new Vector(100, 111), missile.Origin);
            Assert.True(missile.Spawning);
        }
    }

    [Fact]
    public void HelitReloadHoldsPositionAndAllowsASecondConsecutiveHeightMatch()
    {
        Target().Origin = (70, 114);
        var body = CreateReviewHelit(0);
        AdvanceReviewHelit(body);
        Assert.Equal(Direction.LEFT, body.Direction);
        Vector first = body.Origin;
        for (int tick = 1; tick <= 26; tick++)
        {
            AdvanceReviewHelit(body);
            Assert.Equal(first, body.Origin);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(304)), body.Velocity);
            Assert.Equal(tick switch { < 2 => 0, < 9 => 1, < 17 => 2, < 25 => 3, _ => 0 }, body.CurrentAnimation.CurrentFrame);
            Assert.Single(ReviewHelitShots());
        }
        AdvanceReviewHelit(body);
        Assert.Equal(2, ReviewHelitShots().Length);
        Assert.Equal(new Vector(100, 100 + FixedSingle.FromSubpixels(608)), body.Origin);
        Vector second = body.Origin;
        AdvanceReviewHelit(body, 26);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        AdvanceReviewHelit(body, 40);
        Assert.Equal(second, body.Origin);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-16)), body.Velocity);
        Assert.Equal(second + body.Velocity, body.Origin);
        Assert.Equal(2, ReviewHelitShots().Length);
    }

    [Fact]
    public void HelitReconsidersVerticalDirectionOnlyAfterSixtyFourCountdownTicks()
    {
        Target().Origin = (70, 50);
        var body = CreateReviewHelit(0);
        AdvanceReviewHelit(body, 64);
        Assert.Equal(new Vector(100, 176), body.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(304)), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 176 + FixedSingle.FromSubpixels(304)), body.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-304)), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 176), body.Origin);
        Assert.Empty(ReviewHelitShots());
    }

    [Theory]
    [InlineData(-97, false)]
    [InlineData(-96, true)]
    [InlineData(95, true)]
    [InlineData(96, false)]
    public void HelitHorizontalGateIsHalfOpenAndUsesPostMoveIntegerCoordinates(int distance, bool fires)
    {
        int x = distance < 0 ? 98 : 101;
        Target().Origin = (x + distance, 210);
        var body = CreateReviewHelit(0x83);
        AdvanceReviewHelit(body, 64);
        Assert.Empty(ReviewHelitShots());
        Assert.Equal(new Vector(100, 176), body.Origin);
        var speed = new Vector(FixedSingle.FromSubpixels(distance < 0 ? -352 : 352), 0);
        Assert.Equal(speed, body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(100, 176) + speed, body.Origin);
        Assert.Equal(fires ? 1 : 0, ReviewHelitShots().Length);
    }

    [Fact]
    public void HelitHorizontalPairCopiesSeparateTurnHeightsAndDelaysEscape()
    {
        Target().Origin = (170, 210 + FixedSingle.FromSubpixels(1));
        var body = CreateReviewHelit(0x80);
        AdvanceReviewHelit(body, 65);
        Vector launch = body.Origin;
        var first = Assert.Single(ReviewHelitShots());
        Assert.Equal(new Vector(101, 186), first.Origin);
        first.NotifySpawn();
        first.PostSpawn();
        first.KillOnOffscreen = false;
        AdvanceReviewHelit(first, 23);
        Assert.Equal(new Vector(101, 209), first.Origin);
        Assert.Equal(new Vector(0, 1), first.Velocity);
        AdvanceReviewHelit(first);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(608), 0), first.Velocity);
        AdvanceReviewHelit(body, 26 + 32);
        Assert.Single(ReviewHelitShots());
        Assert.Equal(launch, body.Origin);
        AdvanceReviewHelit(body);
        var second = Assert.Single(ReviewHelitShots(), shot => shot != first);
        Assert.Equal(new Vector(101, 186), second.Origin);
        second.NotifySpawn();
        second.PostSpawn();
        second.KillOnOffscreen = false;
        AdvanceReviewHelit(second);
        Assert.Equal(new Vector(101, 187), second.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(576), 0), second.Velocity);
        AdvanceReviewHelit(body, 26 + 40);
        Assert.Equal(launch, body.Origin);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(48), 0), body.Velocity);
        Assert.Equal(launch + body.Velocity, body.Origin);
        AdvanceReviewHelit(body, 11);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(510), FixedSingle.FromSubpixels(-66)), body.Velocity);
        var beforeClamp = body.Origin;
        AdvanceReviewHelit(body);
        Assert.Equal(beforeClamp + new Vector(FixedSingle.FromSubpixels(546), FixedSingle.FromSubpixels(-78)), body.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(512), FixedSingle.FromSubpixels(-78)), body.Velocity);
        AdvanceReviewHelit(body, 35);
        Assert.Equal(new Vector(2, -2), body.Velocity);
        AdvanceReviewHelit(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(504), -2), body.Velocity);
    }
}
