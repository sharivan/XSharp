using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BarWayingReviewTests
{
    [Theory]
    [InlineData(0, false, false, false)]
    [InlineData(2, true, false, false)]
    [InlineData(0xC2, true, true, true)]
    public void NativePlacementSplitsSentryAndBothOrientationFlags(int input, bool sentry, bool inverted, bool right)
    {
        var args = BarWaying.Data.PlacementParameters((ushort) input, (72, 96));
        Assert.Equal(sentry, args.GetType().GetProperty(nameof(BarWaying.Sentry))!.GetValue(args));
        Assert.Equal(inverted, args.GetType().GetProperty(nameof(BarWaying.CeilingMounted))!.GetValue(args));
        Assert.Equal(right, args.GetType().GetProperty(nameof(BarWaying.StartsRight))!.GetValue(args));
        Assert.Equal(false, args.GetType().GetProperty(nameof(BarWaying.UnsupportedPlacement))!.GetValue(args));
        Assert.Equal(21, BarWaying.Data.Profile.Health);
        Assert.Equal(2, BarWaying.Data.Profile.Damage);
    }

    [Theory]
    [InlineData(112)]
    [InlineData(-112)]
    public void SentryWaitsForStrictRangeAndLastOpeningPoseBeforeSpawning(int delta)
    {
        var body = new BarWayingMotion((100, 50), true, false);
        int attempts = 0;
        bool Emit() { attempts++; return true; }
        body.Advance(100 + delta, FailRandom, NoTerrain, Emit);
        Assert.Equal(BarWayingPhase.Watching, body.Phase);
        Assert.Equal(0, body.Frame);
        body.Advance(100 + delta - System.Math.Sign(delta), FailRandom, NoTerrain, Emit);
        Assert.Equal(BarWayingPhase.Opening, body.Phase);
        for (int i = 0; i < 51; i++)
            body.Advance(800, FailRandom, NoTerrain, Emit);
        Assert.Equal(11, body.Frame);
        body.Advance(800, FailRandom, NoTerrain, Emit);
        Assert.Equal(23, body.Frame);
        Assert.Equal(0, attempts);
        body.Advance(800, FailRandom, NoTerrain, Emit);
        Assert.Equal(1, attempts);
        Assert.Equal(12, body.Frame);
        Assert.Equal(BarWayingPhase.Extending, body.Phase);
        Assert.Equal(new Vector(100, 50), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.True(body.Link());
        Assert.False(body.Link());
        Assert.Equal(BarWayingPhase.Linked, body.Phase);
    }

    [Fact]
    public void RejectedAllocationLeavesTheLastPoseEligibleForAnotherAttempt()
    {
        var body = new BarWayingMotion((0, 0), true, false);
        int attempts = 0;
        bool Emit() => ++attempts == 2;
        for (int i = 0; i < 54; i++)
            body.Advance(0, FailRandom, NoTerrain, Emit);
        Assert.Equal(1, attempts);
        Assert.Equal(BarWayingPhase.Opening, body.Phase);
        body.Advance(0, FailRandom, NoTerrain, Emit);
        Assert.Equal(2, attempts);
        Assert.Equal(BarWayingPhase.Extending, body.Phase);
    }

    [Fact]
    public void PatrolDefersTheFirstMoveAndRerollsAfterSixteenUpdates()
    {
        var body = new BarWayingMotion((100, 80), false, false);
        int calls = 0;
        ushort Random() { calls++; return 0; }
        for (int i = 1; i <= 17; i++)
        {
            body.Advance(0, Random, p => p.Y == 104, NeverEmit);
            Assert.Equal(i == 17 ? 2 : 1, calls);
            Assert.Equal(new Vector(100 - System.Math.Max(i - 2, 0), 80), body.Origin);
            Assert.Equal(new Vector(-1, 0), body.Velocity);
            if (i == 7) Assert.Equal(0, body.Frame);
            if (i == 8) Assert.Equal(21, body.Frame);
        }
    }

    [Theory]
    [InlineData(96, 3, (int) BarWayingPhase.Left)]
    [InlineData(96, 4, (int) BarWayingPhase.Right)]
    [InlineData(96, 13, (int) BarWayingPhase.Opening)]
    [InlineData(96, 15, (int) BarWayingPhase.Left)]
    [InlineData(95, 9, (int) BarWayingPhase.Opening)]
    [InlineData(64, 8, (int) BarWayingPhase.Right)]
    [InlineData(63, 4, (int) BarWayingPhase.Right)]
    [InlineData(0, 5, (int) BarWayingPhase.Opening)]
    [InlineData(-1, 7, (int) BarWayingPhase.Left)]
    [InlineData(-1, 8, (int) BarWayingPhase.Opening)]
    public void DistanceChoiceKeepsTheComparisonCarry(int delta, int sample, int expected)
    {
        Assert.Equal((BarWayingPhase) expected, BarWayingMotion.Choose(delta, sample));
    }

    [Theory]
    [InlineData(false, -1)]
    [InlineData(true, 1)]
    public void LinkedTipMovesThreeAndAHalfPixelsPerTickAndWaitsForTheLatchPose(bool inverted, int sign)
    {
        var tip = new BarWayingTipMotion((100, 150), inverted);
        Assert.Equal(new Vector(100, 150 + sign * 48), tip.Origin);
        for (int i = 1; i <= 3; i++)
        {
            tip.Advance(_ => i == 3);
            Assert.Equal(new Vector(100, 150 + sign * (48 + 3.5 * i)), tip.Origin);
        }
        Assert.Equal(Vector.NULL_VECTOR, tip.Velocity);
        Assert.False(tip.Linked);
        for (int i = 4; i <= 12; i++)
            tip.Advance(NoTerrain);
        Assert.False(tip.Linked);
        Assert.Equal(15, tip.Frame);
        tip.Advance(NoTerrain);
        Assert.True(tip.Linked);
        Assert.Equal(15, tip.Frame);
        Assert.Equal(10, tip.Extension);
    }

    [Theory]
    [InlineData(8, (int) BarWayingPhase.Opening)]
    [InlineData(9, (int) BarWayingPhase.Reverse)]
    public void MissingEitherSupportProbeSelectsTheObstacleRow(int roll, int expected)
    {
        var body = new BarWayingMotion((100, 100), false, true);
        int calls = 0;
        ushort Random() => (ushort) (++calls == 1 ? 0 : roll);
        for (int i = 0; i < 3; i++)
            body.Advance(0, Random, p => p.Y == 76 && p.X > 100, NeverEmit);
        Assert.Equal(2, calls);
        Assert.Equal((BarWayingPhase) expected, body.Phase);
        Assert.Equal(new Vector(99, 100), body.Origin);
        if (body.Phase == BarWayingPhase.Reverse)
        {
            body.Advance(0, FailRandom, p => p.Y == 76, NeverEmit);
            Assert.Equal(new Vector(100, 100), body.Origin);
            Assert.Equal(new Vector(1, 0), body.Velocity);
        }
    }

    private static ushort FailRandom() => throw new InvalidOperationException("Unexpected random draw.");
    private static bool NeverEmit() => throw new InvalidOperationException("Unexpected extension.");
    private static bool NoTerrain(Vector _) => false;
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2BarWayingReviewLinksOneTipThenRetiresItWithItsOwner()
    {
        Prepare(typeof(BarWaying));
        Target();
        BarWaying body = engine.Entities.Create<BarWaying>(new { Origin = new Vector(100, 100), Sentry = true });
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        for (int i = 0; i < 53; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Assert.Empty(engine.Entities.OfType<BarWayingExtension>());
        body.PreThink();
        body.DoFrame();
        body.PostThink();
        var tip = Assert.Single(engine.Entities.OfType<BarWayingExtension>());
        tip.NotifySpawn();
        tip.PostSpawn();
        Assert.Equal(new Vector(100, 52), tip.Origin);
        Assert.Equal(new Vector(0, -3.5), tip.Velocity);
        Assert.Equal(15, tip.CurrentAnimation.CurrentFrame);
        Assert.Equal(0, (int) tip.ContactDamage);
        for (int i = 0; i < 12; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            tip.PreThink();
            tip.DoFrame();
            tip.PostThink();
        }
        Assert.Single(engine.Entities.OfType<BarWayingExtension>());
        Assert.Equal(new Vector(100, 10), tip.Origin);
        body.Kill();
        tip.PreThink();
        tip.DoFrame();
        tip.PostThink();
        Assert.True(tip.MarkedToRemove);
    }

    [Fact]
    public void X2BarWayingReviewCannotImportAnOrphanedExtensionAsAPatrol()
    {
        var args = BarWaying.Data.PlacementParameters(4, (100, 100));
        Assert.True((bool) args.GetType().GetProperty(nameof(BarWaying.UnsupportedPlacement))!.GetValue(args)!);
    }
}
