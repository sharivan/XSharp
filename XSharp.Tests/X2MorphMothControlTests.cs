using XSharp.Bosses.X2;
using Xunit;
using Contact = XSharp.Bosses.X2.MorphMothControl.Contact;
using Event = XSharp.Bosses.X2.MorphMothControl.Event;
using Hit = XSharp.Bosses.X2.MorphMothControl.Hit;
using Inputs = XSharp.Bosses.X2.MorphMothControl.Inputs;
using Phase = XSharp.Bosses.X2.MorphMothControl.Phase;
using Signal = XSharp.Bosses.X2.MorphMothControl.Signal;

namespace XSharp.Tests;

public sealed class X2MorphMothControlTests
{
    private static List<Signal> Tick(MorphMothControl body, Inputs input = default)
    {
        var events = new List<Signal>();
        body.Advance(input, events.Add);
        return events;
    }

    private static void Repeat(MorphMothControl body, int updates)
    {
        for (int n = 0; n < updates; n++)
            body.Advance(default);
    }

    private static MorphMothControl Enter(bool rematch = false)
    {
        var body = new MorphMothControl();
        body.Initialize(0x1430, 0x0708, rematch, weaponCleared: rematch);
        Tick(body);
        Tick(body);
        Assert.Equal(Phase.Lower, body.State);
        return body;
    }

    private static MorphMothControl Fight(bool rematch = false)
    {
        var body = Enter(rematch);
        Repeat(body, 96 + 1 + 66);
        Assert.Equal(Phase.StartSwing, body.State);
        Assert.Equal(32, body.Health);
        return body;
    }

    private static MorphMothControl Lift(bool rematch = false, bool weakness = false)
    {
        var body = Fight(rematch);
        Tick(body, new() { Damage = 21, Weakness = weakness });
        Assert.Equal(11, body.Health);
        Tick(body);
        Assert.Equal(Phase.StartChange, body.State);
        Tick(body, new() { ReleaseHorizontal = 0x400, Contacts = Contact.Left });
        Assert.Equal(-1, body.Horizontal);
        Assert.Equal(12, body.Health);
        var impact = Tick(body, new() { Contacts = Contact.Ground | Contact.Right });
        Assert.Equal(0, body.Horizontal);
        Assert.Equal(-64, body.Upward);
        Assert.Contains(new Signal(Event.RequestThread), impact);
        Tick(body);
        Assert.Equal(Phase.WaitForLift, body.State);
        Tick(body, new() { ThreadLength = 1 });
        Assert.Equal(Phase.Lift, body.State);
        return body;
    }

    private static MorphMothControl Flight(bool rematch = false, bool weakness = false)
    {
        var body = Lift(rematch, weakness);
        Repeat(body, 128 + 29 + 120);
        Assert.Equal(Phase.RequestMoth, body.State);
        Assert.Contains(new Signal(Event.Load, rematch ? 1 : 15), Tick(body));
        Tick(body, new() { Loading = true });
        Assert.Equal(Phase.LoadMoth, body.State);
        Assert.Contains(new Signal(Event.AttachWings, 0x21), Tick(body));
        Tick(body);
        Assert.Equal(Phase.Flight, body.State);
        return body;
    }

