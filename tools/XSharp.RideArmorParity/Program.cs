using System.Dynamic;
using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Keys = XSharp.Engine.Keys;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            if (args.Length < 3) throw new ArgumentException("movie.bk2 reference-directory empty-output-directory [start-frame]");
            string moviePath = Path.GetFullPath(args[0]), reference = Path.GetFullPath(args[1]), output = Path.GetFullPath(args[2]);
            int first = args.Length > 3 ? int.Parse(args[3]) : 0;
            int last = args.Length > 4 ? int.Parse(args[4]) : 1695;
            bool nativeCadence = args.Contains("--native-cadence");
            var movie = Bk2MovieFile.Read(moviePath);
            if (movie.Headers.GetValueOrDefault("SHA1") != "C65216760BA99178100A10D98457CF11496C2097")
                throw new InvalidDataException("This capture adapter requires X1 USA Rev 1.");
            var lines = File.ReadAllLines(Path.Combine(reference, "frames.csv"));
            var columns = lines[0].Split(',');
            var rows = lines.Skip(1).Select(l => l.Split(',')).Select(values => columns.Select((c, i) => (c, values[i])).ToDictionary(p => p.c, p => int.Parse(p.Item2, CultureInfo.InvariantCulture))).ToArray();
            byte[] scene = File.ReadAllBytes(Path.Combine(reference, "scene.bin"));
            if (first < 0 || last < first || last > movie.FrameCount || rows.Length != movie.FrameCount + 1 || scene.Length != rows.Length * 8192)
                throw new InvalidDataException("Expected consecutive frame-zero capture and a bounded movie interval.");
            if (Directory.Exists(output) && Directory.EnumerateFileSystemEntries(output).Any()) throw new IOException("Use an empty output directory.");
            Directory.CreateDirectory(output);
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
            dynamic init = new ExpandoObject(); init.control = form;
            BaseEngine.Initialize(typeof(ReplayEngine), init, new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule(), new X1ObjectsModule(), new XSharp.Bosses.X1.X1BossesModule() },
                new DemoGameManager("X1.RideArmorParity", XSharp.Engine.Levels.LevelDefinition.FromResource("X1/Penguin", System.Reflection.Assembly.Load("XSharpDemo"), "XSharp.Demo.Assets.Levels.Penguin.xlevel")) { InitialCheckpoint = 1 });
            var engine = (ReplayEngine)BaseEngine.Engine;
            engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX with { AllowHeldDashGroundJumps = false };
            for (int c = 0; c < 8; c++) engine.GetSoundChannelByIndex(c).Volume = 0;
            for (int i = 0; i < 420; i++) BaseEngine.RunSingleFrame();
            var initial = rows[first];
            engine.Player.SetStandState(Direction.RIGHT);
            typeof(Player).GetMethod("ResetKeys", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine.Player, null);
            engine.Player.Origin = Position(initial, "x", "y"); engine.Player.Velocity = Vector.NULL_VECTOR;
            engine.Player.Health = initial["health"] & 127;
            engine.RNG.UpdateSeed((ushort)initial["rng"]);
            engine.Camera.SetOrigin(new Vector(initial["camera_x"], initial["camera_y"]) + engine.Camera.Size * FixedSingle.HALF, false);
            engine.Camera.StopMoving();
            // Discard warmup vehicle state before the one-time clip alignment. Placement came from the asset.
            foreach (var old in engine.Entities.OfType<RideArmor>().Where(a => a.Alive && !a.MarkedToRemove).ToArray())
            {
                var parameters = (Dictionary<string, object>)typeof(Entity).GetField("initParams", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(old)!;
                Vector authored = (Vector)parameters["Origin"];
                old.Kill();
                if (initial["state"] != 44)
                {
                    RideArmor replacement = engine.Entities.Create<RideArmor>(new { Origin = authored, NativeEventPlacement = true }); replacement.Place();
                }
            }
            if (initial["state"] == 44)
            {
                RideArmor armor = engine.Entities.Create<RideArmor>(new { Origin = Position(initial, "vehicle_x", "vehicle_y") });
                armor.Spawn(); BaseEngine.RunSingleFrame();
                if (!armor.TryMount(engine.Player)) throw new InvalidOperationException("Mounted initial-state adapter failed.");
                for (int i = 0; i < 200 && armor.Control.State != RideArmorState.Idle; i++) armor.Control.Step(Keys.NONE, Keys.NONE, true, false, false);
                armor.Control.Step(Keys.NONE, Keys.NONE, true, false, false);
                armor.Origin = Position(initial, "vehicle_x", "vehicle_y");
                engine.Player.Origin = Position(initial, "x", "y");
            }
            int[] captures = [0, 95, 132, 170, 215, 258, 300, 340, 370, 371, 376, 393, 452, 515, 616, 658, 691, 766, 820, 912, 985, 1042, 1104, 1182, 1280, 1416, 1472, 1508, 1540, 1595, 1695];
            using var csv = new StreamWriter(Path.Combine(output, "comparison.csv"));
            csv.WriteLine("frame,input,native_x,native_y,xsharp_x,xsharp_y,native_vehicle_x,native_vehicle_y,xsharp_vehicle_x,xsharp_vehicle_y,native_state,xsharp_state,native_vx,native_vy,xsharp_vx,xsharp_vy,native_body_frame,xsharp_body_frame,mounted,landed,blocked_left,blocked_right,blocked_up,igloo_count,native_first_igloo_hp,xsharp_first_igloo_hp,native_rider_frame,xsharp_rider_frame");
            int? firstArmorStateDifference = null; int? firstMountDifference = null;
            int heldUpdates = 0, exactPlayerPositions = 0, exactVehicleMotion = 0;
            for (int f = first; f <= last; f++)
            {
                if (f > first)
                {
                    // Diagnostic assistance only: the game's $0B9C clock can hold while islagged() stays false.
                    if (nativeCadence && scene[f * 8192 + 0xB9C] == scene[(f - 1) * 8192 + 0xB9C]) heldUpdates++;
                    else { engine.Input = movie[f - 1]; BaseEngine.RunSingleFrame(); }
                }
                var native = rows[f]; var armor = engine.Player.MountedVehicle as RideArmor ?? engine.Entities.OfType<RideArmor>().FirstOrDefault(a => a.Alive && !a.MarkedToRemove);
                bool mounted = engine.Player.MountedVehicle != null;
                if ((native["state"] == 44) != mounted) firstMountDifference ??= f;
                if (native["state"] == 44 && armor != null && native["vehicle_state"] != (int)armor.Control.State) firstArmorStateDifference ??= f;
                if (SP(engine.Player.Origin.X) == native["x"] && SP(engine.Player.Origin.Y) == native["y"]) exactPlayerPositions++;
                if (armor != null && SP(armor.Origin.X) == native["vehicle_x"] && SP(armor.Origin.Y) == native["vehicle_y"] && armor.Control.VelocityX == native["vehicle_vx"] && armor.Control.VelocityY == native["vehicle_vy"]) exactVehicleMotion++;
                var rider = engine.Entities.OfType<Sprite>().FirstOrDefault(e => e.Alive && !e.MarkedToRemove && e.GetType().Name == "RideArmorRider");
                var igloo = engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Igloo>().FirstOrDefault(e => e.Alive && !e.MarkedToRemove && e.Origin.X.Floor() == 4816);
                int? nativeIglooHealth = scene[f * 8192 + 0xEE8] != 0 && scene[f * 8192 + 0xEF2] == 0x57 ? scene[f * 8192 + 0xF0F] & 127 : null;
                csv.WriteLine(string.Join(',', new object?[] { f, f == first ? 0 : (int)movie[f - 1], native["x"], native["y"], SP(engine.Player.Origin.X), SP(engine.Player.Origin.Y), native["vehicle_x"], native["vehicle_y"], armor == null ? null : SP(armor.Origin.X), armor == null ? null : SP(armor.Origin.Y), native["vehicle_state"], armor == null ? null : (int)armor.Control.State, native["vehicle_vx"], native["vehicle_vy"], armor?.Control.VelocityX, armor?.Control.VelocityY, native["vehicle_frame"] & 127, armor?.Control.Animation.Frame, mounted, armor?.Landed, armor?.BlockedLeft, armor?.BlockedRight, armor?.BlockedUp, engine.Entities.OfType<XSharp.Engine.Entities.Enemies.Igloo>().Count(e => e.Alive), nativeIglooHealth, igloo?.Health.Floor(), scene[f * 8192 + 0xBBF] & 127, rider?.CurrentAnimation.CurrentFrame }));
                if (f > first && captures.Contains(f))
                {
                    using var surface = engine.Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, Path.Combine(output, $"xsharp-{f}.png"), SharpDX.Direct3D9.ImageFileFormat.Png);
                }
            }
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
            var report = new { movie = Path.GetFileName(moviePath), movieSha256 = Hash(moviePath), referenceTraceSha256 = Hash(Path.Combine(reference, "frames.csv")), referenceSceneSha256 = Hash(Path.Combine(reference, "scene.bin")), frames = movie.FrameCount, startFrame = first, lastFrame = last, initialization = "One-time player/camera/RNG alignment; mounted clip creates one idle armor. Native state is not translated. Enemies retain checkpoint warmup history; engine uses imported USA 1.0 stage assets, movie is Rev 1.", initialOnly = true, nativeCadenceAssistance = nativeCadence, heldUpdates, automaticWholeSceneParity = false, firstMountDifference, firstArmorStateDifference, comparedFrames = last - first + 1, exactPlayerPositions, exactVehicleMotion };
            File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine(JsonSerializer.Serialize(report)); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }
    private static Vector Position(Dictionary<string, int> r, string x, string y) => (FixedSingle.FromSubpixels(r[x]), FixedSingle.FromSubpixels(r[y]));
    private static int SP(FixedSingle n) => n.RawValue >> 8;
    private sealed class ReplayEngine : DX9Engine
    {
        protected override XSharp.Engine.Sound.SoundChannel CreateSoundChannel(float volume = 1)
            => new XSharp.Engine.Sound.NAudioSoundChannel(volume) { Muted = true };
        public Keys Input { get; set; }
        protected override Keys ReadFrameInput(out bool nextFrame) { nextFrame = true; return Input; }
    }
}
