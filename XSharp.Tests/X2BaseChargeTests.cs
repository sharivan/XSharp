using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2BaseChargeStartsOnTheShotEdgeBeforeTheFiringPoseExpires()
    {
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        // Gap Jumps 549..551, 567, 570 and 607..608. The previous
        // release left +57 and +82 intact at the start of the movie.
        byte[] slot = new byte[0x90];
        slot[0x57] = 103;
        slot[0x82] = 2;
        player.RestoreMovieCharge(OriginalGame.X2, slot);
        Assert.Equal(new SnesBusterChargeControl.State(103, 0, 0, 0, 2), player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(PlayerWeaponKind.Lemon, Assert.Single(shots));
        Assert.True(player.Shooting);
        Assert.Equal(new SnesBusterChargeControl.State(0, 2, 0, 0, 2), player.NativeBusterChargeState);
        for (int counter = 1; counter <= 19; counter++)
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            Assert.Equal(new SnesBusterChargeControl.State((byte)counter, 2, 0, 0, 2), player.NativeBusterChargeState);
        }
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(20, 4, 4, 4, 0), player.NativeBusterChargeState);
        for (int counter = 21; counter <= 57; counter++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(57, 4, 4, 1, 2), player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(new SnesBusterChargeControl.State(57, 0, 0, 0, 0), player.NativeBusterChargeState);
        Assert.Equal(new[] { PlayerWeaponKind.Lemon, PlayerWeaponKind.SemiCharged }, shots);
        Assert.False(player.BusterChargeSoundActive);
    }

    [Theory]
    [InlineData(20, null)]
    [InlineData(21, PlayerWeaponKind.SemiCharged)]
    [InlineData(80, PlayerWeaponKind.SemiCharged)]
    [InlineData(81, PlayerWeaponKind.Charged)]
    [InlineData(257, PlayerWeaponKind.Charged)]
    [InlineData(326, PlayerWeaponKind.Charged)]
    public void X2BaseChargeUsesTheReleasePhaseEvenAfterByteWrap(int held, PlayerWeaponKind? release)
    {
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        for (int i = 0; i < held; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        byte counter = unchecked((byte)(held - 1));
        Assert.Equal(counter, player.NativeBusterChargeState.Counter);
        Assert.Equal(held > 80 ? 6 : held > 20 ? 4 : 2, player.NativeBusterChargeState.Phase);
        Assert.Equal(held > 80, player.BusterChargeAtMaximum);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
        if (held > 20)
        {
            var cue = Assert.Single(cues);
            Assert.Equal(OriginalGame.X2, cue.Game);
            Assert.Equal(2, cue.Command);
        }
        else
            Assert.Empty(cues);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(counter, player.NativeBusterChargeState.Counter);
        Assert.Equal(0, player.NativeBusterChargeState.Phase);
        Assert.Equal(0, player.NativeBusterChargeState.PaletteTimer);
        Assert.Equal(release.HasValue ? new[] { PlayerWeaponKind.Lemon, release.Value }
            : new[] { PlayerWeaponKind.Lemon }, shots);
    }

    [Fact]
    public void X2BaseChargeProjectileGateStopsTheClockButStillAdmitsAFreshLemon()
    {
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        // A released shot owns +7D. At $08:BBD7 this only blocks the
        // clock, so an edge can still reach the shot dispatcher.
        var idle = new SnesBusterChargeControl.State(57, 0, 0, 0, 0);
        player.RestoreNativeBusterCharge(idle);
        player.shootingCharged = true;
        TickOnlyWeaponInput(player, Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(idle, player.NativeBusterChargeState);
        Assert.Equal(PlayerWeaponKind.Lemon, Assert.Single(shots));
        player.NotifyShotEnded(true);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(0, 2, 0, 0, 0), player.NativeBusterChargeState);
        Assert.Single(shots);
    }

    [Fact]
    public void X2BaseChargeUsesThePackagedThresholdsAndKeepsTimingOverridesIndependent()
    {
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.X2;
        using var asset = JsonDocument.Parse(File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "buster-profile.json")));
        Assert.Equal(20, asset.RootElement.GetProperty("minimumChargeFrames").GetInt32());
        Assert.Equal(80, asset.RootElement.GetProperty("fullChargeFrames").GetInt32());
        Assert.Equal(20, engine.PlayerBuster.MinimumChargeFrames);
        Assert.Equal(80, engine.PlayerBuster.FullChargeFrames);
        Assert.True(player.UsesNativeCharge);
        Assert.Equal(OriginalGame.X2, player.NativeChargeGame);
        engine.PlayerBuster = BusterProfile.X2 with { MinimumChargeFrames = 4, FullChargeFrames = 60 };
        Assert.False(player.UsesNativeCharge);
        engine.PlayerBuster = BusterProfile.Custom with { SourceGame = OriginalGame.X2 };
        Assert.False(player.UsesNativeCharge);
        engine.PlayerBuster = BusterProfile.X3;
        Assert.True(player.UsesNativeCharge);
        Assert.Equal(OriginalGame.X3, player.NativeChargeGame);
    }
}
