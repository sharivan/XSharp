using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CroakerHopperReviewAllocatesItsCompanionInsteadOfStayingIdle()
    {
        Prepare(typeof(CroakerHopper));
        var body = Spawn(typeof(CroakerHopper));
        Assert.False(body.UsesGenericController);
        Assert.Equal((FixedSingle) 12, body.Health);
        Assert.Equal((FixedSingle) 3, body.ContactDamage);
        Assert.Equal("Original", body.CurrentAnimationName);
        TickCroaker(body);
        Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    private static void TickCroaker(ContentEnemy enemy, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(0x40, true)]
    public void CroakerHopperReviewTranslatesThePlacementAtImport(int source, bool mobile)
    {
        var data = Prepare(typeof(CroakerHopper));
        var enemy = Assert.IsType<CroakerHopper>(ContentEnemyRegistration.Create(engine, data, (ushort) source, (100, 100)));
        Assert.Equal(mobile, enemy.Mobile);
        Assert.Equal((ushort) 0, enemy.Subtype);
    }

    [Theory]
    [InlineData(63, 47, true)]
    [InlineData(64, 47, false)]
    [InlineData(63, 48, false)]
    [InlineData(-63, -47, true)]
    [InlineData(-64, 0, false)]
    public void CroakerHopperReviewChecksBothStrictProximityBounds(int x, int y, bool close)
    {
        Prepare(typeof(CroakerHopper));
        Target().Origin = (100 + x, 100 + y);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        engine.RNG.UpdateSeed(1);
        TickCroaker(body, 2);
        Assert.Equal(close ? CroakerHopperAction.DoubleHop : CroakerHopperAction.Rest, body.Action);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void CroakerHopperReviewDoubleHopPreparesSpeedBeforeTheBodyAndChildSeePoseSix()
    {
        Prepare(typeof(CroakerHopper));
        Target();
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        TickCroaker(body);
        CompleteSpawns();
        var child = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        TickCroaker(body, 5);
        Assert.Equal(CroakerHopperAction.DoubleHop, body.Action);
        Assert.Equal(5, body.Pose.Frame);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);

        // $07:AA50 decrements the fourth time, selects pose 6 and writes both speeds.
        var launch = new Vector(FixedSingle.FromSubpixels(0x2A0), -2);
        TickCroaker(body);
        Assert.Equal(launch, body.Velocity);
        Assert.Equal(3, body.Pose.Frame);
        Assert.False(body.Pose.Marker);
        TickCroaker(body, 5);
        Assert.True(body.Pose.Marker);
        Assert.Equal(13, body.Pose.Frame);
        Assert.Equal(body.Origin, child.Origin);
        // The child read the new marker after the body. $07:AAF4 observes it
        // now, selecting motion for the following visit without integrating.
        TickCroaker(body);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(launch, body.Velocity);
        Assert.Equal(body.Origin + new Vector(FixedSingle.FromSubpixels(0x180),
            FixedSingle.FromSubpixels(-0x640)), child.Origin);
        TickCroaker(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x2A0), FixedSingle.FromSubpixels(-0x1C0)), body.Velocity);
        Assert.Equal(new Vector(100, 100) + body.Velocity, body.Origin);
    }

    [Fact]
    public void CroakerHopperReviewSingleHopWaitsForThePoseSixMarker()
    {
        Prepare(typeof(CroakerHopper));
        var player = Target();
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        TickCroaker(body);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
        player.Origin = body.Origin = (228, 100);
        TickCroaker(body, 2);
        Assert.Equal(CroakerHopperAction.Hop, body.Action);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x180), -3), body.Velocity);
        VerifyCroakerLaunchGate(body, -0x2C0);
    }

    [Fact]
    public void CroakerHopperReviewSecondHopWaitsAgainAfterLanding()
    {
        Prepare(typeof(CroakerHopper));
        Floor();
        Target();
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        TickCroaker(body, 14);
        for (int i = 0; i < 80 && body.Velocity.Y != -2; i++)
            TickCroaker(body);
        Assert.Equal(CroakerHopperAction.DoubleHop, body.Action);
        Assert.Equal((FixedSingle) (-2), body.Velocity.Y);
        Assert.Equal(3, body.Pose.Frame);
        VerifyCroakerLaunchGate(body, -0x1C0);
    }

    private static void VerifyCroakerLaunchGate(CroakerHopper body, int movingSpeed)
    {
        var origin = body.Origin;
        var launch = body.Velocity;
        for (int i = 1; i <= 6; i++)
        {
            TickCroaker(body);
            Assert.Equal(origin, body.Origin);
            Assert.Equal(launch, body.Velocity);
            Assert.Equal(i >= 5, body.Pose.Marker);
        }
        TickCroaker(body);
        Assert.Equal(FixedSingle.FromSubpixels(movingSpeed), body.Velocity.Y);
        Assert.Equal(origin + body.Velocity, body.Origin);
    }

    [Theory]
    [InlineData(100, 1)]
    [InlineData(99, -1)]
    public void CroakerHopperReviewFiresThreeMirroredShotsOneUpdateAfterReadingTheMarker(int x, int sign)
    {
        Prepare(typeof(CroakerHopper));
        Target().Origin = (x, 100);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        body.Mobile = false;
        TickCroaker(body, 84);
        Assert.Equal(CroakerHopperAction.Volley, body.Action);
        Assert.Equal(25, body.Pose.Frame);
        Assert.False(body.Pose.Marker);
        TickCroaker(body);
        Assert.Equal(26, body.Pose.Frame);
        Assert.True(body.Pose.Marker);
        TickCroaker(body);
        Assert.Empty(engine.Entities.OfType<CroakerHopperProjectile>());
        TickCroaker(body);
        var shots = engine.Entities.OfType<CroakerHopperProjectile>().OrderBy(s => s.Launch.Y.RawValue).ToArray();
        Assert.Equal(3, shots.Length);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.All(shots, shot => Assert.Equal(new Vector(100, 90), shot.Origin));
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * 195), FixedSingle.FromSubpixels(-473)), shots[0].Launch);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * 425), FixedSingle.FromSubpixels(-284)), shots[1].Launch);
        Assert.Equal(new Vector(2 * sign, 0), shots[2].Launch);
        TickCroaker(body, 6);
        Assert.Equal(3, engine.Entities.OfType<CroakerHopperProjectile>().Count());
    }

    [Fact]
    public void CroakerHopperReviewProjectileMovesForNinetySixUpdatesAndExpires()
    {
        Prepare(typeof(CroakerHopper));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
        var shot = engine.Entities.Create<CroakerHopperProjectile>().Target;
        shot.Initialize((80, 100), Direction.RIGHT, 512, 0);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(new Vector(80, 100), shot.Origin);
        Assert.Equal(new Vector(2, 0), shot.Velocity);
        for (int i = 1; i <= 96; i++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(new Vector(80 + 2 * i, 100), shot.Origin);
            Assert.Equal(i == 96, shot.MarkedToRemove);
        }
    }

    [Fact]
    public void CroakerHopperReviewTossWaitsForTheBodyMarkerAndReturnsOnDescent()
    {
        Prepare(typeof(CroakerHopper));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
        Target().Origin = (200, 100);
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        engine.RNG.UpdateSeed(0x50); // $08:CB42 leaves the high nibble at 5.
        TickCroaker(body);
        CompleteSpawns();
        var child = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        TickCroaker(body, 7);
        Assert.Equal(CroakerHopperAction.Toss, body.Action);
        Assert.True(body.Pose.Marker);
        Assert.Equal(body.Origin, child.Origin);
        TickCroaker(body);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-0x460)), child.Velocity);
        Assert.Equal(body.Origin + child.Velocity, child.Origin);
        TickCroaker(body, 35);
        Assert.True(child.Returned);
        Assert.False(child.Orphaned);
        Assert.Equal(new Vector(100, 100), body.Origin);
        body.Kill();
        Assert.True(child.Orphaned);
    }

    [Theory]
    [InlineData(127, false)]
    [InlineData(128, true)]
    public void CroakerHopperReviewAtTheHomeLimitChoosesASingleHop(int offset, bool single)
    {
        Prepare(typeof(CroakerHopper));
        var player = Target();
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        TickCroaker(body);
        body.Origin = (100 + offset, 100);
        player.Origin = body.Origin;
        TickCroaker(body, 2);
        Assert.Equal(single ? CroakerHopperAction.Hop : CroakerHopperAction.DoubleHop, body.Action);
        Assert.Equal(single ? new Vector(FixedSingle.FromSubpixels(384), -3) : Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void CroakerHopperReviewRetreatCountsFromEntryAndReleasesTheCompanion()
    {
        Prepare(typeof(CroakerHopper));
        var body = (CroakerHopper) Spawn(typeof(CroakerHopper));
        body.Condition = CroakerHopperCondition.Retreat;
        TickCroaker(body, 3);
        CompleteSpawns();
        var companion = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        Assert.Equal(CroakerHopperAction.Retreat, body.Action);
        Assert.Equal(20, body.Pose.Frame);
        TickCroaker(body, 179);
        Assert.False(body.MarkedToRemove);
        Assert.False(companion.Orphaned);
        TickCroaker(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(companion.Orphaned);
    }
}
