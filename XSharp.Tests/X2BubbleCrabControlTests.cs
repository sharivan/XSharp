using XSharp.Bosses.X2;
using Xunit;
using static XSharp.Bosses.X2.BubbleCrabControl;
using Move = XSharp.Bosses.X2.BubbleCrabControl.Action;

namespace XSharp.Tests;

public sealed class X2BubbleCrabControlTests
{
    private static readonly Input Room = new(0, 256, 0, 256, 1);

    private sealed class Host : IHost
    {
        public bool HasBarrierSlot { get; set; } = true;
        public byte Roll;
        public int Draws, Moves, Requests;
        public byte Contact = 4;
        public bool Touch, AcceptShot;
        public Hit? Weapon;
        public List<Event> Events { get; } = [];
        public List<(short X, short Y)> Spread { get; } = [];
        public List<(byte Pattern, byte Index)> Summons { get; } = [];
        public byte NextRandom()
        {
            Draws++;
            return Roll;
        }
        public Terrain Resolve(int previousX, int previousY, int movedX, int movedY, short upward, bool right)
        {
            Moves++;
            return new(movedX, (Contact & 4) == 0 ? movedY : previousY, Contact);
        }
        public bool TouchPlayer(Receiver receiver) => Touch;
        public Hit? ReceiveWeapon(Receiver receiver)
        {
            var hit = Weapon;
            Weapon = null;
            return hit;
        }
        public void Notify(Event signal) => Events.Add(signal);
        public bool TryLinkedShot()
        {
            Requests++;
            return AcceptShot;
        }
        public void RequestSpreadShot(short horizontal, short upward) => Spread.Add((horizontal, upward));
        public void RequestSummon(byte pattern, byte index) => Summons.Add((pattern, index));
    }

    private static void Steps(BubbleCrabControl crab, Host host, int count)
    {
        for (int i = 0; i < count; i++)
            crab.Advance(Room, host);
    }

    private static (BubbleCrabControl, Host) Battle(bool rematch = false)
    {
        var crab = Start(rematch);
        var host = new Host();
        for (int i = 0; i < 400 && crab.State != Phase.Battle; i++)
            crab.Advance(Room, host);
        Assert.Equal(Phase.Battle, crab.State);
        Assert.Equal(32, crab.Health);
        Assert.Equal(0, host.Draws);
        return (crab, host);
    }

    [Fact]
    public void ClearedGateOnlyAppliesOutsideRematchAndWaitingDoesNotStartMovement()
    {
        var host = new Host();
        var skipped = Start(cleared: true);
        Steps(skipped, host, 2);
        Assert.Equal(Phase.Removed, skipped.State);
        Assert.Equal(Event.FinishStage, Assert.Single(host.Events));

        var crab = Start(rematch: true, cleared: true, fractionX: 128, fractionY: 32);
        var room = Room with { CameraX = 0x2345, CameraY = 0x25AB, Waiting = true };
        crab.Advance(room, host);
        crab.Advance(room, host);
        Assert.Equal(Phase.Waiting, crab.State);
        Assert.Equal([Event.LockPlayer, Event.StageEntry], host.Events.TakeLast(2));
        crab.Advance(room with { Waiting = false }, host);
        Assert.Equal(Phase.Drop, crab.State);
        Assert.Equal(0x3D080, crab.X);
        Assert.Equal(0x54020, crab.Y);
        Assert.Equal(0, host.Moves);
        Assert.Equal(6, crab.Animation);
        Assert.Equal(16, crab.Remaining);
    }

    [Fact]
    public void FloorGateThenMarkersThenDelayThenEverySecondTickFillsHealth()
    {
        var crab = Start();
        var host = new Host();
        Steps(crab, host, 22);
        Assert.Equal(Phase.Drop, crab.State);
        Assert.Equal(0, crab.Timer);
        Assert.Equal(20, host.Moves);
        Steps(crab, host, 1);
        Assert.Equal(Phase.Landing, crab.State);
        Assert.Equal(0, crab.Upward);
        Assert.Equal(2, crab.Remaining);
        Steps(crab, host, 24);
        Assert.True(crab.Marker);
        Assert.Equal(7, crab.Animation);
        Steps(crab, host, 1);
        Assert.Equal(Phase.Challenge, crab.State);
        Steps(crab, host, 115);
        Assert.True(crab.Marker);
        Assert.Equal(3, crab.Animation);
        Steps(crab, host, 1);
        Assert.Equal(80, crab.Timer);
        Steps(crab, host, 79);
        Assert.Equal(Phase.Delay, crab.State);
        Steps(crab, host, 2);
        Assert.Equal(Phase.Fill, crab.State);
        Assert.Equal(0, crab.Health);
        Steps(crab, host, 1);
        Assert.Equal(1, crab.Health);
        Steps(crab, host, 62);
        Assert.Equal(32, crab.Health);
        Assert.Equal(32, host.Events.Count(e => e == Event.HealthCue));
        Steps(crab, host, 1);
        Assert.Equal(Phase.Fill, crab.State);
        Steps(crab, host, 1);
        Assert.Equal(Phase.Battle, crab.State);
        Assert.Equal(Event.ReleasePlayer, host.Events.Last());
    }

