using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2BodyCacheTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X2_GATOR_SCENE")]
    [InlineData(7395, 7253, 7226, 7224)]
    public void BareBodyRebindsOnSlideAndAcceptedShots(int inputs, int active, int cached, int pending)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GATOR_SCENE")!;
        var movie = Bk2MovieFile.Read(Path.Combine(root, "source.bk2"));
        Assert.Equal(inputs, movie.FrameCount);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        using var scene = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        int visits = 0, images = 0, requests = 0;
        game.Demo.StartPartialPlayback(movie);
        try
        {
            for (int display = 0; display <= inputs; display++)
            {
                if (display != 0) game.AdvanceMovieLogic();
                scene.ReadExactly(memory);
                var player = memory.AsSpan(X2SceneMemory.PlayerAddress);
                Assert.Equal(player[1] == 2, game.Demo.PlayerDispatched);
                if (!game.Demo.PlayerDispatched) continue;
                visits++;
                var body = game.Player.X2Followers;
                Assert.NotNull(body);
                Assert.Empty(body.Active);
                if (body.CachedFrame is byte frame)
                {
                    Assert.Equal(player[0xA4], frame);
                    images++;
                }
                if (body.FramePending is bool request)
                {
                    Assert.Equal((player[0x17] & 128) != 0, request);
                    requests++;
                }
            }
            Assert.Equal(scene.Length, scene.Position);
            Assert.Equal((active, cached, pending), (visits, images, requests));
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}
