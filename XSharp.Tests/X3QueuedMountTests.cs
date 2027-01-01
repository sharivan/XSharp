using System.Reflection;
using Moq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3QueuedMountTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (climbing to body armor)")]
    public void AReleasedMountCanStillDrawButDoesNotOwnTheNextEffectsSlot(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var stage = new PackagedStage(true, keepFrames: true);
        var start = MovieSceneTrace.RequireStartup(movie);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        var host = (IDemoStateHost)game;
        var calls = Mock.Get(game).Invocations;
        SnesObjectPoolController Effects() => game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1818);
        MetaCapsuleMount Mount() => Assert.Single(game.Entities.OfType<MetaCapsuleMount>(), s => s.Alive);
        void Draw(MetaCapsuleMount mount)
        {
            calls.Clear();
            mount.Render(game);
            Assert.Single(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        }
        void Released(MetaCapsuleMount mount)
        {
            Assert.True(mount.MarkedToRemove);
            Assert.Equal(0x1858, mount.ReleasedSubmission);
            Assert.False(Effects().Pool.TryGetOwnedSlot(mount.Index, out _));
            Assert.False(Effects().Pool.TryGetOwner(0x1858, out _));
            Draw(mount);
            Draw(mount);
        }
        Assembly? ResolveHost(object? _, ResolveEventArgs e) =>
            e.Name == game.GetType().Assembly.FullName ? game.GetType().Assembly : null;
        AppDomain.CurrentDomain.AssemblyResolve += ResolveHost;
        try
        {
            for (int i = 1; i <= 99; ++i) game.AdvanceMovieLogic();
            Assert.True(Effects().Pool.TryGetOwner(0x1858, out int owner));
            Assert.Equal(owner, Mount().Index);
            Assert.Equal(0, Mount().ReleasedSubmission);
            Draw(Mount());
            var before = host.CaptureDemoState();
            game.AdvanceMovieLogic();
            Released(Mount());
            var pending = host.CaptureDemoState();
            game.AdvanceMovieLogic();
            Assert.Empty(game.Entities.OfType<MetaCapsuleMount>());
            game.Demo.StopPlayback();

            host.RestoreDemoState(pending);
            Released(Mount());
            var pool = Effects().Pool;
            Assert.True(pool.TryAllocateAt(20_000, (0x1858 - 0x1818) / 32, out var replacement));
            Assert.Equal(0x1858, replacement.Address);
            Draw(Mount());
            stage.Tick();
            Assert.Empty(game.Entities.OfType<MetaCapsuleMount>());
            Assert.True(pool.TryGetOwner(0x1858, out int successor));
            Assert.Equal(20_000, successor);
            pool.Release(successor, default);

            host.RestoreDemoState(before);
            var first = Mount();
            first.Kill();
            Assert.Equal(0, first.ReleasedSubmission);
            calls.Clear();
            first.Render(game);
            Assert.DoesNotContain(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
            Assert.False(Effects().Pool.TryGetOwner(0x1858, out _));

            host.RestoreDemoState(pending);
            Released(Mount());
            game.Player.Die();
            Assert.True(game.Player.Dying);
            stage.Tick();
            Assert.Empty(game.Entities.OfType<MetaCapsuleMount>());

            host.RestoreDemoState(pending);
            Released(Mount());
            game.ReloadLevel();
            MovieSceneTrace.WaitForStand(game, 1200);
            Assert.Empty(game.Entities.OfType<MetaCapsuleMount>());
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= ResolveHost;
            if (game.Demo.Mode is DemoMode.Playback or DemoMode.Completed) game.Demo.StopPlayback();
        }
    }
}