    [Theory]
    [InlineData(31, 0, Move.WalkCenter)]
    [InlineData(32, 0, Move.WalkRight)]
    [InlineData(191, 8, Move.JumpVertical)]
    [InlineData(192, 8, Move.Special)]
    [InlineData(191, 15, Move.Special)]
    [InlineData(192, 15, Move.WalkRight)]
    [InlineData(192, 2, Move.JumpCenter)]
    public void LookupCarriesRightBoundaryIntoTheDraw(int offset, byte random, Move expected) =>
        Assert.Equal(expected, ChooseAction(offset, random));

    [Fact]
    public void WalkingStopsBeforeMotionOnTheSixtyFourthUpdate()
    {
        var (crab, host) = Battle();
        Steps(crab, host, 1);
        Assert.Equal(Move.WalkCenter, crab.Current);
        int moves = host.Moves;
        Steps(crab, host, 63);
        Assert.Equal(145 << 8, crab.X);
        Assert.Equal(-256, crab.Horizontal);
        Assert.False(crab.Right);
        Assert.Equal(1, crab.Timer);
        Steps(crab, host, 1);
        Assert.Equal(Move.Decide, crab.Current);
        Assert.Equal(moves + 63, host.Moves);
        Assert.Equal(1, host.Draws);
    }

    [Theory]
    [InlineData(184, true, Move.WalkCenter)]
    [InlineData(185, true, Move.Guard)]
    [InlineData(185, false, Move.WalkCenter)]
    public void GuardOverridesTheDrawOnlyForALivePlayerWithinTwentyFourPixels(ushort playerX, bool alive, Move expected)
    {
        var (crab, host) = Battle();
        crab.Advance(Room with { PlayerX = playerX, PlayerAlive = alive }, host);
        Assert.Equal(expected, crab.Current);
        Assert.Equal(1, host.Draws);
    }

    [Theory]
    [InlineData(true, Move.Decide)]
    [InlineData(false, Move.GuardJump)]
    public void GuardRemembersTouchUntilTheDecision(bool touch, Move expected)
    {
        var (crab, host) = Battle();
        crab.Advance(Room with { PlayerX = 208 }, host);
        host.Touch = touch;
        Steps(crab, host, 1);
        host.Touch = false;
        Assert.True(crab.Expanded);
        Steps(crab, host, 29);
        Assert.Equal(1, crab.Timer);
        Steps(crab, host, 1);
        Assert.Equal(expected, crab.Current);
    }

