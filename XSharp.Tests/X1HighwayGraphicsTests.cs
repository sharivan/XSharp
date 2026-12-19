using System.Text.Json;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class X1HighwayGraphicsTests
{
    [Theory]
    [InlineData(3952, 4, 4)]
    [InlineData(4336, 4, 8)]
    [InlineData(4352, 4, 4)]
    [InlineData(4464, 6, 4)]
    [InlineData(4480, 8, 4)]
    public void MapPatchSplitsOnlyRowsCrossingAnActualTilePage(int left, int width, int segments)
    {
        Assert.Equal(segments, X1HighwayMainWork.PatchSegments(left, width));
    }

    [Fact]
    public void AnOrdinaryFractureCanMissDispatchWhenScrolling()
    {
        // Same pressure as the third movie's first collapsing road.
        var work = new X1HighwayMainWork();
        work.CollapsePatch(3952, 4);
        work.RoadSection(80, true);
        work.Submit(10, 128);
        work.Submit(8, 128);
        work.RoadEffect(80, true, false, 11, null);
        int[] slots = [3, 4, 5, 9, 10, 11, 12, 13];
        for (int i = 0; i < 13; i++)
            work.RoadEffect(80, i < 11, true, 1, i < slots.Length ? slots[i] : null);

        Assert.False(work.Overruns(0, 0));
        Assert.True(work.Overruns(2, 0));
    }

    [Theory]
    [InlineData(4336, true)]
    [InlineData(4352, false)]
    public void RebuildingASeamAndProcessingAnEnemyCanExhaustTheBudget(int left, bool overrun)
    {
        // The interrupted dispatch left the last chip in the renderer.
        var work = new X1HighwayMainWork();
        work.CollapsePatch(left, 4);
        for (int i = 0; i < 4; i++)
            work.RoadSection(80, i == 0);
        work.Submit(8, 128);
        work.Submit(8, 128);
        work.RoadEffect(80, true, false, 11, null);
        int[] slots = [1, 5, 6, 9, 10, 11, 12, 13];
        for (int i = 0; i < 12; i++)
            work.RoadEffect(80, i < 6, true, 1, i < slots.Length ? slots[i] : null);

        Assert.False(work.Overruns(0, 0));
        work.BombBeen(197, bomb: false);
        Assert.Equal(overrun, work.Overruns(0, 0));
    }

    // X1 USA Rev 1. Both wrecks draw the same 109 parts and clip nine
    // more on the rotor. Only one moves horizontally and probes the wall.
    [Fact]
    public void WreckRecoilCanTipAnOtherwiseIdenticalDeckDispatch()
    {
        var work = new X1HighwayMainWork();
        work.Submit(9, 231);
        work.BeePlayer(movedHorizontally: true, enteringMotion: false);
        work.BeeRotor(1, -17);
        work.BeeDeck(108, 169);
        for (int i = 0; i < 3; i++)
            work.Shot(1, 75);
        foreach (int age in new[] { 19, 15, 11, 7 })
            work.Explosion(age, 150, visible: true);

        Assert.False(work.Overruns(0, 255)); // Deck without a wreck.
        var stationary = work;
        stationary.BeeWreck(144, 124, false);
        var recoiling = work;
        recoiling.BeeWreck(144, 95, true);
        Assert.False(stationary.Overruns(0, 0));
        Assert.True(recoiling.Overruns(0, 0));
    }

    [Fact]
    public void WreckQueueRetainsTheRetiringExplosionAndPaysForLastUpdatesUpload()
    {
        var work = new X1HighwayMainWork();
        work.BeeWreck(144, 134, false);
        work.BeeDeck(108, 185);
        work.BeeRotor(0, -57);
        work.Submit(6, 240);
        work.BeePlayer(movedHorizontally: true, enteringMotion: false);
        for (int i = 0; i < 3; i++)
            work.Shot(1, 33);
        foreach (int age in new[] { 18, 14, 6 })
            work.Explosion(age, 150, visible: true);
        Assert.False(work.Overruns(0, 31));
        work.BeeRetiredExplosions(1);
        Assert.False(work.Overruns(0, 0));
        Assert.True(work.Overruns(0, 31));
    }

    [Fact]
    public void EnteringPreWalkAndFinishingItHaveDifferentWorkForTheSameSubmission()
    {
        // The same 108 visible parts and nine clipped rotor parts. On entry
        // $81:83A6 installs the new velocity and pose. At expiry $81:83F4
        // exits before the horizontal movement and collision probes.
        var work = new X1HighwayMainWork();
        work.BeeWreck(144, 123, false);
        work.BeeDeck(108, 167);
        work.BeeRotor(3, -6);
        work.Submit(9, 229);
        for (int i = 0; i < 3; i++)
            work.Shot(1, 75);
        foreach (int age in new[] { 21, 17, 13, 9, 5 })
            work.Explosion(age, 150, visible: true);

        var entry = work;
        entry.BeePlayer(movedHorizontally: true, enteringMotion: true);
        Assert.True(entry.Overruns(0, 0));
        var expiry = work;
        expiry.BeePlayer(movedHorizontally: false, enteringMotion: false);
        Assert.False(expiry.Overruns(0, 0));
        var steady = work;
        steady.BeePlayer(movedHorizontally: true, enteringMotion: false);
        Assert.False(steady.Overruns(0, 0));
    }

    [Fact]
    public void BothLandingsPatchTheRoadButOnlyTheBusierOneMissesDispatch()
    {
        var first = new X1HighwayMainWork();
        first.BeeWreck(144, 298, false);
        first.Submit(10, 248);
        first.Explosion(17, 163, visible: true);
        first.BeeDeckLanding();
        Assert.False(first.Overruns(0, 0));

        var second = new X1HighwayMainWork();
        second.BeeWreck(144, 294, false);
        second.Submit(9, 248);
        second.Explosion(19, 141, visible: true);
        second.Explosion(11, 170, visible: true);
        Assert.False(second.Overruns(0, 25));
        second.BeeDeckLanding();
        Assert.False(second.Overruns(0, 0));
        Assert.True(second.Overruns(0, 25));
    }

    [Fact]
    public void BreakingTheLowerLayerCanMissTheDispatchWithFewerVisibleParts()
    {
        // USA Rev 1. Two neighboring drill impacts share the same pair of
        // carriers, offscreen chain and Gun Volt. The first finishes despite
        // submitting three more OBJ. The second rebuilds the damaged row above.
        var work = new X1HighwayMainWork();
        work.Submit(8, 128);
        work.Carrier(false);
        work.Head(true);
        work.Carrier(false);
        work.Head(false);
        work.Submit(13, 140);
        work.Submit(1, 140);
        work.GunVolt(0, 235);
        for (int i = 0; i < 7; ++i)
            work.Link();
        work.Shot(1, 160);
        work.Submit(4, 220);

        var upper = work;
        upper.Submit(4, 220);
        upper.BreakTerrain(2, 1);
        foreach (int slot in new[] { 9, 10, 11, 12, 13, 14 })
            upper.Debris(false, slot);
        Assert.False(upper.Overruns(0, 29));

        var lower = work;
        lower.Shot(1, 175);
        lower.BreakTerrain(2, 3);
        foreach (int slot in new[] { 7, 15, 16, 17, 18, 19 })
        {
            lower.Debris(false, null);
            lower.Debris(false, slot);
        }
        Assert.True(lower.Overruns(0, 31));
        Assert.True(lower.Clocks(0, 31) > upper.Clocks(0, 29));
    }

    [Fact]
    public void OffscreenSearchAndCullingCostTimeButDoNotEnableTheModelByThemselves()
    {
        var work = new X1HighwayMainWork();
        for (int i = 0; i < 4; ++i)
            work.GunVolt(0, 128);
        Assert.False(work.Overruns(0, 0));
        work.Carrier(false);
        Assert.True(work.Overruns(0, 0));

        var clipped = new X1HighwayMainWork();
        clipped.Submit(13, 267);
        Assert.True(clipped.Clocks(0, 0) > 0);
        var visible = new X1HighwayMainWork();
        visible.Submit(13, 128);
        Assert.True(clipped.Clocks(0, 0) < visible.Clocks(0, 0));
        var crowded = clipped;
        clipped.Debris(false, 0);
        crowded.Debris(false, 20);
        Assert.Equal(20 * 140, crowded.Clocks(0, 0) - clipped.Clocks(0, 0));
        Assert.Equal(27 * 256, crowded.Clocks(0, 27) - crowded.Clocks(0, 0));
    }

    // USA Rev 1 group 1. The sequence begins on the column crossing.
    // Each item is the pose part count, prior actor workload and new
    // player tile request. The overrun is not supplied to the scheduler.
    [Fact]
    public void TrafficChangesWhetherTheFinalPollMissesTheMainTask()
    {
        int[] parts = [9, 9, 7, 7, 7, 5, 5, 9, 9, 10, 10, 10, 9, 9, 9, 10, 10, 10];
        int[] playerDma = [0, 0, 28, 0, 0, 24, 0, 25, 0, 32, 0, 0, 31, 0, 0, 29, 0, 0];
        var state = X1HighwayGraphics.Start(1);
        for (int i = 0; i < parts.Length; i++)
        {
            var work = new X1HighwayWork(i is 0 or 11 ? 2 : 0, parts[i], true, false,
                i < 12 ? 2 : 1, 4, 0, playerDma[i]);
            var saved = JsonSerializer.Deserialize<X1HighwayGraphics>(JsonSerializer.Serialize(state));
            Assert.Equal(state, saved);
            state = saved.Advance(work, out var sample, out bool overrun);
            Assert.True(state.IsValid());
            Assert.Equal(i == 13, overrun);
            Assert.Equal(i < 8 ? 0x1F : i < 17 ? 0x30 : 0, sample.Key);
            Assert.Equal(i < 4 || i is >= 8 and <= 13, sample.Busy);
            Assert.Equal(playerDma[i] + (i switch { 5 or 14 => 64, 7 => 12, 16 => 46, _ => 0 }), sample.Tiles);
        }
        Assert.False(state.Active);

        // Same $30 descriptor, without the two vehicles and their exhaust.
        state = X1HighwayGraphics.Start(3);
        int[] quiet = [7, 7, 5, 5, 9, 9, 10, 10, 10, 9, 9];
        for (int i = 0; i < quiet.Length; i++)
        {
            var work = new X1HighwayWork(i switch { 0 => 2, 6 => 1, _ => 0 }, quiet[i], false, false, 0, 0, 0,
                i switch { 2 => 24, 4 => 25, 6 => 32, 9 => 31, _ => 0 });
            state = state.Advance(work, out var sample, out bool overrun);
            Assert.False(overrun);
            Assert.Equal(i == 0 || i is >= 3 and <= 5, sample.Busy);
        }
        Assert.False(state.Active);
    }

    [Theory]
    [InlineData(31, 95, 2)]
    [InlineData(32, 32, 1)]
    [InlineData(44, 44, 1)]
    public void CheckTileLimitBeforeSubmittingThePage(int tiles, int expected, int next)
    {
        var state = new X1HighwayGraphics(2, 0, 0, 1, 0);
        var after = state.Advance(default(X1HighwayWork) with { TileRequests = tiles }, out var sample, out bool hold);
        Assert.False(hold);
        Assert.Equal(next, after.Upload);
        Assert.Equal(expected, sample.Tiles);
        Assert.Equal(expected, after.PreviousTiles);
    }

    [Theory]
    [InlineData(318, 319, 0)]
    [InlineData(319, 321, 2)]
    [InlineData(328, 327, 1)]
    [InlineData(336, 335, 2)]
    public void ColumnWorkUsesBothScrollRates(int previous, int current, int expected) =>
        Assert.Equal(expected, X1HighwayWork.ChangedColumns(previous, current));

    [Fact]
    public void DecoderCanDelayTheMainPassAndThenOverrunItsOwnLastPoll()
    {
        // $1D has processed 564 groups at this boundary. Its next poll
        // includes the group at 192 remaining. Even a light main pass can
        // overrun if the decoder has not yet returned control.
        var start = X1HighwayGraphics.Start(7) with { Progress = 1118960 };
        var work = new X1HighwayWork { MainClocks = 222600 };
        var paused = start.Advance(work, out var sample, out bool overrun);
        Assert.False(overrun);
        Assert.Equal(new X1GraphicsSample(7, 0x1D, true, 0), sample);
        Assert.Equal(1176164, paused.Progress);
        Assert.Equal(12304, paused.SuspendedClocks);
        Assert.True(paused.IsValid());
        Assert.False((paused with { Progress = paused.Progress + 1 }).IsValid());
        Assert.False((paused with { Upload = 1 }).IsValid());
        Assert.False((paused with { SuspendedClocks = -1 }).IsValid());

        var saved = JsonSerializer.Deserialize<X1HighwayGraphics>(JsonSerializer.Serialize(paused));
        Assert.Equal(paused, saved);
        var tail = saved.Advance(default, out sample, out overrun);
        Assert.True(overrun);
        Assert.True(sample.Busy);
        Assert.Equal(0, tail.SuspendedClocks);
        Assert.Equal(new X1GraphicsSample(7, 0x1D, false, 0), tail.CompletedDecode());
        Assert.Equal(1, tail.Upload);

        // At exactly the same decoder position the pass fits without the
        // two column updates. Budget spent reaching the poll is counted once.
        var fits = start.Advance(work with { MainClocks = 182000 }, out _, out overrun);
        Assert.False(overrun);
        Assert.Equal(0, fits.SuspendedClocks);
        Assert.Equal(1204460, fits.Progress);
    }

    [Theory]
    [InlineData(200195, false)]
    [InlineData(200196, true)]
    [InlineData(262039, true)]
    [InlineData(262040, false)]
    public void SecondCarPageCanOnlyYieldBeforeItsLastPoll(int progress, bool overrun)
    {
        var start = X1HighwayGraphics.Start(7) with { Page = 1, Progress = 136980 };
        var work = new X1HighwayWork { MainClocks = 267500 - (progress - start.Progress) };
        var result = start.Advance(work, out var sample, out bool missed);
        Assert.Equal(overrun, missed);
        Assert.Equal(0x26, sample.Key);
        Assert.Equal(progress < 262040, sample.Busy);
        Assert.Equal(progress >= 200196 ? 1 : 0, result.Upload);
        Assert.True(result.IsValid());
    }

    [Fact]
    public void CarLoadIncludesFragmentsAndTheirDisplayPass()
    {
        var main = new X1HighwayMainWork();
        main.RoadAttacker(100, 4, true, 15, 1);
        main.RoadAttacker(165, 2, false, 16, 12);
        main.RoadShot(120);
        main.Submit(8, 90);
        Assert.False(main.Overruns(2, 0));
        var hidden = main;
        for (int i = 0; i < 6; i++)
        {
            hidden.RoadDebris(110, 32, false, i);
            main.RoadDebris(110, 32, i % 2 == 0, i);
        }
        Assert.False(hidden.Overruns(2, 0));
        Assert.False(main.Overruns(0, 0));
        Assert.True(main.Overruns(2, 0));
    }

    [Fact]
    public void InvalidQueuesCannotEnterTheScheduler()
    {
        foreach (var invalid in new[] { -1, 0, 8, 255 })
            Assert.False(X1HighwayGraphics.Start(invalid).Active);
        var state = X1HighwayGraphics.Start(1);
        Assert.True(state.IsValid());
        Assert.False((state with { Group = -1 }).IsValid());
        Assert.False((state with { Page = -1 }).IsValid());
        Assert.False((state with { Page = 3 }).IsValid());
        Assert.False((state with { Upload = 4 }).IsValid());
        Assert.False((state with { Progress = 550204 }).IsValid());
        Assert.False((state with { Progress = 100, Upload = 1 }).IsValid());
        Assert.False((state with { PreviousTiles = 256 }).IsValid());
        Assert.False((state with { Page = 2, Upload = 1 }).IsValid());
    }
}
