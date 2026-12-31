using System.Diagnostics;
using System.Globalization;
using XSharp.Engine;

namespace XSharp.Tests;

// Use the same clock, frame boundaries and CSV precision for both DX9 scenes.
internal static class StagePassTrace
{
    internal readonly record struct Device(int Presents, long PresentTicks, int Draws, int Reads);
    internal readonly record struct Frame(int Visit, long FrameNumber, byte? Level, int CameraX,
        long Ticks, Device Delta);

    internal static Frame Capture(BaseEngine game, int visit, Action advance, Func<Device> sample, Func<byte?> readLevel)
    {
        Device before = sample();
        long start = Stopwatch.GetTimestamp();
        advance();
        long ticks = Stopwatch.GetTimestamp() - start;
        Device after = sample();
        var delta = new Device(after.Presents - before.Presents, after.PresentTicks - before.PresentTicks,
            after.Draws - before.Draws, after.Reads - before.Reads);
        return new(visit, game.FrameCounter, readLevel(), game.Camera.Left.Floor(), ticks, delta);
    }

    internal static void Write(TextWriter output, Frame[] frames, string level, string draws, Func<int, string> phase)
    {
        output.WriteLine($"visit,frame,phase,{level},camera_x,frame_ms,present_ms,presents,{draws},pass_reads");
        foreach (Frame frame in frames)
        {
            var d = frame.Delta;
            output.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{frame.Visit},{frame.FrameNumber},{phase(frame.Visit)},{frame.Level},{frame.CameraX},{Ms(frame.Ticks):F6},{Ms(d.PresentTicks):F6},{d.Presents},{d.Draws},{d.Reads}"));
        }
    }

    private static double Ms(long ticks) => 1000.0 * ticks / Stopwatch.Frequency;

    internal static string Summary(Frame[] frames)
    {
        long[] times = frames.Select(f => f.Ticks).Order().ToArray();
        double P(int percentile) => Ms(times[(times.Length * percentile + 99) / 100 - 1]);
        int over = times.Count(ticks => Ms(ticks) > 1000.0 / 60.0);
        return string.Create(CultureInfo.InvariantCulture,
            $"{times.Length} frames, median {P(50):F3} ms, p95 {P(95):F3} ms, p99 {P(99):F3} ms, max {P(100):F3} ms, {over} above 16.67 ms");
    }
}
