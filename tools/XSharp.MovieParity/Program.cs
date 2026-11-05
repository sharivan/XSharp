using System.Dynamic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

public sealed class MovieParityEngine : DX9Engine
{
    public static string SourceRom { get; set; } = "";
    public Keys Input { get; set; }
    protected override Keys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
    protected override void LoadInitialLevel() => LoadLevel(SourceRom, 2, 1);
}

internal static class Program
{
    private const string RomSha1 = "637079014421563283CDED6AEAA0604597B2E33C";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private sealed record Original(int Frame, int Lag, int Stage, int Mode, int ModeSubstate,
        int X, int Y, int VX, int VY, int Gravity, int State, int Substate, int Health, int CameraX, int CameraY);

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length < 4 || (args.Length - 4) % 2 != 0)
        {
            Console.Error.WriteLine("Usage: XSharp.MovieParity <movie.bk2> <X2-USA.sfc> <capture/frames.csv> <empty-output-directory> [--frames count] [--verify-state-at frame]");
            return 1;
        }
        string? previousProfile = Environment.GetEnvironmentVariable("XSHARP_PHYSICS");
        Environment.SetEnvironmentVariable("XSHARP_PHYSICS", "x2");
        string output = Path.GetFullPath(args[3]);
        string previousDirectory = Environment.CurrentDirectory;
        bool ownsOutput = false;
        try
        {
            string moviePath = Path.GetFullPath(args[0]), rom = Path.GetFullPath(args[1]), reference = Path.GetFullPath(args[2]);
            var options = new Dictionary<string, int>();
            for (int i = 4; i < args.Length; i += 2)
            {
                Require(args[i] is "--frames" or "--verify-state-at", "Unknown option.");
                Require(options.TryAdd(args[i], int.Parse(args[i + 1], CultureInfo.InvariantCulture)), "Duplicate option.");
            }
            var movie = Bk2MovieFile.Read(moviePath);
            int framesToRun = options.GetValueOrDefault("--frames", movie.FrameCount);
            int? stateFrame = options.TryGetValue("--verify-state-at", out int sf) ? sf : null;
            Require(framesToRun > 0 && framesToRun <= movie.FrameCount, "Frame limit must be inside the movie.");
            Require(stateFrame == null || stateFrame >= 0 && stateFrame + 20 <= framesToRun, "State verification requires 20 following input frames.");
            Require(movie.Headers.GetValueOrDefault("SHA1") == RomSha1, "Movie must identify the documented X2 USA ROM.");
            byte[] bytes = File.ReadAllBytes(rom);
            var romPayload = bytes.Length % 0x8000 == 512 ? bytes.AsSpan(512) : bytes.AsSpan();
            Require(Convert.ToHexString(SHA1.HashData(romPayload)) == RomSha1, "Wrong ROM revision.");
            using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(reference)!, "metadata.json")));
            Require(metadata.RootElement.GetProperty("movie_sha256").GetString() == Hash(moviePath), "Reference belongs to a different movie.");
            Require(metadata.RootElement.GetProperty("trace_sha256").GetString() == Hash(reference), "Reference trace hash differs from its metadata.");
            var rows = ReadReference(reference);
            Require(rows.Length == movie.FrameCount + 1 && rows.Select((row, index) => row.Frame == index).All(value => value), "Capture must include frame zero and every input frame.");
            Require(rows.All(row => row.Lag == 0 && row.Stage == 2 && row.Mode == 4 && row.ModeSubstate == 4), "This initial-state adapter currently supports uninterrupted Sponge gameplay only.");
            var initial = rows[0];
            Require(initial.State == 0 && initial.Substate == 2 && initial.VX == 0 && initial.VY == 0 && movie[0] == Keys.NONE,
                "Initial-state adapter requires an idle standing player with released controls.");
            Require(!Directory.Exists(output) || !Directory.EnumerateFileSystemEntries(output).Any(), "Choose an absent or empty output directory.");
            Directory.CreateDirectory(output);
            ownsOutput = true;
            // The native backend locates shaders/audio relative to its executable, independent of the caller's cwd.
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            MovieParityEngine.SourceRom = rom;
            using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
            dynamic init = new ExpandoObject(); init.control = form;
            BaseEngine.Initialize<MovieParityEngine>(init, new IGameContentModule[] { new XSharp.Enemies.X2.X2EnemiesModule() });
            var engine = (MovieParityEngine)BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            Require(engine.Player.Alive && engine.Player.Standing, "X2 stage/player did not finish normal spawn.");
            for (int channel = 0; channel < 8; channel++) engine.GetSoundChannelByIndex(channel).Volume = 0;

            // Explicit player-state alignment only. No SNES core state or RNG/actor state is converted.
            engine.HealthCapacity = initial.Health;
            engine.Player.Health = initial.Health;
            engine.Player.Direction = Direction.RIGHT;
            engine.Player.SetStandState();
            typeof(Player).GetMethod("ResetKeys", Private)!.Invoke(engine.Player, null);
            engine.Player.Origin = (FixedSingle.FromSubpixels(initial.X), FixedSingle.FromSubpixels(initial.Y));
            engine.Player.Velocity = Vector.NULL_VECTOR;
            engine.Camera.LeftTop = (initial.CameraX, initial.CameraY);
            Console.WriteLine($"Aligned movie frame 0 at {engine.Player.Origin}; grounded={engine.Player.Landed}; stage=2, checkpoint=1.");

            var differences = new List<object>();
            int? firstDifference = null;
            int? firstPositionDifference = null;
            int? firstVelocityDifference = null;
            int? firstDyingFrame = null;
            int? firstNotAliveFrame = null;
            int exactFrames = 0;
            byte[]? snapshot = null;
            var expectedReplay = new List<(Vector Origin, Vector Velocity)>();
            long maximumXError = 0, maximumYError = 0;
            using var csv = new StreamWriter(Path.Combine(output, "comparison.csv"));
            csv.WriteLine("frame,input,original_x,original_y,original_vx,original_vy,xsharp_x,xsharp_y,xsharp_vx,xsharp_vy,dx,dy,dvx,dvy,original_state,original_substate,xsharp_state,alive,landed,blocked_up,blocked_left,blocked_right,camera_x,camera_y,x_residue,y_residue,vx_residue,vy_residue");
            for (int frame = 0; frame <= framesToRun; frame++)
            {
                Keys input = frame == 0 ? Keys.NONE : movie[frame - 1];
                if (frame > 0)
                {
                    engine.Input = input;
                    long before = engine.FrameCounter;
                    BaseEngine.RunSingleFrame();
                    Require(engine.FrameCounter == before + 1, "The host did not execute exactly one simulation tick for this movie input.");
                }
                var expected = rows[frame];
                var player = engine.Player;
                if (frame == stateFrame)
                {
                    using var state = new MemoryStream();
                    engine.Serialize(new BinaryWriter(state));
                    snapshot = state.ToArray();
                }
                if (stateFrame.HasValue && frame > stateFrame && frame <= stateFrame + 20)
                    expectedReplay.Add((player.Origin, player.Velocity));
                if (player.Dying) firstDyingFrame ??= frame;
                if (!player.Alive) firstNotAliveFrame ??= frame;
                int x = Subpixels(player.Origin.X), y = Subpixels(player.Origin.Y), vx = Subpixels(player.Velocity.X), vy = -Subpixels(player.Velocity.Y);
                long dx = (long)x - expected.X, dy = (long)y - expected.Y, dvx = (long)vx - expected.VX, dvy = (long)vy - expected.VY;
                maximumXError = System.Math.Max(maximumXError, System.Math.Abs(dx));
                maximumYError = System.Math.Max(maximumYError, System.Math.Abs(dy));
                int xr = player.Origin.X.RawValue & 255, yr = player.Origin.Y.RawValue & 255;
                int vxr = player.Velocity.X.RawValue & 255, vyr = player.Velocity.Y.RawValue & 255;
                bool positionMatches = dx == 0 && dy == 0 && xr == 0 && yr == 0;
                bool velocityMatches = dvx == 0 && dvy == 0 && vxr == 0 && vyr == 0;
                if (!positionMatches) firstPositionDifference ??= frame;
                if (!velocityMatches) firstVelocityDifference ??= frame;
                bool exact = positionMatches && velocityMatches;
                if (exact) exactFrames++;
                else
                {
                    firstDifference ??= frame;
                    if (differences.Count < 20) differences.Add(new { frame, input = input.ToString(), dx, dy, dvx, dvy, originalState = expected.State, originalSubstate = expected.Substate, xsharpState = player.State.ToString() });
                }
                csv.WriteLine(FormattableString.Invariant($"{frame},{(int)input},{expected.X},{expected.Y},{expected.VX},{expected.VY},{x},{y},{vx},{vy},{dx},{dy},{dvx},{dvy},{expected.State},{expected.Substate},{player.State},{player.Alive},{player.Landed},{player.BlockedUp},{player.BlockedLeft},{player.BlockedRight},{Subpixels(engine.Camera.Left)},{Subpixels(engine.Camera.Top)},{xr},{yr},{vxr},{vyr}"));
                if (frame % 600 == 0) { csv.Flush(); Console.WriteLine($"Movie frame {frame}/{movie.FrameCount}; first difference={firstDifference?.ToString() ?? "none"}."); }
            }
            csv.Flush();
            if (snapshot != null)
            {
                using var state = new MemoryStream(snapshot);
                engine.Deserialize(new BinaryReader(state));
                for (int step = 0; step < expectedReplay.Count; step++)
                {
                    engine.Input = movie[stateFrame!.Value + step];
                    BaseEngine.RunSingleFrame();
                    Require(expectedReplay[step] == (engine.Player.Origin, engine.Player.Velocity), $"State restoration diverged at replay update {step}.");
                }
                Console.WriteLine($"PASS {expectedReplay.Count}-update replay from movie frame {stateFrame} after the continuous capture.");
            }
            var report = new
            {
                status = firstDifference == null ? "player-observables-match" : "diverged",
                movie = Path.GetFileName(moviePath), movieSha256 = Hash(moviePath), romSha1 = RomSha1,
                referenceSha256 = Hash(reference), engineBuild = typeof(BaseEngine).Assembly.ManifestModule.ModuleVersionId,
                movieInputFrames = movie.FrameCount, inputFrames = framesToRun, comparedStates = framesToRun + 1, exactFrames, firstDifference, firstPositionDifference, firstVelocityDifference, firstDyingFrame, firstNotAliveFrame,
                maximumXErrorSubpixels = maximumXError, maximumYErrorSubpixels = maximumYError,
                firstDifferences = differences,
                initialization = new { stage = 2, checkpoint = 1, warmupFrames = 420, playerX = initial.X, playerY = initial.Y, facing = "right", health = initial.Health },
                stateVerification = new { frame = stateFrame, updates = expectedReplay.Count, passed = snapshot != null },
                scope = "Continuous original inputs, one setup at frame zero, no per-frame position correction. Exact comparison of X/Y/VX/VY only; original VY is positive up. Actor state, RNG, animations, camera and native BizHawk state are not equivalent or certified."
            };
            File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Require(Hash(moviePath) == metadata.RootElement.GetProperty("movie_sha256").GetString(), "Source movie changed during playback.");
            Console.WriteLine($"Completed {framesToRun} input frames. First difference: {firstDifference?.ToString() ?? "none"}. Report: {output}");
            return firstDifference == null ? 0 : 2;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            if (ownsOutput) File.WriteAllText(Path.Combine(output, "error.txt"), error.ToString());
            return 1;
        }
        finally { BaseEngine.DisposeEngine(); Environment.SetEnvironmentVariable("XSHARP_PHYSICS", previousProfile); Environment.CurrentDirectory = previousDirectory; }
    }

    private static Original[] ReadReference(string path)
    {
        var lines = File.ReadAllLines(path);
        Require(lines[0] == "frame,lag,stage,mode,mode_substate,x,y,vx,vy,gravity,state,substate,health,camera_x,camera_y", "Unsupported reference CSV schema.");
        return lines.Skip(1).Select(line =>
        {
            var v = line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray();
            Require(v.Length == 15, "Malformed reference row.");
            return new Original(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7], v[8], v[9], v[10], v[11], v[12], v[13], v[14]);
        }).ToArray();
    }
    private static int Subpixels(FixedSingle value) => value.RawValue >> 8;
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