    [Fact]
    public void JumpSamplesWaterAfterMotionAndRestoresTheAscentAndLanding()
    {
        var (crab, host) = Battle();
        host.Roll = 2;
        host.Contact = 0;
        Steps(crab, host, 23);
        Assert.Equal(Move.JumpCenter, crab.Current);
        Assert.True(crab.Marker);
        Assert.Equal(4, crab.Animation);
        Steps(crab, host, 1);
        Assert.Equal(5, crab.Animation);
        Assert.Equal(0x630, crab.Upward);
        Assert.Equal(96, crab.Gravity);
        var underwater = Room with { Waterline = 0 };
        crab.Advance(underwater, host);
        Assert.Equal(0x5D0, crab.Upward);
        Assert.Equal(206 << 8, crab.X);
        Assert.Equal(65536 - 0x5D0, crab.Y);
        Assert.Equal(48, crab.Gravity);
        var resumed = BossSnapshot.Restore(crab);
        var other = new Host { Contact = 0, Roll = host.Roll };
        for (int i = 0; i < 60; i++)
        {
            if (i == 33)
                host.Contact = other.Contact = 4;
            crab.Advance(underwater, host);
            resumed.Advance(underwater, other);
            if (i == 0)
                Assert.Equal(0x5A0, crab.Upward);
            Assert.Equal((crab.X, crab.Y, crab.Upward, crab.Horizontal), (resumed.X, resumed.Y, resumed.Upward, resumed.Horizontal));
            Assert.Equal((crab.Current, crab.Substate, crab.Frame, crab.Remaining),
                (resumed.Current, resumed.Substate, resumed.Frame, resumed.Remaining));
        }
        Assert.Equal(Move.WalkLeft, crab.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AbsentOrRemovedBarrierCannotLeaveTheBodyInvulnerable(bool removed)
    {
        var (crab, host) = Battle();
        if (removed)
            Raise(crab, host);
        host.HasBarrierSlot = false;
        host.Roll = 10;
        Steps(crab, host, 20);
        Assert.False(crab.BodyProtected);
        Assert.False(crab.BarrierActive);
        Assert.Equal(0, crab.BarrierHealth);
        Assert.Equal(BarrierMode.Hidden, crab.Barrier);
        host.Weapon = new Hit(29, false, 10);
        crab.Advance(Room, host);
        Assert.Equal(29, crab.Health);
    }

    private static void Raise(BubbleCrabControl crab, Host host)
    {
        host.Roll = 10;
        Steps(crab, host, 2);
        Assert.Equal(Move.RaiseBarrier, crab.Current);
        Steps(crab, host, 15);
        Assert.False(crab.BarrierActive);
        Assert.Equal(24, crab.Frame);
        Steps(crab, host, 1);
        Assert.True(crab.BarrierActive);
        Assert.True(crab.BodyProtected);
        crab.AdvanceBarrier(host);
        Assert.Equal(35, crab.BarrierHealth);
    }

    [Fact]
    public void BarrierTakesTheHitAndProtectsTheBodyThroughElevenBurstUpdates()
    {
        var (crab, host) = Battle();
        Raise(crab, host);
        host.Weapon = new Hit(0, false, 3);
        Steps(crab, host, 1);
        Assert.NotNull(host.Weapon);
        crab.AdvanceBarrier(host);
        Assert.Null(host.Weapon);
        Assert.Equal(BarrierMode.Burst, crab.Barrier);
        for (int i = 0; i < 10; i++)
            crab.AdvanceBarrier(host);
        Assert.True(crab.BodyProtected);
        crab.AdvanceBarrier(host);
        Assert.False(crab.BodyProtected);
        Assert.False(crab.BarrierActive);
        Assert.Equal(32, crab.Health);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LinkedShotFailureRecoversImmediatelyAndSuccessWaitsForDetach(bool allocated)
    {
        var (crab, host) = Battle();
        Raise(crab, host);
        Steps(crab, host, 32);
        host.Roll = 0;
        host.AcceptShot = allocated;
        Steps(crab, host, 77);
        Assert.Equal(0, host.Requests);
        Steps(crab, host, 1);
        Assert.Equal(1, host.Requests);
        Assert.Equal(allocated ? 11 : 12, crab.Animation);
        Assert.Equal(allocated, host.Events.Contains(Event.ShotCue));
        crab.Advance(Room with { ShotDetached = true }, host);
        Assert.Equal(12, crab.Animation);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    public void SummonUsesFiveVectorsBelowEightHpOtherwiseAttemptsThreeOnGlobalCadence(byte hp)
    {
        var (crab, host) = Battle();
        host.Weapon = new Hit(hp, true, 1);
        Steps(crab, host, 19);
        Assert.Equal(Move.Decide, crab.Current);
        Raise(crab, host);
        Steps(crab, host, 33 + 73);
        Assert.True(crab.Marker);
        Assert.Empty(host.Spread);
        Steps(crab, host, 1);
        if (hp < 8)
        {
            Assert.Equal(new (short, short)[] { (-672, 320), (-448, 608), (-160, 744), (160, 744), (448, 608) }, host.Spread);
            Assert.Empty(host.Summons);
        }
        else
        {
            Assert.Empty(host.Spread);
            for (byte i = 15; i <= 48; i++)
                crab.Advance(Room with { Frame = i }, host);
            Assert.Equal(new (byte, byte)[] { (2, 0), (2, 1), (2, 2) }, host.Summons);
        }
        Assert.Equal(60, crab.Timer);
        Steps(crab, host, 1);
        Assert.Equal(Move.Decide, crab.Current);
        Assert.Equal(59, crab.Timer);
    }

    [Theory]
    [InlineData(false, Event.FinishStage)]
    [InlineData(true, Event.FinishRematch)]
    public void LethalHitWaitsForTheHostAndFinishesOnlyOnce(bool rematch, Event expected)
    {
        var (crab, host) = Battle(rematch);
        host.Weapon = new Hit(0, false, 2);
        Steps(crab, host, 3);
        Assert.Equal(Phase.Defeat, crab.State);
        Assert.Equal(17, crab.Animation);
        Assert.Equal(Event.StartDefeat, host.Events.Last());
        crab.Advance(Room with { DefeatComplete = true }, host);
        Steps(crab, host, 1);
        Assert.Equal(Phase.Removed, crab.State);
        Assert.Equal(1, host.Events.Count(e => e == expected));
    }
}
