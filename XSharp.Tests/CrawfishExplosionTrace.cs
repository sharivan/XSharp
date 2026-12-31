using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Tests.StagePassTrace;

namespace XSharp.Tests;

internal static class X3SceneEntrance
{
    internal static void Position(BaseEngine game, int left, int top, int x, int y, int scanDistance = 9)
    {
        var player = game.Player;
        var camera = Assert.Single(game.Entities.OfType<X3CameraBoundsController>());
        camera.OnCameraConstraintsRequested(new Box(left, top, 256, 224));
        player.Origin = (x, y);
        var scanner = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
        var viewport = game.Camera;
        for (int cx = left - scanDistance; cx <= left; cx++)
        {
            viewport.SetOrigin(viewport.Origin + new Vector(cx, top) - viewport.LeftTop, false);
            scanner.OnCameraUpdated();
        }
        camera.CompleteDoorScroll(true);
        camera.CompleteDoorScroll(false);
    }
}

// Shared by the packaged simulation and the optional Direct3D 9 trace.
// Only the engine frame and timed Present call are inside the measured interval.
internal static class CrawfishExplosionTrace
{
    internal const int Baseline = 60;
    internal const int Duration = 410;

    internal static Frame[] Measure(BaseEngine game, Action advance, Func<Device> sample)
    {
        game.EquipArmor(ArmorLoadout.FromParts(ArmorParts.Helmet | ArmorParts.Arms |
            ArmorParts.Legs | ArmorParts.Body, OriginalGame.X2));
        X3SceneEntrance.Position(game, 5376, 2560, 5424, 2735);
        var body = Assert.Single(game.Entities.OfType<CrawfishControlUnit>());
        for (int i = 0; i < 15 && !body.Alive; i++) advance();
        Assert.True(body.Alive);
        for (int i = 0; i < 30; i++) advance();

        var frames = new Frame[Baseline + Duration];
        Func<byte?> readLevel = () => game.X3FixedWhite();
        long first = game.FrameCounter;
        for (int i = 0; i < frames.Length; i++)
        {
            int visit = i + 1 - Baseline;
            if (visit == 1) body.Break();
            frames[i] = Capture(game, visit, advance, sample, readLevel);
        }

        // Validate afterwards to avoid assertions and formatting in the measured interval.
        foreach (var frame in frames)
        {
            int visit = frame.Visit;
            Assert.Equal(first + Baseline + visit, frame.FrameNumber);
            Assert.Equal(5376 + 2 * System.Math.Clamp(visit - 157, 0, 128), frame.CameraX);
            byte? expected = visit switch
            {
                < 17 or 410 => null,
                <= 141 => (byte)((visit - 17) >> 2),
                < 285 => 31,
                _ => (byte)((127 - (visit - 285)) >> 2)
            };
            Assert.Equal(expected, frame.Level);
        }
        Assert.False(game.Player.InputLocked);
        Assert.False(game.Player.Shooting);
        return frames;
    }

    internal static void CheckPasses(Frame[] frames, bool readback)
    {
        Assert.Equal(393, frames.Count(f => f.Level.HasValue));
        Assert.All(frames, frame => Assert.Equal(1, frame.Delta.Presents));
        Assert.All(frames.Where(f => f.Level.HasValue), f =>
        {
            Assert.Equal(readback, f.Delta.Reads > 0);
            Assert.Equal(!readback, f.Delta.Draws > 0);
        });
    }

    internal static void Write(TextWriter output, Frame[] frames) =>
        StagePassTrace.Write(output, frames, "white", "flash_draws", visit => visit switch
        {
            <= 0 => "baseline", <= 16 => "explosions", <= 141 => "brighten",
            <= 284 => "transfer", < Duration => "restore", _ => "complete"
        });
}
