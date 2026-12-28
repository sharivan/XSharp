using System.Dynamic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using System.IO.Compression;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

public sealed class MovieParityEngine : DX9Engine
{
    protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
        => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
    public static string SourceRom { get; set; } = "";
    public static ushort SourceStage { get; set; }
    public static ushort SourceCheckpoint { get; set; }
    public Keys Input { get; set; }
    protected override Keys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
    protected override void LoadInitialLevel()
    {
        UseOriginalObjectSlots = true;
        PlayerPhysics = PlayerPhysicsProfile.MegaManX2 with { AllowHeldDashGroundJumps = false };
        LoadLevel(SourceRom, SourceStage, SourceCheckpoint);
    }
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
        XSharp.RomCompatibility.Registration.Enable();
        if (args.Length < 4 || (args.Length - 4) % 2 != 0)
        {
            Console.Error.WriteLine("Usage: XSharp.MovieParity <movie.bk2> <X2-USA.sfc> <capture/frames.csv> <empty-output-directory> [--frames last-frame] [--start-frame frame] [--verify-state-at frame] [--reference-cadence 0|1]");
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
                Require(args[i] is "--frames" or "--start-frame" or "--verify-state-at" or "--reference-cadence", "Unknown option.");
                Require(options.TryAdd(args[i], int.Parse(args[i + 1], CultureInfo.InvariantCulture)), "Duplicate option.");
            }
            int cadenceOption = options.GetValueOrDefault("--reference-cadence");
            Require(cadenceOption is 0 or 1, "Reference cadence must be 0 or 1.");
            bool referenceCadence = cadenceOption == 1;
            var movie = Bk2MovieFile.Read(moviePath);
            int framesToRun = options.GetValueOrDefault("--frames", movie.FrameCount);
            int startFrame = options.GetValueOrDefault("--start-frame");
            int? stateFrame = options.TryGetValue("--verify-state-at", out int sf) ? sf : null;
            Require(framesToRun > 0 && framesToRun <= movie.FrameCount, "Frame limit must be inside the movie.");
            Require(startFrame >= 0 && startFrame < framesToRun, "Start frame must precede the last compared frame.");
            Require(stateFrame == null || stateFrame >= startFrame && stateFrame + 20 <= framesToRun, "State verification requires 20 following input frames inside the compared interval.");
            Require(movie.Headers.GetValueOrDefault("SHA1") == RomSha1, "Movie must identify the documented X2 USA ROM.");
            byte[] bytes = File.ReadAllBytes(rom);
            var romPayload = bytes.Length % 0x8000 == 512 ? bytes.AsSpan(512) : bytes.AsSpan();
            Require(Convert.ToHexString(SHA1.HashData(romPayload)) == RomSha1, "Wrong ROM revision.");
            using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(reference)!, "metadata.json")));
            Require(metadata.RootElement.GetProperty("movie_sha256").GetString() == Hash(moviePath), "Reference belongs to a different movie.");
            Require(metadata.RootElement.GetProperty("trace_sha256").GetString() == Hash(reference), "Reference trace hash differs from its metadata.");
            var rows = ReadReference(reference);
            Require(rows.Length == movie.FrameCount + 1 && rows.Select((row, index) => row.Frame == index).All(value => value), "Capture must include frame zero and every input frame.");
            var initial = rows[startFrame];
            Require(rows.Skip(startFrame).All(row => row.Stage == initial.Stage), "Stage transitions require a separate initial-state adapter.");
            Require(initial.Mode == 4 && initial.ModeSubstate == 4, "Start frame must be normal gameplay; use an explicit --start-frame for movies beginning during stage entry.");
            byte[]? sceneMemory = null;
            if (metadata.RootElement.TryGetProperty("scene_memory", out var sceneMetadata))
            {
                Require(sceneMetadata.GetProperty("layout").GetString() == "x2-usa-low-wram-v1" &&
                    sceneMetadata.GetProperty("domain").GetString() == "WRAM" &&
                    sceneMetadata.GetProperty("first_address").GetInt32() == 0 &&
                    sceneMetadata.GetProperty("bytes_per_frame").GetInt32() == X2SceneMemory.BytesPerFrame &&
                    sceneMetadata.GetProperty("first_frame").GetInt32() == 0 &&
                    sceneMetadata.GetProperty("frame_count").GetInt32() == rows.Length, "Unsupported scene-memory layout.");
                string sceneName = sceneMetadata.GetProperty("file").GetString()!;
                Require(Path.GetFileName(sceneName) == sceneName, "Scene-memory name must be a sibling filename.");
                string scenePath = Path.Combine(Path.GetDirectoryName(reference)!, sceneName);
                Require(Hash(scenePath) == sceneMetadata.GetProperty("sha256").GetString(), "Scene-memory hash mismatch.");
                sceneMemory = File.ReadAllBytes(scenePath);
                Require(sceneMemory.Length == rows.Length * X2SceneMemory.BytesPerFrame, "Truncated scene-memory trace.");
            }
            Require(!referenceCadence || sceneMemory != null, "Reference cadence requires independently captured logic counters.");
            bool[] sourceTick = Enumerable.Repeat(true, rows.Length).ToArray();
            if (sceneMemory != null)
                for (int frame = startFrame + 1; frame <= framesToRun; frame++)
                {
                    int difference = (sceneMemory[frame * X2SceneMemory.BytesPerFrame + 0x9CC] - sceneMemory[(frame - 1) * X2SceneMemory.BytesPerFrame + 0x9CC]) & 255;
                    Require(difference is 0 or 1, "Unsupported native logic-counter discontinuity.");
                    sourceTick[frame] = difference != 0;
                }
            bool RunTick(int frame) => !referenceCadence || sourceTick[frame];
            Require(initial.State == 0 && initial.Substate == 2 && initial.VX == 0 && initial.VY == 0 && movie[startFrame] == Keys.NONE && (startFrame == 0 || movie[startFrame - 1] == Keys.NONE),
                "Initial-state adapter requires an idle standing player with released controls.");
            Require(sceneMemory != null || initial.Stage == 2 && startFrame == 0, "Other stages and restricted clips require source scene memory for the initial checkpoint and facing.");
            ReadOnlySpan<byte> initialMemory = sceneMemory == null ? default : sceneMemory.AsSpan(startFrame * X2SceneMemory.BytesPerFrame, X2SceneMemory.BytesPerFrame);
            Require(initial.Stage is >= 0 and <= 12, "Unsupported X2 stage.");
            Require(sceneMemory == null || initialMemory[0x1FAD] == initial.Stage, "Initial native stage disagrees with the frame CSV.");
            int checkpoint = sceneMemory == null ? 1 : initialMemory[0x1FB4];
            Direction facing = sceneMemory == null || (initialMemory[0x9E9] & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT;
            X2CameraLimits? initialCameraLimits = sceneMemory == null ? null : X2SceneMemory.DecodeCameraLimits(initialMemory);
            int[]? sourceRngCalls = ReadRngCallCounts(metadata.RootElement, reference, movie.FrameCount);
            Require(!Directory.Exists(output) || !Directory.EnumerateFileSystemEntries(output).Any(), "Choose an absent or empty output directory.");
            Directory.CreateDirectory(output);
            ownsOutput = true;
            // The native backend locates shaders/audio relative to its executable, independent of the caller's cwd.
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            MovieParityEngine.SourceRom = rom;
            MovieParityEngine.SourceStage = checked((ushort)initial.Stage);
            MovieParityEngine.SourceCheckpoint = checked((ushort)checkpoint);
            using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
            dynamic init = new ExpandoObject(); init.control = form;
            BaseEngine.Initialize<MovieParityEngine>(init, new IGameContentModule[] { new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true }, new XSharp.Gameplay.X2.X2GameplayModule { EnableNativeBuster = true, EnableNativeDust = true,EnableNativePlayerAnimation=true, EnableNativeCameraBounds=true } });
            var engine = (MovieParityEngine)BaseEngine.Engine;
            engine.CameraFocusScreenBounds = (128, 96, 0, 32);
            engine.UpdatePlayerWeaponsAfterPlayer = true;
            // The checkpoint warmup precedes the one-time native slot import.
            // Its proximity enemies must never claim the clip's initial slots.
            var placements = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Enemy>()
                .Where(e => sceneMemory != null && e.SpawnOnNear).ToArray();
            foreach (var enemy in placements) enemy.SpawnOnNear = false;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            foreach (var enemy in placements) enemy.SpawnOnNear = true;
            Require(engine.Player.Alive && engine.Player.Standing, "X2 stage/player did not finish normal spawn.");
            for (int channel = 0; channel < 8; channel++) engine.GetSoundChannelByIndex(channel).Volume = 0;

            // One explicit clip initialization, not conversion of a native emulator save state.
            // Actor slot storage is imported below; unsupported actor controllers are still reported as unmapped.
            engine.HealthCapacity = initial.Health;
            engine.Player.Health = initial.Health;
            engine.Player.Direction = facing;
            engine.Player.SetStandState();
            typeof(Player).GetMethod("ResetKeys", Private)!.Invoke(engine.Player, null);
            engine.Player.Origin = (FixedSingle.FromSubpixels(initial.X), FixedSingle.FromSubpixels(initial.Y));
            engine.Player.Velocity = Vector.NULL_VECTOR;
            if (initialCameraLimits is { } limits)
                engine.CameraConstraintsBox = (limits.MinX, limits.MinY,
                    limits.MaxX - limits.MinX + engine.Camera.Width,
                    limits.MaxY - limits.MinY + engine.Camera.Height);
            // LeftTop's setter is ignored while FocusOn is set. SetOrigin performs the one initial alignment directly.
            engine.Camera.SetOrigin(new Vector(initial.CameraX, initial.CameraY) +
                new Vector(engine.Camera.Width, engine.Camera.Width) * FixedSingle.HALF, false);
            engine.Camera.StopMoving();
            if (sceneMemory != null)
            {
                // The checkpoint's warmup uses a different initial graphics set.
                // Import it once alongside the other source initial scene state.
                engine.ObjectTile=initialMemory[0x1F18];
                engine.RNG.UpdateSeed(X2SceneMemory.Decode(initialMemory).RngSeed);
                // Levels without implemented placed enemies have no enemy dispatcher.
                foreach (var dispatcher in engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>())
                    dispatcher.ImportInitialEnemyPool(initialMemory);
                engine.Entities.OfType<XSharp.Gameplay.X2.PlayerWeaponController>().Single()
                    .ImportInitialState(initialMemory);
                engine.Entities.OfType<XSharp.Gameplay.X2.PlayerAnimationController>().Single()
                    .ImportInitialState(initialMemory);
                engine.Entities.OfType<XSharp.Gameplay.X2.CameraBoundsController>().Single()
                    .ImportInitialState(initialMemory);
                foreach (var pool in engine.Entities.OfType<SnesObjectPoolController>())
                    pool.Pool.ImportInitialState(initialMemory);
            }
            Console.WriteLine($"Aligned movie frame {startFrame} at {engine.Player.Origin}; grounded={engine.Player.Landed}; stage={initial.Stage}, checkpoint={checkpoint}.");

            var differences = new List<object>();
            int? firstDifference = null;
            int? firstPositionDifference = null;
            int? firstVelocityDifference = null;
            int? firstDyingFrame = null;
            int? firstNotAliveFrame = null;
            int exactFrames = 0;
            int? firstCameraDifference = null, firstRngDifference = null, firstAccelerationDifference = null;
            int? firstPlayerHealthDifference = null;
            int? firstRngCallCountDifference = null;
            int rngFrame = 0, rngCalls = 0, totalRngCalls = 0;
            int? firstCameraVelocityDifference = null, firstCameraAccelerationDifference = null;
            var originalDispatches = new Dictionary<string, int>();
            var layers = new MovieLayerAudit();
            var nativeEnemyAudit = new X2EnemyParityAudit();
            var nativeWeaponAudit = new X2WeaponParityAudit();
            var nativeSmallObjectAudit = new X2SmallObjectParityAudit();
            var nativePlayerAnimationAudit=new X2PlayerAnimationParityAudit();
            var unmappedObjectAudit = new X2UnmappedObjectAudit();
            int? firstGraphicsLoadSetDifference=null;
            var originalSkippedLogicFrames = new List<int>();
            var inputStepAudit = sceneMemory == null ? null : new X2InputStepAudit(startFrame);
            byte? previousOriginalLogicCounter = null;
            int previousVX = 0, previousVY = 0, previousCameraX = 0, previousCameraY = 0;
            int previousOriginalCameraVX = 0, previousOriginalCameraVY = 0, previousCameraVX = 0, previousCameraVY = 0;
            byte[]? snapshot = null;
            var expectedReplay = new List<(Vector Origin, Vector Velocity, Vector Camera, ushort Rng, string Actors,int ObjectTile)>();
            long maximumXError = 0, maximumYError = 0;
            using var csv = new StreamWriter(Path.Combine(output, "comparison.csv"));
            using var sceneCsv = new StreamWriter(Path.Combine(output, "scene-comparison.csv"));
            using var sourceActors = CompressedWriter(Path.Combine(output, "original-entities.jsonl.gz"));
            using var engineActors = CompressedWriter(Path.Combine(output, "xsharp-entities.jsonl.gz"));
            using var rngCsv = new StreamWriter(Path.Combine(output, "xsharp-rng-calls.csv"));
            using var graphicsCsv = new StreamWriter(Path.Combine(output,"graphics-comparison.csv"));
            using var cameraBoundsCsv = new StreamWriter(Path.Combine(output, "camera-bounds-comparison.csv"));
            cameraBoundsCsv.WriteLine("frame,original_min_x,original_max_x,original_min_y,original_max_y,xsharp_min_x,xsharp_max_x,xsharp_min_y,xsharp_max_y,original_requested_min_x,original_requested_max_x,original_requested_min_y,original_requested_max_y,xsharp_requested_min_x,xsharp_requested_max_x,xsharp_requested_min_y,xsharp_requested_max_y");
            int? firstCameraBoundsDifference = null, firstCameraRequestDifference = null;
            graphicsCsv.WriteLine("frame,original_load_set,xsharp_load_set,original_graphics_job,original_graphics_task_pending");
            rngCsv.WriteLine("frame,call,seed_before,seed_after");
            void ObserveRng(ushort previous, ushort next)
            {
                rngCalls++; totalRngCalls++;
                rngCsv.WriteLine($"{rngFrame},{rngCalls},{previous},{next}");
            }
            engine.RNG.Advanced += ObserveRng;
            sceneCsv.WriteLine("frame,original_camera_x,original_camera_y,xsharp_camera_x,xsharp_camera_y,original_camera_dx,original_camera_dy,xsharp_camera_dx,xsharp_camera_dy,original_camera_ddx,original_camera_ddy,xsharp_camera_ddx,xsharp_camera_ddy,original_ax,original_ay,xsharp_ax,xsharp_ay,original_rng_seed,xsharp_rng_seed,original_slots,xsharp_entities,original_logic_counter,original_health,xsharp_health_raw,original_rng_calls,xsharp_rng_calls");
            csv.WriteLine("frame,input,original_x,original_y,original_vx,original_vy,xsharp_x,xsharp_y,xsharp_vx,xsharp_vy,dx,dy,dvx,dvy,original_state,original_substate,xsharp_state,alive,landed,blocked_up,blocked_left,blocked_right,camera_x,camera_y,x_residue,y_residue,vx_residue,vy_residue");
            for (int frame = startFrame; frame <= framesToRun; frame++)
            {
                rngFrame = frame; rngCalls = 0;
                Keys input = frame == startFrame ? Keys.NONE : movie[frame - 1];
                long before = engine.FrameCounter;
                if (frame > startFrame)
                {
                    engine.Input = input;
                    if (RunTick(frame)) BaseEngine.RunSingleFrame();
                    Require(engine.FrameCounter == before + (RunTick(frame) ? 1 : 0), "The host did not follow the selected display/logic cadence.");
                }
                if (frame > startFrame && sourceRngCalls != null && sourceRngCalls[frame] != rngCalls)
                    firstRngCallCountDifference ??= frame;
                var expected = rows[frame];
                var player = engine.Player;
                string actors = ObserveEntities(engine);
                engineActors.WriteLine($"{{\"frame\":{frame},\"entities\":{actors}}}");
                var frameMemory = sceneMemory == null ? ReadOnlySpan<byte>.Empty :
                    sceneMemory.AsSpan(frame * X2SceneMemory.BytesPerFrame, X2SceneMemory.BytesPerFrame);
                layers.ObserveFrame(frame, OriginalGame.X2, frameMemory, engine);
                X2SceneObservation? originalScene = frameMemory.IsEmpty ? null : X2SceneMemory.Decode(frameMemory);
                if (originalScene != null)
                {
                    if (frame > startFrame)
                        inputStepAudit!.Observe(frame, expected.Lag, before, engine.FrameCounter,
                            sceneMemory!.AsSpan((frame - 1) * X2SceneMemory.BytesPerFrame, X2SceneMemory.BytesPerFrame), frameMemory);
                    var bounds = X2SceneMemory.DecodeCameraLimits(frameMemory);
                    var requests = X2SceneMemory.DecodeRequestedCameraLimits(frameMemory);
                    var controller = engine.Entities.OfType<XSharp.Gameplay.X2.CameraBoundsController>().Single();
                    var actualBounds = controller.EffectiveBounds; var actualRequests = controller.RequestedBounds;
                    if (bounds != actualBounds) firstCameraBoundsDifference ??= frame;
                    if (requests != actualRequests) firstCameraRequestDifference ??= frame;
                    cameraBoundsCsv.WriteLine($"{frame},{bounds.MinX},{bounds.MaxX},{bounds.MinY},{bounds.MaxY},{actualBounds.MinX},{actualBounds.MaxX},{actualBounds.MinY},{actualBounds.MaxY},{requests.MinX},{requests.MaxX},{requests.MinY},{requests.MaxY},{actualRequests.MinX},{actualRequests.MaxX},{actualRequests.MinY},{actualRequests.MaxY}");
                    unmappedObjectAudit.Observe(frame,originalScene);
                    int nativeLoadSet=sceneMemory![frame*X2SceneMemory.BytesPerFrame+0x1F18];
                    if(nativeLoadSet!=engine.ObjectTile) firstGraphicsLoadSetDifference??=frame;
                    graphicsCsv.WriteLine(FormattableString.Invariant($"{frame},{nativeLoadSet},{engine.ObjectTile},{sceneMemory[frame*X2SceneMemory.BytesPerFrame+0x98]},{sceneMemory[frame*X2SceneMemory.BytesPerFrame+0xF5]}"));
                    nativeEnemyAudit.Observe(frame, frameMemory, engine, layers);
                    nativeWeaponAudit.Observe(frame, frameMemory, engine, layers);
                    nativeSmallObjectAudit.Observe(frame, frameMemory, engine, layers);
                    nativePlayerAnimationAudit.Observe(frame,sceneMemory!.AsSpan(frame*X2SceneMemory.BytesPerFrame,X2SceneMemory.BytesPerFrame),engine);
                    var sourcePlayer = originalScene.Objects.Single(actor => actor.Address == X2SceneMemory.PlayerAddress);
                    Require(sourcePlayer.X == expected.X && sourcePlayer.Y == expected.Y &&
                        originalScene.CameraX == expected.CameraX && originalScene.CameraY == expected.CameraY,
                        "Scene-memory record disagrees with its frame CSV.");
                    sourceActors.WriteLine(JsonSerializer.Serialize(new { frame, scene = originalScene }));
                    if (previousOriginalLogicCounter == originalScene.LogicCounter)
                        originalSkippedLogicFrames.Add(frame);
                    previousOriginalLogicCounter = originalScene.LogicCounter;
                    foreach (var actor in originalScene.Objects.Where(actor => actor.Address != X2SceneMemory.PlayerAddress))
                    {
                        string dispatch = $"{actor.Pool:X4}/{actor.DispatchId:X2}";
                        originalDispatches[dispatch] = originalDispatches.GetValueOrDefault(dispatch) + 1;
                    }
                    if (engine.RNG.Value != originalScene.RngSeed) firstRngDifference ??= frame;
                }
                if (frame == stateFrame)
                {
                    using var state = new MemoryStream();
                    engine.Serialize(new BinaryWriter(state));
                    snapshot = state.ToArray();
                }
                if (stateFrame.HasValue && frame > stateFrame && frame <= stateFrame + 20)
                    expectedReplay.Add((player.Origin, player.Velocity, engine.Camera.LeftTop, engine.RNG.Value, actors,engine.ObjectTile));
                if (player.Dying) firstDyingFrame ??= frame;
                if (!player.Alive) firstNotAliveFrame ??= frame;
                if (player.Health != expected.Health) firstPlayerHealthDifference ??= frame;
                int x = Subpixels(player.Origin.X), y = Subpixels(player.Origin.Y), vx = Subpixels(player.Velocity.X), vy = -Subpixels(player.Velocity.Y);
                int cameraX = Subpixels(engine.Camera.Left), cameraY = Subpixels(engine.Camera.Top);
                if (cameraX != expected.CameraX * 256 || cameraY != expected.CameraY * 256 ||
                    (engine.Camera.Left.RawValue & 255) != 0 || (engine.Camera.Top.RawValue & 255) != 0)
                    firstCameraDifference ??= frame;
                int? ax = frame == startFrame ? null : vx - previousVX, ay = frame == startFrame ? null : vy - previousVY;
                int? originalAX = frame == startFrame ? null : expected.VX - rows[frame - 1].VX;
                int? originalAY = frame == startFrame ? null : expected.VY - rows[frame - 1].VY;
                if (ax != originalAX || ay != originalAY) firstAccelerationDifference ??= frame;
                int? cameraVX = frame == startFrame ? null : cameraX - previousCameraX;
                int? cameraVY = frame == startFrame ? null : cameraY - previousCameraY;
                int? originalCameraVX = frame == startFrame ? null : (expected.CameraX - rows[frame - 1].CameraX) * 256;
                int? originalCameraVY = frame == startFrame ? null : (expected.CameraY - rows[frame - 1].CameraY) * 256;
                int? cameraAX = frame < startFrame + 2 ? null : cameraVX - previousCameraVX;
                int? cameraAY = frame < startFrame + 2 ? null : cameraVY - previousCameraVY;
                int? originalCameraAX = frame < startFrame + 2 ? null : originalCameraVX - previousOriginalCameraVX;
                int? originalCameraAY = frame < startFrame + 2 ? null : originalCameraVY - previousOriginalCameraVY;
                if (cameraVX != originalCameraVX || cameraVY != originalCameraVY) firstCameraVelocityDifference ??= frame;
                if (cameraAX != originalCameraAX || cameraAY != originalCameraAY) firstCameraAccelerationDifference ??= frame;
                sceneCsv.WriteLine(FormattableString.Invariant($"{frame},{expected.CameraX * 256},{expected.CameraY * 256},{cameraX},{cameraY},{originalCameraVX},{originalCameraVY},{cameraVX},{cameraVY},{originalCameraAX},{originalCameraAY},{cameraAX},{cameraAY},{originalAX},{originalAY},{ax},{ay},{originalScene?.RngSeed},{engine.RNG.Value},{originalScene?.Objects.Count},{engine.Entities.Count},{originalScene?.LogicCounter},{expected.Health},{player.Health.RawValue},{sourceRngCalls?[frame]},{rngCalls}"));
                previousVX = vx; previousVY = vy; previousCameraX = cameraX; previousCameraY = cameraY;
                previousCameraVX = cameraVX ?? 0; previousCameraVY = cameraVY ?? 0;
                previousOriginalCameraVX = originalCameraVX ?? 0; previousOriginalCameraVY = originalCameraVY ?? 0;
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
                if (frame % 600 == 0) { csv.Flush(); sceneCsv.Flush(); Console.WriteLine($"Movie frame {frame}/{movie.FrameCount}; first player/camera/RNG differences={firstDifference?.ToString() ?? "none"}/{firstCameraDifference?.ToString() ?? "none"}/{firstRngDifference?.ToString() ?? "none"}."); }
            }
            // Audit only the continuous timeline; the optional rewind is a separate execution.
            engine.RNG.Advanced -= ObserveRng;
            rngCsv.Flush();
            csv.Flush();
            if (snapshot != null)
            {
                using var state = new MemoryStream(snapshot);
                engine.Deserialize(new BinaryReader(state));
                for (int step = 0; step < expectedReplay.Count; step++)
                {
                    engine.Input = movie[stateFrame!.Value + step];
                    if (RunTick(stateFrame.Value + step + 1)) BaseEngine.RunSingleFrame();
                    var actual = (engine.Player.Origin, engine.Player.Velocity, engine.Camera.LeftTop,
                        engine.RNG.Value, ObserveEntities(engine),engine.ObjectTile);
                    if (expectedReplay[step] != actual)
                    {
                        var expectedState = expectedReplay[step];
                        File.WriteAllText(Path.Combine(output, "state-replay-difference.json"), JsonSerializer.Serialize(new
                        {
                            step, movieFrame = stateFrame + step + 1,
                            expected = new { playerX = expectedState.Origin.X.RawValue, playerY = expectedState.Origin.Y.RawValue,
                                vx = expectedState.Velocity.X.RawValue, vy = expectedState.Velocity.Y.RawValue,
                                cameraX = expectedState.Camera.X.RawValue, cameraY = expectedState.Camera.Y.RawValue,
                                rng = expectedState.Rng, actors = JsonSerializer.Deserialize<JsonElement>(expectedState.Actors),objectTile=expectedState.ObjectTile },
                            actual = new { playerX = actual.Item1.X.RawValue, playerY = actual.Item1.Y.RawValue,
                                vx = actual.Item2.X.RawValue, vy = actual.Item2.Y.RawValue,
                                cameraX = actual.Item3.X.RawValue, cameraY = actual.Item3.Y.RawValue,
                                rng = actual.Item4, actors = JsonSerializer.Deserialize<JsonElement>(actual.Item5),objectTile=actual.Item6 }
                        }, new JsonSerializerOptions { WriteIndented = true }));
                        throw new InvalidOperationException($"State restoration diverged at replay update {step}; see state-replay-difference.json.");
                    }
                }
                Console.WriteLine($"PASS {expectedReplay.Count}-update replay from movie frame {stateFrame} after the continuous capture.");
            }
            var report = new
            {
                status = firstDifference == null && firstCameraDifference == null && firstCameraBoundsDifference == null && firstCameraRequestDifference == null && firstRngDifference == null && firstPlayerHealthDifference == null && firstRngCallCountDifference == null &&
                    layers.Player.Different == 0 && layers.MatchedObjects.Different == 0 &&
                    layers.SameLayerOrder.Different == 0 ? "incomplete-scene-parity" : "diverged",
                timingAssistance = new { enabled = referenceCadence, source = referenceCadence ? "independent native logic counter; diagnostic only" : "one engine tick per movie input", skippedDisplayFrames = referenceCadence ? Enumerable.Range(startFrame + 1, framesToRun - startFrame).Where(frame => !sourceTick[frame]).ToArray() : [] },
                movie = Path.GetFileName(moviePath), movieSha256 = Hash(moviePath), romSha1 = RomSha1,
                referenceSha256 = Hash(reference), engineBuild = typeof(BaseEngine).Assembly.ManifestModule.ModuleVersionId,
                movieInputFrames = movie.FrameCount, firstComparedFrame = startFrame, lastComparedFrame = framesToRun,
                excludedPrefixInputFrames = startFrame, inputFrames = framesToRun - startFrame, comparedStates = framesToRun - startFrame + 1, exactFrames, firstDifference, firstPositionDifference, firstVelocityDifference, firstDyingFrame, firstNotAliveFrame,
                maximumXErrorSubpixels = maximumXError, maximumYErrorSubpixels = maximumYError,
                firstDifferences = differences,
                scene = new
                {
                    firstCameraDifference, firstCameraVelocityDifference, firstCameraAccelerationDifference,
                    firstCameraBoundsDifference, firstCameraRequestDifference,
                    firstRngDifference, firstPlayerAccelerationDifference = firstAccelerationDifference, firstPlayerHealthDifference,
                    firstRngCallCountDifference, xsharpRngCalls = totalRngCalls,
                    originalRngCalls = sourceRngCalls?.Skip(startFrame + 1).Take(framesToRun - startFrame).Sum(),
                    originalMemoryCaptured = sceneMemory != null,
                    originalSkippedLogicFrames, inputStepAudit,
                    nativeEnemyAudit, nativeWeaponAudit, nativeSmallObjectAudit,nativePlayerAnimationAudit, layers,
                    unmappedObjectAudit,
                    graphicsLoadSetDiagnostic = new {firstDifference=firstGraphicsLoadSetDifference,scope="Native 1F18 versus engine ObjectTile; task timing and rendered graphics are separate audits."},
                    entityComparison = "partial: Scriver, Aclanda, Aclanda projectiles, native buster weapons, enemy fragments and wall dust have class-specific audits; other actors and effects remain unmapped",
                    originalPoolDispatchObservations = originalDispatches,
                    fullSceneParityPassed = false,
                    cameraDerivatives = "Observed displacement and its first difference, in 1/256 pixel units; the initial clip frame has no derivative and its following frame has no acceleration."
                },
                initialization = new { stage = initial.Stage, checkpoint, movieFrame = startFrame, warmupFrames = 420, playerX = initial.X, playerY = initial.Y,
                    cameraX = initial.CameraX, cameraY = initial.CameraY, cameraFocusScreenX = 128,
                    cameraFocusScreenTop = 96, cameraFocusScreenBottom = 128,
                    rngSeed = sceneMemory == null ? (ushort?)null : X2SceneMemory.Decode(initialMemory).RngSeed,
                    facing = facing.ToString(), health = initial.Health, updatePlayerWeaponsAfterPlayer = engine.UpdatePlayerWeaponsAfterPlayer,
                    updatePlayerPhysicsBeforeActors = engine.UpdatePlayerPhysicsBeforeActors,
                    useOriginalObjectSlots = engine.UseOriginalObjectSlots,
                    allowHeldDashGroundJumps = engine.Player.Physics.AllowHeldDashGroundJumps,
                    initialNativeEnemyAndProjectilePoolsImported = sceneMemory != null && engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>().Any(),
                    initialGraphicsLoadSet=sceneMemory==null ? (int?)null : initialMemory[0x1F18],initialNativeGraphicsLoadSetImported=sceneMemory!=null,
                    initialCameraLimits, cameraBoundsImported = initialCameraLimits != null,
                    pendingCameraLimitInterpolationImported = sceneMemory != null, unsupportedNativeActorControllersImported = false },
                stateVerification = new { frame = stateFrame, updates = expectedReplay.Count, passed = snapshot != null },
                scope = "Continuous original inputs with one initial player/camera/RNG and enemy/projectile-pool alignment. Player motion, observed acceleration, camera positions/derived motion and RNG seeds are compared. Scriver, Aclanda and Aclanda projectile identities, lifecycle, state and animation have explicit comparisons. Native buster weapons have a separate active-state audit; other actors and effects remain unmapped; full-scene parity cannot pass yet. No per-frame state correction. Any reference execution cadence is declared in timingAssistance and cannot certify autonomous pacing."
            };
            File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            nativePlayerAnimationAudit.WriteControlTrace(Path.Combine(output,"player-animation-control.csv"));
            Require(Hash(moviePath) == metadata.RootElement.GetProperty("movie_sha256").GetString(), "Source movie changed during playback.");
            if (referenceCadence) Console.WriteLine("DIAGNOSTIC: native execution cadence supplied by the reference. This cannot certify autonomous whole-scene parity.");
            Console.WriteLine($"Completed {framesToRun - startFrame} input frames ({startFrame}..{framesToRun}). First player/camera/RNG differences: {firstDifference?.ToString() ?? "none"}/{firstCameraDifference?.ToString() ?? "none"}/{firstRngDifference?.ToString() ?? "none"}. First mapped enemy/small-object differences: {nativeEnemyAudit.FirstDifference?.ToString() ?? "none"}/{nativeSmallObjectAudit.FirstDifference?.ToString() ?? "none"}. Whole-scene equivalence remains incomplete. Report: {output}");
            Console.WriteLine($"Native player animation first difference: {nativePlayerAnimationAudit.FirstDifference?.ToString() ?? "none"}.");
            // A player-only match cannot satisfy the required scene/actor/RNG parity contract.
            return 2;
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
    private static int[]? ReadRngCallCounts(JsonElement metadata, string reference, int frameCount)
    {
        if (!metadata.TryGetProperty("rng_calls", out var calls)) return null;
        string name = calls.GetProperty("file").GetString()!;
        Require(Path.GetFileName(name) == name, "RNG call trace must be a sibling filename.");
        Require(calls.GetProperty("entry_address").GetString() == "08CB42" &&
            calls.GetProperty("seed_address").GetString() == "0009D6", "Unsupported RNG call trace.");
        string path = Path.Combine(Path.GetDirectoryName(reference)!, name);
        Require(Hash(path) == calls.GetProperty("sha256").GetString(), "Original RNG call trace hash mismatch.");
        var lines = File.ReadAllLines(path);
        Require(lines.Length > 1 && lines[0] == "frame,seed_before,D,stack,return_pc", "Unsupported RNG call CSV.");
        var counts = new int[frameCount + 1];
        int previousFrame = 1;
        foreach (var line in lines.Skip(1))
        {
            var values = line.Split(',').Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray();
            Require(values.Length == 5 && values[0] >= previousFrame && values[0] <= frameCount &&
                values[1] is >= 0 and <= ushort.MaxValue && values[2] is >= 0 and <= ushort.MaxValue &&
                values[3] is >= 0 and <= ushort.MaxValue && values[4] is >= 0 and <= 0xFFFFFF, "Invalid RNG call row.");
            counts[values[0]]++; previousFrame = values[0];
        }
        return counts;
    }
    private static StreamWriter CompressedWriter(string path) => new(new GZipStream(File.Create(path), CompressionLevel.Fastest));
    private static string ObserveEntities(BaseEngine engine) => JsonSerializer.Serialize(engine.Entities.OrderBy(entity => entity.Index).Select(entity => new
    {
        entity.Index, entity.SpawnFrame, type = entity.GetType().FullName, entity.Name,
        entity.Alive, entity.Dead, entity.Spawning, entity.MarkedToRemove, entity.FrameCounter, direction = (int)entity.Direction,
        xRaw = entity.Origin.X.RawValue, yRaw = entity.Origin.Y.RawValue,
        vxRaw = entity is Sprite sprite ? (int?)sprite.Velocity.X.RawValue : null,
        vyRaw = entity is Sprite moving ? (int?)moving.Velocity.Y.RawValue : null,
        healthRaw = entity is Sprite health ? (int?)health.Health.RawValue : null,
        invincible = entity is Sprite protectedSprite ? (bool?)protectedSprite.Invincible : null,
        entity.CurrentStateID, state = entity.GetType().GetProperty("State")?.GetValue(entity)?.ToString(),
        nativeSlotAddress = entity.GetType().GetProperty("NativeSlotAddress")?.GetValue(entity),
        visible = entity is Sprite drawn ? (bool?)drawn.Visible : null,
        layer = entity is Sprite spriteLayer ? (int?)spriteLayer.Layer : null,
        order = entity is Sprite spriteOrder ? (int?)spriteOrder.Priority : null,
        originalState = entity.GetType().GetProperty("OriginalState")?.GetValue(entity)
    }));
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}
