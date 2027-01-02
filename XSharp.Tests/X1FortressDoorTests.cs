using System.Reflection;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1FortressDoorTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PenguinRematchRestoresBeforeOpeningTheGate(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true)
            { ProfileOverride = PlayerProfile.X1Strict };
        stage.LoadX1(10, 0, levelTest: true);
        var game = stage.Game;
        for (int f = 0; f < 520 && game.Player is not { Alive: true, Landed: true, PlayerSpawning: false, InputLocked: false }; f++)
            stage.Tick();

        // The snapshot includes delegates bound to the in-memory host.
        Assembly? ResolveHost(object? _, ResolveEventArgs e) =>
            e.Name == game.GetType().Assembly.FullName ? game.GetType().Assembly : null;
        var keys = Keys.NONE;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveHost;
        try
        {
            Assert.Equal(0, PenguinRematchSmoke.Run(game, input => keys = input, () => stage.Tick(keys)));
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveHost;
        }
    }

    [Fact]
    public void RematchesUseThePlacementWordsEvenWhenBothFractionsSurvive()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX1(11, 2, levelTest: true);
        var game = stage.Game;

        void Check<T>(int x, int y) where T : Boss
        {
            var boss = Assert.Single(game.Entities.OfType<T>());
            boss.Spawn();
            game.CompleteGameplaySpawns();
            Assert.True(boss.Alive);
            var placement = boss.Origin.RoundToFloor();
            var camera = placement - new Vector(x, y);
            Assert.True(boss.IsDoorRematchAt(camera));
            boss.Origin = placement + new Vector(0.75, 0.5);
            Assert.True(boss.IsDoorRematchAt(camera));
            Assert.False(boss.IsDoorRematchAt(camera + (1, 0)));
            Assert.False(boss.IsDoorRematchAt(camera + (0, 1)));
        }

        Check<Armadillo>(208, 8);
        Check<Mandrill>(208, 72);
        Check<Octopus>(192, 0);
        Check<Chameleon>(208, 64);
        Check<Mammoth>(255, 160);
    }
}
