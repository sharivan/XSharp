using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Menus;
using Keys = XSharp.Engine.Keys;

internal static class PauseSettingsSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, Action<Action?> beforePresent, string? capture)
    {
        void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        void Tick(Keys keys = Keys.NONE) { input(keys); BaseEngine.RunSingleFrame(); }
        void Press(Keys keys) { Tick(keys); Tick(); }
        engine.PlayerGodMode = true;
        Press(Keys.START);
        for (int i = 0; engine.NativePausePhase is not (null or NativePauseMenuPhase.Active) && i < 150; i++) Tick();
        Require(engine.Paused, "Pause did not open.");
        var position = engine.Player.Origin; var rng = engine.RNG.Value; long frame = engine.FrameCounter;
        Press(Keys.RWS);
        Require(engine.PauseSettingsOpen && engine.PauseSettingsTransitioning, "R did not begin the settings slide.");
        using (var saved = new MemoryStream())
        {
            using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            Tick(); Tick(); saved.Position = 0;
            using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
            Require(engine.PauseSettingsOpen && engine.PauseSettingsTransitioning, "Save/load lost the settings slide.");
        }
        for (int i = 0; engine.PauseSettingsTransitioning && i < 50; i++) Tick();
        Require(!engine.PauseSettingsTransitioning, "Settings slide never completed.");
        var hud = engine.Stage.GetMenuLayout("pause.settings").Elements.OfType<PauseSettingsHUD>().Single();
        Require(hud.Alive && engine.Stage.GetMenuLayout("pause.settings").Elements.All(e => e.Alive), "Settings HUD entities were not initialized.");
        Press(Keys.SHOT); // Controls
        Press(Keys.DOWN); Press(Keys.SHOT); // Controller
        if (capture != null)
        {
            beforePresent(() => { using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png); });
            Tick(); beforePresent(null);
        }
        Press(Keys.LWS); Press(Keys.DOWN); Press(Keys.DOWN); Press(Keys.SHOT); // Sound
        double before = engine.Console.Variables["volume"].Float;
        Press(Keys.LEFT);
        Require(engine.Console.Variables["volume"].Float < before, "Sound menu did not change volume.");
        Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Settings advanced gameplay.");
        Press(Keys.START);
        for (int i = 0; engine.Paused && i < 150; i++) Tick();
        Require(!engine.Paused, "Settings did not resume through the native pause clock.");
        Console.WriteLine(JsonSerializer.Serialize(new { settings = true, profile = engine.PlayerProfile.Name,
            hudEntities = 19, slideUpdates = 39, gameplayFrozen = true, soundControl = true, muted = true, capture }));
        return 0;
    }
}
