using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X1CapsuleDialogueSmoke
{
    private static readonly List<byte> messages = [];
    private static readonly List<X1CapsuleDialogueWindowControl.Update> windows = [];
    private static void Require(bool test, string message) { if (!test) throw new InvalidOperationException(message); }
    private static X1CapsuleDialogueHUD? Hud(BaseEngine engine) => engine.Entities.OfType<X1CapsuleDialogueHUD>().FirstOrDefault(h => h.Alive && !h.MarkedToRemove);
    private static void WindowRequested(X1CapsuleDialogueHUD hud, X1CapsuleDialogueWindowControl.Update step) => windows.Add(step);
    private static void Requested(X1ArmorCapsuleHologramEffect effect, X1ArmorCapsuleHologramControl.Update step)
    {
        var engine = BaseEngine.Engine;
        if (step.DialogueMessage is { } message)
        {
            messages.Add(message);
            var hud = engine.Entities.Create<X1CapsuleDialogueHUD>(new { Stage = effect.Stage,
                InitialMessageId = (byte?)message, InputOverride = (Keys?)Keys.START, Layer = 0 }).Target;
            hud.NativeWindowRequest += WindowRequested;
            hud.Spawn(); effect.DialogueSource = hud;
        }
        if (step.CreatePortrait)
        {
            var hud = Hud(engine); Require(hud != null, "X1 portrait has no native text window.");
            engine.Entities.Create<X1CapsulePortraitHUD>(new { Stage = effect.Stage, DialogueSource = hud, Layer = 1 }).Target.Spawn();
        }
    }
    internal static int Run(BaseEngine engine, string? capture)
    {
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted = true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip = engine.Player.InputLocked = engine.Player.Invincible = true;
        engine.Player.Origin = engine.Camera.Origin + new Vector(-48, 64);
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), cases = 0, frames = 0;
        string inventory = engine.GameManager.CaptureState(); bool restored = false, captured = false;
        foreach (int stage in new[] { 2, 3, 4, 5, 8 })
        {
            cases++; messages.Clear(); windows.Clear();
            var effect = engine.Entities.Create<X1ArmorCapsuleHologramEffect>(new { Stage = stage,
                Origin = engine.Camera.Origin + new Vector(24, 60), Direction = Direction.RIGHT }).Target;
            effect.NativeRequest += Requested; effect.Spawn();
            for (int tick = 0; effect.Spawning || effect.Alive; tick++)
            {
                Require(tick < 1600, "Hosted X1 dialogue did not finish.");
                var hud = Hud(engine);
                if (!restored && stage == 3 && hud?.TextState?.Phase == X1CapsuleDialogueTextControl.Phase.PageWait)
                {
                    hud.InputOverride = Keys.NONE;
                    string Observe() => JsonSerializer.Serialize(new { effect.ControlState, hud.WindowState, hud.TextState,
                        hud.DialogueSignals, Portrait = engine.Entities.OfType<X1CapsulePortraitHUD>().FirstOrDefault(p => p.Alive)?.ControlState });
                    string before = Observe(); int effectId = effect.Index, hudId = hud.Index;
                    using var saved = new MemoryStream();
                    using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                    for (int i = 0; i < 9; i++) BaseEngine.RunSingleFrame();
                    string expected = Observe(), surface = SurfaceHash(hud);
                    saved.Position = 0; using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                    Mute(); effect = engine.Entities.OfType<X1ArmorCapsuleHologramEffect>().Single(e => e.Index == effectId);
                    hud = engine.Entities.OfType<X1CapsuleDialogueHUD>().Single(h => h.Index == hudId);
                    Require(before == Observe(), "X1 dialogue changed on engine restore.");
                    for (int i = 0; i < 9; i++) BaseEngine.RunSingleFrame();
                    Require(expected == Observe() && surface == SurfaceHash(hud), "X1 glyph surface or continuation diverged after restore.");
                    if (capture != null)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
                        using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
                        SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png); captured = true;
                    }
                    hud.InputOverride = Keys.START; restored = true;
                }
                if (hud?.Visible == true) frames++;
                BaseEngine.RunSingleFrame();
            }
            Require(messages.Count == 1, "X1 hologram repeated its message.");
            Require(windows.Count(w => w.InitializeWindow) == 1 && windows.Count(w => w.RestorePreviousScene) == 1, "X1 window did not initialize/restore exactly once.");
            Require(Hud(engine) == null && !engine.Entities.OfType<X1CapsulePortraitHUD>().Any(p => p.Alive && !p.MarkedToRemove), "X1 dialogue left a HUD or portrait active.");
            BaseEngine.RunSingleFrame();
        }
        Require(restored && (capture == null || captured), "X1 dialogue missed its saved page/capture.");
        Require(inventory == engine.GameManager.CaptureState(), "X1 dialogue awarded inventory.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "X1 dialogue loaded late assets.");
        Require(engine.ROMPath == null, "X1 dialogue read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1NativeDialogue = true, cases, frames, portrait = true,
            nativeFont = true, hadoukenPage = true, savedSurfaceContinuation = restored, noLateAssets = true,
            noRom = true, muted = true, scope = "Hologram, text/window and portrait; full capsule body/acquisition scene is separate." }));
        return 0;
    }
    private static string SurfaceHash(X1CapsuleDialogueHUD hud)
    {
        var canvas = (X1CapsuleDialogueCanvas)typeof(X1CapsuleDialogueHUD).GetField("canvas", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(hud)!;
        uint[] pixels = new uint[256 * 224]; canvas.Render(pixels);
        return Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan())));
    }
}
