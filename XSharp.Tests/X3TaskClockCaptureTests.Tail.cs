using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record TailInput(int Other, X3PlayerTailClock Entry, X3PlayerTailResult After);

    private static int TailWork(TailInput? input, int before, int? nested = null)
    {
        if (input == null) return nested ?? before;
        Assert.InRange(input.Other, 0, before);
        int total = (nested ?? input.Other) + input.Entry.BeforePose() + input.Entry.Return(out var after);
        Assert.Equal(input.After, after);
        Assert.Equal(before, total);
        return total;
    }

    [Fact]
    public void PlayerTailChecksInhibitBeforeTheThreeDisplacementExits()
    {
        for (int action = 0; action <= byte.MaxValue; action++)
        {
            var entry = new X3PlayerTailClock { Action = (byte)action };
            int prefix = action switch { 0x6E => 728, 0x70 => 760, 0x72 => 792, _ => 2074 };
            Assert.Equal(prefix, entry.BeforePose());
            Assert.Equal(666, (entry with { Inhibit = 1 }).BeforePose());
        }
    }

    [Theory]
    [InlineData(0x0A)] // Updated pose, as on 733.
    [InlineData(0x8A)] // The matching saved pose bypasses the transfer.
    public void PlayerTailMasksTheSavedPoseAndExcludesTheDisplayWork(byte pose)
    {
        var entry = new X3PlayerTailClock(4, 0, 5, 0xF3, 0xAC, 0x40, 8, pose, 0x45);
        var after = new X3PlayerTailResult(0x4B, 0xA4, 10, 0x45, 5, 0, 0, 0, 0);
        Assert.Equal(470, entry.Return(out var saved));
        Assert.Equal(after, saved);
        Assert.Equal(8054, TailWork(new(5510, entry, after), 8054));
        Assert.Equal(8054, TailWork(null, 8054));
    }
}
