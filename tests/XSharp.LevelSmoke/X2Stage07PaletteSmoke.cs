using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

internal static class X2Stage07PaletteSmoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentStage == 7 && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2, "Expected the regenerated X2 stage07 map.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().ToArray()) { enemy.SpawnOnNear = enemy.Respawnable = false; enemy.Kill(); }
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Camera.FocusOn = null!; engine.NoCameraConstraints = true;
        var overlay = Overlay(); Require(!overlay.Alive && !overlay.Spawning, "Distant stage placement started prematurely.");
        WalkCamera(0, 2304);
        overlay = Overlay(); Require(overlay.Alive && !overlay.MarkedToRemove, "Palette controller did not spawn through camera-column streaming.");
        Require(overlay.Remaining == 5 && overlay.AnimationFrame == 0, "The inactive palette band consumed its countdown.");
        Position(2560); Tick(); Require(overlay.Remaining == 4, "The active palette band did not consume one tick.");
        var colors = new HashSet<string>();
        for (int i = 0; i < 30; i++) { Tick(); colors.Add(Colors()); }
        Require(colors.Count == 3, "The three native palette frames were not applied.");
        int remaining = overlay.Remaining, frame = overlay.AnimationFrame;
        Position(5312);
        for (int i = 0; i < 20; i++) Tick();
        Require(overlay.Remaining == remaining && overlay.AnimationFrame == frame && overlay.Alive, "Inactive and retirement regions were conflated.");
        Position(3000); Tick();
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var first = Observe(80); snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(first.SequenceEqual(Observe(80)), "Palette colors/countdown/RNG failed full snapshot continuation.");
        Position(1471); Tick(); Tick();
        Require(!Overlay().Alive || Overlay().MarkedToRemove, "The controller failed to retire below its presence range.");
        WalkCamera(1344, 2304); overlay = Overlay();
        Require(overlay.Alive && !overlay.MarkedToRemove && overlay.Remaining == 5 && overlay.AnimationFrame == 0, "The retired placement did not rearm with a fresh palette clock.");
        Position(7392); Tick(); Tick();
        for (int left = 7264; left >= 2304; left -= 16) { Position(left + 128); Tick(); }
        Require(!engine.Entities.OfType<PaletteAnimation>().Any(a => a.TargetName == "x2_stage07_overlay_palette" && (a.Alive || a.Spawning)),
            "The permanently completed controller rearmed after leaving to the right.");
        Console.WriteLine(JsonSerializer.Serialize(new { stagPalette = true, naturalAdmission = true, paletteFrames = colors.Count,
            independentPresence = true, respawn = true, permanentRight = true, snapshotFrames = 80, noRom = engine.ROMPath == null, muted = true }));
        return 0;

        PaletteAnimation Overlay() => engine.Entities.OfType<PaletteAnimation>().Single(a => a.TargetName == "x2_stage07_overlay_palette");
        void Tick() => BaseEngine.RunSingleFrame();
        void Position(int x) { engine.Player.Origin = new(x, 4992); engine.Player.Velocity = Vector.NULL_VECTOR; engine.Camera.SetOrigin(new(x, 4992), false); }
        void WalkCamera(int from, int to) { for (int left = from; left <= to; left += 16) { Position(left + 128); Tick(); } }
        string Colors() => string.Join(',', Enumerable.Range(5, 3).Select(i => engine.ForegroundPalette.GetColor(i).ToBgra()));
        string[] Observe(int count)
        {
            var result = new string[count];
            for (int i = 0; i < count; i++) { Tick(); var a = Overlay(); result[i] = $"{a.AnimationFrame}:{a.Remaining}:{engine.RNG.Value}:{Colors()}"; }
            return result;
        }
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
