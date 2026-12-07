using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Keys = XSharp.Engine.Keys;

internal static class WallContactMovieSmoke
{
    internal static int Run(BaseEngine engine, string path, bool allowCrossBuild)
    {
        var movie = Bk2MovieFile.Read(path);
        var host = (IDemoStateHost)engine;
        if (!movie.HasInitialState || movie.EngineBuild != host.BuildId && !allowCrossBuild)
            throw new InvalidDataException("A matching build or explicit --diagnostic-cross-build is required.");
        host.RestoreDemoState(movie.InitialState);
        for (int channel = 0; channel < 8; channel++)
        {
            engine.GetSoundChannelByIndex(channel).Volume = 0;
            if (engine.GetSoundChannelByIndex(channel) is XSharp.Engine.Sound.NAudioSoundChannel output)
                output.Muted = true;
        }
        string outputPath = Path.Combine(Path.GetTempPath(), "xsharp-wall-contact-" + Guid.NewGuid().ToString("N") + ".csv");
        using var csv = new StreamWriter(outputPath);
        csv.WriteLine("frame,input,x,y,vx,vy,state,animation,animation_frame,landed,blocked_left,blocked_right,previous_contact,walking,dashing");
        var contact = typeof(Player).GetProperty("PreviousHorizontalContact", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int blockedWalkingStreak = 0, maximumBlockedWalkingStreak = 0;
        void Row(int frame, Keys input)
        {
            var player = engine.Player;
            csv.WriteLine(string.Join(',', frame, (int)input, player.Origin.X.RawValue, player.Origin.Y.RawValue,
                player.Velocity.X.RawValue, player.Velocity.Y.RawValue, player.State, player.CurrentAnimation?.Name,
                player.CurrentAnimation?.CurrentFrame, player.Landed, player.BlockedLeft, player.BlockedRight,
                contact?.GetValue(player), player.Walking, player.Dashing));
            bool heldAgainstWall = (input & Keys.LEFT) != 0 && player.BlockedLeft
                || (input & Keys.RIGHT) != 0 && player.BlockedRight;
            blockedWalkingStreak = player.Landed && player.Walking && heldAgainstWall
                ? blockedWalkingStreak + 1 : 0;
            maximumBlockedWalkingStreak = System.Math.Max(maximumBlockedWalkingStreak, blockedWalkingStreak);
        }
        Row(0, Keys.NONE);
        engine.Demo.StartInputPlayback(movie);
        for (int frame = 0; frame < movie.FrameCount; frame++)
        {
            BaseEngine.RunSingleFrame();
            Row(frame + 1, movie[frame]);
        }
        Console.WriteLine(JsonSerializer.Serialize(new { wallContactMovie = true, path = Path.GetFullPath(path),
            frames = movie.FrameCount, output = outputPath, movie.EngineBuild, runtimeBuild = host.BuildId,
            crossBuild = movie.EngineBuild != host.BuildId, muted = true, inputOrPositionCorrection = false,
            maximumBlockedWalkingStreak, passed = maximumBlockedWalkingStreak <= 1 }));
        // Native control consumes the final side contact on the next update.
        // A second consecutive grounded walking update is the reported failure.
        return maximumBlockedWalkingStreak <= 1 ? 0 : 1;
    }
}
