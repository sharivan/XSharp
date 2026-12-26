using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class SpecialWeaponChargeTests
{
    [Theory]
    [InlineData(19, false)] [InlineData(20, false)] [InlineData(79, false)]
    [InlineData(80, false)] [InlineData(139, false)] [InlineData(140, true)]
    [InlineData(200, true)] [InlineData(260, true)]
    public void SpecialReleaseUsesTheSource140ThresholdAndClearsChargeMarkers(int age, bool charged)
    {
        var control = new X2BusterChargeControl();
        Assert.Equal(PlayerWeaponKind.Lemon, control.StepSpecial(true, true, false, true, true).Shot);
        for (int i = 0; i < age; i++) control.StepSpecial(true, false, false, true, true);
        int marker = age >= 200 ? 2 : charged ? 1 : 0;
        Assert.Equal(marker, control.Snapshot.FirstStored);
        Assert.Equal(marker, control.Snapshot.SecondStored);
        var release = control.StepSpecial(false, false, false, true, true);
        Assert.Equal((byte)0, control.Snapshot.FirstStored);
        Assert.Equal((byte)0, control.Snapshot.SecondStored);
        Assert.Equal(charged ? PlayerWeaponKind.Charged : age >= 20 ? PlayerWeaponKind.Lemon : (PlayerWeaponKind?)null, release.Shot);
        Assert.Equal((byte)0, release.ArmRequest);
        Assert.False(release.StoredSound);
        Assert.False(control.Charging);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 200)]
    [InlineData(OriginalGame.X3, 0)]
    public void IdleCounterDoesNotPrechargeTheNextShot(OriginalGame game, byte idleCounter)
    {
        SnesBusterChargeControl control = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
        control.Restore(new(200, 0, 0, 0, 0));
        control.StepSpecial(false, false, false, true, true);
        Assert.Equal(idleCounter, control.Snapshot.Counter);
        Assert.False(control.Charging);
        Assert.Equal(PlayerWeaponKind.Lemon, control.StepSpecial(true, true, false, true, true).Shot);
        Assert.Equal((byte)0, control.Snapshot.Counter);
        Assert.Equal((byte)2, control.Snapshot.Phase);
        control.Cancel();
        Assert.Equal(default, control.Snapshot);
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void RejectedChargedReleaseCannotLeaveAStockThatBlocksTheNextCharge(OriginalGame game)
    {
        SnesBusterChargeControl control = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
        control.StepSpecial(true, true, false, true, true);
        for (int i = 0; i < 150; i++) control.StepSpecial(true, false, false, true, true);
        Assert.Null(control.StepSpecial(false, false, false, false, true).Shot);
        Assert.Equal(0, control.Snapshot.FirstStored);
        Assert.Equal((byte)0, control.Snapshot.SecondStored);
        Assert.False(control.VisibleCharge);
        control.StepSpecial(true, true, false, true, true);
        for (int i = 0; i < 140; i++) control.StepSpecial(true, false, false, true, true);
        Assert.Equal(PlayerWeaponKind.Charged, control.StepSpecial(false, false, false, true, true).Shot);
    }

    [Theory]
    [InlineData(OriginalGame.X2, 4)]
    [InlineData(OriginalGame.X3, 12)]
    public void SpecialMaximumKeepsTheBlinkHalfAndLocksDoNotConsumeMarkers(OriginalGame game, byte program)
    {
        SnesBusterChargeControl control = game == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
        control.Restore(new(199, 8, 1, 1, program, 1, 1));
        control.StepSpecial(true, false, false, true, true);
        Assert.Equal(new SnesBusterChargeControl.State(200, 10, 1, 2, (byte)(program ^ 2), 2, 2), control.Snapshot);
        var held = control.StepSpecial(false, false, true, true, true);
        Assert.Null(held.Shot);
        Assert.False(held.StoredSound);
        Assert.Equal(new SnesBusterChargeControl.State(200, 10, 1, 1, (byte)(program ^ 2), 2, 2), control.Snapshot);
        var release = control.StepSpecial(false, false, false, true, true);
        Assert.Equal(PlayerWeaponKind.Charged, release.Shot);
        Assert.Equal(0, release.ArmRequest);
        Assert.Equal(0, control.Snapshot.SecondStored);
    }

    [Fact]
    public void ArmsAreRequiredAndControlLocksPreserveTheCounter()
    {
        var control = new X2BusterChargeControl();
        for (int i = 0; i < 220; i++) control.StepSpecial(true, i == 0, false, true, false);
        Assert.False(control.Charging);
        control.StepSpecial(true, true, false, true, true);
        for (int i = 0; i < 35; i++) control.StepSpecial(true, false, false, true, true);
        byte counter = control.Snapshot.Counter;
        for (int i = 0; i < 90; i++) control.StepSpecial(true, false, true, false, true);
        Assert.Equal(counter, control.Snapshot.Counter);
        Assert.True(control.StepSpecial(true, false, false, true, false).StopSound);
        Assert.False(control.Charging);
    }

    [Fact]
    public void ChargedCostsUseWholePointAdmissionAndOnlyAcceptedShotsSpendEnergy()
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager("charge-test", new("test", () => new MemoryStream())));
        bool accept = false, discounted = false;
        int ordinary = 0, charged = 0;
        engine.RegisterSpecialWeapon(new("test", "Test", 7168, 256)
        { ChargedShotCost = 512, ChargeGame = OriginalGame.X2, MinimumShotEnergy = 256, EnergyUnitsPerPoint = 256 },
            new(_ => { ordinary++; return accept; })
            {
                ChargedFire = _ => { charged++; return accept; },
                ShotCost = (_, full) => (full ? 512 : 256) / (discounted ? 2 : 1)
            });
        engine.TryUnlockWeapon("test"); engine.TrySelectWeapon("test");
        var player = new Player();
        Assert.False(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(7168, engine.GetWeaponEnergy("test"));
        accept = true; Assert.True(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(6656, engine.GetWeaponEnergy("test"));
        discounted = true; engine.TrySetWeaponEnergy("test", 255);
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        engine.TrySetWeaponEnergy("test", 256);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        Assert.Equal(128, engine.GetWeaponEnergy("test"));
        engine.TrySetWeaponEnergy("test", 256); discounted = false;
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        Assert.Equal(0, engine.GetWeaponEnergy("test")); // Native subtraction clamps a partial charged cost.
        Assert.Equal(1, ordinary); Assert.Equal(3, charged);
    }

    [Fact]
    public void ChargeableDefinitionCannotBeRegisteredWithoutItsChargedController()
    {
        var engine = new Mock<BaseEngine>().Object;
        Assert.Throws<ArgumentException>(() => engine.RegisterSpecialWeapon(new("test", "Test", 28, 1)
            { ChargedShotCost = 2, ChargeGame = OriginalGame.X2 }, _ => true));
    }

    [Theory]
    [InlineData(0,4,5)] [InlineData(1,1,0)] [InlineData(2,1,0)]
    [InlineData(3,0,1)] [InlineData(4,0,1)] [InlineData(5,3,2)]
    [InlineData(8,3,2)] [InlineData(9,2,3)] [InlineData(12,2,3)]
    [InlineData(13,4,5)] [InlineData(0x33,4,5)]
    public void FloorClassificationUsesVelocityBeforeFacingAndFlatHasItsOwnClasses(byte material, int right, int left)
    {
        Assert.Equal(right, X2SpinWheelControl.SlopeClass(material, 1, false));
        Assert.Equal(left, X2SpinWheelControl.SlopeClass(material, -1, true));
        Assert.Equal(right, X2SpinWheelControl.SlopeClass(material, 0, true));
        Assert.Equal(left, X2SpinWheelControl.SlopeClass(material, 0, false));
    }

    [Fact]
    public void HiddenDustKeepsItsAnimationClockAndRepeatedRequestsRestartIt()
    {
        var visible = new X2SpinWheelDustControl(); var hidden = new X2SpinWheelDustControl();
        visible.Begin(); hidden.Begin(); Assert.False(visible.Visible);
        for (int i = 0; i < 40; i++)
        {
            visible.Step(true); hidden.Step(false);
            Assert.Equal((visible.Image, visible.Script, visible.Remaining), (hidden.Image, hidden.Script, hidden.Remaining));
            Assert.True(visible.Visible); Assert.False(hidden.Visible);
        }
        visible.RequestSelector(6); visible.Step(true);
        var initial = (visible.Image, visible.Script, visible.Remaining);
        for (int i = 0; i < 3; i++) visible.Step(true);
        visible.RequestSelector(6); visible.Step(true);
        Assert.Equal(initial, (visible.Image, visible.Script, visible.Remaining));
        Assert.Throws<ArgumentOutOfRangeException>(() => visible.RequestSelector(4));
    }
}
