using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareDoorCharge(X1BusterChargeControl.State start, bool strict = true)
    {
        PrepareNativeChargeResources();
        engine.PlayerBuster = BusterProfile.X1Strict;
        var player = StandingPlayer(strict ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.MegaManX);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Visible = true;
        player.RestoreX1BusterCharge(start);
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        return player;
    }

    [Theory]
    [InlineData("penguin-ending", 556, 726, 810, 810)]
    [InlineData("penguin-fight", 84, 254, 338, 547)]
    public void PenguinDoorChargeRunsThePaletteBeforeTheLockedInputGate(
        string fixture, int contact, int landing, int close, int release)
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1", fixture + ".bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= contact; i++)
            source.ReadExactly(ram);
        X1BusterChargeControl.State NativeCharge() => new(
            ram[0xBFF], ram[0xC00], ram[0xC03], ram[0xC02], ram[0xC2A], (ram[0xC2F] & 64) != 0);
        var player = PrepareDoorCharge(NativeCharge());
        Assert.NotEqual(0, ram[0xC16]);
        Assert.True(player.X1BusterChargeState.SoundActive);
        // Isolate the player dispatcher. Door events run after the player.
        // The two cue transfers and decoder repeat have separate tests.
        for (int i = contact + 1; i <= release; i++)
        {
            bool interrupted = release != close && (i is >= 339 and <= 342 or 361 or >= 541 and <= 546);
            if (!interrupted)
                player.Tick((i & 1) != 0 ? Keys.SHOT : Keys.NONE);
            if (i == landing)
                player.BeginDoorLanding();
            if (i == close)
            {
                player.StopBossDoorCrossing();
                player.RestoreDoorControllerSpeed((1, 0));
                if (release != close)
                    typeof(BaseEngine).GetProperty(nameof(BaseEngine.BossIntroducing))!.SetValue(engine, true);
            }
            if (i == release)
                player.InputLocked = false;
            byte clock = ram[0xB9C];
            source.ReadExactly(ram);
            Assert.Equal(interrupted, ram[0xB9C] == clock);
            Assert.Equal(player.InputLocked, ram[0xC16] != 0);
            Assert.Equal((i, NativeCharge()), (i, player.X1BusterChargeState));
            Assert.False(player.Shooting);
        }
        Assert.NotNull(player.ChargingEffect);
    }

    [Theory]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public void PenguinDoorChargeKeepsTheExistingVisibilityAndChargedOwnershipGates(
        bool strict, bool visible, bool free)
    {
        var start = new X1BusterChargeControl.State(51, 4, 2, 1, 0, true);
        var player = PrepareDoorCharge(start, strict);
        player.Visible = visible;
        player.shootingCharged = !free;
        player.Tick(Keys.NONE);
        Assert.Equal(strict && visible && free ? start with { PaletteTimer = 2, PaletteIndex = 2 } : start,
            player.X1BusterChargeState);
        Assert.False(player.Shooting);
    }
}
