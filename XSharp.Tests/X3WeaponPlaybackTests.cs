using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3WeaponPlaybackTests
{
    [Fact]
    public void ReleasingChargedBladeWithTheShotButtonPlaysBothSounds()
    {
        using var stage = new PackagedStage(true);
        var game = stage.Game;
        stage.MountCommonEffects(OriginalGame.X3, 2, 0x39, 0x3F, 0x4F);
        stage.LoadX3(1, 0, levelTest: true);
        for (int i = 0; i < 500; i++) stage.Tick();
        game.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        game.TryUnlockWeapon(BaseEngine.SpinningBladeWeaponId);
        Assert.True(game.TrySelectWeapon(BaseEngine.SpinningBladeWeaponId));
        for (int i = 0; i < 160; i++) stage.Tick(Keys.SHOT);
        var channels = new[] { 4, 6, 7 }.Select(game.GetSoundChannelByIndex).ToArray();
        long before = channels.Sum(c => c.PlaybackRevision);
        Assert.True(game.GetSoundChannelByIndex(2).Playing);
        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += requests.Add;
        stage.Tick();
        stage.Tick();
        Assert.Equal(new byte[] { 0x4F, 0x3F }, requests.Select(r => r.Command));
        Assert.False(game.GetSoundChannelByIndex(2).Playing);
        // The earlier ordinary pair's $39 can still own the third channel.
        Assert.Equal(before + 2, channels.Sum(c => c.PlaybackRevision));
        foreach (string name in new[] { "Native/X3/Common/4F", "Native/X3/Common/3F" })
            Assert.Single(channels, c => c.Playing && c.Stream.Source.Names.Contains(name));
    }

    [Theory]
    [InlineData("acid_burst", false, "42")]
    [InlineData("acid_burst", true, "01")]
    [InlineData("parasitic_bomb", false, "01")]
    [InlineData("parasitic_bomb", true, "03")]
    [InlineData("triad_thunder", false, "3C")]
    [InlineData("triad_thunder", true, "48")]
    [InlineData("spinning_blade", false, "3F3F")]
    [InlineData("spinning_blade", true, "4F3F")]
    [InlineData("ray_splasher", false, "43")]
    [InlineData("ray_splasher", true, "01")]
    [InlineData("gravity_well", false, "01")]
    [InlineData("gravity_well", true, "47")]
    [InlineData("frost_shield", false, "")]
    [InlineData("frost_shield", true, "54")]
    [InlineData("tornado_fang", false, "01")]
    [InlineData("tornado_fang", true, "0344")]
    public void AcceptedShotQueuesPlayerThenProjectileSounds(string id, bool charged, string commands)
    {
        using var stage = new PackagedStage(false);
        var game = stage.Game;
        byte[] expected = Convert.FromHexString(commands);
        stage.MountCommonEffects(OriginalGame.X3, expected.Append((byte)0x40).Append((byte)2).Distinct().ToArray());
        stage.LoadX3(1, 0, levelTest: true);
        for (int i = 0; i < 500; i++) stage.Tick();
        game.TryUnlockWeapon(id);
        Assert.True(game.TrySelectWeapon(id));
        bool heldActivation = expected.Contains((byte)3);
        if (heldActivation)
        {
            game.StartNativeChargeSound(OriginalGame.X3);
            Assert.True(game.GetSoundChannelByIndex(2).Playing);
        }
        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += requests.Add;
        var channels = new[] { 4, 6, 7 }.Select(game.GetSoundChannelByIndex).ToArray();
        long before = channels.Sum(c => c.PlaybackRevision);
        if (charged && id == BaseEngine.ParasiticBombWeaponId)
            game.BeginBombBatch(game.Player);
        else
            Assert.True(game.TryFireSelectedWeapon(game.Player, charged));
        if (heldActivation)
            Assert.False(game.GetSoundChannelByIndex(2).Playing);
        stage.Tick();
        Assert.Contains(game.ActivePlayerWeapons(game.Player), w => w.InventoryFamily == id);
        Assert.Equal(commands, Convert.ToHexString(requests.Where(r => r.Game == OriginalGame.X3)
            .Select(r => r.Command).ToArray()));
        Assert.Equal(before + expected.Distinct().Count(c => c != 3), channels.Sum(c => c.PlaybackRevision));
        if (id == BaseEngine.FrostShieldWeaponId && !charged)
        {
            for (int i = 1; i < 20; i++) stage.Tick();
            Assert.Equal(new byte[] { 0x40 }, requests.Select(r => r.Command));
            Assert.Equal(before + 1, channels.Sum(c => c.PlaybackRevision));
        }
        if (id == BaseEngine.ParasiticBombWeaponId)
        {
            requests.Clear();
            if (charged) game.BeginBombBatch(game.Player);
            else Assert.False(game.TryFireSelectedWeapon(game.Player));
            Assert.Empty(requests);
        }
    }
}
