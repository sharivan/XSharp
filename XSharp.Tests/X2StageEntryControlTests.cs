using XSharp.Engine.Demos;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StageEntryControlTests
{
    internal static X2SelectedStage Select(byte[]? data = null) =>
        X2SelectedStageTests.Select(data ?? X2SelectedStageTests.Progress())
            .PrepareStage(X2SelectedStageTests.LevelDirectory());

    [Fact]
    public void EightCameraScansIncludeTheExactTargetBeforeThePlayerPointIsInstalled()
    {
        var control = new X2StageEntryControl(Select());
        Assert.Equal(16, control.CameraY);
        Assert.Equal(0xFFF0, control.PreviousY);
        Assert.Null(control.PlayerPoint);
        Assert.False(control.SpawnRequested);
        for (int i = 1; i <= 8; i++)
        {
            control.Advance();
            Assert.Equal(16 + 32 * i, control.CameraY);
            Assert.Equal(0xFFF0, control.PreviousY);
            Assert.Equal(10, control.Scan.Length);
            Assert.Equal(new CameraEventBand(0xFFE0, (ushort) (256 + 32 * i), 32), control.Scan[0]);
            Assert.Equal(new CameraEventBand(256, (ushort) (256 + 32 * i), 32), control.Scan[^1]);
            Assert.Equal(i == 4, control.Scan[5].Contains(128, 384));
            if (i < 4)
                Assert.True(control.PaletteSelectors.IsEmpty);
            else
                Assert.True(control.PaletteSelectors.SequenceEqual<byte>([0x1B, 0x0D]));
            Assert.Null(control.PlayerPoint);
            Assert.Null(control.PendingCommand);
            Assert.Equal(0, control.Submode);
            Assert.Equal(1, control.Phase);
        }

        control.Advance();
        Assert.True(control.Scan.IsEmpty);
        Assert.Equal(272, control.CameraY);
        Assert.Equal(272, control.PreviousY);
        Assert.Equal(new X2StagePlayerPoint(128, 272, 18, 0x40), control.PlayerPoint);
        Assert.Equal(2, control.Submode);
        Assert.Equal(0, control.Phase);
        Assert.Equal((byte) 0x13, control.PendingCommand);
        Assert.Throws<InvalidOperationException>(() => control.Advance());
        Assert.Throws<InvalidOperationException>(() => control.CompleteCommand(0x12));
        Assert.Equal((byte) 0x13, control.PendingCommand);
        Assert.False(control.Ready.HasReady);
        Assert.Equal(0, control.Brightness);
    }

    [Fact]
    public void AllocationDelayScriptReleaseAndSpawnRequestAreDifferentAdmissions()
    {
        var control = new X2StageEntryControl(Select());
        Assert.Throws<InvalidOperationException>(() => control.CompleteCommand(0x13));
        for (int i = 0; i < 9; i++)
            control.Advance();
        control.CompleteCommand(0x13);
        Assert.Null(control.PendingCommand);
        Assert.False(control.Ready.HasReady);
        Assert.Throws<InvalidOperationException>(() => control.CompleteCommand(0x13));
        control.Advance();
        Assert.Equal(1, control.Phase);
        Assert.Equal(164, control.Ready.Remaining);
        Assert.False(control.Ready.Enabled);
        Assert.Equal(1, control.Brightness);
        Assert.Equal(0, control.Ready.Script);
        Assert.Equal(18, control.Health);
        for (int i = 1; i < 164; i++)
        {
            control.Advance();
            Assert.False(control.SpawnRequested);
            Assert.Equal(164 - i, control.Ready.Remaining);
            Assert.Equal(System.Math.Max(0, 33 - i), control.Ready.DisplayDelay);
            Assert.Equal(i >= 34, control.Ready.Enabled);
            Assert.Equal(System.Math.Min(15, 1 + i / 2), control.Brightness);
            if (i == 1)
                Assert.Equal((0xC7D1, 2, 0), (control.Ready.Script, control.Ready.Ticks, control.Ready.Image));
        }
        Assert.Equal((0xC81C, 8, 12), (control.Ready.Script, control.Ready.Ticks, control.Ready.Image));
        control.Advance();
        Assert.True(control.SpawnRequested);
        Assert.Equal(4, control.Submode);
        Assert.Equal(0, control.Phase);
        Assert.Equal(15, control.Brightness);
        Assert.False(control.Ready.HasReady);
        Assert.Throws<InvalidOperationException>(() => control.Advance());
        Assert.Throws<InvalidOperationException>(() => control.Ready.AdvanceReady());
        Assert.Throws<InvalidOperationException>(() => new X2StageOpening(165).AdvanceReady());
    }

    [Theory]
    [InlineData(0x1FB2, 1)]
    [InlineData(0x1FB5, 1)]
    [InlineData(0x1FAE, 4)]
    [InlineData(0x1FD2, 0)]
    [InlineData(0x1FC7, 0x40)]
    public void AlternateOrPreviouslyLoadedRoutesRequireTheirOwnEntryService(int address, byte value)
    {
        var bytes = X2SelectedStageTests.Progress();
        bytes[address - X2StageProgress.Address] = value;
        Assert.Throws<NotSupportedException>(() => new X2StageEntryControl(Select(bytes)));
    }

    [Fact]
    public void AMatchingStageNumberAloneCannotInventCheckpointMetadata()
    {
        var level = X2SelectedStageTests.Level();
        var selected = X2SelectedStageTests.Select(X2SelectedStageTests.Progress()).PrepareStage(level);
        Assert.Throws<NotSupportedException>(() => new X2StageEntryControl(selected));
    }
}
