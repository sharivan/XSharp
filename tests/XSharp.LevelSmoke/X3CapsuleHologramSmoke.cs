using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Control = XSharp.Engine.Players.X3ArmorCapsuleHologramControl;

internal static class X3CapsuleHologramSmoke
{
    private static readonly List<Control.Update> requests = [];
    // Static handlers can be saved without retaining a test closure. The host
    // verifies that the entity's callback is restored together with its clocks.
    private static void Requested(X3ArmorCapsuleHologramEffect effect, Control.Update step)
    {
        requests.Add(step);
        if (step.SetContinuation is { } flag)
            effect.DialogueState = effect.DialogueState with { ContinuationPending = flag };
    }

    internal static int Run(BaseEngine engine, string? capture)
    {
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted = true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); requests.Clear();
        engine.Player.NoClip = engine.Player.InputLocked = engine.Player.Invincible = true;
        engine.Player.Origin = engine.Camera.Origin + new Vector(-40, 40);
        var equipment = engine.PlayerArmorEquipment;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), cases = 0, frames = 0;
        bool restored = false;
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        foreach (int stage in Enumerable.Range(1, 8).Append(10)) Run(stage, ArmorCapsuleAdmission.Available);
        foreach (int stage in new[] { 1, 3, 4, 6 })
            foreach (var refusal in new[] { ArmorCapsuleAdmission.RequiresBasePart, ArmorCapsuleAdmission.AnotherChipInstalled }) Run(stage, refusal);
        Require(restored, "Hologram never passed through full engine state restoration.");
        Require(equipment == engine.PlayerArmorEquipment, "A hologram awarded armor instead of the reward overlay.");
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Hologram loaded assets during gameplay.");
        Require(cues.Count(c => c.Source == typeof(X3ArmorCapsuleHologramEffect).FullName && c.Command == 0x5B) == cases,
            "Hologram voice cue was lost or repeated.");
        Require(engine.ROMPath == null, "Hologram acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3Hologram = true, cases, visibleUpdates = frames,
            stageFacing = true, nativeDialogueRequests = true, binaryStateAndCallbackRestore = restored,
            noReward = true, noLateAssets = true, noRom = true, muted = true,
            scope = "Simulated dialogue-status input; native text UI and enclosing world capsule are not exercised." }));
        return 0;

        void Drive(X3ArmorCapsuleHologramEffect effect)
        {
            effect.DialogueState = effect.DialogueState with { Visible = true,
                Printing = engine.FrameCounter % 9 != 0, Mouth = (byte)(engine.FrameCounter % 3),
                AdvanceSpeech = (engine.FrameCounter & 1) == 0 };
            BaseEngine.RunSingleFrame();
        }

        void Run(int stage, ArmorCapsuleAdmission admission)
        {
            cases++;
            var effect = engine.Entities.Create<X3ArmorCapsuleHologramEffect>(new { Stage = stage, Admission = admission,
                PlayerOwner = engine.Player, Origin = engine.Camera.Origin + new Vector(32, 0), Direction = Direction.RIGHT }).Target;
            effect.NativeRequest += Requested;
            effect.Spawn(); int ticks = 0, offset = requests.Count;
            bool heardVoice = false;
            string Observe() => JsonSerializer.Serialize(new { effect.ControlState, effect.DialogueState, effect.Direction,
                effect.Visible, origin = effect.Origin.ToString(), image = effect.CurrentAnimation.CurrentFrame });
            while (effect.Spawning || effect.Alive)
            {
                Require(++ticks < 180, "Hologram did not finish its native sequence.");
                Drive(effect);
                if (engine.GetSoundChannelByIndex(5).Stream.Playing) heardVoice = true;
                if (effect.Visible)
                {
                    frames++;
                    Require(effect.CurrentAnimation.CurrentFrame is >= 0 and <= 10, "Hologram frame escaped its atlas.");
                Require(effect.DefaultDirection == Direction.LEFT &&
                    effect.Direction == (stage is 6 or 10 ? Direction.RIGHT : Direction.LEFT),
                    "Hologram lost the stage-facing override.");
                    if (!restored && stage == 6 && effect.ControlState?.Phase == Control.Phase.SpeakingFirst)
                    {
                        string before = Observe(); int index = effect.Index, count = requests.Count;
                        using var snapshot = new MemoryStream();
                        using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                        for (int i = 0; i < 9; i++) Drive(effect);
                        string expected = Observe(), expectedRequests = JsonSerializer.Serialize(requests.Skip(count));
                        snapshot.Position = 0;
                        using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                        Mute(); effect = engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Single(e => e.Index == index);
                        Require(before == Observe(), "Hologram pose/dialogue/clock changed on restoration.");
                        requests.RemoveRange(count, requests.Count - count);
                        for (int i = 0; i < 9; i++) Drive(effect);
                        Require(expected == Observe() && expectedRequests == JsonSerializer.Serialize(requests.Skip(count)),
                            "Hologram state or callback continuation diverged.");
                        restored = true;
                    }
                    if (capture != null && stage == 6 && effect.ControlState?.Phase == Control.Phase.SpeakingFirst)
                    {
                        using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                        SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                        capture = null;
                    }
                }
            }
            var steps = requests.Skip(offset).ToArray();
            Require(heardVoice, "The prepared native hologram cue never started.");
            Require(steps.Count(s => s.Initialize) == 1 && steps.Count(s => s.RestorePlayerAndCamera) == 1 &&
                steps.Count(s => s.ReleaseSceneLock) == 1, "Hologram skipped or repeated scene restoration.");
            int expectedMessages = stage is 1 or 3 or 4 or 6 or 10 ? admission == ArmorCapsuleAdmission.Available ? 2 : 3 : 1;
            Require(steps.Count(s => s.DialogueMessage.HasValue) == expectedMessages, "Hologram routed an incorrect dialogue sequence.");
            Require(!engine.GetSoundChannelByIndex(5).Stream.Playing, "Hologram left its sustained cue playing after retirement.");
            BaseEngine.RunSingleFrame();
        }
    }
}
