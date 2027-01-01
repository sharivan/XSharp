using XSharp.Engine.Demos;
using Xunit;
using Phase = XSharp.Engine.Players.X3CapsuleDialogueWindowControl.Phase;

namespace XSharp.Tests;

public sealed class X3CapsuleWindowTaskTests
{
    [Fact]
    public void FontAndBackupBothWaitForTheResourceQueue()
    {
        var task = new X3CapsuleWindowTask(13, new byte[80]);
        byte[] scene = new byte[8192];
        scene[0x1F38] = 1;
        Assert.Equal(default, task.Advance(scene, false));
        Assert.Equal(Phase.WaitForFont, task.State.Phase);
        Assert.Equal(0, scene[0xA4]);
        scene[0x1F38] = 0;
        Assert.True(task.Advance(scene, false).RequestFont);
        Assert.Equal((8, 9), (scene[0xA4], scene[0x504]));
        scene[0x1F38] = 1;
        Assert.Equal(default, task.Advance(scene, false));
        Assert.Equal(Phase.WaitForPaletteBackup, task.State.Phase);
        scene[0x1F38] = 0;
        scene[0xA3] = 2;
        Assert.True(task.Advance(scene, false).BackupPalette);
        Assert.Equal(6, scene[0xA3]);
    }

    [Fact]
    public void HardwareRetainsThePreviousListThroughRepackingAndRelease()
    {
        var task = new X3CapsuleWindowTask(13, Enumerable.Repeat((byte)43, 80).ToArray());
        task.Advance(new byte[8192], false);
        task.Advance(new byte[8192], false);
        byte[] scene = new byte[8192];
        Assert.True(task.Advance(scene, false).InitializeWindow);
        Assert.Equal((1, 0, 1, 11), (scene[0xA1], scene[0xC4], scene[0x8D1], scene[0x8DB]));
        Assert.Equal((80, 0, 0, 127, 17), (scene[0x952], scene[0x954], scene[0x955], scene[0x956], scene[0x958]));
        for (int i = 1; i <= 88; i++)
        {
            var previous = scene[0x952..0x9A2];
            scene = new byte[8192];
            Assert.False(task.Advance(scene, false).BeginText);
            Assert.Equal(0xC0, scene[0xC4]);
            Assert.Equal(previous, scene[0x902..0x952]);
            Assert.Equal(i < 17 ? 11 : 9, scene[0x8DB]);
            Assert.Equal(43, scene[0x9A1]);
        }
        scene = new byte[8192];
        Assert.True(task.Advance(scene, false).BeginText);
        Assert.Equal((1, 0x24, 0xE6, 13), (scene[0x60], scene[0x62], scene[0x63], scene[0x1F46]));
        task.Advance(new byte[8192], true);
        Assert.Equal(Phase.WaitForText, task.State.Phase);
        task.Advance(new byte[8192], false);
        Assert.Equal(Phase.Closing, task.State.Phase);
        for (int i = 0; i < 48; i++) task.Advance(new byte[8192], false);
        Assert.Equal((40, 0), (task.State.HalfWidth, task.State.HalfHeight));
        scene = new byte[8192];
        scene[0x1F38] = 1;
        Assert.False(task.Advance(scene, false).ClearMask);
        scene = new byte[8192];
        Assert.True(task.Advance(scene, false).ClearMask);
        Assert.Equal((0xC0, 0, 4), (scene[0xC4], scene[0x8D1], scene[0xA3]));
        scene = new byte[8192];
        Assert.True(task.Advance(scene, false).Remove);
        Assert.Equal((0, 1), (scene[0xC4], scene[0xA1]));
        Assert.Throws<InvalidOperationException>(() => task.Advance(scene, false));
    }

    [Fact]
    public void IncompleteScenesAndConflictingOwnersCannotAdvanceTheWindow()
    {
        Assert.Throws<ArgumentException>(() => new X3CapsuleWindowTask(128, new byte[80]));
        Assert.Throws<ArgumentException>(() => new X3CapsuleWindowTask(1, new byte[79]));
        var task = new X3CapsuleWindowTask(1, new byte[80]);
        Assert.Throws<ArgumentException>(() => task.Advance(new byte[8191], false));
        Assert.Throws<NotSupportedException>(() => task.Advance(new byte[8192], true));
        foreach (int offset in new[] { 0xC4, 0x8D1, 0x8D8, 0x60, 0xA4 })
        {
            byte[] scene = new byte[8192];
            scene[offset] = 1;
            Assert.Throws<NotSupportedException>(() => task.Advance(scene, false));
            Assert.Equal(Phase.WaitForFont, task.State.Phase);
        }
    }
}
