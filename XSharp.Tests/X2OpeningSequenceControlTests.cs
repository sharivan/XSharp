using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningSequenceControlTests
{
    private static readonly X2OpeningPad Start = new X2OpeningPad().Poll(Keys.START);

    [Fact]
    public void WorkMustReturnBeforeTheNextPassCanConsumeAnEdge()
    {
        var opening = new X2OpeningSequenceControl();
        opening.Advance(Start);
        Assert.Equal(X2OpeningWork.ResetOpening, opening.PendingWork);
        Assert.Equal(0, opening.Mode);
        Assert.Equal(2, opening.Phase);
        Assert.Throws<InvalidOperationException>(() => opening.Advance(Start));
        Assert.Throws<InvalidOperationException>(() => opening.CompleteWork(X2OpeningWork.ResetPoint));
        Assert.Equal(X2OpeningWork.ResetOpening, opening.PendingWork);
        opening.CompleteWork(X2OpeningWork.ResetOpening);
        Assert.Throws<InvalidOperationException>(() => opening.CompleteWork(X2OpeningWork.None));
        Assert.Equal(0, opening.Mode);
        opening.Advance(Start.Poll(Keys.START));
        Assert.Equal(0, opening.Mode);
        Assert.Equal(0, opening.Scene);
        opening.Advance(Start);
        Assert.Equal(0x80, opening.Brightness);
        Assert.Equal(1, opening.SynchronousDelay);
        Assert.False(opening.TransitionActive);
        opening.Advance(Start);
        Assert.Equal(0, opening.Mode);
        Assert.Equal(2, opening.Scene);
        Assert.Equal(0, opening.Brightness);
        Assert.Equal(X2OpeningWork.ResetPoint, opening.PendingWork);
    }

    [Fact]
    public void BypassPreservesThePreviousEdgeUntilTheHandlerReturns()
    {
        var opening = new X2OpeningSequenceControl();
        opening.Advance(default);
        opening.CompleteWork(X2OpeningWork.ResetOpening);
        opening.Advance(Start.Poll(Keys.NONE, bypass: true));
        Assert.Equal(2, opening.Mode);
        Assert.Equal(0, opening.Phase);
        Assert.Null(opening.Menu);
        opening.Advance(default);
        Assert.Equal(2, opening.Phase);
        Assert.Equal(0x80, opening.Brightness);
        opening.Advance(default);
        Assert.Equal(X2OpeningWork.ResetMenu, opening.PendingWork);
        Assert.Null(opening.Menu);
    }

    private static X2OpeningSequenceControl LoadFirstPoint()
    {
        var opening = new X2OpeningSequenceControl();
        opening.Advance(default);
        opening.CompleteWork(X2OpeningWork.ResetOpening);
        opening.Advance(default); // $86D4 returns to the outer handler.
        opening.Advance(default); // $88EB forced blank.
        opening.Advance(default); // $88F2 has not returned to the input test.
        opening.CompleteWork(X2OpeningWork.ResetPoint);
        opening.Advance(default);
        opening.CompleteWork(X2OpeningWork.PointList20);
        opening.Advance(default);
        Assert.Equal(0, opening.Checkpoint);
        opening.CompleteWork(X2OpeningWork.PointList04);
        Assert.Equal(3, opening.Checkpoint);
        opening.Advance(default);
        opening.CompleteWork(X2OpeningWork.LoadPoint);
        Assert.Equal(0, opening.Mode);
        Assert.Equal(1536, opening.CameraY);
        return opening;
    }

    [Fact]
    public void AnEdgeOnPreloadReturnAppliesAfterCameraPlacement()
    {
        var opening = LoadFirstPoint();
        opening.Advance(Start);
        Assert.Equal(1280, opening.CameraY);
        Assert.Equal(1248, opening.PreviousCameraY);
        Assert.Equal(2, opening.Mode);
        Assert.Equal(0, opening.Phase);
        Assert.Equal(0, opening.Scene);
        Assert.False(opening.TransitionActive);
    }

    private static X2OpeningSequenceControl ReachActiveScene()
    {
        var opening = LoadFirstPoint();
        opening.Advance(default);
        Assert.Equal(1536, opening.TargetY);
        for (int i = 1; i <= 8; i++)
        {
            opening.Advance(default);
            Assert.Equal(1280 + i * 32, opening.CameraY);
            Assert.Equal(1248, opening.PreviousCameraY);
            Assert.Equal(2, opening.Scene);
            Assert.False(opening.TransitionActive);
        }
        opening.Advance(default);
        Assert.Equal(1536, opening.CameraY);
        Assert.Equal(1536, opening.PreviousCameraY);
        Assert.Equal(4, opening.Scene);
        Assert.Equal(0, opening.SceneClock);
        Assert.Equal(1, opening.Brightness);
        Assert.Equal(2, opening.TransitionDelay);
        return opening;
    }

    [Fact]
    public void NaturalCompletionObservesZeroBeforeTheSlotAndStopsAtTheFollowingScene()
    {
        var opening = ReachActiveScene();
        opening.Advance(default, 0x7F);
        Assert.Equal(4, opening.Scene);
        opening.Advance(default, 0x80);
        Assert.Equal(6, opening.Scene);
        Assert.Equal(0, opening.Brightness);
        Assert.Equal(2, opening.TransitionDelay);
        opening.Advance(default);
        Assert.Equal(3, opening.SceneClock);
        Assert.Equal(8, opening.Scene);
        Assert.Equal(1, opening.TransitionDelay);
        Assert.True(opening.NeedsNextScene);
        Assert.Null(opening.Menu);
        Assert.Throws<InvalidOperationException>(() => opening.Advance(default));
    }

    [Fact]
    public void StartWinsOverANaturalSceneChangeEvenOnTheZeroVisit()
    {
        var opening = ReachActiveScene();
        opening.Advance(default, 0xFF);
        opening.Advance(Start);
        Assert.Equal(2, opening.Mode);
        Assert.Equal(0, opening.Scene);
        Assert.False(opening.NeedsNextScene);
        Assert.Equal(2, opening.SceneClock);
        Assert.True(opening.TransitionActive);
        opening.Advance(default);
        Assert.False(opening.TransitionActive);
        Assert.Equal(1, opening.SynchronousDelay);
        Assert.Equal(0x80, opening.Brightness);
    }

    [Fact]
    public void TheSkipPassStillVisitsActorsAndSlotFourThenMenuSetupCancelsTheSlot()
    {
        var opening = ReachActiveScene();
        opening.Advance(default);
        opening.Advance(Start);
        Assert.Equal(2, opening.SceneClock);
        Assert.Equal(2, opening.Mode);
        Assert.Equal(0, opening.Phase);
        Assert.Equal(2, opening.Brightness);
        Assert.Equal(2, opening.TransitionDelay);
        foreach (var (value, delay) in new[] { (1, 2), (1, 1), (0, 2), (0, 1), (0x80, 1) })
        {
            opening.Advance(default);
            Assert.Equal(2, opening.Phase);
            Assert.Equal(value, opening.Brightness);
            Assert.Equal(delay, opening.SynchronousDelay);
            Assert.Equal(0, opening.TransitionDelay);
            Assert.False(opening.TransitionActive);
            Assert.Equal(2, opening.SceneClock);
        }
        opening.Advance(Start);
        Assert.Equal(X2OpeningWork.ResetMenu, opening.PendingWork);
        Assert.Equal(0, opening.Brightness);
        Assert.Equal(3, opening.Checkpoint);
        PrepareMenuActors(opening);
        for (int i = 1; i <= 4; i++)
        {
            opening.Advance(Start);
            Assert.Equal(i, opening.MenuActorVisits);
            Assert.Null(opening.Menu);
            Assert.Equal(0x80, opening.Brightness);
        }
        opening.Advance(Start);
        var menu = Assert.IsType<X2OpeningMenuControl>(opening.Menu);
        Assert.Equal(1, menu.Brightness);
        Assert.Equal(2, menu.TransitionDelay);
        Assert.Equal(0xFF, menu.Countdown);
        Assert.Equal(2, menu.Phase);
        Assert.Throws<InvalidOperationException>(() => opening.Advance(default));
        menu.Advance(Start.Poll(Keys.START).Pressed, new RNG());
        Assert.Equal(0xFE, menu.Countdown);
    }

    private static void PrepareMenuActors(X2OpeningSequenceControl opening)
    {
        opening.CompleteWork(X2OpeningWork.ResetMenu);
        opening.Advance(default);
        opening.CompleteWork(X2OpeningWork.MenuList20);
        opening.Advance(default);
        Assert.Equal(0, opening.Checkpoint);
        Assert.Equal(0, opening.CameraY);
        Assert.Equal(0x80, opening.Brightness);
        for (int prefix = 0; prefix < 2; prefix++)
        {
            opening.Advance(default);
            opening.CompleteWork(X2OpeningWork.MenuList26);
            opening.Advance(default); // $9263 resumes at $9266 and waits again.
            Assert.Equal(X2OpeningWork.None, opening.PendingWork);
            Assert.Equal(0, opening.MenuActorVisits);
            if (prefix == 0)
            {
                opening.Advance(default);
                opening.CompleteWork(X2OpeningWork.MenuList28);
                opening.CompleteWork(X2OpeningWork.MenuDirectStores);
                opening.CompleteWork(X2OpeningWork.MenuList78);
                opening.Advance(default); // $924E resumes at the independent $911F prefix.
            }
        }
    }

    [Fact]
    public void OnlyObjectPassesAdvanceTheByteClock()
    {
        var opening = ReachActiveScene();
        var held = Start.Poll(Keys.START);
        for (int pass = 0; pass < 256; pass++)
            opening.Advance(held);
        Assert.Equal(0, opening.SceneClock);
        Assert.Equal(4, opening.Scene);
        Assert.Equal(15, opening.Brightness);
        Assert.False(opening.TransitionActive);
        opening.Advance(held.Poll(Keys.NONE).Poll(Keys.START));
        Assert.Equal(1, opening.SceneClock);
        Assert.Equal(2, opening.Mode);
    }

    // Check the observed reset boundaries separately from scheduling the work.
    // An extra NMI occurred during each reset while the pass number was held.
    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void CapturedResetPollsAndTaskVisitsHaveDifferentClocks(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        byte[] ram = capture.Ram;
        var opening = new X2OpeningSequenceControl();
        var pad = new X2OpeningPad();
        while (capture.ReadNext())
        {
            if (capture.Frame > 0)
                pad = pad.Poll(capture.Input);
            if (ram[0x38] == 0 && ram[0x39] == 2 && ram[0x3A] == 0 && ram[0xD6] == 0x3C)
                break;
        }

        void ReadField(int passes)
        {
            int before = ram[0x9CB];
            int nmi = ram[0x9CF];
            Assert.True(capture.ReadNext());
            Assert.Equal((before + passes) & 255, ram[0x9CB]);
            Assert.Equal((nmi + 1) & 255, ram[0x9CF]);
            Assert.Equal(0, ram[0x1F63]);
            pad = pad.Poll(capture.Input);
            Assert.Equal(pad.Pressed.HasStart() ? 0x10 : 0, ram[0xAD] & 0x10);
        }

        void CheckVisit()
        {
            opening.Advance(pad);
            Assert.Equal(opening.Mode, ram[0x38]);
            Assert.Equal(opening.Phase, ram[0x39]);
            Assert.Equal(opening.Scene, ram[0x3A]);
            Assert.Equal(opening.Brightness, ram[0xB4]);
        }

        void FinishReset(X2OpeningWork work)
        {
            Assert.Equal(work, opening.PendingWork);
            Assert.Equal(3, ram[0x30]);
            ReadField(0);
            Assert.Equal(2, ram[0x30]);
            Assert.Equal(1, ram[0x31]);
            opening.CompleteWork(work);
        }

        CheckVisit();
        FinishReset(X2OpeningWork.ResetOpening);
        ReadField(1);
        CheckVisit();
        ReadField(1);
        CheckVisit();
        Assert.Equal(1, opening.SynchronousDelay);
        ReadField(1);
        Assert.True(pad.Pressed.HasStart());
        CheckVisit();
        FinishReset(X2OpeningWork.ResetPoint);
        Assert.False(pad.Pressed.HasStart());
        ReadField(1);
        CheckVisit();
        Assert.Equal(X2OpeningWork.PointList20, opening.PendingWork);
    }

    // The first post-load camera sample and first menu actor identify two
    // uninterrupted windows. During each, predict one pass per input and
    // assert the counters independently. Variable load durations stay open.
    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void CapturedApproachSkipAndMenuAdmissionMatchWithoutTimingCorrections(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        byte[] ram = capture.Ram;
        var opening = LoadFirstPoint();
        var pad = new X2OpeningPad();
        int previousPass = -1;
        bool waitingForActors = false;
        while (capture.ReadNext())
        {
            if (capture.Frame > 0)
                pad = pad.Poll(capture.Input);
            if (previousPass < 0)
            {
                if (waitingForActors)
                {
                    if (ram[0x38] != 2 || ram[0x39] != 2 || ram[0xD18] != 1 || ram[0xD22] != 0x6C)
                        continue;
                }
                else if (ram[0x38] != 0 || ram[0x39] != 2 || ram[0x3A] != 2 || ram[0x1FB4] != 3 ||
                    capture.Word(0xD6) - capture.Word(0x1E60) != 256 ||
                    capture.Word(0x1E60) - capture.Word(0x1E7C) != 32)
                    continue;
            }
            else
                Assert.Equal((previousPass + 1) & 255, ram[0x9CB]);

            previousPass = ram[0x9CB];
            Assert.Equal(0, ram[0x1F63]);
            Assert.Equal(pad.Pressed.HasStart() ? 0x10 : 0, ram[0xAD] & 0x10);
            Assert.Equal(0, ram[0x1F36] & 0x80);
            opening.Advance(pad);
            Assert.Equal(opening.Mode, ram[0x38]);
            Assert.Equal(opening.Phase, ram[0x39]);
            Assert.Equal(opening.Scene, ram[0x3A]);
            Assert.Equal(opening.Checkpoint, ram[0x1FB4]);
            Assert.Equal(opening.CameraY, capture.Word(0x1E60));
            Assert.Equal(opening.PreviousCameraY, capture.Word(0x1E7C));
            Assert.Equal(opening.SceneClock, ram[0x9CC]);
            Assert.Equal(opening.Brightness, ram[0xB4]);
            Assert.Equal(opening.TransitionActive ? 2 : 0, ram[0x70]);
            Assert.Equal(opening.TransitionDelay, ram[0x71]);
            if (opening.SynchronousDelay != 0)
                Assert.Equal(opening.SynchronousDelay, ram[0x31]);
            if (opening.PendingWork == X2OpeningWork.ResetMenu)
            {
                Assert.False(waitingForActors);
                PrepareMenuActors(opening);
                waitingForActors = true;
                previousPass = -1;
            }
            if (opening.Menu is { } menu)
            {
                Assert.Equal(menu.Countdown, ram[0x3B]);
                Assert.Equal(0x864D, capture.Word(0x72));
                break;
            }
        }
        Assert.True(waitingForActors);
        Assert.Equal(4, opening.MenuActorVisits);
        Assert.NotNull(opening.Menu);
    }
}
