using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using static XSharp.Bosses.X3.BlastHornetControl;
using Xunit;

namespace XSharp.Tests;

public class X3BlastHornetControlTests
{
    private static readonly Input Normal = new((0, 256), (197, 425), RandomByte: 1);

    private static void Run(BlastHornetControl body, int updates)
    {
        for (int i = 0; i < updates; i++)
            body.Advance(Normal);
    }

    [Fact]
    public void EntryWaitsForBothGatesAndDropsOnlyAfterTheSixtiethTick()
    {
        var body = new BlastHornetControl((210, 320));
        body.Advance(Normal with { Level = 12, PlayerBusy = true });
        Assert.Equal(Phase.Waiting, body.State);
        Assert.True(body.Advance(Normal).StartEncounter);
        body.Advance(Normal with { Loading = true });
        Assert.Equal(Phase.Loading, body.State);
        var result = body.Advance(Normal with { EffectSlotFree = false });
        Assert.False(result.SpawnEntryEffect);
        Assert.Equal(Phase.Delay, body.State);
        Assert.Equal(new Vector(208, 224), body.Origin);
        Assert.Equal(new Vector(0, 6), body.Velocity);
        Assert.False(body.FacingRight);
        Assert.Equal(4, body.Animation);
        Run(body, 59);
        Assert.Equal(1, body.Timer);
        body.Advance(Normal);
        Assert.Equal(Phase.Descent, body.State);
        Assert.Equal(18, body.Timer);
        Assert.Equal(new Vector(208, 224), body.Origin);
        Run(body, 18);
        Assert.Equal(new Vector(208, 332), body.Origin);
        Assert.Equal(new Vector(0, 6), body.Velocity);
        body.Advance(Normal);
        Assert.Equal(new Vector(208, 337.75), body.Origin);
        Assert.Equal(new Vector(0, 5.75), body.Velocity);
        Run(body, 42);
        Assert.Equal(new Vector(208, 353.5), body.Origin);
        Assert.Equal(new Vector(0, -4.75), body.Velocity);
        body.Advance(Normal);
        Assert.Equal(Phase.EntryPause, body.State);
        Assert.Equal(new Vector(208, 353.5), body.Origin);
    }

    [Fact]
    public void IntroReadsMarkersBeforeAdvancingAndWaitsOneExtraHealthInterval()
    {
        var body = Begin();
        Run(body, 60 + 18 + 44 + 20);
        Assert.Equal(Phase.EntryPause, body.State);
        body.Advance(Normal);
        Assert.Equal(1, body.Animation);
        Run(body, 102);
        Assert.False(body.EndMarker);
        body.Advance(Normal);
        Assert.True(body.EndMarker);
        body.Advance(Normal);
        Assert.Equal(7, body.Animation);
        Run(body, 20);
        Assert.True(body.EndMarker);
        body.Advance(Normal);
        Assert.Equal(Phase.Fill, body.State);
        Assert.Equal(0, body.Health);
        Assert.False(body.Advance(Normal).FillPulse);
        Assert.True(body.Advance(Normal).FillPulse);
        Assert.Equal(1, body.Health);
        Run(body, 62);
        Assert.Equal(32, body.Health);
        body.Advance(Normal);
        Assert.Equal(Phase.Fill, body.State);
        Assert.True(body.Advance(Normal).ReleasePlayer);
        Assert.Equal(Phase.Rise, body.State);
        Run(body, 4);
        Assert.Equal(Phase.Rise, body.State);
        Assert.Equal(new Vector(208, 345.5), body.Origin);
        body.Advance(Normal);
        Assert.Equal(Phase.Orbit, body.State);
        Assert.Equal(new Vector(208, 343.5), body.Origin);
        Assert.Equal(new Vector(0, -4.75), body.Velocity);
    }