    private static MorphMothControl Sweep()
    {
        var body = Flight();
        Tick(body, new() { PlayerY = (ushort)((body.Y >> 8) + 128) });
        Tick(body, new() { PlayerX = (ushort)(body.X >> 8) });
        Assert.Equal(Phase.Fold, body.State);
        Assert.True(body.Right);
        Tick(body, new() { Frame = 1 });
        Assert.Equal(32, body.Horizontal);
        Assert.Equal(-383, body.Upward);
        Assert.Equal(Phase.Fold, body.State);
        Tick(body, new() { ScriptEnded = true });
        Assert.Equal(4, body.Script);
        Tick(body, new() { ScriptEnded = true });
        Assert.Equal(Phase.Sweep, body.State);
        Assert.Equal(5, body.Script);
        return body;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AdultHitFlashIsNotSuppressedByTheCocoonsLastBurn(bool rematch)
    {
        var body = Flight(rematch, weakness: true);
        Tick(body, new() { Damage = 1, Weakness = true });
        Assert.Equal(60, body.Recovery);
        Assert.Equal(5, body.WeaponDamageRow);
        Assert.False(body.Burning);
        Repeat(body, 59);
        Assert.Equal(5, body.WeaponDamageRow);
        Tick(body);
        Assert.Equal(0x16, body.WeaponDamageRow);
    }

    [Theory]
    [InlineData(false, true, Phase.Inactive)]
    [InlineData(false, false, Phase.LoadCocoon)]
    [InlineData(true, true, Phase.LoadCocoon)]
    public void OnlyTheOrdinaryClearedStageSkips(bool rematch, bool cleared, Phase expected)
    {
        var body = new MorphMothControl();
        body.Initialize(123, 456, rematch, cleared);
        var events = Tick(body);
        Assert.Equal(expected, body.State);
        Assert.Equal(!rematch && !cleared, events.Contains(new Signal(Event.Load, 14)));
        Tick(body, new() { Loading = true });
        Assert.Equal(expected, body.State);
        Assert.Equal(456 << 8, body.Y);
    }

    [Fact]
    public void LoweringLinksAndHealthBarHaveSeparateTerminalUpdates()
    {
        var body = Enter();
        var events = new List<Signal>();
        for (int n = 0; n < 96; n++)
            body.Advance(default, events.Add);
        Assert.Equal(0x0768 << 8, body.Y);
        Assert.Equal(Phase.Lower, body.State);
        Assert.Equal(Enumerable.Range(0, 12).Select(n => new Signal(Event.AddLink, n, 0x710 + n * 8)), events);
        Assert.Contains(new Signal(Event.AttachHealthBar), Tick(body));
        Repeat(body, 63);
        Assert.Equal(31, body.Health);
        Tick(body);
        Assert.Equal(32, body.Health);
        Tick(body);
        Assert.Equal(Phase.Fill, body.State);
        Assert.Contains(new Signal(Event.StartFight), Tick(body));
    }

    [Fact]
    public void FirstCrossingBoostsAfterMovementAndSaveKeepsBothSwingClocks()
    {
        var body = Fight();
        Tick(body);
        Assert.Equal(7, body.Count);
        Tick(body, new() { AnchorX = 0x143012, AnchorY = 0x076867 });
        Assert.Equal((0x143012, 0x076867), (body.X, body.Y));
        Assert.Equal(0x7FF0, body.Angle);
        Assert.Equal(-144, body.AngularSpeed);
        Assert.Equal(6, body.Count);
        var copy = BossSnapshot.Restore(body);
        int draws = 0;
        for (int n = 1; n <= 2048 && body.State != Phase.Drop; n++)
        {
            var input = new Inputs { Frame = n, Random = 0, ReleaseHorizontal = 300, ReleaseUpward = 80 };
            var events = Tick(body, input);
            Assert.Equal(events, Tick(copy, input));
            draws += events.Count(e => e.Kind == Event.ReadRandom);
            Assert.Equal((body.State, body.Angle, body.AngularSpeed, body.Count, body.Timer),
                         (copy.State, copy.Angle, copy.AngularSpeed, copy.Count, copy.Timer));
        }
        Assert.Equal(2, draws);
        Assert.Equal(Phase.Drop, body.State);
        Assert.Equal((300, 80), ((int)body.Horizontal, (int)body.Upward));
        int y = body.Y;
        Tick(body);
        Assert.Equal(y - 16, body.Y);
    }

    [Fact]
    public void WallTurnBrakeThreadAndTwoHalfTurnsReturnToTheSwing()
    {
        var body = Fight();
        for (int n = 0; n < 2048 && body.State != Phase.Drop; n++)
            body.Advance(default);
        Assert.Equal(Phase.Drop, body.State);
        Tick(body, new() { Contacts = Contact.Ground });
        for (int n = 0; n < 130 && body.State != Phase.Roll; n++)
            body.Advance(default);
        Assert.Equal(Phase.Roll, body.State);
        Assert.True(body.Right);
        Tick(body, new() { Contacts = Contact.Left, CorrectedX = 0x145800 });
        Assert.False(body.Right);
        Assert.Equal(2, body.Timer);
        Tick(body);
        Assert.Equal(8, body.Horizontal);
        Tick(body);
        Assert.Equal(Phase.Brake, body.State);
        Tick(body);
        Assert.Equal(Phase.Catch, body.State);
        Assert.Contains(new Signal(Event.RequestThread), Tick(body));
        Tick(body, new() { ThreadLength = 13 });
        Repeat(body, 7);
        Assert.Equal(Phase.Pull, body.State);
        Assert.Contains(new Signal(Event.RemoveLink, 0), Tick(body));
        Assert.Equal(Phase.Rebuild, body.State);
        Assert.Equal(12, Tick(body).Count(e => e.Kind == Event.AddLink));
        Tick(body);
        Assert.Equal(Phase.Spin, body.State);
        int shots = 0;
        for (int n = 0; n < 256; n++)
            shots += Tick(body).Count(e => e.Kind == Event.SpinShot);
        Assert.Equal(64, shots);
        Assert.Equal(2, body.Shape);
        Assert.Equal(Phase.StartSwing, body.State);
    }

    [Fact]
    public void ExactThresholdsRemainActiveAndLethalDamageUsesTheImmediateBranch()
    {
        var body = Fight();
        Tick(body, new() { Scale = 0x0A10, Damage = 20 });
        Tick(body);
        Assert.Equal(12, body.Health);
        Assert.Equal(Phase.Accelerate, body.State);
        Tick(body, new() { Scale = 0x0A0F });
        Assert.Equal(Phase.StartChange, body.State);
        body = Fight();
        Tick(body, new() { Damage = 32 });
        Assert.Equal(Phase.StartChange, body.State);
        Assert.Equal(0, body.Health);
        Tick(body);
        Assert.Equal(12, body.Health);
    }

    [Fact]
    public void ShortScaleCanPreserveMoreThanTwelveHealth()
    {
        var body = Fight();
        Tick(body, new() { Scale = 0x0A0F });
        Tick(body);
        Assert.Equal(32, body.Health);
        Assert.Equal(Phase.Fall, body.State);
    }

    [Fact]
    public void LiftMovesOnly127TimesAndRoofPairsEndAtTheShellSplit()
    {
        var body = Lift();
        int y = body.Y;
        var events = new List<Signal>();
        for (int n = 0; n < 128; n++)
            body.Advance(default, events.Add);
        Assert.Equal(y - (254 << 8), body.Y);
        Assert.Equal(2, events.Count(e => e.Kind == Event.RemoveLink));
        Assert.Equal(Phase.OpenRoof, body.State);
        for (int n = 0; n < 29; n++)
            body.Advance(default, events.Add);
        Assert.Equal(8, events.Count(e => e.Kind == Event.RoofPair));
        Assert.Equal(Phase.Split, body.State);
        Repeat(body, 119);
        Assert.False(body.Adult);
        Assert.Contains(new Signal(Event.ReplaceWithMoth, 0x4B, 12), Tick(body));
        Assert.True(body.Adult);
        Assert.Equal(0x1480 << 8, body.X);
    }

    [Theory]
    [InlineData(15, Phase.StartDive)]
    [InlineData(16, Phase.Flight)]
    public void FlightHasAStrictSixteenPixelWindow(int difference, Phase next)
    {
        var body = Flight();
        int x = body.X;
        Tick(body, new() { Frame = 32, PlayerX = (ushort)(x >> 8), PlayerY = (ushort)((body.Y >> 8) + 128 + difference) });
        Assert.True(body.Right);
        Assert.Equal(next, body.State);
        Assert.Equal(next == Phase.Flight ? x + 256 : x, body.X);
        Assert.Equal(next == Phase.Flight ? -16 : 0, body.Upward);
    }

    [Theory]
    [InlineData(0x33, true, 0, Phase.StartFlight, false)]
    [InlineData(0x32, true, 0, Phase.StartBeam, true)]
    [InlineData(0x32, true, 1, Phase.Recover, true)]
    [InlineData(0x32, false, 0, Phase.Recover, false)]
    public void WallDecisionUsesTheTileBeforeAnyRandomDraw(int tile, bool visible, int random, Phase next, bool drew)
    {
        var body = Sweep();
        var events = Tick(body, new() { Frame = 8, Contacts = Contact.Right, TileBelow = (byte)tile,
            OnScreen = visible, Random = (byte)random, PlayerY = (ushort)((body.Y >> 8) - 48) });
        Assert.Equal(next, body.State);
        Assert.Equal(drew, events.Contains(new Signal(Event.ReadRandom)));
        Assert.Contains(new Signal(Event.Scatter), events);
        Assert.Equal(0, body.Horizontal);
    }

    [Fact]
    public void BeamUsesAnOpenLowerBoundAndClosedUpperBoundAndResumesAtItsOwnClock()
    {
        var body = Sweep();
        Tick(body, new() { Contacts = Contact.Right, OnScreen = true });
        Tick(body, new() { PlayerX = ushort.MaxValue });
        Tick(body, new() { ScriptEnded = true });
        int x = body.X;
        Repeat(body, 48);
        Assert.Equal(x + 47 * 512, body.X);
        Assert.Equal(Phase.Aim, body.State);
        Tick(body, new() { ScriptEnded = true, AimAngle = 0 });
        Assert.Equal(32, body.Angle);
        var copy = BossSnapshot.Restore(body);
        for (int n = 1; n <= 16; n++)
        {
            var input = new Inputs { AimAngle = (ushort)(n == 1 ? 28 : 36), BeamBlocked = n == 3 };
            var events = Tick(body, input);
            Assert.Equal(events, Tick(copy, input));
            Assert.Equal(n is not (1 or 3 or 16), events.Contains(new Signal(Event.HitPlayer, 2)));
            Assert.Equal(n == 16, events.Contains(new Signal(Event.StopRay)));
        }
        Assert.Equal(Phase.StartFlight, copy.State);
    }

    [Theory]
    [InlineData(true, Event.RematchClear)]
    [InlineData(false, Event.StageClear)]
    public void DefeatNeedsTheSharedSequenceAndOnlyCompletesOnce(bool rematch, Event outcome)
    {
        var body = Flight(rematch);
        Tick(body, new() { Damage = 1, Weakness = true });
        Tick(body);
        Repeat(body, 29);
        Assert.Equal(Phase.Stun, body.State);
        Tick(body);
        Assert.Equal(Phase.StartFlight, body.State);
        Repeat(body, 29);
        bool before = body.Right;
        Tick(body, new() { ResolveHit = () => new Hit(11, false) { FacingRight = !before } });
        Assert.Equal(Phase.StartDeath, body.State);
        Assert.Equal(before, body.Right);
        Tick(body);
        Assert.Equal(!before, body.Right);
        Assert.Equal(9, body.Script);
        Tick(body, new() { Contacts = Contact.Ground });
        Assert.Equal(Phase.DeathFall, body.State);
        Tick(body, new() { DeathMotionEnabled = true, Contacts = Contact.Ground });
        Assert.Equal(Phase.DeathWait, body.State);
        Tick(body, new() { DeathBurst = true });
        Assert.Equal(Phase.DeathFinish, body.State);
        Assert.Contains(new Signal(outcome), Tick(body, new() { DeathComplete = true }));
        Assert.Empty(Tick(body, new() { DeathComplete = true }));
    }
}
