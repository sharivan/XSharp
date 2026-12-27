using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;
using static XSharp.Gameplay.X2.X2SpriteCommandBoundary;

namespace XSharp.Tests;

public sealed class X2SpriteCommandWorkPlannerTests
{
    [Fact]
    public void NormalCostIncludesLifeBarRemaindersPlayerVisibilityAndQueuedActors()
    {
        static int Work(byte life, bool visible, int actors = 0) =>
            X2SpriteCommandWorkPlanner.PrepareNormal(1, 5, 1, 5, life, 18, visible, actors);

        Assert.Equal(14378, Work(18, true));
        Assert.Equal(Work(18, true), Work(20, true));
        Assert.Equal(13948, Work(16, true));
        Assert.Equal(12176, Work(8, false));
        Assert.Equal(Work(8, false) + 1756, Work(8, true));
        Assert.Equal(Work(8, false) + 1996, Work(8, false, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Work(18, false, 193));
        Assert.Throws<NotSupportedException>(() => Work(0, true));
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandWorkPlanner.PrepareNormal(31, 5, 32, 5, 18, 18, true, 0));
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandWorkPlanner.PrepareNormal(31, 5, 31, 6, 18, 18, true, 0));
    }

    [Fact]
    public void EachPollNeedsAStatusAndCanWaitIndefinitelyWithoutADeviceResult()
    {
        foreach (var read in new[] { IdleRead, PageRead, CommandRead })
        {
            Assert.Throws<ArgumentException>(() => X2SpriteCommandWorkPlanner.Advance(read));
            Assert.Equal(new X2SpriteCommandStep(read, 78), X2SpriteCommandWorkPlanner.Advance(read, 0xC0));
            Assert.NotEqual(read, X2SpriteCommandWorkPlanner.Advance(read, 0xBF).Next);
        }
        Assert.Throws<ArgumentException>(() => X2SpriteCommandWorkPlanner.Advance(Entry, 0));
        Assert.Throws<InvalidOperationException>(() => X2SpriteCommandWorkPlanner.Advance(Complete));
    }

    [Theory]
    [InlineData(4641952254L, 1154, 91, true, 2, 4641971190L, 4641971586L, 18, 4641973078L, 50, 4641977206L, 4641978550L)]
    [InlineData(4767381882L, 774, 87, false, 0, 4767396706L, 4767397102L, 6, 4767397618L, 33, 4767400380L, 4767401724L)]
    public void NativeReadResultsReproduceTheCpuIntervalFromMainReturnToTheSlotOneTest(
        long start, int horizontal, int line, bool odd, int queued, long entry,
        long page, int pageReads, long command, int commandReads, long returned, long slotOne)
    {
        // Poll results come from the independent instruction trace for this
        // CPU-only test. The planner makes no prediction of device readiness.
        var clock = new SnesNtscCpuClock(start, horizontal, line, odd);
        int preparation = X2SpriteCommandWorkPlanner.PrepareNormal(5261, 280, 5264, 280, 18, 18, true, queued);
        clock.AdvanceCpuWork(preparation);
        Assert.Equal(entry, clock.MasterCycles);

        var state = Entry;
        void Step(byte? status = null)
        {
            var step = X2SpriteCommandWorkPlanner.Advance(state, status);
            state = step.Next;
            clock.AdvanceCpuWork(step.IntrinsicMasterCycles);
        }
        void Poll(int reads)
        {
            Step();
            for (int i = 1; i < reads; i++) Step(0x40);
            Step(0);
        }

        Poll(1);
        Assert.Equal(InterruptsMasked, state);
        Step();
        Assert.Equal(PageSelected, state);
        Assert.Equal(page, clock.MasterCycles);
        Poll(pageReads);
        Assert.Equal(CommandStarted, state);
        Assert.Equal(command, clock.MasterCycles);
        Poll(commandReads);
        Assert.Equal(InterruptsRestored, state);
        Step();
        Assert.Equal(Complete, state);
        Assert.Equal(returned, clock.MasterCycles);
        clock.AdvanceCpuWork(X2SpriteCommandWorkPlanner.ReturnToSlotOneMasterCycles);
        Assert.Equal(slotOne, clock.MasterCycles);
    }
}
