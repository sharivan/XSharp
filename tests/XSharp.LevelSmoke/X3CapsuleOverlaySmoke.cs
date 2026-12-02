using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class X3CapsuleOverlaySmoke
{
    internal static int Run(BaseEngine engine, string? capture, bool hyperOnly = false)
    {
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Mute() { for (int channel = 0; channel < 8; channel++) if (engine.GetSoundChannelByIndex(channel) is NAudioSoundChannel sound) sound.Muted = true; }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip = true; engine.Player.InputLocked = true; engine.Player.Invincible = true;
        engine.Player.Origin = engine.Camera.Origin + new Vector(0, 40);
        engine.EquipArmor(ArmorLoadout.Empty);
        string initialInventory = engine.GameManager.CaptureState();
        var requests = new List<NativeSoundRequest>(); engine.NativeSoundRequested += requests.Add;
        var parts = new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs };
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), visibleFrames = 0;
        bool restored = false;
        if (!hyperOnly)
        {
            foreach (var part in parts) Run(part, false, false);
            Run(ArmorParts.Arms, true, false); Run(ArmorParts.Body, false, true);
        }
        engine.GameManager.RestoreState(initialInventory);
        foreach (var part in parts) Require(engine.TryAcquireX3ArmorCapsule(part), "Cannot prepare Hyper Chip base parts.");
        int hyperSnapshots = 0, hyperFrames = 0;
        RunHyper(false); RunHyper(true);
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Capsule effects loaded late assets.");
        Require(engine.ROMPath == null, "Capsule effects acquired a runtime ROM dependency.");
        Require((hyperOnly || restored) && hyperSnapshots == 8, "The capsule effects missed engine state restoration.");
        Require(requests.Count(r => r.Source == typeof(X3ArmorCapsuleOverlayEffect).FullName && r.Command == 0x2B) == (hyperOnly ? 1 : 6),
            "Incoming/outgoing effects produced the wrong number of upgrade cues.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3CapsuleOverlay = true, fourParts = true, armChip = true,
            outgoing = true, rewardOnce = true, nativeResourceFill = true, visibleFrames, stateRestore = restored,
            ordinaryCases = hyperOnly ? 0 : 6, hyperChipCases = 2, hyperSnapshots, hyperFrames,
            noLateAssets = true, noRom = true, muted = true }));
        return 0;

        void RunHyper(bool outbound)
        {
            engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, outbound ? 7 : 0);
            var effect = engine.Entities.Create<X3ArmorCapsuleOverlayEffect>(new
                { HyperChip = true, Outbound = outbound, PlayerOwner = engine.Player }).Target;
            effect.Spawn(); int updates = 0; var cycles = new HashSet<byte>(); var restoredCycles = new HashSet<byte>();
            string Observe() => JsonSerializer.Serialize(new { effect.ControlState, effect.SpriteSheetName,
                origin = effect.Origin.ToString(), effect.Direction, effect.Visible, image = effect.CurrentAnimation.CurrentFrame,
                bounds = effect.CurrentAnimation.CurrentFrameBoundingBox.ToString(), rng = engine.RNG.Value,
                equipment = engine.PlayerArmorEquipment, energy = engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) });
            while (effect.Spawning || effect.Alive)
            {
                Require(++updates < 260, "Hyper Chip overlay did not retire."); BaseEngine.RunSingleFrame();
                if (!effect.Visible) continue;
                hyperFrames++;
                var state = effect.ControlState!.Value; byte cycle = (byte)System.Math.Min(state.Cycle, (byte)3);
                cycles.Add(cycle);
                string key = "X3/Capsule/ArmorCapsule" + parts[cycle] + "OverlayX3";
                Require(effect.SpriteSheetName == key, "Hyper Chip selected the wrong prepared part atlas.");
                var sequence = effect.SpriteSheet.GetFrameSequence("Original");
                Require(effect.CurrentAnimation.CurrentFrameBoundingBox == sequence[effect.CurrentAnimation.CurrentFrame].BoundingBox,
                    "Hyper Chip kept a cached frame from the previous part atlas.");
                Require(ReferenceEquals(typeof(XSharp.Engine.Graphics.Animation).GetProperty("Sequence", BindingFlags.NonPublic | BindingFlags.Instance)!
                    .GetValue(effect.CurrentAnimation), sequence), "Hyper Chip animation still references another atlas.");
                int lastBeforeTerminal = cycle == 0 ? outbound ? 2 : 32 : 17;
                if (!restoredCycles.Contains(cycle) && state.AnimationRemaining == 1 && state.Entry == (cycle < 3 ? lastBeforeTerminal : 2))
                {
                    string before = Observe(); int index = effect.Index;
                    using var saved = new MemoryStream();
                    using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                    for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
                    string expected = Observe(); saved.Position = 0;
                    using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                    Mute(); effect = engine.Entities.OfType<X3ArmorCapsuleOverlayEffect>().Single(e => e.Index == index);
                    Require(before == Observe(), "Hyper Chip state changed on binary restoration.");
                    for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
                    Require(expected == Observe(), "Hyper Chip atlas transition/RNG diverged after restoration.");
                    restoredCycles.Add(cycle); hyperSnapshots++;
                }
            }
            Require(cycles.Count == 4 && restoredCycles.Count == 4, "Hyper Chip missed a part or snapshot boundary.");
            foreach (var part in parts)
                Require(engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, part, true) &&
                    engine.PlayerArmorEquipment.Get(part) == new ArmorPartEquipment(OriginalGame.X3, true), "Hyper Chip lost a reward.");
            Require(engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == (outbound ? 7 : 0x1C00), "Hyper Chip repeated its resource fill.");
            BaseEngine.RunSingleFrame();
        }

        void Run(ArmorParts part, bool enhanced, bool outbound)
        {
            if (enhanced) engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 0);
            X3ArmorCapsuleOverlayEffect effect = engine.Entities.Create<X3ArmorCapsuleOverlayEffect>(new
                { Part = part, Enhanced = enhanced, Outbound = outbound, PlayerOwner = engine.Player, Origin = engine.Player.Origin }).Target;
            effect.Spawn(); int updates = 0; bool observed = false;
            string Observe() => JsonSerializer.Serialize(new { effect.ControlState, origin = effect.Origin.ToString(), effect.Direction,
                effect.Visible, image = effect.CurrentAnimation.CurrentFrame });
            while (effect.Spawning || effect.Alive)
            {
                Require(++updates < 100, "Capsule overlay did not retire.");
                BaseEngine.RunSingleFrame();
                if (effect.Visible)
                {
                    observed = true; visibleFrames++;
                    Require(effect.CurrentAnimation.CurrentFrame is >= 0 and < 30, "Capsule frame escaped its source atlas.");
                    if (!restored && part == ArmorParts.Arms && !enhanced && !outbound)
                    {
                        string before = Observe(); int index = effect.Index;
                        using var state = new MemoryStream();
                        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                        for (int tick = 0; tick < 9; tick++) BaseEngine.RunSingleFrame();
                        string expected = Observe();
                        state.Position = 0; using (var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                        Mute(); effect = engine.Entities.OfType<X3ArmorCapsuleOverlayEffect>().Single(e => e.Index == index);
                        Require(before == Observe(), "Capsule pose/clock changed on state restoration.");
                        for (int tick = 0; tick < 9; tick++) BaseEngine.RunSingleFrame();
                        Require(expected == Observe(), "Capsule continuation diverged after state restoration.");
                        restored = true;
                    }
                    if (capture != null && part == ArmorParts.Legs && !outbound && !enhanced)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
                        using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
                        SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                        capture = null;
                    }
                }
            }
            Require(observed, "Capsule overlay never became visible.");
            Require(engine.PlayerArmorEquipment.Get(part) == new ArmorPartEquipment(OriginalGame.X3, enhanced), "Capsule equipment was not granted correctly.");
            if (enhanced)
            {
                Require(engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == 0x1C00, "The arm chip did not fill Hyper Charge.");
                engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 0);
                Require(!engine.TryAcquireX3ArmorCapsule(part, true) && engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == 0,
                    "Repeated capsule acquisition refilled Hyper Charge.");
            }
            BaseEngine.RunSingleFrame(); // Drain the normal deferred removal queue.
        }
    }
}
