using XSharp.Bosses.X1;
using Xunit;
using Contacts = XSharp.Bosses.X1.ArmoredArmadilloContacts;
using State = XSharp.Bosses.X1.ArmoredArmadilloState;
using Weapon = XSharp.Bosses.X1.ArmoredArmadilloWeapon;

namespace XSharp.Tests;

public class X1ArmoredArmadilloControlTests
{
    private static readonly ArmoredArmadilloInput Room = new(100, 120, 150);
    private static readonly ArmoredArmadilloInput Floor = Room with { Contacts = Contacts.Floor };
    private static readonly ArmoredArmadilloInput Wall = Room with { Contacts = Contacts.Wall };

    private static void Tick(ArmoredArmadilloControl boss, int count, ArmoredArmadilloInput? input = null)
    {
        for (int i = 0; i < count; i++)
            boss.Step(input ?? Room);
    }

    private static ArmoredArmadilloControl Battle()
    {
        var boss = new ArmoredArmadilloControl();
        Tick(boss, 60);
        Tick(boss, 2, Floor);
        Tick(boss, 25 + 60);
        Tick(boss, 32, Room with { OddGameplayTick = true });
        Tick(boss, 10);
        Assert.Equal(State.Jump, boss.State);
        return boss;
    }

    private static void StartRoll(ArmoredArmadilloControl boss)
    {
        Tick(boss, 1 + 42);
        Tick(boss, 2, Floor);
        Assert.Equal(State.Roll, boss.State);
    }

    private static void ReachWait(ArmoredArmadilloControl boss)
    {
        StartRoll(boss);
        boss.Step(Wall with { DecisionRoll = 5 });
        boss.Step(Floor);
        Tick(boss, 25 + 1);
        Assert.Equal(State.Wait, boss.State);
    }

    private static ArmoredArmadilloControl Volley(byte roll = 0)
    {
        var boss = Battle();
        ReachWait(boss);
        Tick(boss, 30);
        boss.Step(Room with { DecisionRoll = roll });
        Assert.Equal(State.Volley, boss.State);
        return boss;
    }

    [Fact]
    public void AdmissionChecksStageAndCountsHealthOnlyAfterThePoseOnOddUpdates()
    {
        var boss = new ArmoredArmadilloControl();
        boss.Step(Room with { ClearedStage = true });
        Assert.Equal(State.Retired, boss.State);

        boss = new();
        boss.Step(Room with { ClearedStage = true, Refight = true });
        Tick(boss, 58);
        Assert.Equal(1, boss.Delay);
        boss.Step(Room);
        Assert.Equal(State.Drop, boss.State);
        Assert.True(boss.Ball);
        Assert.Equal(-0x40, boss.Step(Floor).MoveY);
        Assert.Equal(0x20, boss.VelocityY);
        Assert.False(boss.RoundBounds);
        boss.Step(Floor);
        Tick(boss, 24);
        Assert.Equal(State.Settle, boss.State);
        boss.Step(Room);
        Assert.Equal(21, boss.Selector);
        var odd = Room with { OddGameplayTick = true };
        Tick(boss, 60, odd);
        Assert.Equal(0, boss.Health);
        Tick(boss, 31, odd);
        boss.Step(Room);
        Assert.Equal(31, boss.Health);
        boss.Step(odd);
        Assert.Equal(32, boss.Health);
        Tick(boss, 9);
        Assert.Equal(State.Ready, boss.State);
        boss.Step(Room);
        Assert.Equal(State.Jump, boss.State);
    }

    [Fact]
    public void RollUsesPreImpactMotionAndVerticalContactWinsOnRicochetCorners()
    {
        var boss = Battle();
        Assert.Equal(0, boss.Step(Room).MoveY);
        Assert.Equal(0x506, boss.VelocityY);
        Assert.Equal(0x4C6, boss.Step(Room).MoveY);
        Tick(boss, 40);
        Assert.Equal(State.Curl, boss.State);
        boss.Step(Room);
        Assert.True(boss.RoundBounds);
        Assert.Equal(-0x5BA, boss.Step(Floor).MoveY);
        Assert.Equal(0x5BA, boss.VelocityY);
        var rebound = boss.Step(Floor);
        Assert.Equal(0x57A, rebound.MoveY);
        Assert.False(rebound.ProbeTerrain);
        Assert.Equal(0x600, boss.Step(Wall with { DecisionRoll = 6 }).MoveX);
        Assert.Equal(State.Ricochet, boss.State);
        Assert.Equal((-0x43B, 0x43B), (boss.VelocityX, boss.VelocityY));
        var corner = boss.Step(Room with { Contacts = Contacts.Ceiling | Contacts.Wall });
        Assert.False(corner.UsedDecisionRoll);
        Assert.Equal((-0x43B, -0x43B), (boss.VelocityX, boss.VelocityY));
        boss.Step(Floor with { DecisionRoll = 5 });
        Assert.Equal(State.Open, boss.State);
        Assert.Equal((-0x100, 0x506), (boss.VelocityX, boss.VelocityY));
        Assert.True(boss.RoundBounds);
        boss.Step(Wall);
        Assert.Equal(0x100, boss.VelocityX);
        Assert.False(boss.RoundBounds);
    }

