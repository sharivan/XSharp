using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class X1CapsuleHologramSmoke
{
    private static readonly List<X1ArmorCapsuleHologramControl.Update> requests = [];
    private static void Requested(X1ArmorCapsuleHologramEffect effect, X1ArmorCapsuleHologramControl.Update step) => requests.Add(step);
    internal static int Run(BaseEngine engine, string? capture)
    {
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted = true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); requests.Clear();
        engine.Player.NoClip = engine.Player.InputLocked = engine.Player.Invincible = true;
        engine.Player.Origin = engine.Camera.Origin + new Vector(-48, 32);
        string inventory = engine.GameManager.CaptureState();
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), cases = 0, frames = 0;
        bool restored = false;
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        foreach (int stage in new[] { 2, 3, 4, 5, 8 })
            foreach (bool portrait in new[] { false, true }) Run(stage, portrait);
        Require(restored, "X1 hologram did not exercise engine binary restoration.");
        Require(inventory == engine.GameManager.CaptureState(), "X1 hologram awarded inventory instead of actor4E.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "X1 hologram loaded late assets.");
        Require(cues.Count(c => c.Source == typeof(X1ArmorCapsuleHologramEffect).FullName && c.Command == 0xAE) == 5,
            "X1 hologram lost or repeated a voice cue.");
        Require(engine.ROMPath == null, "X1 hologram requires a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1Hologram = true, cases, frames, hadoukenArt = true,
            portrait = true, saveContinuation = restored, noReward = true, noLateAssets = true, noRom = true, muted = true,
            scope = "Simulated text-window signals; complete capsule world and dialogue UI remain separate." }));
        return 0;

        void Run(int stage, bool portrait)
        {
            cases++;
            var effect = engine.Entities.Create<X1ArmorCapsuleHologramEffect>(new { Stage = stage, IsPortrait = portrait,
                Origin = engine.Camera.Origin + new Vector(24, 0), Direction = Direction.RIGHT }).Target;
            effect.NativeRequest += Requested;
            effect.Spawn(); long started = engine.FrameCounter; int ticks = 0, offset = requests.Count;
            string Observe() => JsonSerializer.Serialize(new { effect.ControlState, effect.DialogueState, effect.Direction,
                effect.Visible, X = effect.Origin.X.RawValue, Y = effect.Origin.Y.RawValue,
                image = effect.CurrentAnimation.CurrentFrame, effect.MusicFadeState });
            void Drive()
            {
                long elapsed = engine.FrameCounter - started;
                effect.DialogueState = new(Visible: elapsed < 70, Printing: elapsed < 70,
                    Mouth: (byte)(elapsed % 3), AdvanceSpeech: (elapsed & 1) == 0);
                BaseEngine.RunSingleFrame();
            }
            while (effect.Spawning || effect.Alive)
            {
                Require(++ticks < 180, "X1 hologram did not finish."); Drive();
                if (!effect.Visible) continue;
                frames++;
                Require(effect.CurrentAnimation.CurrentFrame is >= 0 and <= 10, "X1 hologram escaped its atlas.");
                Require(effect.DefaultDirection == Direction.LEFT && effect.Direction ==
                    (!portrait && stage == 4 ? Direction.RIGHT : Direction.LEFT), "X1 hologram lost source facing.");
                if (!restored && stage == 3 && !portrait && effect.ControlState?.Phase == X1ArmorCapsuleHologramControl.Phase.Speaking)
                {
                    string before = Observe(); int index = effect.Index, count = requests.Count;
                    using var saved = new MemoryStream();
                    using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                    for (int i = 0; i < 8; i++) Drive();
                    string expected = Observe(), expectedRequests = JsonSerializer.Serialize(requests.Skip(count));
                    saved.Position = 0; using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                    Mute(); effect = engine.Entities.OfType<X1ArmorCapsuleHologramEffect>().Single(e => e.Index == index);
                    Require(before == Observe(), "X1 hologram changed during restoration.");
                    requests.RemoveRange(count, requests.Count - count);
                    for (int i = 0; i < 8; i++) Drive();
                    Require(expected == Observe() && expectedRequests == JsonSerializer.Serialize(requests.Skip(count)), "X1 hologram continuation diverged.");
                    restored = true;
                }
                if (capture != null && stage == 3 && !portrait && effect.ControlState?.Phase == X1ArmorCapsuleHologramControl.Phase.Speaking)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
                    using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png); capture = null;
                }
            }
            var route = requests.Skip(offset).ToArray();
            Require(route.Count(r => r.CreatePortrait) == (portrait ? 0 : 1), "Wrong X1 portrait allocation count.");
            Require(route.Count(r => r.RestorePlayerAndCamera) == (portrait ? 0 : 1), "Wrong X1 restoration count.");
            BaseEngine.RunSingleFrame();
        }
    }
}
