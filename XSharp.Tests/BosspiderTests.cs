using Moq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public class BosspiderTests
{
    private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class DetachedState : EntityState
    {
        protected override void OnStart(EntityState lastState, bool resetFrameCounter = true)
        {
        }
    }

    private static Bosspider CreateBoss(int lane, int speed, int[] bridges)
    {
        var boss = new Bosspider { Origin = (Bosspider.GetLaneX(lane), 224) };
        var states = Enumerable.Range(0, Enum.GetNames<BosspiderState>().Length).Select(_ => (EntityState) new DetachedState()).ToArray();
        typeof(Entity).GetField("stateArray", PrivateInstance)!.SetValue(boss, states);
        typeof(Bosspider).GetField("bridges", PrivateInstance)!.SetValue(boss, bridges);
        typeof(Bosspider).GetField("travelSpeed", PrivateInstance)!.SetValue(boss, (FixedSingle) speed);
        typeof(Bosspider).GetField("descentStep", PrivateInstance)!.SetValue(boss, (FixedSingle) speed);
        boss.HitResponse = HitResponse.REFLECT;
        boss.State = BosspiderState.DESCENDING;
        return boss;
    }

    private static void Tick(Bosspider boss, string method, long frame = 0)
    {
        typeof(Bosspider).GetMethod(method, PrivateInstance)!.Invoke(boss, [null, frame]);
    }

    [Theory]
    [InlineData(32, 4)]
    [InlineData(17, 4)]
    [InlineData(16, 4)]
    [InlineData(15, 5)]
    [InlineData(8, 5)]
    [InlineData(7, 6)]
    [InlineData(1, 6)]
    [InlineData(0, 6)]
    public void SpeedChangesAtOriginalHealthThresholds(int health, int expected)
    {
        Assert.Equal((FixedSingle) expected, Bosspider.GetTravelSpeed(health));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(-1, 1, 1)]
    [InlineData(-1, 2, 2)]
    [InlineData(-1, 3, 0)]
    [InlineData(0, 0, 1)]
    [InlineData(0, 1, 2)]
    [InlineData(1, 0, 2)]
    [InlineData(1, 1, 0)]
    [InlineData(2, 0, 0)]
    [InlineData(2, 1, 1)]
    public void BridgeSelectionMatchesOriginalBranches(int previous, int random, int expected)
    {
        Assert.Equal(expected, Bosspider.SelectBridge(previous, random));
    }

    [Fact]
    public void AllRandomBytesKeepConsecutiveBridgesDistinct()
    {
        for (int previous = 0; previous < 3; previous++)
            for (int random = 0; random <= byte.MaxValue; random++)
            {
                int bridge = Bosspider.SelectBridge(previous, random);
                Assert.InRange(bridge, 0, 2);
                Assert.NotEqual(previous, bridge);
            }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void LaneOutsideArenaIsRejected(int lane)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Bosspider.GetLaneX(lane));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    public void BridgeRowOutsideArenaIsRejected(int row)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Bosspider.GetBridgeY(row));
    }

    [Fact]
    public void AssetIsAvailableAtTheNormalEmbeddedResourcePath()
    {
        Assert.NotEqual(typeof(BaseEngine).Assembly, typeof(Bosspider).Assembly);
        using var stream = typeof(Bosspider).Assembly.GetManifestResourceStream("XSharp.Bosses.X1.Assets.Sprites.Enemies.Bosses.X1.Bosspider.png");
        Assert.NotNull(stream);
        Assert.True(stream.Length > 1000);
    }

    [Fact]
    public void EveryStartLaneAndHealthBandFollowsThePlannedConnections()
    {
        var previousEngine = BaseEngine.Engine;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, new Mock<BaseEngine>().Object);
        try
        {
            foreach (int speed in new[] { 4, 5, 6 })
                for (int seed = 0; seed < 256; seed++)
                    for (int startLane = 0; startLane < 4; startLane++)
                    {
                        int previous = -1;
                        int[] bridges = Enumerable.Range(0, 8).Select(row => previous = Bosspider.SelectBridge(previous, seed >> (row % 4))).ToArray();
                        int expectedLane = startLane;
                        int expectedX = Bosspider.GetLaneX(startLane);
                        foreach (int bridge in bridges)
                            if (expectedLane == bridge || expectedLane == bridge + 1)
                            {
                                bool right = expectedLane == bridge;
                                expectedLane = bridge * 2 + 1 - expectedLane;
                                int target = Bosspider.GetLaneX(expectedLane);
                                // The probe behind the moving body first enters a right
                                // endpoint at x >= target and a left endpoint at x < target.
                                expectedX += right
                                    ? ((target - expectedX + speed - 1) / speed) * speed
                                    : -((expectedX - target) / speed + 1) * speed;
                            }
                        var boss = CreateBoss(startLane, speed, bridges);
                        int frames = 0;
                        while (boss.State != BosspiderState.VULNERABLE && frames++ < 1000)
                        {
                            Tick(boss, boss.State == BosspiderState.DESCENDING ? "OnDescending" : "OnTraversing");
                        }
                        Assert.True(frames < 1000);
                        int floorY = 224 + ((432 - 224 + speed - 1) / speed) * speed;
                        Assert.Equal(new Vector(expectedX, floorY), boss.Origin);
                        Assert.Equal(Vector.NULL_VECTOR, boss.Velocity);
                        Assert.Equal(HitResponse.REFLECT, boss.HitResponse);
                        Tick(boss, "OnVulnerable", 0);
                        Assert.Equal(HitResponse.ACCEPT, boss.HitResponse);
                        Tick(boss, "OnVulnerable", 23);
                        Assert.Equal(BosspiderState.VULNERABLE, boss.State);
                        Tick(boss, "OnVulnerable", 24);
                        Assert.Equal(BosspiderState.RETREATING, boss.State);
                        Assert.Equal(HitResponse.REFLECT, boss.HitResponse);
                        for (int frame = 0; frame < 100 && boss.State == BosspiderState.RETREATING; frame++)
                        {
                            Tick(boss, "OnRetreating");
                        }
                        Assert.Equal(BosspiderState.WAITING, boss.State);
                        Assert.Equal((FixedSingle)(floorY - ((floorY - 224) / 3 + 1) * 3), boss.Origin.Y);
                        Assert.Equal(Vector.NULL_VECTOR, boss.Velocity);
                    }
        }
        finally
        {
            typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previousEngine);
        }
    }

    [Fact]
    public void DamageDuringAnAttackPreservesItsLatchedSpeed()
    {
        var previousEngine = BaseEngine.Engine;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, new Mock<BaseEngine>().Object);
        try
        {
            var boss = CreateBoss(0, 4, new int[8]);
            boss.Health = 7;
            Tick(boss, "OnDescending");
            Assert.Equal(new Vector(0, 4), boss.Velocity);
        }
        finally
        {
            typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previousEngine);
        }
    }

    [Theory]
    [InlineData(0, 14, -13, 3, -3, 1)]
    [InlineData(1, -14, -13, -3, -3, 1)]
    [InlineData(2, 14, -10, 1, -2, 0)]
    [InlineData(3, -14, -10, -1, -2, 0)]
    public void PetitpiderSpawnTuplesMatchOriginalTable(int index, int x, int y, int vx, int vy, int variant)
    {
        Assert.Equal(new Vector(x, y), Petitpider.GetSpawnOffset(index));
        Assert.Equal(new Vector(vx, vy), Petitpider.GetSpawnVelocity(index));
        Assert.Equal(variant, Petitpider.GetSpawnVariant(index));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 3)]
    public void PetitpiderVariantsUseOriginalWalkingSpeeds(int variant, int expected)
    {
        Assert.Equal((FixedSingle) expected, Petitpider.GetWalkingSpeed(variant));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void InvalidSpawnTupleIsRejected(int index)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Petitpider.GetSpawnOffset(index));
        Assert.Throws<ArgumentOutOfRangeException>(() => Petitpider.GetSpawnVelocity(index));
        Assert.Throws<ArgumentOutOfRangeException>(() => Petitpider.GetSpawnVariant(index));
    }

    [Theory]
    [InlineData(PetitpiderState.FLYING, 0.25)]
    [InlineData(PetitpiderState.LANDING, 0)]
    [InlineData(PetitpiderState.WALKING, 0)]
    [InlineData(PetitpiderState.CLIMBING, 0)]
    public void PetitpiderGravityOnlyAppliesDuringTheLaunch(PetitpiderState state, double expected)
    {
        var enemy = new Petitpider();
        var states = Enumerable.Range(0, 4).Select(_ => (EntityState) new DetachedState()).ToArray();
        typeof(Entity).GetField("stateArray", PrivateInstance)!.SetValue(enemy, states);
        enemy.State = state;
        Assert.Equal((FixedSingle) expected, enemy.GetGravity());
    }

    [Fact]
    public void PetitpiderLandingStopsItsLaunchAndWaitsForTheLandingAnimation()
    {
        var enemy = new Petitpider { Velocity = (3, 2) };
        var states = Enumerable.Range(0, 4).Select(_ => (EntityState) new DetachedState()).ToArray();
        typeof(Entity).GetField("stateArray", PrivateInstance)!.SetValue(enemy, states);
        enemy.State = PetitpiderState.FLYING;
        typeof(Petitpider).GetMethod("OnLanded", PrivateInstance)!.Invoke(enemy, null);
        Assert.Equal(PetitpiderState.LANDING, enemy.State);
        Assert.Equal(Vector.NULL_VECTOR, enemy.Velocity);
    }
}
