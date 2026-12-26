using XSharp.Bosses.X2;
using Xunit;
using static XSharp.Bosses.X2.WheelGatorControl;

namespace XSharp.Tests;

public sealed class X2WheelGatorControlTests
{
    private static readonly Input Room = new(0, 0, 128, 120, RoomReady: true);
    private static byte NoDraw() => throw new InvalidOperationException("Unexpected RNG request.");

    [Fact]
    public void EntryHonorsTheRoomGateLoadingAndSeparateRematchRoute()
    {
        var body = new WheelGatorControl();
        body.Advance(Room with { RoomReady = false, PreviouslyCleared = true }, NoDraw);
        Assert.Equal(Phase.Entry, body.Current);
        Assert.Equal(Signal.StageClear, body.Advance(Room with { PreviouslyCleared = true }, NoDraw).Signals);
        Assert.Equal(Phase.Retired, body.Current);
        Assert.Equal(Signal.None, body.Advance(Room, NoDraw).Signals);

        body = new();
        var rematch = Room with { RoomReady = false, PreviouslyCleared = true, Rematch = true };
        Assert.Equal(Signal.LockPlayer, body.Advance(rematch, NoDraw).Signals);
        Assert.Equal(Phase.Load, body.Current);
        body.Advance(rematch with { Loading = true }, NoDraw);
        Assert.Equal(Phase.Load, body.Current);
        body.Advance(rematch with { CameraLeft = 768, CameraTop = 1024 }, NoDraw);
        Assert.Equal((768 + 184) * 256, body.X256);
        Assert.Equal((1024 + 232) * 256 + 64, body.Y256);
        Assert.Equal(1984, body.Upward);
        Assert.Equal(5, body.Selector);
    }

    [Fact]
    public void EntryMovesBeforeTestingApexAndWaitsForOneMoreTickPairAtFullHealth()
    {
        var body = new WheelGatorControl();
        Assert.Equal(Signal.StartRoom | Signal.LockPlayer, body.Advance(Room, NoDraw).Signals);
        Run(body, 32);
        Assert.Equal(Phase.IntroRise, body.Current);
        Assert.Equal((116 * 256, 0), (body.Y256, body.Upward));
        Run(body, 1);
        Assert.Equal(Phase.IntroFall, body.Current);
        Assert.Equal((116 * 256 + 64, -64, 7), (body.Y256, body.Upward, body.Selector));
        Run(body, 21);
        Assert.Equal((179 * 256 + 64, Phase.IntroFall), (body.Y256, body.Current));
        Assert.Equal(ChildKind.Splash, body.Advance(Room, NoDraw).Spawn!.Value.Kind);
        Assert.Equal((185, Phase.Fill, 60, 9), (body.Y, body.Current, body.Timer, body.Selector));
        Run(body, 59);
        Assert.Equal(0, body.Health);
        int age = body.AnimationAge;
        Assert.Equal(Signal.FillHealth, body.Advance(Room, NoDraw).Signals);
        Assert.Equal((1, age), (body.Health, body.AnimationAge));
        Run(body, 63);
        Assert.Equal((32, Phase.Fill), (body.Health, body.Current));
        Assert.Equal(Signal.ReleasePlayer, body.Advance(Room, NoDraw).Signals);
        Assert.Equal(Phase.Dive, body.Current);
    }

