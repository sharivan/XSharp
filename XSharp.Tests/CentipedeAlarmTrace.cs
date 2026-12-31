using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using Xunit;
using static XSharp.Tests.StagePassTrace;

namespace XSharp.Tests;

internal static class CentipedeAlarmTrace
{
    internal const int Baseline = 60;
    internal const int Duration = 36;

    internal static Frame[] Measure(BaseEngine game, StageVariant route, Action advance, Func<Device> sample)
    {
        Assert.Equal(route == StageVariant.X2Final, game.X2FinalStage);
        var frames = new Frame[Baseline + Duration];
        long first = game.FrameCounter;
        for (int i = 0; i < Baseline; i++)
            frames[i] = Capture(game, i - Baseline, advance, sample, static () => null);

        // Keep the same scripted entry as the 4x composition regression.
        game.Camera.FocusOn = null!;
        game.Camera.StopMoving();
        game.Camera.NoConstraints = true;
        game.Camera.LeftTop = (704, 272);
        game.Player.NoClip = true;
        game.Player.Origin = (720, 376);
        Assert.Single(game.Entities.OfType<CameraEventSpawner>()).RestartScan();
        game.CompleteGameplaySpawns();
        var entity = Assert.Single(game.AliveEntities.Where(e => e is IX2SpotlightColor));
        var light = (IX2SpotlightColor)entity;
        Func<byte?> readLevel = () => light.AlarmRed;
        var positions = new int[Duration];
        for (int t = 0; t < Duration; t++)
        {
            if (t == 2) game.Player.Origin = entity.Origin;
            frames[Baseline + t] = Capture(game, t, advance, sample, readLevel);
            positions[t] = entity.Origin.X.Floor();
        }

        // Validate after the timed sequence so assertions cannot affect the interval.
        foreach (var frame in frames)
        {
            int t = frame.Visit;
            Assert.Equal(first + Baseline + t + 1, frame.FrameNumber);
            if (t < 0) continue;
            Assert.Equal(704, frame.CameraX);
            Assert.Equal(t < 2 ? 826 + t : 828, positions[t]);
            byte? expected = t < 2 ? null : t < 4 ? (byte)0 : (byte)((t - 3) & 31);
            Assert.Equal(expected, frame.Level);
        }
        return frames;
    }

    internal static void CheckPasses(Frame[] frames, bool readback)
    {
        Assert.Equal(31, frames.Count(f => f.Level is > 0));
        foreach (var frame in frames)
        {
            Assert.Equal(1, frame.Delta.Presents);
            int passes = frame.Level is > 0 ? 3 : 0;
            Assert.Equal(readback ? passes : 0, frame.Delta.Reads);
            Assert.Equal(readback ? 0 : passes, frame.Delta.Draws);
        }
    }

    internal static void Write(TextWriter output, Frame[] frames) =>
        StagePassTrace.Write(output, frames, "red", "alarm_draws", visit => visit switch
        {
            < 0 => "baseline", < 2 => "sweep", < 4 => "contact", < 35 => "alarm", _ => "wrap"
        });
}
