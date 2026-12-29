using Xunit;
using TextTask = XSharp.Engine.Players.X3CapsuleDialogueTextControl;

namespace XSharp.Tests;

public sealed class X3StoryDialogueTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(0xFF)]
    public void DirectPortraitAssignmentConsumesOneOperandAndYieldsEvenOnAdvance(byte next)
    {
        byte[] script = [0x8A, 0x8B, next, 0x8A, 0x82];
        var task = new TextTask(script);
        Assert.True(task.Advance().RequestFont);
        task.Advance();
        Assert.Equal(1, task.Snapshot.Visible);
        var step = task.Advance(new(AdvanceRequested: true));
        Assert.False(step.Finished);
        Assert.Empty(step.Commands);
        Assert.Equal((3, next, 1), (task.Snapshot.Position, task.Snapshot.Visible, (int)task.Snapshot.WaitRemaining));
        var copy = new TextTask(script);
        copy.Restore(task.Snapshot);
        Assert.Throws<ArgumentException>(() => copy.Restore(task.Snapshot with { Position = 2 }));
        Assert.Equal(task.Advance(), copy.Advance());
        Assert.Equal(task.Snapshot, copy.Snapshot);
        Assert.Equal(unchecked((byte)(next+1)), task.Snapshot.Visible);
        Assert.True(task.Advance().Finished);
        Assert.Equal(0, task.Snapshot.Visible);
        Assert.Throws<InvalidDataException>(() => new TextTask([0x8B]));
        Assert.Throws<InvalidDataException>(() => new TextTask([0x8B, 0x82]));
    }
}
