using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X2InputStepAuditTests
{
    private static byte[] Frame(byte counter, byte signal = 0, byte task = 0, byte job = 0)
    {
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        memory[0x09CC] = counter;
        memory[0x09CE] = signal;
        memory[0x00F5] = task;
        memory[0x0098] = job;
        return memory;
    }

    // Counter, pending signal and graphics task observations from the original
    // Stag and Gap captures. Neither hold was marked as a lagged joypad poll.
    [Theory]
    [InlineData(216, 0xE5, 0xFF, 0, 0x3D)]
    [InlineData(2185, 0x66, 0, 1, 0x19)]
    public void NativeHoldAndExtraEngineUpdateHaveDistinctEvidence(int frame, byte counter, byte signal, byte task, byte job)
    {
        var audit = new X2InputStepAudit(frame - 1);
        var before = Frame(counter, signal, task, job);
        var after = Frame(counter, job: job);
        audit.Observe(frame, 0, 420, 421, before, after);
        Assert.Equal(frame, audit.FirstDifference);
        Assert.Equal(1, audit.InputRows);
        Assert.Equal(1, audit.EngineUpdates);
        Assert.Equal(0, audit.NativeUpdates);
        var step = Assert.Single(audit.NonUnitSteps);
        Assert.Equal(frame - 1, step.InputRow);
        Assert.Equal(0, step.JoypadLag);
        Assert.Equal(0, step.NativeUpdates);
        Assert.Equal(1, step.EngineUpdates);
        Assert.Equal(signal, step.Before.PendingSignal);
        Assert.Equal(task, step.Before.GraphicsTaskPending);
        Assert.Equal(job, step.After.GraphicsJob);
        Assert.Equal(0, step.After.PendingSignal);
        Assert.Equal(0, step.After.GraphicsTaskPending);
        Assert.Empty(step.ChangedNativeSlots);
    }

    [Fact]
    public void NeitherCounterWrapNorJoypadLagImpliesAMissingUpdate()
    {
        var audit = new X2InputStepAudit(0);
        audit.Observe(1, 1, 99, 100, Frame(255), Frame(0));
        Assert.Null(audit.FirstDifference);
        Assert.Empty(audit.NonUnitSteps);
        audit.Observe(2, 0, 100, 100, Frame(0), Frame(1));
        Assert.Equal(2, audit.FirstDifference);
        Assert.Equal(2, audit.InputRows);
        Assert.Equal(2, audit.NativeUpdates);
        Assert.Equal(1, audit.EngineUpdates);
        Assert.Equal(1, Assert.Single(audit.NonUnitSteps).InputRow);
    }

    [Fact]
    public void MatchingHeldCountersCanStillChangeThePlayerAndInvisibleActors()
    {
        var audit = new X2InputStepAudit(0);
        var before = Frame(5, 255);
        var after = Frame(5);
        before[0x09FF] = 0x92;
        after[0x09FF] = 0x12;
        before[0x1A18] = after[0x1A18] = 1;
        after[0x1A18 + 19] = 2;
        after[0x1A38 + 19] = 4; // Both slots inactive at this address.
        before[0x1E08] = 1; // Last logical controller retires.
        audit.Observe(1, 0, 45, 45, before, after);
        Assert.Null(audit.FirstDifference);
        var step = Assert.Single(audit.NonUnitSteps);
        Assert.Equal(0x92, step.Before.PlayerHealthByte);
        Assert.Equal(0x12, step.After.PlayerHealthByte);
        Assert.Equal(new[] { 0x09D8, 0x1A18, 0x1E08 }, step.ChangedNativeSlots);
    }

    [Fact]
    public void MissingOrRepeatedRowsAndMalformedStepsAreRejectedWithoutAdvancingTheAudit()
    {
        var audit = new X2InputStepAudit(0);
        Assert.Throws<ArgumentOutOfRangeException>(() => audit.Observe(0, 0, 2, 3, Frame(0), Frame(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => audit.Observe(2, 0, 2, 3, Frame(0), Frame(1)));
        Assert.Throws<ArgumentException>(() => audit.Observe(1, 0, 2, 3, Frame(0), new byte[15]));
        Assert.Throws<ArgumentException>(() => audit.Observe(1, 0, 2, 3, Frame(0), Frame(2)));
        Assert.Throws<ArgumentException>(() => audit.Observe(1, 0, 2, 4, Frame(0), Frame(1)));
        Assert.Equal(0, audit.InputRows);
        audit.Observe(1, 0, 2, 3, Frame(0), Frame(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => audit.Observe(1, 0, 3, 4, Frame(1), Frame(2)));
        Assert.Throws<ArgumentException>(() => audit.Observe(2, 0, 5, 6, Frame(1), Frame(2)));
        Assert.Throws<ArgumentException>(() => audit.Observe(2, 0, 3, 4, Frame(2), Frame(3)));
        Assert.Equal(1, audit.InputRows);
    }
}
