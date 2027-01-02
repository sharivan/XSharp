using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Menus;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RematchPauseRoomsTests
{
    // $00:98F6 visits from the short reload, including the first stationary
    // player dispatch. The graphics slot and the spin clock affect Snail's
    // first gain. Its admission still occurs on the first visit.
    [Theory]
    [InlineData(2, 0, 100)]
    [InlineData(3, 0, 198)]
    [InlineData(4, 0, 248)]
    [InlineData(5, 64, 237)]
    [InlineData(6, 0, 142)]
    [InlineData(7, 0, -1)]
    [InlineData(8, 32, 418)]
    [InlineData(9, 0, 115)]
    public void StartPreservesTheFirstVisitAndTheLiveMeter(ushort room, int admission, int firstGain)
    {
        foreach (bool limited in new[] { true, false })
        {
            using var stage = new PackagedStage(limited, nativeCameraBounds: true);
            var game = stage.Game;
            stage.LoadX2(12, 1, levelTest: true);
            for (int i = 0; i < 330; i++) stage.Tick();
            Assert.True(game.TryReloadRoom(room));
            int gain = firstGain;
            for (int visit = 0; visit < 800; visit++)
            {
                if (gain < 0 && game.Boss is CrystalSnail { Control: { State: CrystalSnailControl.Phase.Fill, Timer: 1, Health: 0 } })
                    gain = visit;
                bool edge = visit == 0 || visit == admission || visit == gain || gain > 0 && visit == gain + 64;
                long before = game.FrameCounter;
                stage.Tick(edge ? Keys.START : Keys.NONE);
                Assert.Equal(before + 1, game.FrameCounter);
                Assert.Equal(edge, game.Paused);
                var actor = game.Boss as X2Maverick;
                bool released = gain > 0 && visit == gain + 64;
                bool locked = visit >= admission && !released;
                // Stag owns its encounter while still waiting for X to stand.
                Assert.True(locked == game.Player.InputLocked && (!locked || game.BossIntroducing),
                    $"Room {room}, visit {visit}, expected lock {locked}.");
                int expected = gain < 0 || visit < gain ? 0 : System.Math.Min(32, 1 + (visit - gain) / 2);
                Assert.Equal(expected, actor?.Health ?? 0);
                if (locked || released)
                    Assert.Equal(room, Assert.IsAssignableFrom<X2Maverick>(actor).RematchCheckpoint);
                if (edge)
                {
                    Resume(stage, actor);
                    ++visit; // closing returns directly to the next gameplay visit
                    Assert.Equal(locked, game.Player.InputLocked);
                    if (locked || released) Assert.Equal(locked, game.BossIntroducing);
                }
                if (released)
                {
                    Assert.True(game.BossBattle);
                    break;
                }
                Assert.True(visit < 799, $"No release for room {room}.");
            }
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OstrichReadsBothLaterProjectionsAfterTheirOwnActorPasses(bool limited)
    {
        using var stage = new PackagedStage(limited, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 330; i++) stage.Tick();
        Assert.True(game.TryReloadRoom(8));
        for (int visit = 0; visit <= 207; visit++)
        {
            stage.Tick();
            if (visit < 32)
            {
                Assert.False(game.Player.InputLocked);
                continue;
            }
            var actor = Assert.IsType<OverdriveOstrich>(game.Boss);
            Assert.True(game.Player.InputLocked);
            var run = actor.Runner;
            if (visit >= 34 && actor.Visible)
            {
                Assert.True(((IX2OstrichArena)actor).InterleaveMaps);
                Assert.Equal(visit < 205 ? -2 : 0, actor.ObjectPlane);
            }
            if (visit == 32) Assert.Equal(OverdriveOstrichControl.State.AwaitRoom, actor.Control.Mode);
            if (visit == 33) Assert.Equal(OverdriveRunnerControl.Phase.Run, run.Mode);
            if (visit == 34) Assert.Equal(1546, actor.Origin.X.Floor());
            if (visit is >= 122 and <= 124)
            {
                Assert.Equal(OverdriveRunnerControl.Phase.Anticipation, run.Mode);
                Assert.True(run.TrailVisible && !run.Visible && actor.Visible);
                Assert.Equal(1722, actor.Origin.X.Floor());
                Assert.Equal(visit == 122 ? 1722 : 1714, run.Origin.X.Floor());
            }
            if (visit == 125)
            {
                Assert.True(!run.TrailVisible && run.Visible && actor.Visible);
                Assert.Equal(1714, actor.Origin.X.Floor());
            }
            if (visit == 205)
            {
                Assert.Equal(OverdriveRunnerControl.Phase.Finished, run.Mode);
                Assert.Equal(OverdriveOstrichControl.State.Approach, actor.Control.Mode);
            }
            if (visit == 206) Assert.Equal(OverdriveOstrichControl.State.Fall, actor.Control.Mode);
            if (visit <= 34 || visit >= 205)
                Assert.Equal(visit is 34 or 207, actor.Visible);
        }
    }

    private sealed class GraphicsSlot : IX2ObjectGraphicsTask
    {
        public bool Busy { get; set; }
        public void Request(int stage, int loadSet) { }
        public bool IsActive(int stage) => stage == 12 && Busy;
    }

    [Fact]
    public void SnailWaitsForSlotOneAndUsesTheLiveClockForHisSpin()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var game = stage.Game;
        stage.LoadX2(12, 1, levelTest: true);
        for (int i = 0; i < 455; i++) stage.Tick();
        Assert.True(game.TryReloadRoom(7));
        var graphics = new GraphicsSlot();
        game.X2ObjectGraphicsTask = graphics;
        for (int visit = 0; visit <= 706; visit++)
        {
            // Separate scheduler control. The first actor sees $09CC=$C8.
            // $0040 is still busy when $F5 first clears, until visit 43.
            graphics.Busy = visit < 43;
            stage.Tick();
            Assert.Equal((200 + visit) & 255, game.FrameCounter & 255);
            var actor = Assert.IsType<CrystalSnail>(game.Boss);
            if (visit < 43) Assert.Equal(CrystalSnailControl.Phase.WaitForRoom, actor.Control.State);
            if (visit == 43) Assert.Equal(CrystalSnailControl.Phase.Prepare, actor.Control.State);
            if (visit == 44) Assert.Equal(CrystalSnailControl.Phase.Drop, actor.Control.State);
            if (visit == 320) Assert.Equal(CrystalSnailControl.Phase.Align, actor.Control.State);
            if (visit == 385) Assert.Equal(CrystalSnailControl.Phase.Bounce, actor.Control.State);
            Assert.Equal(visit < 706, game.Player.InputLocked);
            Assert.Equal(visit < 642 ? 0 : System.Math.Min(32, 1 + (visit - 642) / 2), actor.Control.Health);
        }
    }

    private static void Resume(PackagedStage stage, X2Maverick actor)
    {
        var game = stage.Game;
        var player = game.Player;
        Assert.Equal(NativePauseMenuPhase.Opening, game.NativePausePhase);
        Assert.True(player.Keys.HasFlag(Keys.START));
        Assert.False(player.LastKeys.HasFlag(Keys.START));
        var frame = game.FrameCounter;
        var motion = (player.Origin, player.Velocity, game.Camera.LeftTop, game.RNG.Value);
        var boss = (actor?.Origin, actor?.Velocity, actor?.Health);
        long? logic = actor == null ? null : ILogicClockSource.GetTick(actor);
        void Frozen()
        {
            Assert.Equal(frame, game.FrameCounter);
            Assert.Equal(motion, (player.Origin, player.Velocity, game.Camera.LeftTop, game.RNG.Value));
            Assert.Equal(boss, (actor?.Origin, actor?.Velocity, actor?.Health));
            if (actor != null) Assert.Equal(logic, ILogicClockSource.GetTick(actor));
        }

        for (int i = 0; i < NativePauseMenuTiming.X2.ActiveAt; i++)
        {
            stage.Tick();
            Frozen();
        }
        Assert.Equal(NativePauseMenuPhase.Active, game.NativePausePhase);
        stage.Tick();
        stage.Tick(Keys.START);
        Assert.Equal(NativePauseMenuPhase.Closing, game.NativePausePhase);
        for (int i = 0; i < 100 && game.Paused; i++)
        {
            Frozen();
            stage.Tick();
        }
        Assert.False(game.Paused);
        Assert.Equal(frame + 1, game.FrameCounter);
        if (actor != null) Assert.Same(actor, game.Boss);
    }
}
