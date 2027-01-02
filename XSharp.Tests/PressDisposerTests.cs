using System;
using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class PressDisposerTests
{
    private static readonly Vector Left = new(48, 174);
    private static readonly Vector Right = new(208, 174);

    private static PressDisposerControl Start()
    {
        var c = new PressDisposerControl();
        for (int i = 1; i < 94; i++)
        {
            Assert.False(c.Advance(Left).Start);
            Assert.False(c.ConveyorActive);
            Assert.Equal(i < 30 ? 0 : 1 + (i - 30) / 2, c.Fill);
        }
        Assert.True(c.Advance(Left).Start);
        Assert.True(c.ConveyorActive);
        return c;
    }

    [Theory]
    [InlineData(208, 127, 192, false)]
    [InlineData(207, 127, 192, true)]
    [InlineData(208, 128, 100, true)]
    [InlineData(207, 128, 191, false)]
    [InlineData(207, 128, null, false)]
    [InlineData(208, 128, null, true)]
    public void PlayerColumnSelectsEitherTheHeightOrTheCargoTest(int x, int y, int? cargo, bool warn)
    {
        var c = Start();
        c.Advance(new(x, y), cargoX: cargo);
        Assert.Equal(warn ? PressPhase.Warning : PressPhase.Waiting, c.Phase);
        Assert.Equal(warn ? 48 : 1, c.Timer);
    }

    [Fact]
    public void IdleClockWaitsForTheNozzleAndTetherToReleaseTheSharedRequest()
    {
        var c = Start();
        c.Advance(Left);
        c.Advance(Left);
        Assert.Equal(NozzlePhase.Outward, c.Nozzle);
        Assert.Equal(60, c.Timer);
        bool tether = false;
        for (int tick = 0; tick < 400; tick++)
        {
            c.Advance(Left, blocked: true);
            Assert.Equal(PressPhase.Waiting, c.Phase);
            Assert.Equal(60, c.Timer);
            if (c.Tether != TetherPhase.Hidden)
                tether = true;
            else if (tether)
                break;
        }
        Assert.True(tether);
        Assert.Equal(TetherPhase.Hidden, c.Tether);
        c.Advance(Left);
        Assert.Equal(59, c.Timer);
    }

    [Fact]
    public void RecallingTheNozzleWaitsForItsShotBoundaryBeforeWarning()
    {
        var c = Start();
        c.Advance(Left);
        c.Advance(Left);
        int shots = 0;
        for (int i = 0; i < 18 && c.Nozzle != NozzlePhase.Idle; i++)
        {
            if (c.Advance(Right).Launch) shots++;
            Assert.Equal(PressPhase.Waiting, c.Phase);
            Assert.Equal(60, c.Timer);
        }
        Assert.Equal(1, shots);
        Assert.Equal(NozzlePhase.Idle, c.Nozzle);
        c.Advance(Right);
        Assert.Equal(PressPhase.Warning, c.Phase);
        Assert.Equal(48, c.Timer);
    }

    [Fact]
    public void PressWaitsForThresholdThenRetractsOverEightyTicks()
    {
        var c = Start();
        c.Advance(new(207, 128));
        Assert.Equal(PressPhase.Waiting, c.Phase);
        c.Advance(new(208, 128));
        Assert.Equal(PressPhase.Warning, c.Phase);
        for (int i = 1; i <= 48; i++)
        {
            c.Advance(Left);
            Assert.Equal((i & 1) * 2, c.Offset);
        }
        for (int i = 1; i <= 20; i++)
        {
            Assert.Equal(i == 20, c.Advance(Left).Impact);
            Assert.Equal(i * 4, c.Offset);
            Assert.Equal(c.Offset + 57, c.NozzleY);
        }
        for (int i = 0; i < 120; i++) c.Advance(Left);
        Assert.Equal(PressPhase.Rising, c.Phase);
        for (int i = 1; i <= 80; i++)
        {
            c.Advance(Left);
            Assert.Equal(80 - i, c.Offset);
        }
        Assert.Equal(PressPhase.Waiting, c.Phase);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FourShotsThenTetherRespectsCaptureProtection(bool allowed)
    {
        var c = Start();
        int shots = 0;
        for (int i = 0; i < 150 && c.Tether != TetherPhase.Extending; i++)
            if (c.Advance(Left).Launch) shots++;
        Assert.Equal(4, shots);
        Assert.Equal(TetherPhase.Extending, c.Tether);
        Assert.True(c.TipVelocity.X < 0 && c.TipVelocity.Y > 0);
        for (int i = 0; i < 16; i++) c.Advance(Left);
        c.Advance(Left, touch: true, canHold: allowed);
        Assert.Equal(allowed, c.Holding);
        Assert.Equal(TetherPhase.Retracting, c.Tether);
        bool released = false;
        for (int i = 0; i < 20; i++) released |= c.Advance(c.Tip).Release;
        Assert.Equal(allowed, released);
        Assert.False(c.Holding);
        Assert.Equal(TetherPhase.Closing, c.Tether);
    }

    [Fact]
    public void BrokenNozzleForcesPressAndFloodThenDisablesBelt()
    {
        var c = Start();
        c.DamageNozzle(31);
        Assert.Equal(1, c.NozzleHealth);
        c.DamageNozzle(2);
        for (int i = 1; i <= 32; i++) Assert.Equal(i == 32, c.Advance(Left).Break);
        // The first controller visit after break requests tether recall.
        c.Advance(Left);
        Assert.Equal(PressPhase.Waiting, c.Phase);
        for (int i = 0; i < 69; i++) Assert.Equal(i == 68, c.Advance(Left).Flood);
        Assert.Equal(PressPhase.Flooding, c.Phase);
        c.Advance(Left, flooded: true);
        Assert.Equal(50, c.Timer);
        Assert.False(c.ConveyorActive);
        int initialX = c.DispenserX;
        bool moved = false, dropped = false;
        for (int i = 0; i < 300; i++)
        {
            var step = c.Advance(Right);
            Assert.False(step.Impact || step.Launch);
            moved |= initialX != c.DispenserX;
            dropped |= step.Drop;
        }
        Assert.True(moved);
        Assert.True(dropped);
        c.Defeat();
        Assert.Equal(default, c.Advance(Right));
    }

    [Fact]
    public void OccupiedDispenserKeepsTheFirstLoadUntilThePressFalls()
    {
        var c = Start();
        bool impact = false;
        for (int t = 0; t < 520; t++)
        {
            var step = c.Advance(Left, blocked: true, cargoX: 40 + t / 2);
            Assert.False(step.Drop);
            if (step.Impact) { impact = true; break; }
        }
        Assert.True(impact);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 USA image.";
        }
    }

    [SourceFact]
    public void EventAndProjectileDispatchReachTheReviewedControllers()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x13C5FD, rom.LogicEntry(PressDisposerControl.Event).Entry);
        Assert.Equal(0x08CEFD, rom.Number(rom.Number(0x00F8D8 + 2 * 0x1B, 2) + 1, 3));
        Check(0x13C5FD, 0xCAF, "30FB821D11452CCCB9B747B1A56051C317872D2FAB413799C1C6680DF0BEEFEA");
        Check(0x08CEFD, 0x5A4, "E330BFD16FC51C086D2584C07EB8B50CBF2C3094F4DD26C158EFC5712F22E8A8");
        Check(0x05B159, 0x81, "BB15A98F29DBFF2FF614904833D1BA1A54CB1F8EBAA8D3D9D44520C0DF174328");
        Check(0x32F73A, 0xA5, "B10FD11959DBEB3E75F227C08BEEF36AAC84CA0A1AD84B21CC34B1CC4642374C");
        Check(0x06CE57, 0x6A, "ABD9659D6D88408CF5564A896F57E4A1103AD6104EF1084617008BF968D66574");
        int row = 0x06E4A5 + rom.Number(0x06E4A5 + 2 * 0x1B, 2);
        for (int i = 0; i < 38; i++) Assert.Equal(rom.Number(row + i), PressDisposerControl.Damage(i));
        Assert.Equal(FixedSingle.FromSubpixels(-848), PressDisposerControl.ShotSpeed(154, 48));
        Assert.Equal(FixedSingle.FromSubpixels(-400), PressDisposerControl.ShotSpeed(154, 204));
        void Check(int address, int length, string expected) =>
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
    }
}