    [Fact]
    public void OrbitConsumesOneRollAtTheGateAndKeepsFractionsOnTableWrites()
    {
        var body = Orbit();
        for (int i = 1; i < 16; i++)
            Assert.False(body.Advance(Normal).UsedRandom);
        Assert.True(body.Advance(Normal with { RandomByte = 0xF0 }).UsedRandom);
        Assert.Equal(Phase.Orbit, body.State);
        Assert.Equal(new Vector(197, 313.5), body.Origin);
        Run(body, 127);
        Assert.Equal(143, body.OrbitIndex);
        Assert.True(body.Advance(Normal).UsedRandom);
        Assert.Equal(Phase.DiveWindup, body.State);
        Assert.Equal(new Vector(52, 313.5), body.Origin);
        Assert.Equal(6, body.Animation);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(3, 3)]
    [InlineData(8, 5)]
    public void VolleyMakesFiveAttemptsOnlyOnTheReleaseMarker(int free, int expected)
    {
        var body = CompleteDive(12);
        Assert.Equal(20, body.Health);
        Assert.Equal(Phase.PrepareVolley, body.State);
        body.Advance(Normal);
        Assert.Equal(5, body.Animation);
        Run(body, 21);
        Assert.False(body.ReleaseMarker);
        Assert.Equal(0, body.Advance(Normal).Shots.Attempts);
        Assert.True(body.ReleaseMarker);
        var shots = body.Advance(Normal with { FreeShots = free }).Shots;
        Assert.Equal(ShotKind.Volley, shots.Kind);
        Assert.Equal(5, shots.Attempts);
        Assert.Equal(expected, shots.Count);
        Assert.Equal(14, shots.FirstArgument);
        Assert.Equal(new Vector(229, 292), shots.Origin);
        Assert.Equal(0, body.Advance(Normal).Shots.Attempts);
        Run(body, 24);
        Assert.True(body.EndMarker);
        body.Advance(Normal);
        Assert.Equal(Phase.Orbit, body.State);
        Assert.Equal(4, body.Animation);
        body.Advance(Normal with { LogicCounter = 2 });
        Assert.Equal(14, body.OrbitIndex);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void VolleyAttemptsExhaustTheByteReusedForTheFirstTrackerDelay(int slots)
    {
        var body = CompleteDive(12);
        body.Advance(Normal);
        Run(body, 22);
        var volley = body.Advance(Normal with { FreeShots = slots, Damage = 1 }).Shots;
        Assert.Equal(slots, volley.Count);
        Assert.Equal(0, body.Timer);
        for (int i = 0; body.State != Phase.TrackerDelay && i < 900; i++)
            body.Advance(Normal with { Contact = body.State == Phase.Dive });
        Assert.Equal(Phase.TrackerDelay, body.State);
        Assert.Equal(0, body.Timer);
        Run(body, 1);
        Assert.Equal(255, body.Timer);
        Run(body, 254);
        Assert.Equal(1, body.Timer);
        Assert.Equal(ShotKind.Tracker, body.Advance(Normal).Shots.Kind);
    }

    [Fact]
    public void LowHealthUsesTrackerAndFailedBeeAllocationDoesNotConsumeTheCounter()
    {
        var body = CompleteDive(13);
        Assert.Equal(19, body.Health);
        Assert.Equal(Phase.TrackerDelay, body.State);
        Run(body, 29);
        Assert.Equal(1, body.Timer);
        var tracker = body.Advance(Normal).Shots;
        Assert.Equal(ShotKind.Tracker, tracker.Kind);
        Assert.Equal(1, tracker.Count);
        Assert.Equal(40, body.Timer);
        Run(body, 40);
        Assert.Equal(9, body.Animation);
        Run(body, 21);
        Assert.Equal(10, body.Animation);
        Run(body, 3);
        Assert.True(body.ReleaseMarker);
        Assert.Equal(0, body.Advance(Normal).Shots.Attempts);
        var bee = body.Advance(Normal with { FreeShots = 0 }).Shots;
        Assert.Equal(ShotKind.Bee, bee.Kind);
        Assert.Equal(1, bee.Attempts);
        Assert.Equal(0, bee.Count);
        Assert.Equal(4, body.BeesRemaining);
        Run(body, 26);
        bee = body.Advance(Normal).Shots;
        Assert.Equal(1, bee.Count);
        Assert.Equal(0x83, bee.FirstArgument);
        Assert.Equal(3, body.BeesRemaining);
        body.Advance(Normal with { TrackerFinished = true });
        Run(body, 26);
        Assert.Equal(Phase.EndSignal, body.State);
        Assert.Equal(11, body.Animation);
        Run(body, 10);
        Assert.Equal(Phase.WaitForBees, body.State);
        Run(body, 1);
        Assert.Equal(Phase.WaitForBees, body.State);
        body.Advance(Normal with { ReturnedBees = 1 });
        Assert.Equal(Phase.TrackerDelay, body.State);
        Assert.Equal(30, body.Timer);
    }

    [Theory]
    [InlineData(false, false, 0, Phase.Dispatch, 0)]
    [InlineData(true, false, 0, Phase.EndSignal, 0)]
    [InlineData(false, true, 0, Phase.EndSignal, 0)]
    [InlineData(false, false, 1, Phase.BeeDelay, 0)]
    [InlineData(false, false, 4, Phase.BeeDelay, 3)]
    [InlineData(true, false, 4, Phase.EndSignal, 4)]
    public void FailedTrackerWaitsForNotificationOrFreeBee(bool expired, bool locked, int returns, Phase expected, int remaining)
    {
        var body = CompleteDive(15);
        Run(body, 29);
        Assert.Equal(1, body.Timer);
        var group = new BlastHornetProjectiles();
        var tracker = body.Advance(group.Prepare(Normal, 0)).Shots;
        Assert.Equal(ShotKind.Tracker, tracker.Kind);
        Assert.Equal(0, tracker.Count);
        group.Launch(null!, tracker);
        var dispatch = new List<int>();
        for (int tick = 1; tick < 200; tick++)
        {
            var attempt = body.Advance(group.Prepare(Normal, 8)).Shots;
            if (attempt.Count > 0)
            {
                Assert.Equal(ShotKind.Bee, attempt.Kind);
                dispatch.Add(tick);
            }
            if (tick >= 173)
            {
                Assert.Equal(Phase.Dispatch, body.State);
                Assert.Equal(0, body.BeesRemaining);
                Assert.Equal(0, attempt.Attempts);
            }
            if (tick == 179)
                body = BossSnapshot.Restore(body);
        }
        Assert.Equal(new[] { 66, 93, 120, 147 }, dispatch);
        group.ObserveTracker(expired, locked);
        for (int i = 0; i < returns; i++)
            group.ReturnBee(body.BeesRemaining);
        var result = body.Advance(group.Prepare(Normal, 8));
        Assert.Equal(expected, body.State);
        Assert.Equal(remaining, body.BeesRemaining);
        Assert.Equal(expected == Phase.BeeDelay ? 1 : 0, result.Shots.Attempts);
    }

    [Fact]
    public void SkipEntryAndTrackerAllocationFailureHaveNoRetrySideEffects()
    {
        var skipped = new BlastHornetControl((0, 0));
        Assert.True(skipped.Advance(Normal with { AlreadyCleared = true }).Remove);
        Assert.False(skipped.Advance(Normal).Remove);

        var body = CompleteDive(18);
        Run(body, 29);
        var shots = body.Advance(Normal with { FreeShots = 0, LogicCounter = 2 }).Shots;
        Assert.Equal(ShotKind.Tracker, shots.Kind);
        Assert.Equal(1, shots.Attempts);
        Assert.Equal(0, shots.Count);
        Assert.Equal(47, body.OrbitIndex);
        Assert.Equal(0, body.Advance(Normal).Shots.Attempts);
        Assert.Equal(39, body.Timer);
    }

    [Fact]
    public void DefeatResetsVelocityBeforeFallingAndRequiresBothFloorAndCompletion()
    {
        var body = Orbit();
        body.Advance(Normal with { Damage = 32 });
        Assert.Equal(Phase.Defeat, body.State);
        Assert.Equal(8, body.Animation);
        body.Advance(Normal);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Vector start = body.Origin;
        body.Advance(Normal);
        Assert.Equal(start + (0, FixedSingle.FromSubpixels(64)), body.Origin);
        Run(body, 29);
        Assert.Equal(Phase.Fall, body.State);
        Assert.Equal(30, body.Timer);
        body.Advance(Normal with { Contact = true });
        Assert.Equal(Phase.Fall, body.State);
        Assert.Equal(29, body.Timer);
        var landing = body.Origin;
        Run(body, 29);
        Assert.Equal(landing, body.Origin);
        Assert.Equal(0, body.Timer);
        Assert.Equal(Phase.Fall, body.State);
        body.Advance(Normal);
        Assert.Equal(Phase.Explosions, body.State);
        body.Advance(Normal with { DefeatComplete = true });
        Assert.Equal(Phase.Exit, body.State);
        Assert.True(body.Advance(Normal).Remove);
        Assert.False(body.Advance(Normal).Remove);
    }

    private static BlastHornetControl Begin()
    {
        var body = new BlastHornetControl((210, 320));
        body.Advance(Normal);
        Assert.True(body.Advance(Normal).SpawnEntryEffect);
        return body;
    }

    private static BlastHornetControl Orbit()
    {
        var body = Begin();
        Run(body, 60 + 18 + 44 + 20 + 1 + 104 + 21 + 66 + 5);
        Assert.Equal(Phase.Orbit, body.State);
        return body;
    }

    private static BlastHornetControl CompleteDive(int damage)
    {
        var body = Orbit();
        body.Advance(Normal with { Damage = damage });
        Run(body, 15);
        Assert.Equal(Phase.DiveWindup, body.State);
        Run(body, 70);
        Assert.True(body.EndMarker);
        body.Advance(Normal);
        Assert.Equal(Phase.Dive, body.State);
        Assert.Equal(new Vector(197, 313.5), body.Origin);
        Assert.Equal(new Vector(0, 4), body.Velocity);
        Assert.Equal(8, body.ContactDamage);
        body.Advance(Normal with { Contact = true });
        Assert.Equal(new Vector(197, 317.5), body.Origin);
        Assert.Equal(3, body.ContactDamage);
        Assert.Equal(7, body.Animation);
        Run(body, 20);
        Assert.True(body.Advance(Normal).UsedRandom);
        Assert.Equal(new Vector(197, 305), body.ReturnTarget);
        Assert.Equal(new Vector(0, -2), body.Velocity);
        Run(body, 4);
        Assert.Equal(Phase.Return, body.State);
        Assert.Equal(new Vector(197, 309.5), body.Origin);
        body.Advance(Normal);
        Assert.Equal(new Vector(197, 307.5), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        return body;
    }
}
