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
    internal static int Run(BaseEngine engine, string? capture)
    {
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Mute() { for (int channel = 0; channel < 8; channel++) if (engine.GetSoundChannelByIndex(channel) is NAudioSoundChannel sound) sound.Muted = true; }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); engine.Player.NoClip = true; engine.Player.InputLocked = true; engine.Player.Invincible = true;
        engine.Player.Origin = engine.Camera.Origin + new Vector(0, 40);
        engine.EquipArmor(ArmorLoadout.Empty);
        var requests = new List<NativeSoundRequest>(); engine.NativeSoundRequested += requests.Add;
        var parts = new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs };
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), visibleFrames = 0;
        bool restored = false;
        foreach (var part in parts) Run(part, false, false);
        Run(ArmorParts.Arms, true, false); Run(ArmorParts.Body, false, true);
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Capsule effects loaded late assets.");
        Require(engine.ROMPath == null, "Capsule effects acquired a runtime ROM dependency.");
        Require(restored, "The capsule effect was not tested through engine state restoration.");
        Require(requests.Count(r => r.Source == typeof(X3ArmorCapsuleOverlayEffect).FullName && r.Command == 0x2B) == 5,
            "Incoming/outgoing effects produced the wrong number of upgrade cues.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3CapsuleOverlay = true, fourParts = true, armChip = true,
            outgoing = true, rewardOnce = true, nativeResourceFill = true, visibleFrames, stateRestore = restored,
            noLateAssets = true, noRom = true, muted = true }));
        return 0;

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
