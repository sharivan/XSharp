using System.Dynamic;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Keys = XSharp.Engine.Keys;

// This integration probe deliberately uses the normal engine lifecycle, ROM loader and PostThink physics.
// Unit tests cover the renderer-independent controller without creating any native devices.
public sealed class ScriptedEngine : DX9Engine
{
    public Keys Input { get; set; }
    public bool Advance { get; set; } = true;
    protected override Keys ReadFrameInput(out bool nextFrame)
    {
        nextFrame = Advance;
        return Input;
    }
}

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length is < 1 or > 2)
        {
            Console.Error.WriteLine("Usage: XSharp.DemoSmoke <output.bk2> [original-SNES.bk2]");
            return 2;
        }
        string output = Path.GetFullPath(args[0]);
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject();
        initializers.control = form;
        try
        {
            BaseEngine.Initialize<ScriptedEngine>(initializers,
                new XSharp.Engine.Content.IGameContentModule[] { new XSharp.Gameplay.X2.X2GameplayModule(), new XSharp.Enemies.X2.X2EnemiesModule() });
            var engine = (ScriptedEngine)BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            Require(engine.Player?.Alive == true, "Player did not finish spawning.");
            var frames = new List<DemoFrame>();
            engine.DemoFrameCompleted += frames.Add;
            engine.Freeze(8); // Hit-stop ticks still consume input; host frame-advance pauses do not.
            engine.Demo.StartRecording(output);
            long start = engine.FrameCounter;
            for (int frame = 0; frame < 360; frame++)
            {
                engine.Input = frame < 120 ? Keys.RIGHT : frame < 240 ? Keys.LEFT : Keys.NONE;
                if (frame % 90 < 16) engine.Input |= Keys.JUMP;
                if (frame % 120 < 20) engine.Input |= Keys.DASH;
                if (frame % 11 == 0) engine.Input |= Keys.SHOT;
                if (frame is 95 or 105) engine.Input |= Keys.START;
                BaseEngine.RunSingleFrame();
                if (frame % 60 == 0)
                {
                    engine.Advance = false;
                    long held = engine.FrameCounter;
                    int rows = engine.Demo.Position;
                    for (int pause = 0; pause < 3; pause++) BaseEngine.RunSingleFrame();
                    Require(engine.FrameCounter == held && engine.Demo.Position == rows, "A held frame consumed movie input.");
                    engine.Advance = true;
                }
            }
            Require(frames.Count == 360, $"Expected 360 physics observations, got {frames.Count}.");
            var movie = engine.Demo.StopRecording();
            Require(movie.InitialFrame == start && movie.FrameCount == 360, "Wrong recording boundary.");
            var expected = frames.ToArray();
            using (var trace = File.CreateText(output + ".csv"))
            {
                trace.WriteLine(DemoFrame.CsvHeader);
                foreach (var frame in expected) frame.WriteCsv(trace);
            }
            for (int replay = 0; replay < 2; replay++)
            {
                frames.Clear();
                engine.Demo.StartPlayback(output);
                Require(engine.FrameCounter == start, "Initial engine frame was not restored.");
                engine.Input = Keys.SELECT | Keys.UP | Keys.DOWN; // Conflicting live input must be ignored.
                for (int frame = 0; frame < 360; frame++) BaseEngine.RunSingleFrame();
                Require(frames.SequenceEqual(expected), $"Replay {replay} differs at frame {FirstDifference(expected, frames)}.");
                Require(engine.Demo.Mode == DemoMode.Completed, "The movie did not reach EOF.");
                long completed = engine.FrameCounter;
                for (int frame = 0; frame < 5; frame++) BaseEngine.RunSingleFrame();
                Require(engine.FrameCounter == completed && frames.Count == expected.Length, "EOF did not hold the final state.");
                using (var state = new MemoryStream())
                {
                    engine.Serialize(new BinaryWriter(state));
                    state.Position = 0;
                    bool blocked = false;
                    try { engine.Deserialize(new BinaryReader(state)); }
                    catch (InvalidOperationException) { blocked = true; }
                    Require(blocked, "A manual state load was accepted during playback.");
                }
                engine.Demo.StopPlayback();
            }
            Console.WriteLine("PASS 360 recorded ticks, two exact physics/RNG/state replays, held-frame and EOF boundaries.");
            if (args.Length == 2) CheckOriginalMovie(args[1], output + ".bizhawk.bk2");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }

    private static int FirstDifference(DemoFrame[] expected, List<DemoFrame> actual)
    {
        for (int frame = 0; frame < System.Math.Min(expected.Length, actual.Count); frame++)
            if (expected[frame] != actual[frame]) return frame;
        return System.Math.Min(expected.Length, actual.Count);
    }

    private static void CheckOriginalMovie(string path, string output)
    {
        var movie = Bk2MovieFile.Read(path);
        Bk2MovieFile.ExportForBizHawk(output, movie, path);
        var exported = Bk2MovieFile.Read(output);
        Require(exported.FrameCount == movie.FrameCount, "Original BK2 frame count changed.");
        for (int frame = 0; frame < movie.FrameCount; frame++)
            Require(exported[frame] == movie[frame], $"Original BK2 changed at frame {frame}.");
        using var original = ZipFile.OpenRead(path);
        using var result = ZipFile.OpenRead(output);
        foreach (var entry in original.Entries)
        {
            if (entry.FullName == "Input Log.txt" || entry.FullName.StartsWith("XSharp.", StringComparison.Ordinal)) continue;
            using var before = entry.Open();
            using var after = result.GetEntry(entry.FullName)!.Open();
            using var beforeBytes = new MemoryStream();
            using var afterBytes = new MemoryStream();
            before.CopyTo(beforeBytes);
            after.CopyTo(afterBytes);
            Require(beforeBytes.ToArray().SequenceEqual(afterBytes.ToArray()), $"Original BK2 entry changed: {entry.FullName}.");
        }
        Console.WriteLine($"PASS original BK2 import/export, {movie.FrameCount} input rows, core/settings preserved by template.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