    [Theory]
    [InlineData(79, 1, State.VolleyStart)]
    [InlineData(-80, 1, State.Jump)]
    [InlineData(127, 2, State.VolleyStart)]
    [InlineData(128, 2, State.Jump)]
    public void DistanceBandsUseIntegerMagnitudeAndRepeatCap(int gap, byte roll, State expected)
    {
        var boss = Battle();
        ReachWait(boss);
        Tick(boss, 29);
        Assert.Equal(1, boss.Delay);
        var decision = boss.Step(Room with { PlayerX = 100 + gap, DecisionRoll = roll });
        Assert.True(decision.UsedDecisionRoll);
        Assert.Equal(expected, boss.State);
        if (expected == State.Jump)
        {
            ReachWait(boss);
            Tick(boss, 29);
            Assert.False(boss.Step(Room with { DecisionRoll = 5 }).UsedDecisionRoll);
            Assert.Equal(State.VolleyStart, boss.State);
        }
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(1, 5)]
    [InlineData(3, 3)]
    [InlineData(15, 5)]
    public void VolleySpendsARequestOnFailureTurnsAtTheMarkerAndResumesFromASnapshot(byte roll, int count)
    {
        var boss = Volley(roll);
        Assert.Equal(count, boss.ShotsLeft);
        Tick(boss, 23);
        var copy = boss.Snapshot();
        var failed = boss.Step(Room with { FreeShotSlots = 0 });
        Assert.True(failed.Fired);
        Assert.Equal(0, failed.ShotCount);
        Assert.Equal(count - 1, boss.ShotsLeft);
        Assert.Equal(count, copy.ShotsLeft);
        var shot = copy.Step(Room).Shot(0);
        Assert.Equal((115 << 8, 106 << 8, 0x300, 4), (shot.X, shot.Y, shot.VelocityX, shot.Damage));
        var left = Room with { PlayerX = 50 };
        Tick(boss, 3, left);
        Assert.Equal(1, boss.Facing);
        boss.Step(left);
        Assert.Equal(-1, boss.Facing);
        Tick(boss, 35, left);
        Assert.Equal(count - 1, boss.ShotsLeft);
        Assert.Equal(-0x300, boss.Step(left).Shot(0).VelocityX);
        Tick(boss, (count - 2) * 40 + 3);
        Assert.Equal(0, boss.ShotsLeft);
        Assert.Equal(State.Volley, boss.State);
        boss.Step(Room);
        Assert.Equal(State.WaitStart, boss.State);
    }

    [Fact]
    public void ThreatClaimPrecedesGuardRollAndWaitRunsDuringGuard()
    {
        var boss = Battle();
        ReachWait(boss);
        var threat = Room with { Threat = new ArmoredArmadilloThreat(79, -35), GuardRoll = 4 };
        Assert.False(boss.Step(threat with { Threat = new ArmoredArmadilloThreat(-80, 0) }).ClaimedThreat);
        Assert.False(boss.Step(threat with { Threat = new ArmoredArmadilloThreat(0, 36) }).ClaimedThreat);
        Assert.True(boss.Step(threat with { GuardRoll = 3 }).ClaimedThreat);
        Assert.False(boss.Guarding);
        Assert.True(boss.Step(threat).ClaimedThreat);
        Assert.True(boss.Guarding);
        Tick(boss, 29);
        Assert.Equal(1, boss.GuardTicks);
        Assert.Equal(0, boss.Delay);
        boss.Step(Room);
        Assert.Equal(State.Wait, boss.State);
        boss.Step(Room);
        Assert.Equal(State.VolleyStart, boss.State);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(8)]
    public void GuardedBusterDeliversCounterInDescendingDirectionOrder(int capacity)
    {
        var boss = Volley();
        var hit = boss.Step(Room with
        {
            Threat = new ArmoredArmadilloThreat(0, 0), GuardRoll = 4, Weapon = Weapon.Buster
        });
        Assert.True(hit.Reflected);
        Assert.Equal(State.CounterStart, boss.State);
        Assert.Equal(32, boss.Health);
        boss.Step(Room);
        Assert.Equal(0, boss.ShotsLeft);
        Assert.Equal(-0x200, boss.Step(Room).MoveX);
        Assert.Equal(-0x200, boss.Step(Room).MoveX);
        Assert.Equal(0, boss.Step(Room).MoveX);
        // $AF:CD95 selector 14 has 22 four-tick records and a 20-tick hold before the release marker.
        Tick(boss, 104);
        Assert.Equal(State.Counter, boss.State);
        var burst = boss.Step(Room with { FreeShotSlots = capacity });
        Assert.True(burst.Fired);
        Assert.True(burst.Radial);
        Assert.Equal(capacity, burst.ShotCount);
        Assert.Throws<ArgumentOutOfRangeException>(() => burst.Shot(capacity));
        if (capacity >= 2)
        {
            Assert.Equal((-0x5A4, 0x5A4), (burst.Shot(0).VelocityX, burst.Shot(0).VelocityY));
            Assert.Equal((-0x800, 0), (burst.Shot(1).VelocityX, burst.Shot(1).VelocityY));
            Assert.Equal(6, burst.Shot(0).Damage);
        }
        if (capacity == 8)
            Assert.Equal((0, 0x800), (burst.Shot(7).VelocityX, burst.Shot(7).VelocityY));
        Tick(boss, 29);
        Assert.Equal(State.CounterRecovery, boss.State);
        boss.Step(Room);
        Assert.Equal(State.WaitStart, boss.State);
    }

