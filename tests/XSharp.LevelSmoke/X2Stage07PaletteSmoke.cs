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
        CheckPalette(0);
        Position(2560); Tick(); Require(overlay.Remaining == 4, "The active palette band did not consume one tick.");
        CheckPalette(1);
        var colors = new HashSet<string>();
        for (int activeTicks = 2; activeTicks <= 31; activeTicks++)
        {
            Tick();
            CheckPalette(activeTicks);
            colors.Add(Colors());
        }
        Require(colors.Count == 3, "The three native palette frames were not applied.");
        int remaining = overlay.Remaining, frame = overlay.AnimationFrame;
        Position(5312);
        for (int i = 0; i < 20; i++) { Tick(); CheckPalette(31); }
        Require(overlay.Remaining == remaining && overlay.AnimationFrame == frame && overlay.Alive, "Inactive and retirement regions were conflated.");
        Position(3000); Tick();
        CheckPalette(32);
        using var snapshot = Save();
        var first = Observe(80);
        Restore(snapshot);
        CheckPalette(32);
        Require(first.SequenceEqual(Observe(80)), "Palette colors/countdown/RNG failed full snapshot continuation.");
        Position(1471); Tick(); Tick();
        Require(!Overlay().Alive || Overlay().MarkedToRemove, "The controller failed to retire below its presence range.");
        WalkCamera(1344, 2304); overlay = Overlay();
        Require(overlay.Alive && !overlay.MarkedToRemove && overlay.Remaining == 5 && overlay.AnimationFrame == 0, "The retired placement did not rearm with a fresh palette clock.");
        CheckPalette(0);

        // Stall one update before the loop, then overwrite the palette before restoring.
        Position(3000);
        for (int activeTicks = 1; activeTicks <= 14; activeTicks++) { Tick(); CheckPalette(activeTicks); }
        Position(5312); Tick();
        CheckPalette(14);
        using var stalled = Save();
        Position(3000); Tick();
        CheckPalette(15);
        Restore(stalled);
        CheckPalette(14);
        Tick();
        CheckPalette(14);
        Position(3000); Tick();
        CheckPalette(15);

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
        void CheckPalette(int activeTicks)
        {
            // X2 program $21 at $05:833B rotates these words right every five active updates.
            ReadOnlySpan<int> initial = [0x56F8, 0x3E96, 0x2E54];
            int expectedFrame = activeTicks / 5 % 3, expectedTicks = 5 - activeTicks % 5;
            var actor = Overlay();
            Require(actor.Alive && !actor.MarkedToRemove && actor.AnimationFrame == expectedFrame && actor.Remaining == expectedTicks,
                $"Stage07 at active tick {activeTicks}: expected frame/countdown {expectedFrame}/{expectedTicks}, got {actor.AnimationFrame}/{actor.Remaining}.");
            for (int i = 0; i < 3; i++)
            {
                int word = initial[(i + 3 - expectedFrame) % 3];
                var color = engine.ForegroundPalette.GetColor(5 + i);
                Require(color.R == (word & 31) * 8 && color.G == (word >> 5 & 31) * 8 && color.B == (word >> 10 & 31) * 8 && color.A == 255,
                    $"Stage07 at active tick {activeTicks}, slot {5 + i}: expected SNES ${word:X4}, got BGRA {color.ToBgra():X8}.");
            }
        }
        MemoryStream Save()
        {
            var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream, Encoding.UTF8, true)) engine.Serialize(writer);
            stream.Position = 0;
            return stream;
        }
        void Restore(MemoryStream stream)
        {
            using var reader = new BinaryReader(stream, Encoding.UTF8, true);
            engine.Deserialize(reader);
        }
        string[] Observe(int count)
        {
            var result = new string[count];
            for (int i = 0; i < count; i++) { Tick(); var a = Overlay(); result[i] = $"{a.AnimationFrame}:{a.Remaining}:{engine.RNG.Value}:{Colors()}"; }
            return result;
        }
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
