using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void TheArmorPlaysOneBossImpactOnSurvivingDamage()
    {
        var boss = new XSharp.Bosses.X3.VileMkII { Health = 5, Invincible = false };
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var shot = new BusterLemon();
        boss.PlayNativeDamageSound(shot, 1);
        var sound = Assert.Single(requests);
        Assert.Equal(OriginalGame.X3, sound.Game);
        Assert.Equal(0x21, sound.Command);
        requests.Clear();
        boss.PlayNativeDamageSound(shot, 5);
        boss.PlayNativeDamageSound(shot, 0);
        boss.Invincible = true;
        boss.PlayNativeDamageSound(shot, 1);
        Assert.Empty(requests);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 0x13, 0x11)]
    [InlineData(OriginalGame.X2, 0x21, 0x20)]
    [InlineData(OriginalGame.X3, 0x21, 0x20)]
    public void ChangingTheSoundBankKeepsBossAndEnemyHitsDistinct(OriginalGame game, byte boss, byte enemy)
    {
        var bank = game switch
        {
            OriginalGame.X1 => CommonAudioProfile.X1,
            OriginalGame.X2 => CommonAudioProfile.X2,
            _ => CommonAudioProfile.X3
        };
        var source = game == OriginalGame.X1 ? OriginalGame.X3 : OriginalGame.X1;
        Assert.Equal(boss, bank.Resolve(CommonAudioAction.BossDamage, source, 0x12).Command);
        Assert.Equal(enemy, bank.Resolve(CommonAudioAction.EnemyDamage, source, 0x12).Command);
        Assert.Equal(0x12, bank.Resolve(CommonAudioAction.BossDamage, game, 0x12).Command);
    }

    [Theory]
    [InlineData(typeof(XSharp.Bosses.X2.BubbleCrab))]
    [InlineData(typeof(XSharp.Bosses.X2.CrystalSnail))]
    [InlineData(typeof(XSharp.Bosses.X2.FlameStag))]
    [InlineData(typeof(XSharp.Bosses.X2.MorphMoth))]
    [InlineData(typeof(XSharp.Bosses.X2.OverdriveOstrich))]
    [InlineData(typeof(XSharp.Bosses.X2.WireSponge))]
    [InlineData(typeof(XSharp.Bosses.X3.BlastHornet))]
    [InlineData(typeof(XSharp.Bosses.X3.BlizzardBuffalo))]
    [InlineData(typeof(XSharp.Bosses.X3.CrushCrawfish))]
    [InlineData(typeof(XSharp.Bosses.X3.GravityBeetle))]
    [InlineData(typeof(XSharp.Bosses.X3.NeonTiger))]
    [InlineData(typeof(XSharp.Bosses.X3.ToxicSeahorse))]
    [InlineData(typeof(XSharp.Bosses.X3.TunnelRhino))]
    [InlineData(typeof(XSharp.Bosses.X3.VoltCatfish))]
    public void TheWeaponDoesNotDoubleTheControllerImpact(Type type)
    {
        var boss = (Enemy) Activator.CreateInstance(type)!;
        boss.Health = 10;
        boss.Invincible = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        Assert.True(boss.PlayNativeDamageSound(new BusterLemon(), 1));
        Assert.Empty(requests);
    }
}