    [Fact]
    public void GuardReflectsElectricSparkWithoutStartingABusterCounterAndRestartsTheVolleyPose()
    {
        var boss = Volley();
        Tick(boss, 23);
        var output = boss.Step(Room with
        {
            Threat = new ArmoredArmadilloThreat(2, 2), GuardRoll = 4, Weapon = Weapon.ElectricSpark
        });
        Assert.True(output.Fired);
        Assert.True(output.Reflected);
        Assert.Equal(State.VolleyGuard, boss.State);
        Assert.Equal(3, boss.ShotsLeft);
        Assert.Equal(32, boss.Health);
        Assert.Equal(1, boss.GuardTicks);
        boss.Step(Room);
        Assert.Equal(State.Volley, boss.State);
        Assert.Equal(0, boss.PoseAge);
        Tick(boss, 23);
        Assert.True(boss.Step(Room).Fired);
        Assert.Equal(2, boss.ShotsLeft);
    }

    [Fact]
    public void DamageResumesAnInterruptedVolleyAndImmunityExpiresBeforeCollision()
    {
        var boss = Volley();
        boss.Step(Room with { Weapon = Weapon.Buster, HitFromRight = true });
        Assert.Equal(State.HurtStart, boss.State);
        Assert.Equal(31, boss.Health);
        boss.Step(Room);
        Assert.Equal((-0x100, 0x100), (boss.VelocityX, boss.VelocityY));
        boss.Step(Floor);
        Tick(boss, 19);
        Assert.Equal(State.HurtSlide, boss.State);
        boss.Step(Room);
        Assert.Equal(State.Volley, boss.State);
        Assert.Equal(4, boss.ShotsLeft);
        Tick(boss, 36);
        var lethal = Room with { Weapon = Weapon.Other, OtherDamage = 31 };
        boss.Step(lethal);
        Assert.Equal(1, boss.Invulnerability);
        Assert.Equal(31, boss.Health);
        boss.Step(lethal);
        Assert.Equal(State.Defeated, boss.State);
        Assert.Equal(0, boss.Health);
        Assert.False(boss.Step(Room).Fired);
    }

    [Theory]
    [InlineData(Weapon.ElectricSpark, 29)]
    [InlineData(Weapon.ChargedElectricSpark, 26)]
    public void ShockHoldsThenShedsArmorOnTheTwentiethSlideAndDisablesGuard(Weapon weapon, int health)
    {
        var boss = Battle();
        ReachWait(boss);
        boss.Step(Room with { Weapon = weapon });
        Assert.Equal(health, boss.Health);
        Assert.Equal(180, boss.Invulnerability);
        boss.Step(Room);
        boss.Step(Floor);
        Tick(boss, 89);
        Assert.Equal(State.ShockHold, boss.State);
        Assert.Equal(0, boss.Delay);
        Assert.Equal(0, boss.Step(Room).MoveX);
        Assert.Equal(19, boss.Delay);
        Tick(boss, 19);
        Assert.False(boss.ArmorLost);
        Assert.True(boss.Step(Room).ShedArmor);
        Assert.True(boss.ArmorLost);
        Assert.Equal(0, boss.Selector);
        boss.Step(Room);
        var threat = Room with { Threat = new ArmoredArmadilloThreat(1, 1), GuardRoll = 15 };
        Assert.False(boss.Step(threat).ClaimedThreat);
        Tick(boss, 28);
        boss.Step(Room with { DecisionRoll = 5 });
        Assert.Equal(State.Jump, boss.State);
        Tick(boss, 43);
        Assert.True(boss.Ball);
        Assert.False(boss.Deflects);
        boss.Step(Floor with { Weapon = Weapon.Buster });
        Assert.Equal(health - 1, boss.Health);
        Assert.Equal(State.BallRebound, boss.State);
        boss.Step(Floor);
        boss.Step(Wall);
        boss.Step(Floor);
        Assert.Equal(4, boss.Selector);
        Tick(boss, 28);
        Assert.Equal(State.Land, boss.State);
        boss.Step(Room);
        Assert.Equal(State.WaitStart, boss.State);
    }

    [Theory]
    [InlineData(-33, 0, false)]
    [InlineData(-32, -16, true)]
    [InlineData(287, 239, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, -17, false)]
    [InlineData(0, 240, false)]
    public void ShotChecksBoundsAfterItsFirstMove(int x, int y, bool alive)
    {
        var shot = new ArmoredArmadilloShot((x - 3) << 8, y << 8, 0x300, 0, false);
        var next = shot.Advance(0, 0, false);
        Assert.Equal(alive, next.HasValue);
        Assert.Null(shot.Advance(0, 0, true));
    }
}