    [Theory]
    [InlineData(160, true, Phase.Lure)]
    [InlineData(161, true, Phase.Ambush)]
    [InlineData(160, false, Phase.Ambush)]
    public void DiveUsesAnimationEndAndWaitsForTheCompanion(int y, bool wall, Phase expected)
    {
        var body = FirstDive();
        Assert.Equal(Signal.StartWave, body.Advance(Room, NoDraw).Signals);
        Run(body, 21);
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.DiveWindup, body.Current);
        Assert.Equal(new Child(ChildKind.Splash, 168, 185, false), body.Advance(Room, NoDraw).Spawn!.Value);
        Assert.Equal((224, -320), (body.Timer, body.Upward));
        Run(body, 223);
        Assert.Equal(Phase.Sink, body.Current);
        Assert.Equal(ChildKind.Submerged, body.Advance(Room, NoDraw).Spawn!.Value.Kind);
        Assert.Equal(465, body.Y);
        body.Advance(Room with { WaveActive = true }, NoDraw);
        Assert.Equal(Phase.WaitWave, body.Current);
        body.Advance(Room with { PlayerY = y, PlayerOnWall = wall }, NoDraw);
        Assert.Equal(expected, body.Current);
        if (expected == Phase.Lure)
        {
            Assert.Equal(ChildKind.Lure, body.Advance(Room, NoDraw).Spawn!.Value.Kind);
            Run(body, 111);
            Assert.Equal(Phase.LureWait, body.Current);
            Run(body, 1);
            Assert.Equal(Phase.Ambush, body.Current);
        }
    }

    [Theory]
    [InlineData(127, 223)]
    [InlineData(128, 32)]
    public void CaptureUsesThirtySixInputsAndTheRetryWrapsAtTheRightEdge(int playerX, int retryX)
    {
        var body = FirstDive();
        Run(body, 248);
        var capture = body.Advance(Room with { CaptureContact = true }, NoDraw);
        Assert.True(body.Captured);
        Assert.Equal(Signal.Capture, capture.Signals);
        Assert.Equal((128, 222), (capture.PlayerX!.Value, capture.PlayerY!.Value));
        Run(body, 51);
        Assert.Equal(Phase.PullDown, body.Current);
        Run(body, 41);
        Assert.Equal(Phase.Bite, body.Current);
        Run(body, 35, Room with { Buttons = 0x8000 });
        Assert.Equal(35, body.Count);
        Run(body, 1);
        Assert.Equal(Phase.Bite, body.Current);
        Run(body, 1, Room with { Buttons = 0x10 });
        Assert.Equal(Phase.Escape, body.Current);
        body.Advance(Room with { PlayerY = 186 }, NoDraw);
        Assert.True(body.Captured);
        var result = body.Advance(Room with { PlayerY = 185 }, NoDraw);
        Assert.Equal(Signal.ReleasePlayer, result.Signals);
        Assert.Equal((Phase.Retry, 95), (body.Current, body.Timer));
        Run(body, 95, Room with { PlayerX = playerX });
        Assert.Equal((Phase.Rise, retryX, 2048), (body.Current, body.X, body.Upward));
    }

    [Theory]
    [InlineData(false, 16, 3, Phase.Dive)]
    [InlineData(false, 16, 4, Phase.Volley)]
    [InlineData(false, 16, 11, Phase.Volley)]
    [InlineData(false, 16, 12, Phase.Guard)]
    [InlineData(false, 15, 2, Phase.Dive)]
    [InlineData(false, 15, 3, Phase.Volley)]
    [InlineData(false, 15, 7, Phase.Volley)]
    [InlineData(false, 15, 8, Phase.Drill)]
    [InlineData(true, 32, 8, Phase.Drill)]
    public void DecisionUsesDistinctTablesAtHalfHealthAndInRematches(bool rematch, int hp, int draw, Phase phase)
    {
        var body = Decision(rematch, hp);
        var result = body.Advance(Room, () => (byte)draw);
        Assert.Equal(1, result.RandomDraws);
        Assert.Equal(phase, body.Current);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 4)]
    public void VolleyUsesOneTickMarkersAndRejectsThePreviousChoice(int countDraw, int count)
    {
        var body = Decision();
        body.Advance(Room, () => 4);
        var shots = new List<(int, ChildKind, int)>();
        for (int tick = 1; tick <= 300 && body.Current != Phase.VolleyWait; tick++)
        {
            var result = body.Advance(Room, () => (byte)countDraw);
            if (result.Spawn is { } shot)
                shots.Add((tick, shot.Kind, shot.X));
        }
        Assert.Equal(count, shots.Count);
        Assert.Equal((127, ChildKind.FirstWheel, 128), shots[0]);
        Assert.Equal((171, ChildKind.SecondWheel, 112), shots[1]);
        if (count == 4)
        {
            Assert.Equal((251, ChildKind.FirstWheel, 128), shots[2]);
            Assert.Equal((295, ChildKind.SecondWheel, 112), shots[3]);
        }
        Run(body, 60);
        var draws = new Queue<byte>(new byte[] { 5, 12 });
        Assert.Equal(2, body.Advance(Room, draws.Dequeue).RandomDraws);
        Assert.Equal(Phase.Guard, body.Current);
    }

    [Theory]
    [InlineData(0x3E, Phase.Drop)]
    [InlineData(0x13, Phase.Grind)]
    public void DrillChecksReadinessAndSkipsWallEditsOnTheSpecialTile(int tile, Phase phase)
    {
        var body = Decision(true);
        body.Advance(Room, () => 8);
        body.Advance(Room with { DrillBlocked = true }, NoDraw);
        Assert.Equal(Phase.Drill, body.Current);
        Run(body, 1);
        Assert.Equal((Phase.DrillRise, 1600), (body.Current, body.Upward));
        for (int i = 0; i < 80 && body.Current != Phase.DrillWindup; i++)
            Run(body, 1);
        body.Advance(Room with { DrillBusy = true }, NoDraw);
        Assert.Equal(Phase.DrillWindup, body.Current);
        Run(body, 1);
        Assert.Equal((Phase.Charge, -896), (body.Current, body.Horizontal));
        body.Advance(Room with { DrillTile = (byte)tile }, NoDraw);
        Assert.Equal((phase, 128 * 256 - 896, 0), (body.Current, body.X256, body.Horizontal));
        if (phase == Phase.Grind)
        {
            Run(body, 59);
            Assert.True(body.Advance(Room, NoDraw).Signals.HasFlag(Signal.DrillWall));
        }
        Assert.Equal(Phase.Drop, body.Current);
        body.Advance(Room with { Ground = true }, NoDraw);
        Assert.Equal((Phase.Recover, 17), (body.Current, body.Selector));
    }

    [Fact]
    public void GuardAcceptsTheSixtiethTickAndSpitsFourTimesOnlyForEligibleWeapons()
    {
        var body = Decision();
        body.Advance(Room with { ForceGuard = true }, NoDraw);
        Run(body, 54 + 59);
        var saved = BossSnapshot.Restore(body);
        var ignored = BossSnapshot.Restore(body);
        ignored.Advance(Room with { InterceptedWeapon = 2 }, NoDraw);
        // Interception and the transition to digest each advance the new selector.
        Run(ignored, 34);
        Assert.Equal((Phase.Swallow, 35), (ignored.Current, ignored.AnimationAge));
        Run(ignored, 1);
        Assert.Equal((Phase.Digest, 1), (ignored.Current, ignored.AnimationAge));
        Run(ignored, 78);
        Assert.Equal((Phase.Digest, 79), (ignored.Current, ignored.AnimationAge));
        Run(ignored, 1);
        Assert.Equal(Phase.Decide, ignored.Current);
        var caught = Room with { InterceptedWeapon = 0 };
        Assert.Equal(Signal.ConsumeAttack, body.Advance(caught, NoDraw).Signals);
        Run(saved, 1);
        Assert.Equal(Signal.None, saved.Advance(caught, NoDraw).Signals);
        Assert.Equal(Phase.Close, saved.Current);
        Run(body, 35 + 79);
        Assert.Equal(Phase.Spit, body.Current);
        int emitted = 0;
        for (int i = 0; i < 214; i++)
            if (body.Advance(Room, () => 2).Spawn is { } child)
            {
                Assert.Equal(ChildKind.SpitB, child.Kind);
                emitted++;
            }
        Assert.Equal(4, emitted);
        Assert.Equal(Phase.Close, body.Current);
    }

    [Theory]
    [InlineData(false, Signal.StageClear)]
    [InlineData(true, Signal.RematchClear)]
    public void WeaknessRecoilMovesBeforeGravityLandingAndDefeatWaitsForTheHost(bool rematch, Signal completion)
    {
        var body = FirstDive(rematch);
        body.Advance(Room with { ResolvedHit = new Hit(12, 2, false) }, NoDraw);
        Assert.Equal((Phase.Recoil, 30, 59), (body.Current, body.Health, body.Flash));
        Run(body, 1);
        Assert.Equal((185, 185 * 256 - 481, 0, 10, Phase.RecoilWait),
            (body.X, body.Y256, body.Upward, body.Selector, body.Current));
        var fatal = body.Advance(Room with { ResolvedHit = new Hit(1, 30, true) }, NoDraw);
        Assert.True(fatal.Signals.HasFlag(Signal.StartDefeat));
        Assert.True(body.FacingRight);
        Assert.Equal((10, 0), (body.Selector, body.AnimationAge));
        for (int visit = 1; visit <= 61; visit++)
        {
            Run(body, 1);
            Assert.Equal(visit is 2 or 3 ? 34 : 33,
                WheelGatorAnimation.Pose(0x61, body.Selector, body.AnimationAge));
        }
        Assert.Equal(Phase.Defeat, body.Current);
        Assert.Equal(completion, body.Advance(Room with { DefeatComplete = true }, NoDraw).Signals);
        Assert.Equal(Phase.Retired, body.Current);
    }

    [Theory]
    [InlineData(1, Phase.RecoilWait, 0)]
    [InlineData(2, Phase.RecoilFall, 481)]
    public void RecoilChecksTheCameraFloorAfterMotion(int cameraTop, Phase expected, int stored)
    {
        var body = FirstDive();
        body.Advance(Room with { ResolvedHit = new Hit(12, 2, false) }, NoDraw);
        body.Advance(Room with { CameraTop = cameraTop }, NoDraw);
        Assert.Equal((183 * 256 + 31, expected, stored), (body.Y256, body.Current, body.Upward));
    }

    [Fact]
    public void CompanionConsumesTheRequestAfterTheIdleCycleAndAllSevenPulses()
    {
        var arena = new Arena();
        arena.Advance();
        arena.Advance(requestWave: true, suppressMovement: true);
        Assert.True(arena.WaveActive);
        Assert.Equal(65536, arena.Height256);
        arena.Advance();
        Assert.Equal((45, 65581), (arena.Velocity, arena.Height256));
        for (int i = 0; i < 80; i++)
            arena.Advance();
        Assert.Equal(0, arena.Profile);
        var restored = BossSnapshot.Restore(arena);
        for (int i = 0; i < 528; i++)
        {
            Assert.True(restored.WaveActive);
            arena.Advance();
            restored.Advance();
            Assert.Equal((arena.Profile, arena.Height256, arena.Sample(48)),
                (restored.Profile, restored.Height256, restored.Sample(48)));
        }
        Assert.False(arena.WaveActive);
        Assert.False(restored.WaveActive);
        Assert.Equal(65580, arena.Height256);
        Assert.Equal(190, arena.AdjustPlayerY(100, 190, true));
    }

    [Fact]
    public void RestoringDuringTheFirstThrowReproducesLoopMarkersAndChildren()
    {
        var body = Decision();
        body.Advance(Room, () => 4);
        body.Advance(Room, () => 2);
        Run(body, 125);
        Assert.True(body.ThrowMarker);
        var restored = BossSnapshot.Restore(body);
        for (int i = 0; i < 200; i++)
        {
            Assert.Equal(body.Advance(Room, NoDraw), restored.Advance(Room, NoDraw));
            Assert.Equal((body.Current, body.Timer, body.AnimationAge, body.Count, body.X256, body.Y256),
                (restored.Current, restored.Timer, restored.AnimationAge, restored.Count, restored.X256, restored.Y256));
        }
    }

    [Fact]
    public void ContactsUseTheMovedBodyAndOnlySkipWeaponReceptionDuringDescent()
    {
        var body = FirstDive();
        var sensors = new Sensors(body);
        var input = Room with { Sensors = sensors };
        Run(body, 23, input);
        Assert.Equal(Phase.Sink, body.Current);
        Assert.False(sensors.Submerged);
        sensors.Hit = new(0, 1, false);
        Run(body, 223, input);
        Assert.True(sensors.Submerged);
        Assert.Equal(32, body.Health);
        Assert.Equal(185 * 256 + 223 * 320, sensors.Y256);
        body.Advance(input, NoDraw);
        Assert.False(sensors.Submerged);
        Assert.Equal(31, body.Health);
        Assert.Equal(59, body.Flash);
        Assert.Equal(247, sensors.Contacts);
    }

    [Fact]
    public void CaptureProbeRunsAfterAmbushMotionAndCancellationEndsTheHold()
    {
        var body = FirstDive();
        Run(body, 248);
        Assert.Equal(Phase.Ambush, body.Current);
        var sensors = new Sensors(body);
        var result = body.Advance(Room with { Sensors = sensors }, NoDraw);
        Assert.Equal((128, 248), sensors.Grab);
        Assert.True(body.Captured);
        Assert.Equal(222, result.PlayerY);
        body.CancelCapture();
        Assert.False(body.Captured);
        Assert.Equal((Phase.Retry, 96), (body.Current, body.Timer));
    }

    private sealed class Sensors(WheelGatorControl body) : ISensors
    {
        internal Hit? Hit;
        internal int Contacts, Y256;
        internal bool Submerged;
        internal (int, int) Grab;

        public (int, int, bool, bool) Terrain() => throw new InvalidOperationException();
        public byte WallMaterial() => throw new InvalidOperationException();
        public byte? Intercept() => throw new InvalidOperationException();

        public bool CanGrab()
        {
            Grab = (body.X, body.Y);
            return true;
        }

        public Hit? ResolveContacts(bool submerged)
        {
            Contacts++;
            Y256 = body.Y256;
            Submerged = submerged;
            return Hit;
        }
    }

    private static WheelGatorControl FirstDive(bool rematch = false)
    {
        var body = new WheelGatorControl();
        body.Advance(Room with { Rematch = rematch }, NoDraw);
        Run(body, 55 + 124);
        Assert.Equal(Phase.Dive, body.Current);
        return body;
    }

    private static WheelGatorControl Decision(bool rematch = false, int hp = 32)
    {
        var body = FirstDive(rematch);
        body.Advance(Room with { ResolvedHit = new Hit(1, (byte)(32 - hp), false) }, NoDraw);
        Run(body, 247 + 52);
        Assert.Equal(Phase.Decide, body.Current);
        return body;
    }

    private static void Run(WheelGatorControl body, int count, Input? input = null)
    {
        for (int i = 0; i < count; i++)
            body.Advance(input ?? Room, NoDraw);
    }
}
