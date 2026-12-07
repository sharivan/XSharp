using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;

/// <summary>Compare identical movie inputs/snapshot through manual updates and
/// the production presentation scheduler. This diagnoses cross-build movies;
/// it does not relax the engine's normal movie build-identity guard.</summary>
internal static class VideoTimingMovieSmoke
{
    internal static int Run(BaseEngine engine, string path, bool allowCrossBuild)
    {
        var movie = Bk2MovieFile.Read(path);
        var host = (IDemoStateHost)engine;
        if (!movie.HasInitialState || movie.EngineBuild != host.BuildId && !allowCrossBuild)
            throw new InvalidDataException("A matching build or explicit --diagnostic-cross-build is required.");
        var scheduled = typeof(BaseEngine).GetMethod("RenderVideoFrame", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetField("simulationClock", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        var expected = new List<string>();
        List<string> actual = expected;
        engine.DemoFrameCompleted += Capture;
        try
        {
            Restore();
            for (int i = 0; i < movie.FrameCount; i++) BaseEngine.RunSingleFrame();
            if (expected.Count != movie.FrameCount) throw new InvalidOperationException("Incomplete baseline movie.");
            var results = new List<object>();
            foreach (int refresh in new[] { 30, 50, 75, 144, 165 })
            {
                actual = new();
                Restore();
                clock.GetType().GetMethod("Reset")!.Invoke(clock, null);
                int displays = 0;
                while (engine.Demo.Position < movie.FrameCount)
                {
                    if (displays > movie.FrameCount * 5 + 100) throw new InvalidOperationException("Scheduler failed to complete the movie.");
                    scheduled.Invoke(engine, [(long)displays++ * Stopwatch.Frequency / refresh]);
                }
                if (!actual.SequenceEqual(expected))
                {
                    int first = Enumerable.Range(0, System.Math.Min(actual.Count, expected.Count)).FirstOrDefault(i => actual[i] != expected[i], -1);
                    throw new InvalidOperationException($"Movie diverged at {refresh} Hz, row {first + 1}: {actual.Count}/{expected.Count}.");
                }
                results.Add(new { refresh, displays, movieFrames = actual.Count, identical = true });
            }
            string traceHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', expected))));
            Console.WriteLine(JsonSerializer.Serialize(new { videoTimingMovie = true, movie = Path.GetFullPath(path), movie.FrameCount,
                movieSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), movie.EngineBuild,
                runtimeBuild = host.BuildId, crossBuild = movie.EngineBuild != host.BuildId,
                results, traceHash, muted = true, inputOrPositionCorrection = false,
                scope = "Input, frame, RNG, camera, entity origins, velocities, states and animation frames; not original-game parity or pixel/acoustic equivalence" }));
            return 0;
        }
        finally { engine.DemoFrameCompleted -= Capture; }

        void Restore()
        {
            if (engine.Demo.Mode is DemoMode.Playback or DemoMode.Completed) engine.Demo.StopPlayback();
            host.RestoreDemoState(movie.InitialState);
            engine.VerticalSync = false;
            for (int i = 0; i < 8; i++)
            {
                var channel = engine.GetSoundChannelByIndex(i);
                channel.Volume = 0;
                if (channel is XSharp.Engine.Sound.NAudioSoundChannel output) output.Muted = true;
            }
            engine.Demo.StartInputPlayback(movie);
        }

        void Capture(DemoFrame frame)
        {
            var row = new StringBuilder(JsonSerializer.Serialize(frame));
            foreach (var entity in engine.Entities.Where(e => e.Alive).OrderBy(e => e.Index))
            {
                row.Append('|').Append(entity.Index).Append(':').Append(entity.GetType().FullName)
                    .Append(':').Append(entity.Origin.X.RawValue).Append(',').Append(entity.Origin.Y.RawValue)
                    .Append(':').Append(entity.CurrentStateID);
                if (entity is Sprite sprite)
                    row.Append(':').Append(sprite.Velocity.X.RawValue).Append(',').Append(sprite.Velocity.Y.RawValue)
                        .Append(':').Append(sprite.CurrentAnimationIndex).Append(',').Append(sprite.CurrentAnimation?.CurrentFrame);
            }
            actual.Add(row.ToString());
        }
    }
}
