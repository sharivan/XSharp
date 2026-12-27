using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2StageSelectControlTests
{
    private static void CompleteServices(X2StageSelectControl control)
    {
        for (int i = 0; i < 10 && control.PendingWork is { } work; i++)
            control.CompleteWork(work);
        Assert.Null(control.PendingWork);
    }

    private static X2StageSelectControl Open(X2StageSelectRoute route)
    {
        var control = new X2StageSelectControl(route);
        CompleteServices(control);
        for (int i = 0; i < 512 && control.Phase != 10; i++)
            control.Advance(Keys.SHOT | Keys.LEFT);
        Assert.Equal(10, control.Phase);
        Assert.Equal(0xFF, control.PreviousCursor);
        Assert.Equal(15, control.Brightness);
        return control;
    }

    private static void Exit(X2StageSelectControl control)
    {
        Assert.Equal(12, control.Phase);
        for (int i = 0; i < 47; i++)
        {
            Assert.Equal(0, control.Mode);
            control.Advance(Keys.RIGHT | Keys.SHOT);
        }
        Assert.Equal(2, control.Mode);
        Assert.Equal(0, control.Submode);
        Assert.Equal(0, control.Brightness);
        control.Advance(Keys.START);
    }

    private static X2StageHandoff Finish(X2StageSelectControl control)
    {
        Assert.Equal(4, control.Submode);
        Assert.Null(control.Handoff);
        control.Advance(Keys.NONE);
        Service(control, X2StageService.Palette, 0x12);
        Service(control, X2StageService.DisplayList, 0x20);
        Assert.Null(control.Handoff);
        Service(control, X2StageService.DisplayList, 2 * control.Stage + 4);
        Assert.Equal(4, control.Mode);
        Assert.Equal(0, control.Submode);
        Assert.Throws<InvalidOperationException>(() => control.Advance(Keys.START));
        return Assert.IsType<X2StageHandoff>(control.Handoff);
    }

    private static void Service(X2StageSelectControl control, X2StageService kind, int argument)
    {
        var work = new X2StageWork(kind, (byte) argument);
        Assert.Equal(work, Assert.IsType<X2StageWork>(control.PendingWork));
        control.CompleteWork(work);
    }

    [Fact]
    public void OnlyTheOpenGateRequestsTheSelectorAndWorkMustCompleteInOrder()
    {
        var control = new X2StageSelectControl(new(0x40, 0x12, 0x21));
        Assert.Equal(1, control.Submode);
        Assert.Throws<InvalidOperationException>(() => control.Advance(Keys.START));
        Assert.Throws<InvalidOperationException>(() =>
            control.CompleteWork(new(X2StageService.DisplayList, 0x72)));
        foreach (int request in new[] { 0x2E, 0x72, 0x40, 0x20, 0x44, 0x42, 0x7A, 0x80 })
            Service(control, X2StageService.DisplayList, request);
        Assert.Equal(2, control.WeaponCount);
        Assert.Equal(0x12, control.Cursor);
        Service(control, X2StageService.SetupCommand, 0x1D);
        Assert.Equal(2, control.Phase);
        Assert.Throws<InvalidOperationException>(() =>
            control.CompleteWork(new(X2StageService.SetupCommand, 0x1D)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2StageSelectControl(new(1, 0x52)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2StageSelectControl(new(1, 1)));

        control = new(new(0, 0x12, PreviousStage: 7));
        Assert.Null(control.PendingWork);
        Assert.Equal(2, control.Mode);
        Assert.Equal(0, control.Stage);
        control.Advance(Keys.SHOT | Keys.RIGHT);
        Assert.True(control.BypassPresentation);
        Assert.Equal(0, Finish(control).Stage);
    }

    [Theory]
    [InlineData(0x00, Keys.LEFT, 0x24)]
    [InlineData(0x24, Keys.RIGHT, 0x00)]
    [InlineData(0x2D, Keys.LEFT, 0x51)]
    [InlineData(0x51, Keys.RIGHT, 0x2D)]
    [InlineData(0x2D, Keys.UP, 0)]
    [InlineData(0, Keys.UP | Keys.RIGHT, 0x2D)]
    [InlineData(0, Keys.DOWN | Keys.LEFT, 0x2D)]
    [InlineData(0, Keys.LEFT | Keys.RIGHT, 0x24)]
    [InlineData(0x36, Keys.RIGHT, 0x48)]
    [InlineData(0x48, Keys.LEFT, 0x36)]
    [InlineData(0x12, Keys.DOWN, 0x48)]
    [InlineData(0x12, Keys.UP, 0x48)]
    [InlineData(0x24, Keys.SELECT | Keys.DASH | Keys.WEAPON | Keys.LWS | Keys.RWS, 0x24)]
    public void EdgePriorityAndWrappingUseThePreviousAcceptedOffset(byte start, Keys input, int expected)
    {
        var control = Open(new(1, start, 0x7F));
        control.Advance(Keys.NONE);
        control.Advance(input);
        Assert.Equal(expected, control.Cursor);
        Assert.Equal(expected, control.PreviousCursor);
        Assert.Equal(start, control.SavedCursor);
        Assert.Equal(10, control.Phase);
    }

    [Fact]
    public void HeldDirectionDuringSetupDoesNotRepeatAndMarkerFollowsThePreviousSelection()
    {
        var control = new X2StageSelectControl(new(1));
        CompleteServices(control);
        var pad = new X2OpeningPad();
        for (int i = 0; i < 100 && control.Phase != 10; i++)
        {
            pad = pad.Poll(Keys.LEFT);
            control.Advance(pad.Pressed);
        }
        Assert.Equal(10, control.Phase);
        pad = pad.Poll(Keys.LEFT);
        control.Advance(pad.Pressed);
        Assert.Equal(0, control.Cursor);
        Assert.Equal(0, control.Map.Grid.X);
        control.Advance(Keys.NONE);
        Assert.Equal(32, control.Map.Grid.X);
        Assert.Equal(0, control.Map.Marker.X);
        pad = pad.Poll(Keys.NONE).Poll(Keys.LEFT);
        control.Advance(pad.Pressed);
        Assert.Equal(0x24, control.Cursor);
        Assert.Equal(32, control.Map.Grid.X);
        Assert.Equal(152, control.Map.Marker.X);
        control.Advance(pad.Poll(Keys.LEFT).Pressed);
        Assert.Equal(0x24, control.Cursor);
        Assert.Equal(224, control.Map.Grid.X);
        Assert.Equal(131, control.Map.Marker.X);
    }

    [Theory]
    [InlineData(Keys.SHOT)]
    [InlineData(Keys.JUMP)]
    [InlineData(Keys.START)]
    public void ConfirmationWinsOverDirectionsAndTheUpperMiddleOnlyToggles(Keys button)
    {
        var control = Open(new(1, 0x12, PreviousStage: 6));
        control.Advance(button | Keys.DOWN);
        Assert.Equal(0xFF, control.Toggle);
        Assert.Equal(10, control.Phase);
        Assert.Equal(6, control.Stage);
        Assert.Equal(0xFF, control.PreviousCursor);
        control.Advance(button);
        Assert.Equal(0, control.Toggle);
        control.Advance(Keys.RIGHT);
        control.Advance(button | Keys.LEFT);
        Assert.Equal(4, control.Stage);
        Assert.Equal(0x1B, control.SavedCursor);
        Assert.Equal(12, control.Phase);
    }

    [Theory]
    [InlineData(0, 9)]
    [InlineData(1, 10)]
    [InlineData(2, 11)]
    [InlineData(3, 12)]
    [InlineData(4, 5)]
    [InlineData(255, 5)]
    public void CompleteInventoryStartsInTheLowerMiddleAndFirstVisitMayConfirm(byte variant, int expected)
    {
        var control = Open(new(1, 0, 0xFF, variant, 0x80));
        Assert.Equal(0x3F, control.Cursor);
        control.Advance(Keys.JUMP);
        Assert.Equal(0xFF, control.Map.Latch);
        Assert.Equal(expected, control.Stage);
        Exit(control);
        Assert.True(control.BypassPresentation);
        var result = Finish(control);
        Assert.Equal(expected, result.Stage);
        Assert.Equal(3, result.Checkpoint);
        Assert.Equal(0x3F, result.SavedCursor);
        Assert.Equal(2 * expected + 4, result.Request);
    }

    [Fact]
    public void MovementClearsTheLatchAndTheFirstConfirmationOnlyForcesAnEndpoint()
    {
        var control = Open(new(1, 0x24, 0xFF));
        control.Advance(Keys.NONE);
        Assert.Equal(0, control.Map.Latch);
        Assert.Equal(0x200, control.Map.Position);
        Assert.Equal(0, control.Map.Shadow);
        control.Advance(Keys.NONE);
        control.Advance(Keys.NONE);
        Assert.Equal(0x1FE, control.Map.Position);
        control.Advance(Keys.START);
        Assert.Equal(0x1FC, control.Map.Position);
        Assert.Equal(0xFF, control.Map.Latch);
        Assert.False(control.Map.Moving);
        Assert.Equal(10, control.Phase);
        Assert.Equal(0x24, control.SavedCursor);
        control.Advance(Keys.RIGHT);
        Assert.Equal(0x100, control.Map.Position);
        Assert.Equal(4, control.Map.Band);
        Assert.Equal(0, control.Map.Latch);
        control.Advance(Keys.NONE);
        Assert.Equal(6, control.Map.Phase);
        Assert.True(control.Map.Moving);
        control.Advance(Keys.JUMP);
        Assert.Equal(0x102, control.Map.Position);
        Assert.Equal(1, control.Map.Latch);
        Assert.Equal(10, control.Phase);
        control.Advance(Keys.JUMP);
        Assert.Equal(0x200, control.Map.Position);
        Assert.Equal(8, control.Stage);
        Assert.Equal(12, control.Phase);
    }

    [Fact]
    public void NaturalArrivalAcceptsAConfirmationOnlyAfterTheEndpointCheck()
    {
        var control = Open(new(1, WeaponMask: 0xFF));
        control.Advance(Keys.NONE);
        control.Advance(Keys.NONE);
        for (int i = 1; i <= 128; i++)
        {
            control.Advance(Keys.NONE);
            Assert.Equal(512 - 2 * i, control.Map.Position);
            Assert.Equal(i <= 48 ? 0 : i <= 64 ? 1 : i <= 80 ? 2 : i <= 96 ? 3 : 4, control.Map.Band);
            Assert.Equal(0, control.Map.Latch);
            Assert.True(control.Map.Moving);
        }
        control.Advance(Keys.SHOT);
        Assert.Equal(12, control.Phase);
        Assert.Equal(9, control.Stage);
        Assert.False(control.Map.Moving);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(4, 0x80)]
    public void InactiveMarkersAcknowledgeAfterInitializationAndTheReleaseVisitIgnoresInput(byte variant, byte mask)
    {
        var control = new X2StageSelectControl(new(1, Variant: variant, WeaponMask: mask));
        CompleteServices(control);
        for (int i = 0; i < 5 + variant; i++)
            control.Advance(Keys.SHOT);
        Assert.Equal(4, control.Phase);
        control.Advance(Keys.SHOT);
        Assert.Equal(0x80, control.Brightness);
        for (int i = 0; i < 30; i++)
            control.Advance(Keys.SHOT);
        Assert.Equal(6, control.Phase);
        Assert.Equal(15, control.Brightness);
        for (int i = 0; i < 7; i++)
            control.Advance(Keys.START);
        Assert.Equal(8, control.Phase);
        control.Advance(Keys.START);
        for (int slot = 0; slot < 3; slot++)
        {
            control.Advance(Keys.JUMP);
            Assert.Equal(0, control.MarkerFlags[slot]);
            control.Advance(Keys.JUMP);
            Assert.Equal(0xFF, control.MarkerFlags[slot]);
            Assert.Equal(slot, control.Ordinal);
            control.Advance(Keys.JUMP);
            Assert.Equal(slot + 1, control.Ordinal);
        }
        Assert.Equal(1, control.Delay);
        control.Advance(Keys.JUMP);
        Assert.Equal(10, control.Phase);
        Assert.Equal(0xFF, control.PreviousCursor);
        control.Advance(Keys.JUMP);
        Assert.Equal(12, control.Phase);
    }

    [Fact]
    public void RotationSkipsClearedAndReservedStagesAndRetainsRecoveredParts()
    {
        var first = Open(new(1, WeaponMask: 0x21));
        Assert.Equal(new X2HunterPositions(1, 4, 7), first.Hunters);
        var rotated = Open(new(1, WeaponMask: 0x21, Hunters: new(1, 4, 7)));
        Assert.Equal(new X2HunterPositions(3, 5, 8), rotated.Hunters);
        var recovered = Open(new(1, WeaponMask: 0x21, Hunters: new(2, 0x87, 1)));
        Assert.Equal(new X2HunterPositions(0, 0x80, 3), recovered.Hunters);
        var last = Open(new(1, WeaponMask: 0xBF, Hunters: new(5, 5, 5)));
        Assert.Equal(new X2HunterPositions(0, 0, 5), last.Hunters);
    }

    [Theory]
    [InlineData(0x09, 1, 0x04)]
    [InlineData(0x00, 2, 0x20)]
    [InlineData(0x36, 3, 0x02)]
    [InlineData(0x1B, 4, 0x80)]
    [InlineData(0x24, 5, 0x40)]
    [InlineData(0x51, 6, 0x01)]
    [InlineData(0x2D, 7, 0x10)]
    [InlineData(0x48, 8, 0x08)]
    public void AcquisitionBitAloneDecidesThePresentation(byte cursor, byte stage, byte mask)
    {
        var direct = Open(new(1, cursor, mask));
        direct.Advance(Keys.START);
        Exit(direct);
        Assert.True(direct.BypassPresentation);
        Assert.Equal(stage, Finish(direct).Stage);
        var control = Open(new(1, cursor, (byte) ~mask));
        control.Advance(Keys.START);
        Exit(control);
        Assert.Equal(2, control.Submode);
        Assert.False(control.BypassPresentation);
        control.Advance(Keys.START);
        foreach (int request in new[] { 0x34, 0x36, 0x38, 0x20 })
        {
            Assert.Equal(stage, control.Stage);
            Service(control, X2StageService.DisplayList, request);
        }
        Assert.Equal(13, control.Stage);
        Service(control, X2StageService.ObjectGraphics, stage - 1);
        Service(control, X2StageService.SetupCommand, 0x20);
        for (int i = 0; i < 700 && control.Submode == 2; i++)
        {
            Assert.Equal(13, control.Stage);
            Assert.Null(control.Handoff);
            control.Advance(Keys.SHOT | Keys.START);
        }
        Assert.Equal(stage, control.Stage);
        var result = Finish(control);
        Assert.False(result.BypassPresentation);
        Assert.Equal(0, result.Checkpoint);
        Assert.Equal(stage, result.Stage);
    }

    [Fact]
    public void OwnershipUsesTheFirstEightWordsAndRefillSkipsTheNinth()
    {
        ushort[] words = [0x4000, 0xBF00, 0xFFFF, 0x1234, 0, 0xC080, 0, 0, 0x4011, 0x4001, 0xDC80];
        Assert.Equal(0x25, X2StageSelectRoute.PackWeapons(words));
        Assert.Throws<ArgumentException>(() => X2StageSelectRoute.PackWeapons(new ushort[7]));
        var control = Open(new(1, 0, 0x25));
        control.Advance(Keys.START);
        Exit(control);
        var result = Finish(control);
        Assert.Throws<ArgumentException>(() => result.RefillWeapons(new ushort[10]));
        result.RefillWeapons(words);
        Assert.Equal(new ushort[] { 0xDC00, 0xBF00, 0xDC00, 0x1234, 0, 0xDC00, 0, 0, 0x4011, 0xDC00, 0xDC00 }, words);
    }
}
