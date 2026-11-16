using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Enemies.Common;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory, MemberData(nameof(Actors))]
    public void EveryContentEnemyRoutesNonlethalDamageToItsSourceGame(Type type)
    {
        var enemy = (ContentEnemy)Activator.CreateInstance(type)!;
        enemy.Health = 10; enemy.Invincible = false;
        var requests = new List<NativeSoundRequest>(); engine.NativeSoundRequested += requests.Add;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        var request = Assert.Single(requests);
        var game = Enum.Parse<OriginalGame>(enemy.Definition.Art.Game, true);
        Assert.Equal(game, request.Game);
        Assert.Equal(game == OriginalGame.X1 ? 0x11 : 0x20, request.Command);
        Assert.Equal("Nonlethal weapon damage", request.Action);
    }

    [Fact]
    public void LethalAndInvulnerableHitsDoNotRequestTheNonlethalDamageCue()
    {
        var enemy = new XSharp.Enemies.X2.Morgun { Health = 1 };
        var requests = new List<NativeSoundRequest>(); engine.NativeSoundRequested += requests.Add;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        enemy.Health = 10; enemy.Invincible = true;
        enemy.PlayNativeDamageSound(new BusterLemon(), 1);
        Assert.Empty(requests);
    }
}
