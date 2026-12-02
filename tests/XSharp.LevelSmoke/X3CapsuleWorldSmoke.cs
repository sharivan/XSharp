using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X3CapsuleWorldSmoke
{
    private static void Require(bool test, string message) { if (!test) throw new InvalidOperationException(message); }
    internal static int ValidateNativePlacement(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X3 && engine.CurrentLevel is >= 1 and <= 8, "Expected an ordinary native X3 level.");
        var capsules = engine.Entities.OfType<ArmorCapsuleX3>().ToArray();
        Require(capsules.Length == 1, "Native level did not create its named capsule placement.");
        var capsule = capsules[0]; var expected = new X3ArmorCapsuleWorldControl(engine.CurrentLevel);
        Require(capsule.Sequence == (X3CapsuleSequence)engine.CurrentLevel && capsule.Part == expected.Part && capsule.Enhanced == expected.Enhanced,
            "Native capsule lost its authored sequence.");
        Require(capsule.Origin == new Vector(expected.OriginX, expected.OriginY), "Native capsule lost its source position.");
        string sheet = "X3/Capsule/ArmorCapsule" + (expected.Enhanced ? "Pink" : "Blue") + "X3";
        Require(capsule.ResourcesCreated && capsule.SpriteSheetName == sheet && capsule.PaletteName == sheet,
            "Native placement created resources before applying its capsule palette.");
        Require(capsule.SpawnOnNear && capsule.Respawnable, "Native placement lost its proximity policy.");
        Require(engine.ROMPath == null, "Native capsule placement acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3CapsulePlacement = true, stage = engine.CurrentLevel,
            sequence = capsule.Sequence.ToString(), namedProperties = true, sourcePosition = true,
            preparedPalette = true, proximity = true, noRom = true, muted = true,
            scope = "Production package startup and named placement; this does not play through the original capsule room." }));
        return 0;
    }
    internal static int Run(BaseEngine engine, string? capture, X3CapsuleSequence sequence, bool refuse)
    {
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); var player = engine.Player; player.NoClip = false; player.InputLocked = true;
        var binding = new X3ArmorCapsuleWorldControl((int)sequence);
        Require(!refuse || binding.Enhanced, "Only chip capsules have a missing-part refusal.");
        engine.EquipArmor(binding.Part, binding.Enhanced && !refuse ? new(OriginalGame.X3) : null);
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        var oldBounds = engine.CameraConstraintsBox;
        var origin = player.Origin.RoundToFloor() + new Vector(48, -14);
        var capsule = engine.Entities.Create<ArmorCapsuleX3>(new
        { Origin = origin, Sequence = sequence, KillOnOffscreen = false,
            CameraTarget = binding.ChangesCameraBounds ? (Vector?)(engine.Camera.LeftTop + new Vector(16, 0)) : null }).Target;
        capsule.Spawn();
        bool entered = false, particle = false, saved = false, hologramSaved = false;
        void RoundTrip(int frames)
        {
            int index = capsule.Index;
            string Observe() => JsonSerializer.Serialize(new { capsule.ControlState, capsule.PlayerControlled,
                holograms = engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Select(e => new { e.Index, e.ControlState }),
                windows = engine.Entities.OfType<XSharp.Engine.Entities.HUD.X3CapsuleDialogueHUD>().Select(e => new { e.Index, e.WindowState, e.TextState }) });
            string before = Observe();
            using var snapshot = new MemoryStream();
            using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            for (int i = 0; i < frames; i++) BaseEngine.RunSingleFrame();
            string after = Observe(); ushort rng = engine.RNG.Value;
            snapshot.Position = 0;
            using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
            Mute(); player = engine.Player; capsule = engine.Entities.OfType<ArmorCapsuleX3>().Single(e => e.Index == index);
            Require(before == Observe(), "World capsule state changed on restore.");
            for (int i = 0; i < frames; i++) BaseEngine.RunSingleFrame();
            Require(after == Observe() && rng == engine.RNG.Value,
                "World capsule/hologram callbacks or particle RNG diverged after restore.");
        }
        for (int tick = 0; tick < 3000; tick++)
        {
            if (capsule.ControlState?.Phase == X3ArmorCapsuleWorldControl.Phase.Idle)
                player.Origin = origin + new Vector(-30, 14);
            if (capsule.Dialogue is { } hud) hud.InputOverride = Keys.START;
            if (!hologramSaved && engine.Entities.OfType<X3ArmorCapsuleHologramEffect>()
                .Any(e => e.ControlState?.Phase == X3ArmorCapsuleHologramControl.Phase.Materialize))
            { RoundTrip(60); hologramSaved = true; }
            if (!refuse && !entered && capsule.ControlState?.Phase == X3ArmorCapsuleWorldControl.Phase.Open &&
                !capsule.PlayerControlled && !engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Any(e => e.Alive && !e.MarkedToRemove))
            {
                player.Origin = origin + new Vector(0, 14); entered = true;
            }
            particle |= engine.Entities.OfType<X3ArmorCapsuleParticleEffect>().Any(e => e.Alive && !e.MarkedToRemove);
            if (!saved && capsule.ControlState?.Acquisition?.Phase == X3ArmorCapsuleAcquisitionControl.Phase.Charge)
            {
                RoundTrip(11); saved = true;
            }
            if (capsule.ControlState?.Phase == X3ArmorCapsuleWorldControl.Phase.WaitForDespawn && !capsule.PlayerControlled &&
                !engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Any(e => e.Alive && !e.MarkedToRemove)) break;
            Require(tick < 2999, $"World capsule did not complete: {JsonSerializer.Serialize(capsule.ControlState)}, owned={capsule.PlayerControlled}, entered={entered}.");
            BaseEngine.RunSingleFrame();
        }
        Require(hologramSaved, "World capsule skipped hologram callback continuation.");
        Require(refuse || entered && particle && saved, "World capsule skipped entry, particles or full-state continuation.");
        Require(refuse == !engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, binding.Part, binding.Enhanced),
            "World capsule reward inventory did not match admission.");
        Require(refuse || engine.PlayerArmorEquipment.Get(binding.Part) is { Game: OriginalGame.X3 } equipment &&
            equipment.Enhanced == binding.Enhanced, "World capsule did not equip its reward.");
        Require(!capsule.PlayerControlled && player.InputLocked, "World capsule did not restore the original player input lock.");
        Require(engine.CameraConstraintsBox == oldBounds, "World capsule changed stage camera bounds.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "World capsule loaded late assets.");
        if (capture != null)
        {
            using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        capsule.Kill(); BaseEngine.RunSingleFrame();
        var acquired = engine.Entities.Create<ArmorCapsuleX3>(new { Origin = origin, Sequence = sequence }).Target;
        acquired.Spawn(); BaseEngine.RunSingleFrame();
        Require(refuse || acquired.MarkedToRemove || !acquired.Alive, "Collected capsule reappeared.");
        Require(engine.ROMPath == null, "World capsule acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new { worldX3Capsule = true, sequence = sequence.ToString(), refusal = refuse, dialogue = true,
            particles = particle, reward = !refuse, binaryStateAndRngContinuation = saved, hologramCallbackContinuation = hologramSaved,
            collectedCapsuleHidden = !refuse,
            noLateAssets = true, noRom = true, muted = true,
            scope = "Functional placed ordinary capsule; native solid-helper displacement, player poses, palette/audio control and original rendered-scene parity remain pending." }));
        return 0;
    }
}
