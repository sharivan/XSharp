using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;

internal static class CapsuleMovieSmoke
{
    // Diagnostic only: an explicit flag permits inspecting an older snapshot.
    // Production DemoController still requires the exact recorded engine build.
    internal static int Run(BaseEngine engine, string path, bool allowCrossBuild)
    {
        var movie = Bk2MovieFile.Read(path);
        var host = (IDemoStateHost)engine;
        if (!movie.HasInitialState || movie.EngineBuild != host.BuildId && !allowCrossBuild)
            throw new InvalidDataException("The diagnostic requires a snapshot from this build or --diagnostic-cross-build.");
        Console.WriteLine(JsonSerializer.Serialize(new { recording = Path.GetFullPath(path),
            movie.EngineBuild, runtimeBuild = host.BuildId, crossBuild = movie.EngineBuild != host.BuildId,
            movie.FrameCount, diagnostic = true }));
        host.RestoreDemoState(movie.InitialState);
        for (int i = 0; i < 8; i++)
        {
            var channel = engine.GetSoundChannelByIndex(i);
            channel.Volume = 0;
            if (channel is XSharp.Engine.Sound.NAudioSoundChannel native) native.Muted = true;
        }
        engine.Demo.StartInputPlayback(movie);
        var rows = new List<object>();
        var failures = new List<int>();
        var walkingFrames = new HashSet<int>();
        for (int i = 0; i < movie.FrameCount; i++)
        {
            BaseEngine.RunSingleFrame();
            var capsule = engine.Entities.OfType<ArmorCapsule>().FirstOrDefault(c =>
                c.X1ControlState?.Acquisition?.Phase == X1ArmorCapsuleAcquisitionControl.Phase.Walkout);
            if (capsule == null) continue;
            var p = engine.Player;
            var walk = capsule.X1ControlState?.Acquisition ?? throw new InvalidOperationException("Missing walkout state.");
            if (walk.WalkoutEntry == 1 && p.Landed && p.Velocity.X != 0) failures.Add(i);
            if (walk.WalkoutEntry == 2 && walk.WalkoutRemaining < 35 && p.Landed && p.Velocity.X > 0)
            {
                if (!p.Walking || p.CurrentAnimation?.Animating != true) failures.Add(i);
                else walkingFrames.Add(p.CurrentAnimation.CurrentFrame);
            }
            rows.Add(new { frame = i, p.State, x = (double)p.Origin.X, y = (double)p.Origin.Y,
                vx = (double)p.Velocity.X, p.InputLocked, p.ForcedState, p.ScriptedWalking, p.Freezed, p.Animating, animation = p.CurrentAnimation?.Name,
                animationFrame = p.CurrentAnimation?.CurrentFrame,
                floor = p.Landed, physical = p.PhysicalKeys.ToString(), held = p.Keys.ToString(),
                scene = capsule.PlayerScene?.Phase.ToString(),
                scenes = engine.Entities.OfType<X1CapsulePlayerScene>().Select(s => new { s.Index, s.Alive, s.MarkedToRemove, phase=s.Phase.ToString(), controls=s.ControlsPlayer(p), overlay=s.GetInputOverlay(p) }).ToArray(),
                walk = capsule.X1ControlState?.Acquisition });
        }
        Console.WriteLine(JsonSerializer.Serialize(new { capsuleMovieTrace = rows, failures,
            animatedWalkingFrames = walkingFrames.Count, muted = true }));
        if (failures.Count != 0 || walkingFrames.Count < 2)
            throw new InvalidOperationException("The capsule movie still slides instead of walking.");
        return 0;
    }
}
