using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Serialization;
using XSharp.Math.Fixed;
using Xunit;
using Phase = XSharp.Bosses.X2.SergesTankPhase;
using Action = XSharp.Bosses.X2.SergesTankAction;

namespace XSharp.Tests;

public sealed class X2SergesTankControlTests
{
    [Theory]
    [InlineData(0, 536, "E0B6FC8F3C033A4BBEA65222FE9DB93098D5A923C54047110AAC6B5982CFC3AD")]
    [InlineData(1, 552, "BA17C5784B998DF52DE246FF64882C80B148DDFAC03780A7B0B5C12233B73491")]
    [InlineData(2, 550, "11892EF74C19A10CEDF7B5ACFFE5545A591E2834BE518182DCE46812FE1DB8AD")]
    [InlineData(3, 541, "3FC6926998D06DB1A6F270D20DFED55AA332C2E685E9983626102107F7BC8857")]
    public void SupportsMatchEverySubpixelAndSpeedThroughReversalAndRelease(int row, int exit, string digest)
    {
        var support = new SergesTankSupportControl(row, (0, FixedSingle.FromSubpixels(80)));
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int[] fields = new int[3];
        for (int i = 0; i <= exit; i++)
        {
            int hull = i < 524 ? 2920 : support.Target + (i == 524 ? 56 : 55);
            support.Advance(hull, i < 128 ? 0 : 2, i >= 128);
            if (i == 127) Assert.Equal(SergesTankSupportState.Ready, support.State);
            if (i == 524) Assert.NotEqual(SergesTankSupportState.Falling, support.State);
            if (i == 525) Assert.Equal(SergesTankSupportState.Falling, support.State);
            if (i == exit) break;
            Assert.NotEqual(SergesTankSupportState.Retired, support.State);
            (fields[0], fields[1], fields[2]) = (support.X256, support.Y256, support.SpeedY);
            hash.AppendData(MemoryMarshal.AsBytes(fields.AsSpan()));
        }
        Assert.Equal(SergesTankSupportState.Retired, support.State);
        Assert.Equal(digest, Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Fact]
    public void SupportContactMayReleaseEvenWhenThePilotHasStoppedItsArc()
    {
        var support = new SergesTankSupportControl(3);
        for (int i = 0; i < 130; i++) support.Advance(2920, 2, true);
        var point = support.Position;
        support.Advance(2920, 3, false);
        Assert.Equal(SergesTankSupportState.Hold, support.State);
        support.Advance(2872, 3, true);
        Assert.Equal(point, support.Position);
        support.Advance(2871, 3, true);
        Assert.Equal(SergesTankSupportState.Falling, support.State);
        Assert.Equal(0, support.SpeedY);
    }

    private static SergesTankControl Charged()
    {
        var c = new SergesTankControl();
        for (int i = 0; i <= 364; i++)
        {
            c.AdvanceHull(2688);
            c.AdvancePilot(360);
        }
        Assert.Equal(Phase.Cannons, c.Phase);
        return c;
    }

    [Theory]
    [InlineData(343, -2, 0)]
    [InlineData(344, 0, 2)]
    public void VerticalChoiceAndRequestAreSeparateFromTheGunVisit(int targetY, int step, int row)
    {
        var c = Charged();
        c.AdvancePilot(targetY);
        c.AdvancePilot(targetY);
        Assert.Equal(343 + step, c.PilotY);
        for (int i = 0; i < (step == 0 ? 15 : 14); i++) c.AdvancePilot(targetY);
        Assert.Equal((Action.Fire, -1), (c.Action, c.RequestedRow));
        c.AdvancePilot(targetY);
        Assert.Equal((row, 120, 59), (c.RequestedRow, c.Cooldown, c.Delay));
        Assert.False(c.ConsumeRequest(row ^ 1));
        Assert.True(c.ConsumeRequest(row));
        Assert.False(c.ConsumeRequest(row));
        Assert.Equal(-1, c.RequestedRow);
    }

    [Fact]
    public void GunLossPausesAnExistingMoveAndResumesTheRemainingSteps()
    {
        var c = Charged();
        for (int i = 0; i < 3; i++) c.AdvancePilot(300);
        Assert.Equal((339, 13), (c.PilotY, c.Delay));
        c.BreakGun(1);
        for (int i = 0; i < 59; i++)
        {
            c.AdvanceHull(2688);
            c.AdvancePilot(420);
        }
        Assert.Equal((Action.Interrupted, 339, 13), (c.Action, c.PilotY, c.Delay));
        c.AdvancePilot(420);
        Assert.Equal((Action.Up, 339, 13), (c.Action, c.PilotY, c.Delay));
        c.AdvancePilot(420);
        Assert.Equal((337, 12), (c.PilotY, c.Delay));
        for (int i = 0; i < 6; i++) c.AdvanceHull(2688);
        Assert.Equal(2888, c.HullX);
    }

    [Fact]
    public void SaveLoadRetainsTheInterruptAndBothFractionalAxes()
    {
        var control = Charged();
        var platform = new SergesTankSupportControl(3, (0.5, 0.75));
        for (int t = 0; t < 137; t++) platform.Advance(2920, 2, true);
        for (int t = 0; t < 3; t++) control.AdvancePilot(310);
        control.BreakGun(3);
        for (int t = 0; t < 8; t++)
        {
            control.AdvanceHull(2688);
            control.AdvancePilot(310);
        }
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(control);
        serializer.WriteObject(platform);
        bytes.Position = 0;
        var restored = Assert.IsType<SergesTankControl>(serializer.ReadObject());
        var linked = Assert.IsType<SergesTankSupportControl>(serializer.ReadObject());
        Assert.Equal(3, linked.Index);
        for (int t = 0; t < 144; t++)
        {
            foreach (var c in new[] { control, restored })
            {
                c.AdvanceHull(2688);
                c.AdvancePilot(403);
            }
            platform.Advance(control.HullX, 2, true);
            linked.Advance(restored.HullX, 2, true);
            Assert.Equal((control.HullX256, control.PilotY256, control.Action, control.RequestedRow, control.Delay),
                (restored.HullX256, restored.PilotY256, restored.Action, restored.RequestedRow, restored.Delay));
            Assert.Equal((platform.Position, platform.State, platform.SpeedY), (linked.Position, linked.State, linked.SpeedY));
        }
    }

    [Fact]
    public void SeveralLossesLeaveOneNotificationButTheHullCatchesUpOneMoveAtATime()
    {
        var c = Charged();
        c.BreakGun(0);
        c.BreakGun(1);
        c.BreakGun(2);
        c.BreakGun(3);
        Assert.Equal((1, 15), (c.Remaining, c.Destroyed));
        for (int t = 0; t < 65; t++)
        {
            c.AdvanceHull(2688);
            c.AdvancePilot(320);
        }
        Assert.Equal(2888, c.HullX);
        Assert.NotEqual(Action.Interrupted, c.Action);
        c.FinishSweep();
        c.AdvanceHull(2688);
        Assert.Equal((3, 2888), (c.Signal, c.HullX));
        Assert.Equal(Phase.Cannons, c.Phase);
        for (int t = 0; t < 20; t++) c.AdvancePilot(320);
        Assert.Equal(Phase.Exposed, c.Phase);
    }

    [Theory]
    [InlineData(0x3E)]
    [InlineData(0x3F)]
    public void NonPlayerSpikeLandingRequiresTwoPixelsAndRetainsSubpixels(int material)
    {
        int At(int x, int y) => y >= 448 && x == 981 ? material : 0;
        Assert.Null(SergesTankControl.LandingY(1000, 419 * 256 + 255, At));
        Assert.Equal(419 * 256 + 192, SergesTankControl.LandingY(1000, 420 * 256 + 192, At));
        Assert.Null(SergesTankControl.LandingY(1001, 420 * 256 + 192, At));
        Assert.Equal(417 * 256 + 192, SergesTankControl.LandingY(1000, 420 * 256 + 192, (_, _) => 0x33));
    }

    [Fact]
    public void TankRowsCheckBusterWeaknessReflectionAndExceptionalFlashDamage()
    {
        Assert.Equal(new[] { 1, 2, 1, 2, 2, 128, 2, 128, 2, 15, 1, 2, 3, 2, 1, 1, 128, 3, 20, 1,
            3, 1, 3, 1, 15, 16, 32, 15, 15, 1, 15, 20, 20, 20, 20, 1, 7, 127 },
            Enumerable.Range(0, 38).Select(i => (int)SergesTankContact.Response(29, i)));
        Assert.Equal(new[] { 1, 1, 1, 2, 16, 2, 2, 128, 1, 1, 1, 2, 1, 1, 2, 1, 1, 1, 2, 1,
            5, 1, 2, 1, 1, 1, 1, 1, 1, 2, 3, 2, 2, 1, 5, 1, 7, 127 },
            Enumerable.Range(0, 38).Select(i => (int)SergesTankContact.Response(9, i)));
        Assert.Equal(0, SergesTankContact.Response(5, 0));
        Assert.Equal(8, SergesTankContact.Response(5, 4));
        Assert.Equal(128, SergesTankContact.Response(5, 7));
        Assert.Equal(1, SergesTankContact.Response(5, 29));
    }
}
