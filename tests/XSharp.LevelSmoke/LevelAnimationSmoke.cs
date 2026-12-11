using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

internal static class LevelAnimationSmoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentStage == 8 && engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2, "Expected the regenerated Gator map.");
        var scroll = engine.Entities.OfType<BackgroundScroll>().Single();
        var shake = engine.Entities.OfType<ScreenShake>().Single();
        foreach (var enemy in engine.Entities.OfType<Enemy>().ToArray()) { enemy.SpawnOnNear = enemy.Respawnable = false; enemy.Kill(); }
        engine.Player.GodMode = engine.Player.NoClip = true;
        engine.Player.Origin = new(128, 650); engine.Player.Velocity = Vector.NULL_VECTOR;
        engine.Camera.FocusOn = null!; engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin(new(128, 624), false);
        var animation = engine.Entities.OfType<PaletteAnimation>().First(a => a.Program.EndsWith("22.json"));
        if (!animation.Alive && !animation.Spawning) animation.Spawn();
        for (int i = 0; i < 4; i++) Tick();
        var colors = new HashSet<string>(); int pulses = 0;
        for (int i = 0; i < 160; i++)
        {
            var before = scroll.BackgroundCameraPosition; var camera = engine.Camera.Origin;
            Tick();
            Require(scroll.BackgroundCameraPosition.X == (before.X + 1) % 8192, "Background lost its own horizontal clock.");
            Require(engine.Camera.Origin == camera, "Presentation shake moved the tracking camera.");
            Require(scroll.BackgroundCameraPosition.Y == engine.Camera.Top.Floor() / 2,
                $"Wrong vertical background parallax: scroll={scroll.BackgroundCameraPosition}, cameraTop={engine.Camera.Top}, scale={scroll.CameraScale}, speed={scroll.Speed}, initial={scroll.InitialScroll}.");
            Require(shake.CameraShakeOffset.X is var x && (x == 0 || x == 2) && shake.CameraShakeOffset.Y == 0, "Wrong native shake offset.");
            if (shake.CameraShakeOffset.X == 2) pulses++;
            colors.Add(Palette());
        }
        Require(pulses > 0 && colors.Count > 1, "Native shake or palette animation never ran.");
        using var snapshot = new MemoryStream();
        using (var writer = new BinaryWriter(snapshot, Encoding.UTF8, true)) engine.Serialize(writer);
        var first = Observe(80); snapshot.Position = 0;
        using (var reader = new BinaryReader(snapshot, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(first.SequenceEqual(Observe(80)), "Scroll/palette/shake/RNG failed full snapshot continuation.");
        Console.WriteLine(JsonSerializer.Serialize(new { levelAnimation = true, palette = true, backgroundScroll = true,
            foregroundOnlyShake = !shake.AffectBackground, snapshotFrames = 80, noRom = engine.ROMPath == null, muted = true }));
        return 0;

        void Tick() => BaseEngine.RunSingleFrame();
        string Palette() => string.Join(',', Enumerable.Range(48, 16).Select(i => engine.ForegroundPalette.GetColor(i).ToBgra()));
        string[] Observe(int count)
        {
            var result = new string[count];
            for (int i = 0; i < count; i++)
            {
                Tick(); var currentScroll = engine.Entities.OfType<BackgroundScroll>().Single();
                var currentShake = engine.Entities.OfType<ScreenShake>().Single();
                var currentAnimation = engine.Entities.OfType<PaletteAnimation>().First(a => a.Alive && !a.MarkedToRemove && a.Program.EndsWith("22.json"));
                result[i] = $"{currentScroll.BackgroundCameraPosition}:{currentShake.CameraShakeOffset}:{currentAnimation.AnimationFrame}:{currentAnimation.Remaining}:{engine.RNG.Value}:{Palette()}";
            }
            return result;
        }
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
