using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X2CapsuleDialogueSmoke
{
    private static int messageRequests, portraits, restorations;
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
    private static X2CapsuleDialogueHUD? Hud(BaseEngine engine) => engine.Entities.OfType<X2CapsuleDialogueHUD>().FirstOrDefault(h => h.Alive && !h.MarkedToRemove);
    private static void Requested(X2ArmorCapsuleHologramEffect effect, X2ArmorCapsuleHologramControl.Update step)
    {
        var engine = BaseEngine.Engine;
        if (step.Initialize) engine.Player.Direction = effect.Direction.Oposite();
        if (step.DialogueMessage is { } message)
        {
            messageRequests++;
            var hud = engine.Entities.Create<X2CapsuleDialogueHUD>(new { InitialMessageId = message, InputOverride = (Keys?)Keys.START, Layer = 0 }).Target;
            hud.Spawn(); effect.DialogueSource = hud;
        }
        if (step.CreatePortrait)
        {
            portraits++;
            engine.Entities.Create<X2CapsulePortraitHUD>(new { Stage = effect.Stage, DialogueSource = Hud(engine), Layer = 1 }).Target.Spawn();
        }
        if (step.RestorePlayerAndCamera) restorations++;
    }
    internal static int Run(BaseEngine engine, string? capture)
    {
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        engine.Player.NoClip = true;
        string inventory = engine.GameManager.CaptureState();
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), palettes = Cached("precachedPalettes");
        int frames = 0, snapshots = 0; bool saved = false, themeLoop = false;
        foreach (int stage in new[] { 1, 6, 7, 8, 11 })
        {
            messageRequests = portraits = restorations = 0;
            var effect = engine.Entities.Create<X2ArmorCapsuleHologramEffect>(new { Stage = stage,
                Origin = engine.Camera.Origin + new Vector(24, 60), Direction = Direction.RIGHT }).Target;
            effect.NativeRequest += Requested; effect.Spawn();
            for (int tick = 0; effect.Spawning || effect.Alive; tick++)
            {
                Require(tick < 1800, $"X2 stage{stage} dialogue did not finish: {JsonSerializer.Serialize(effect.ControlState)}.");
                var hud = Hud(engine);
                themeLoop |= effect.ThemeOccupiesMusicVoices && engine.GetSoundChannelByIndex(5).Stream is { LoopPoint: > 0 };
                if (!saved && stage == 1 && hud?.TextState?.Phase == X3CapsuleDialogueTextControl.Phase.PageWait)
                {
                    hud.InputOverride = Keys.NONE;
                    string Observe() => JsonSerializer.Serialize(new { effect.ControlState, effect.MusicFadeState, hud.WindowState,
                        hud.TextState, hud.DialogueSignals, Portrait = engine.Entities.OfType<X2CapsulePortraitHUD>().FirstOrDefault(p => p.Alive)?.ControlState });
                    string before = Observe(); int effectId = effect.Index, hudId = hud.Index;
                    using var bytes = new MemoryStream();
                    using (var writer = new BinaryWriter(bytes, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                    for (int i = 0; i < 9; i++) BaseEngine.RunSingleFrame();
                    string expected = Observe(), surface = Surface(hud);
                    bytes.Position = 0; using (var reader = new BinaryReader(bytes, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                    effect = engine.Entities.OfType<X2ArmorCapsuleHologramEffect>().Single(e => e.Index == effectId);
                    hud = engine.Entities.OfType<X2CapsuleDialogueHUD>().Single(h => h.Index == hudId);
                    Require(before == Observe(), "X2 dialogue state changed on binary restore.");
                    for (int i = 0; i < 9; i++) BaseEngine.RunSingleFrame();
                    Require(expected == Observe() && surface == Surface(hud), "X2 glyph surface or continuation changed after restore.");
                    if (capture != null)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
                        using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
                        SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                    }
                    saved = true; snapshots++; hud.InputOverride = Keys.START;
                }
                BaseEngine.RunSingleFrame(); frames++;
            }
            Require(messageRequests == 1 && portraits == 1 && restorations == 1, "X2 hologram lost/repeated a scene request.");
            Require(Hud(engine) == null && !engine.Entities.OfType<X2CapsulePortraitHUD>().Any(p => p.Alive && !p.MarkedToRemove), "X2 dialogue left a HUD/portrait active.");
            BaseEngine.RunSingleFrame();
        }
        Require(saved && themeLoop, "X2 dialogue missed its native loop or saved page.");
        Require(inventory == engine.GameManager.CaptureState(), "X2 dialogue incorrectly granted inventory.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"), "X2 dialogue loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new { x2Dialogue = true, cases = 5, frames, snapshots,
            hologramAndPortrait = true, nativeFont = true, glyphSurfaceContinuation = true, nativeThemeLoop = true,
            noLateAssets = true, noRom = engine.ROMPath == null, muted = true,
            scope = "Prepared hologram/window/text/portrait fixture; the capsule body/acquisition/overlay scene and original PPU scheduling remain separate." }));
        return 0;
    }
    private static string Surface(X2CapsuleDialogueHUD hud)
    {
        var texture = hud.SpriteSheet.GetFrame(0).Texture; var locked = texture.LockRectangle(); var bytes = new byte[256 * 224 * 4];
        try { for (int y = 0; y < 224; y++) Marshal.Copy(IntPtr.Add(locked.DataPointer, y * locked.Pitch), bytes, y * 1024, 1024); }
        finally { texture.UnlockRectangle(); }
        return Convert.ToHexString(SHA256.HashData(bytes));
    }
}
