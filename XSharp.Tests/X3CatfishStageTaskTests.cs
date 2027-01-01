using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CatfishStageTaskTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)")]
    public void AnAirborneDeckSubmissionCanInterruptOnePostWhileTheClearPostAdvances(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, game.Demo.CapturedHolds);
            byte[] ram = new byte[8192];
            ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
            int Position(int address) => BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(address)) & 0xFFFFFF;
            var held = new List<int>();
            for (int n = 1; n <= 877; n++)
            {
                long previous = game.FrameCounter;
                game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                if (n < 247) continue;
                if (game.FrameCounter == previous) held.Add(n);
                if (n == 538)
                {
                    var work = game.Demo.X3TaskWork;
                    Assert.NotNull(work);
                    Assert.True(work.Value.Front is > 0 and <= 277240);
                    Assert.Equal((12, 0), (work.Value.Records, work.Value.PoseBytes));
                }
                observations.Position = n * ram.Length;
                observations.ReadExactly(ram);
                var player = game.Player;
                Assert.True((ram[0x9CB], ram[0x9CC]) == (player.X3TaskCounter, player.X3LogicCounter),
                    $"Display {n}. Expected task {ram[0x9CB]}, logic {ram[0x9CC]}. Observed {player.X3TaskCounter}, {player.X3LogicCounter}.");
                Assert.Equal((Position(0x9DC), Position(0x9DF)), (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8));
                Assert.Equal(((short)Word(0x9F2), -(short)Word(0x9F4)),
                    (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
                Assert.Equal(Word(0x9D6), game.RNG.Value);
                Assert.Equal((Word(0x1E5D), Word(0x1E60)), (game.Camera.Left.Floor(), game.Camera.Top.Floor()));
            }
            Assert.Equal(new[] { 538 }, held);
        }
        finally { game.Demo.StopPlayback(); }
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)")]
    public void ASceneChangeCanReleaseEitherThePlayerOrTheCameraBetweenReads(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        foreach (string name in new[] { "camera", "player" })
        foreach (bool secondRead in new[] { false, true })
        {
            var clock = X3StageTaskClock.Start(game, movie.BizHawk);
            Assert.NotNull(clock);
            if (secondRead) clock.BeginDisplay(default);
            var field = typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!;
            var saved = field.GetValue(game);
            Assert.NotNull(saved);
            try
            {
                field.SetValue(game, null);
                clock.BeginDisplay(default);
                Assert.False(clock.Held);
                Assert.Null(clock.LastWork);
            }
            finally { field.SetValue(game, saved); }
            clock.BeginDisplay(default);
            Assert.False(clock.Held);
            Assert.Null(clock.LastWork);
        }
    }
}
