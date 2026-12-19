using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using static XSharp.Bosses.X3.TunnelRhinoControl;

namespace XSharp.Tests;

public class X3TunnelRhinoControlTests
{
    private static void Advance(TunnelRhinoControl body, int count)
    {
        for (int i = 0; i < count; i++)
            body.Tick();
    }

    private static TunnelRhinoControl Enter()
    {
        var body = new TunnelRhinoControl((180, 150));
        Assert.True(body.Tick().LockPlayer);
        body.Tick(new Input { PlayerGrounded = true });
        return body;
    }

    private static TunnelRhinoControl Active()
    {
        var body = Enter();
        Advance(body, 61);
        body.Tick(new Input { Ground = true, Correction = (0, -1) });
        Advance(body, 21 + 76 + 66);
        Assert.Equal(Phase.ChargeStart, body.State);
        return body;
    }

    private static void StartCharge(TunnelRhinoControl body, bool brake)
    {
        var result = body.Tick(new Input { Roll = brake ? 1 : 0 });
        Assert.Equal(1, result.RandomReads);
        Assert.Equal(Phase.Windup, body.State);
        Assert.Equal(new Vector(-4, 3), body.StoredVelocity);
        Advance(body, 13);
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.Windup, body.State);
        body.Tick();
        Assert.Equal(Phase.Charge, body.State);
        Assert.Equal(2, body.Selector);
        Assert.Equal(new Vector(208, 153), body.Origin);
    }

    [Fact]
    public void RoomChecksAndFacingPrecedeCameraPlacement()
    {
        var body = new TunnelRhinoControl((180, 150));
        var rematch = new Input { Rematch = true, CorrectRoom = true, PlayerState = 1 };
        Assert.False(body.Tick(rematch).LockPlayer);
        Assert.Equal(Phase.Room, body.State);
        Assert.True(body.Tick(rematch with { PlayerState = 0 }).LockPlayer);
        body.Tick(new Input { TransitionBusy = true, PlayerGrounded = true });
        body.Tick();
        Assert.Equal(Phase.WaitForPlayer, body.State);
        Assert.Equal(new Vector(180, 150), body.Origin);
        body.Tick(new Input { Camera = (256, 96), Player = (180, 0), PlayerGrounded = true });
        Assert.Equal(Phase.Drop, body.State);
        Assert.True(body.FacingRight);
        Assert.Equal(new Vector(464, 64), body.Origin);
        Assert.Equal(new Vector(0, 3), body.StoredVelocity);
        Assert.Equal(8, body.Selector);
        Assert.Equal(0, body.Health);

        var other = new TunnelRhinoControl();
        other.Tick(new Input { Rematch = true });
        Assert.Equal(Phase.Dismissed, other.State);
    }

    [Fact]
    public void EntryProbesAfterThresholdAndFillsEverySecondUpdateIncludingFinalWait()
    {
        var body = Enter();
        Advance(body, 60);
        Assert.False(body.Tick(new Input { Ground = true }).ProbeTerrain);
        Assert.Equal(new Vector(208, 151), body.Origin);
        Assert.True(body.Tick(new Input { Ground = true, Correction = (0, -1) }).ProbeTerrain);
        Assert.Equal(Phase.Landing, body.State);
        Assert.Equal(new Vector(208, 153), body.Origin);
        Advance(body, 20);
        Assert.Equal(Phase.Landing, body.State);
        Assert.Equal(0, body.TicksLeft);
        body.Tick();
        Assert.Equal(11, body.Selector);
        Advance(body, 74);
        Assert.False(body.EndMarker);
        body.Tick();
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.Display, body.State);
        body.Tick();
        Assert.Equal(Phase.Fill, body.State);
        Assert.False(body.Tick().HealthPulse);
        Assert.True(body.Tick().HealthPulse);
        Advance(body, 61);
        Assert.Equal(31, body.Health);
        Assert.True(body.Tick().HealthPulse);
        Assert.Equal(32, body.Health);
        Assert.False(body.Tick().ReleasePlayer);
        Assert.True(body.Tick().ReleasePlayer);
        Assert.Equal(Phase.ChargeStart, body.State);
    }

    [Fact]
    public void WallImpactWaitsForRecoveryAndUsesTwoIndependentDecisionRolls()
    {
        var body = Active();
        StartCharge(body, false);
        body.Tick();
        Assert.Equal(new Vector(204, 153), body.Origin);
        var hit = body.Tick(new Input { Wall = true, Correction = (2, 0) });
        Assert.Equal(50, hit.ShakeTicks);
        Assert.Equal(Phase.Impact, body.State);
        Assert.Equal(new Vector(202, 153), body.Origin);
        Assert.Equal(new Vector(-4, 3), body.StoredVelocity);
        Advance(body, 59);
        Assert.Equal(1, body.TicksLeft);
        body.Tick();
        body.Tick(new Input { PlayerState = 0x74 });
        body.Tick(new Input { PlayerBusy = true });
        Assert.Equal(Phase.Wait, body.State);
        body.Tick();
        Advance(body, 29);
        Assert.Equal(Phase.Delay, body.State);
        var choose = body.Tick(new Input { Roll = 1, SecondRoll = 1 });
        Assert.Equal(2, choose.RandomReads);
        Assert.Equal(Phase.ChargeStart, body.State);
        Assert.Equal(0, body.Tick().RandomReads);
        Assert.False(body.FacingRight);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 2)]
    [InlineData(3, 3)]
    public void BrakingUsesStoredQuarterPixelStepsAndCountsThreeDrillsEvenIfSlotsRunOut(int slots, int count)
    {
        var body = Active();
        StartCharge(body, true);
        Advance(body, 20);
        Assert.Equal(new Vector(128, 153), body.Origin);
        Assert.Equal(Phase.Charge, body.State);
        Assert.False(body.Tick(new Input { Wall = true }).ProbeTerrain);
        Assert.Equal(Phase.Brake, body.State);
        Assert.Equal(new Vector(124, 153), body.Origin);
        body.Tick();
        Assert.Equal(new Vector(120, 153), body.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-960), body.StoredVelocity.X);
        Advance(body, 15);
        Assert.Equal(new Vector(90, 153), body.Origin);
        Assert.Equal(Phase.Brake, body.State);
        body.Tick();
        Assert.Equal(Phase.SpreadStart, body.State);
        body.Tick(new Input { Player = (200, 0) });
        Advance(body, 12);
        Assert.False(body.FireMarker);
        body.Tick();
        Assert.True(body.FireMarker);
        var result = body.Tick(new Input { FreeSlots = slots });
        Assert.Equal(count, result.Drills.Count);
        Assert.Equal(3, body.OutstandingDrills);
        Assert.Equal(Phase.SpreadEnd, body.State);
        Assert.Empty(body.Tick(new Input { FreeSlots = 3 }).Drills);
        if (count == 0)
            return;

        var drill = result.Drills[0];
        Assert.Equal(3, drill.Number);
        Assert.Equal(new Vector(94, 153), drill.Origin);
        drill.Tick();
        drill.Tick();
        Assert.Equal(new Vector(76, 129), drill.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(-361), drill.Velocity.X);
        drill.Tick(new DrillInput { Terrain = true });
        Assert.Equal(FixedSingle.FromSubpixels(-91), drill.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(-90), drill.Velocity.Y);
    }

    [Fact]
    public void VolleyFiresOncePerMarkerAcrossLoopAndLineDrillRunsIndependentTimers()
    {
        var body = Active();
        StartCharge(body, false);
        body.Tick(new Input { Wall = true });
        Advance(body, 60 + 1 + 29);
        Assert.Equal(1, body.Tick().RandomReads);
        Assert.Equal(Phase.VolleyStart, body.State);
        Advance(body, 28);
        Assert.True(body.EndMarker);
        body.Tick();
        Assert.Equal(7, body.Selector);
        Advance(body, 5);
        Assert.True(body.FireMarker);
        var shot = Assert.Single(body.Tick(new Input { FreeSlots = 1 }).Drills);
        Assert.Equal(3, shot.Number);
        Assert.Empty(body.Tick(new Input { FreeSlots = 2 }).Drills);
        Advance(body, 48);
        Assert.True(body.EndMarker);
        body.Tick();
        Advance(body, 11);
        Assert.True(body.FireMarker);
        var pair = body.Tick(new Input { FreeSlots = 2 }).Drills;
        Assert.Equal(new[] { 2, 1 }, pair.Select(d => d.Number).ToArray());
        Advance(body, 50);
        Assert.Equal(Phase.ChargeStart, body.State);

        Assert.Equal(new Vector(204, 153), shot.Origin);
        shot.Tick();
        shot.Tick();
        Assert.Equal(new Vector(158, 145), shot.Origin);
        for (int i = 0; i < 159; i++)
            shot.Tick();
        Assert.Equal(15, shot.Selector);
        shot.Tick();
        Assert.Equal(12, shot.Selector);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        shot.Tick();
        Assert.Equal(FixedSingle.FromSubpixels(-64), shot.Velocity.X);
        for (int i = 0; i < 15; i++)
            shot.Tick();
        Assert.Equal(new Vector(-4, 0), shot.Velocity);
        shot.Tick(new DrillInput { Terrain = true });
        Assert.Equal(FixedSingle.FromSubpixels(-176), shot.Velocity.X);
        Assert.Equal(DrillEffect.Pulse, shot.Tick());
        Assert.Equal(DrillEffect.Release, shot.Tick(new DrillInput { Offscreen = true }));
        body.NotifyDrillRemoved();
        Assert.Equal(2, body.OutstandingDrills);
        Assert.Equal(DrillEffect.None, shot.Tick());
    }

    [Theory]
    [InlineData(6, false)]
    [InlineData(7, true)]
    [InlineData(0x10, true)]
    [InlineData(0x11, false)]
    [InlineData(0x18, true)]
    [InlineData(0x21, true)]
    public void ResolvedWeaponHitDistinguishesStaggerFromFlash(int weapon, bool stagger)
    {
        var body = Active();
        body.Tick(new Input { Damage = 1, Weapon = weapon });
        Assert.Equal(stagger ? Phase.Stagger : Phase.Windup, body.State);
        Assert.Equal(stagger ? 10 : 1, body.Selector);
        Assert.Equal(31, body.Health);
        Assert.Equal(1, body.Receiver);
        Assert.Equal(60, body.FlashTicks);
    }

    [Theory]
    [InlineData(12, Phase.VolleyStart)]
    [InlineData(11, Phase.RushStart)]
    public void LowHealthSkipsRandomChoiceAndRushEmitsPlayerCarry(int health, Phase expected)
    {
        var body = Active();
        // Resolved damage is supplied by the host. Exercise both sides of the HP branch.
        body.Tick(new Input { Damage = 32 - health, Weapon = 7 });
        Advance(body, 29);
        Assert.Equal(Phase.Stagger, body.State);
        Assert.Equal(health == 12 ? 1 : 0, body.Tick().RandomReads);
        Assert.Equal(expected, body.State);
        if (expected != Phase.RushStart)
            return;

        body.Tick(new Input { Player = (250, 153) });
        Assert.Equal(5, body.ContactDamage);
        Assert.Equal(13, body.Receiver);
        Advance(body, 14);
        Assert.Equal(Phase.Rush, body.State);
        var contact = body.Tick(new Input { OverlapsPlayer = true, Player = (220, 152), FreeSlots = 1, Wall = true });
        Assert.Equal(new Vector(213, 153), body.Origin);
        Assert.Equal(60, contact.ShakeTicks);
        var carry = Assert.Single(contact.Drills);
        carry.Tick();
        carry.Tick();
        Assert.Equal(DrillEffect.MovePlayer, carry.Tick());
        Assert.Equal(new Vector(221, FixedSingle.FromSubpixels(152 * 256 - 960)), carry.Origin);
        Assert.Equal(DrillEffect.Retire, carry.Tick(new DrillInput { Ground = true }));
        Advance(body, 60);
        Assert.Equal(Phase.RushEnd, body.State);
        Advance(body, 13);
        body.Tick(new Input { PaletteBusy = true });
        Assert.Equal(13, body.Receiver);
        body.Tick();
        Assert.Equal(24, body.Receiver);
        Assert.Equal(3, body.ContactDamage);
        Assert.Equal(Phase.Wait, body.State);
    }

    [Fact]
    public void DefeatReturnsOneHandoffAndStopsMotion()
    {
        var body = Active();
        Assert.True(body.Tick(new Input { Damage = 32 }).BeginDefeat);
        Assert.Equal(Phase.Defeated, body.State);
        Assert.Equal(10, body.Selector);
        var origin = body.Origin;
        Assert.False(body.Tick().BeginDefeat);
        Assert.Equal(origin, body.Origin);
    }
}
