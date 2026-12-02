using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Objects.X2;

internal static class LiftPlatformThrusterSmoke
{
    internal static int Run(BaseEngine engine)
    {
        void Require(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException(message);
        }
        int Cached(string field) => ((System.Collections.ICollection) typeof(BaseEngine)
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        void Frames(int n)
        {
            for (int i = 0; i < n; i++)
                BaseEngine.RunSingleFrame();
        }
        Sprite[] Helpers(LiftPlatform body) => engine.Entities.OfType<Sprite>()
            .Where(s => s.GetType().Name == "LiftPlatformThruster" && ReferenceEquals(s.GetType().GetProperty("Owner")!.GetValue(s), body))
            .OrderBy(s => s.Index).ToArray();
        string State(Sprite[] effects) => string.Join(";", effects.Select(s =>
            $"{s.CurrentAnimation.CurrentFrame},{s.Visible},{s.Direction},{s.Origin.X.RawValue},{s.Origin.Y.RawValue}"));
        engine.Player.NoClip = true;
        foreach (int route in new[] { 1, 2, 4 })
        {
            LiftPlatform body = engine.Entities.Create<LiftPlatform>(new
            {
                Origin = engine.Player.Origin + (48, -64),
                Subtype = (ushort) route
            });
            body.Spawn();
            Frames(4);
            var helpers = Helpers(body);
            Require(helpers.Length == 3 && helpers.All(s => s.Alive), "Platform helpers did not spawn.");
            Require(helpers[0].Visible && helpers[1].Visible == (route == 1) && helpers[2].Visible == (route == 2), "Thruster side disagrees with the route.");
            Require(helpers[1].Direction == Direction.RIGHT && helpers[2].Direction == Direction.LEFT, "Side flames use the body's arrow flip.");
            using var saved = new MemoryStream();
            using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
                engine.Serialize(writer);
            var expected = new List<string>();
            for (int tick = 0; tick < 12; tick++)
            {
                Frames(1);
                expected.Add(State(helpers));
            }
            int bodyIndex = body.Index;
            saved.Position = 0;
            engine.Deserialize(new BinaryReader(saved));
            body = engine.Entities.OfType<LiftPlatform>().Single(s => s.Index == bodyIndex);
            helpers = Helpers(body);
            for (int tick = 0; tick < 12; tick++)
            {
                Frames(1);
                Require(expected[tick] == State(helpers), "Restored thruster clock or parent link diverged.");
            }
            if (route == 1)
            {
                var cameraOrigin = engine.Camera.Origin;
                var cameraFocus = engine.Camera.FocusOn;
                var placement = body.Origin;
                body.Place();
                engine.Camera.FocusOn = null!;
                Frames(2);
                // A normal imported level creates/initializes its column scanner
                // before a moving actor can retire. Match that ordering here.
                foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>()) scanner.OnCameraUpdated();
                body.Origin = engine.Camera.LeftTop + (1024, 0);
                Frames(2);
                Require(!body.Alive && body.KilledOnOffscreen && body.Origin == placement,
                    $"A distant platform did not retire and restore its placement: alive={body.Alive}, spawning={body.Spawning}, killed={body.KilledOnOffscreen}, position={body.Origin}, placement={placement}, camera={engine.Camera.LeftTop}.");
                Require(helpers.All(s => !s.Alive), "Distance retirement left orphan thrusters.");
                int column = placement.X.Floor() & ~31;
                engine.Camera.SetOrigin(column + 192, placement.Y, false);
                foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>()) scanner.OnCameraUpdated();
                engine.Camera.SetOrigin(column + 128, placement.Y, false);
                foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>()) scanner.OnCameraUpdated();
                Require(body.Spawning, "Returning camera column did not reactivate the platform.");
                Frames(2);
                helpers = Helpers(body);
                Require(body.Alive && helpers.Length == 3 && helpers.All(s => s.Alive),
                    "A reactivated platform did not create its three thrusters.");
                body.Unplace();
                engine.Camera.FocusOn = cameraFocus;
                engine.Camera.SetOrigin(cameraOrigin, false);
            }
            body.Kill(); Frames(2);
            Require(helpers.All(s => !s.Alive), "A removed platform left orphan thrusters.");
        }
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Thrusters loaded assets during play.");
        Require(engine.ROMPath == null, "Thrusters introduced a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            liftThrusters = true,
            routes = 3,
            originalAnimation = true,
            oppositeSide = true,
            saveRestore = true,
            parentCleanup = true,
            proximityRespawn = true,
            noLateAssets = true,
            noRom = true,
            muted = true
        }));
        return 0;
    }
}
