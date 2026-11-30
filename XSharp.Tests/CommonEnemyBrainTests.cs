using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class CommonEnemyBrainTests
{
    private static EnemySenses Sense(Vector origin, Vector target, Vector velocity = default, bool ground = false, bool left = false, bool right = false, bool ceiling = false)
    {
        return new(origin, target, true, velocity, ground, left, right, ceiling);
    }

    [Fact]
    public void HopperLaunchesOnlyFromGroundAndWaitsBetweenJumps()
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), -1);
        var profile = new EnemyProfile(EnemyMotion.Hop, Period: 48, Speed: 2, JumpSpeed: 5);
        var launch = brain.Step(profile, Sense((100, 100), (130, 100), ground: true));
        Assert.Equal(new Vector(2, -5), launch.Velocity);
        var air = brain.Step(profile, Sense((102, 95), (130, 100), launch.Velocity));
        Assert.Equal(launch.Velocity, air.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, brain.Step(profile, Sense((104, 100), (130, 100), ground: true)).Velocity);
    }

    [Fact]
    public void PatrolTurnsAtWallAndSpawnRangeWithoutTeleporting()
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), -1);
        var p = new EnemyProfile(EnemyMotion.Patrol, Range: 100, Speed: 1.5);
        Assert.Equal(1.5, (double) brain.Step(p, Sense((100, 100), (0, 100), left: true)).Velocity.X);
        Assert.Equal(-1.5, (double) brain.Step(p, Sense((151, 100), (0, 100))).Velocity.X);
    }

    [Fact]
    public void TurretRequiresTargetAndProducesBoundedBurstOnExactTicks()
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), -1);
        var p = new EnemyProfile(EnemyMotion.Stationary, EnemyAttack.Aimed, Period: 80, Burst: 3);
        var ticks = new List<int>();
        for (int i = 1; i <= 160; i++)
            if (brain.Step(p, Sense((100, 100), (160, 100))).Fire)
                ticks.Add(i);
        Assert.Equal(new[] { 24, 32, 40, 104, 112, 120 }, ticks);
        Assert.False(brain.Step(p, new((100, 100), (160, 100), false, default, false, false, false, false)).Fire);
    }

    [Fact]
    public void ExtendingTrapRetractsToItsAnchorRatherThanDrifting()
    {
        var brain = new EnemyBrain();
        Vector origin = (100, 100);
        brain.Reset(origin, -1);
        var p = new EnemyProfile(EnemyMotion.Extend, Period: 100, Active: 25, Range: 80, Speed: 3);
        var ys = new List<int>();
        for (int i = 0; i < 299; i++)
        {
            origin += brain.Step(p, Sense(origin, (110, 100))).Velocity;
            ys.Add((int) origin.Y);
        }
        Assert.All(ys, y => Assert.InRange(y, 100, 140));
        Assert.Equal(100, (int) origin.Y);
    }

    [Fact]
    public void ShieldOpensDuringAttackAndClosesOutsideIt()
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), -1);
        var p = new EnemyProfile(EnemyMotion.Stationary, EnemyAttack.Horizontal, EnemyDefense.ShieldWhenIdle);
        Assert.True(brain.Step(p, Sense((100, 100), (120, 100))).Reflect);
        for (int i = 1; i < 24; i++)
            brain.Step(p, Sense((100, 100), (120, 100)));
        Assert.False(brain.Step(p, Sense((100, 100), (120, 100))).Reflect);
    }
    [Theory]
    [InlineData(EnemyMotion.Hop)]
    [InlineData(EnemyMotion.Patrol)]
    [InlineData(EnemyMotion.Dive)]
    [InlineData(EnemyMotion.Crawl)]
    [InlineData(EnemyMotion.Extend)]
    public void SaveStateRestoresTimersFacingAndAnchorWithoutChangingContinuation(EnemyMotion motion)
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), -1);
        var p = new EnemyProfile(motion, EnemyAttack.Aimed, Period: 80);
        var senses = Sense((104, 105), (130, 100), new Vector(1, -2));
        for (int i = 0; i < 31; i++)
            brain.Step(p, senses);
        using var bytes = new MemoryStream();
        using var serializer = new XSharp.Serialization.BinarySerializer(bytes);
        serializer.WriteObject(brain);
        bytes.Position = 0;
        var restored = (EnemyBrain) serializer.ReadObject();
        for (int i = 0; i < 200; i++)
            Assert.Equal(brain.Step(p, senses), restored.Step(p, senses));
    }

    [Fact]
    public void CrawlerTurnsOverTheOutsideCornerInsteadOfContinuingUpwardInAir()
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), 1);
        var p = new EnemyProfile(EnemyMotion.Crawl);
        Assert.Equal(new Vector(0, -1), brain.Step(p, Sense((100, 100), (150, 100), right: true)).Velocity);
        Assert.Equal(new Vector(1, 0), brain.Step(p, Sense((100, 80), (150, 100))).Velocity);
    }
    [Fact]
    public void SlideTrapExtendsHorizontallyAndReturnsToItsAnchor()
    {
        var brain = new EnemyBrain();
        brain.Reset((100, 100), -1);
        Vector origin = (100, 100);
        var p = new EnemyProfile(EnemyMotion.Slide, Range: 80, Speed: 2, Period: 100, Active: 25);
        for (int i = 0; i < 99; i++)
        {
            origin += brain.Step(p, Sense(origin, (80, 100))).Velocity;
            Assert.Equal(100, (int) origin.Y);
            Assert.InRange((int) origin.X, 60, 100);
        }
        Assert.Equal(new Vector(100, 100), origin);
    }

}
