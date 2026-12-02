using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(typeof(XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin))]
    [InlineData(typeof(XSharp.Engine.Entities.Enemies.Bosses.Bosspider.Bosspider))]
    public void ReviewedX1BossesUseBossDamageInsteadOfCommonEnemyDamage(Type type)
    {
        var boss = (Enemy) Activator.CreateInstance(type)!;
        boss.Health = 10;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        boss.PlayNativeDamageSound(new BusterLemon(), 1);
        Assert.Equal((byte) 0x13, Assert.Single(requests).Command);
    }

    [Theory, MemberData(nameof(Actors))]
    public void EveryContentEnemyRoutesNonlethalDamageToItsSourceGame(Type type)
    {
        var enemy = (ContentEnemy) Activator.CreateInstance(type)!;
        enemy.Health = 10;
        enemy.Invincible = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        var request = Assert.Single(requests);
        var game = Enum.Parse<OriginalGame>(enemy.Definition.Art.Game, true);
        Assert.Equal(game, request.Game);
        Assert.Equal(game == OriginalGame.X1 ? 0x11 : 0x20, request.Command);
        Assert.Equal("Nonlethal weapon damage", request.Action);
    }

    [Fact]
    public void LegacyCoreBattonBoneGUsesX2DamageAudio()
    {
        var enemy = new BattonBoneG { Health = 10, Invincible = false };
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        var request = Assert.Single(requests);
        Assert.Equal(OriginalGame.X2, request.Game);
        Assert.Equal(0x20, request.Command);
    }

    [Fact]
    public void GasPipeEmitsIgnitionAndFiniteBurnPulsesInHeadlessSimulation()
    {
        Prepare(typeof(XSharp.Enemies.X2.GasPipe));
        var gas = (XSharp.Enemies.X2.GasPipe) Spawn(typeof(XSharp.Enemies.X2.GasPipe));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 31; i++)
        {
            gas.PreThink();
            gas.DoFrame();
            gas.PostThink();
        }
        gas.Ignite();
        gas.Ignite(); // Only the first valid state transition may ignite.
        Assert.Single(requests, r => r.Command == 0x5F);
        for (int i = 0; i < 100; i++)
        {
            gas.PreThink();
            gas.DoFrame();
            gas.PostThink();
        }
        Assert.Contains(requests, r => r.Command == 0x38);
        int pulses = requests.Count(r => r.Command == 0x38);
        for (int i = 0; i < 20; i++)
        {
            gas.PreThink();
            gas.DoFrame();
            gas.PostThink();
        }
        Assert.Equal(pulses, requests.Count(r => r.Command == 0x38));
        Assert.All(requests, r => Assert.Equal(OriginalGame.X2, r.Game));
    }

    [Fact]
    public void LethalAndInvulnerableHitsDoNotRequestTheNonlethalDamageCue()
    {
        var enemy = new XSharp.Enemies.X2.Morgun { Health = 1 };
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        enemy.Health = 10;
        enemy.Invincible = true;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        Assert.Empty(requests);
    }
}
