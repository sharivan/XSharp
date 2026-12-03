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

internal static class X1CapsuleAcquisitionSmoke
{
    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Mute()
        { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted = true; }
        void Tick() { input(Keys.NONE); BaseEngine.RunSingleFrame(); }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); engine.EquipArmor(ArmorLoadout.Empty); engine.PlayerGodMode = true;
        var start = engine.Player.Origin; string inventory = engine.GameManager.CaptureState();
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), palettes = Cached("precachedPalettes");
        int frames = 0, snapshots = 0, particleUpdates = 0;
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        var aborted = engine.Entities.Create<X1CapsulePlayerScene>().Target;
        aborted.Spawn(); Tick(); aborted.BeginAcquisition(2, engine.Player.Origin);
        for (int i = 0; i < 260; i++) Tick();
        Require(engine.Entities.OfType<X1ArmorCapsuleOverlayEffect>().Any(e => e.Alive && !e.MarkedToRemove),
            "X1 abort fixture did not reach the incoming overlay.");
        aborted.Release(); aborted.Kill();
        for (int i = 0; i < 100; i++) Tick();
        Require(engine.PlayerArmorParts == ArmorParts.None, "An aborted X1 overlay granted a late reward.");
        foreach (var route in new[] { (Stage: 2, Part: ArmorParts.Body, Updates: 525),
            (Stage: 4, Part: ArmorParts.Arms, Updates: 821), (Stage: 5, Part: ArmorParts.Helmet, Updates: 645),
            (Stage: 8, Part: ArmorParts.Legs, Updates: 663) })
        {
            engine.GameManager.RestoreState(inventory); engine.EquipArmor(ArmorLoadout.Empty);
            var player = engine.Player; player.NoClip = player.InputLocked = player.Invincible = false;
            player.Origin = start; player.Velocity = Vector.NULL_VECTOR; player.SetStandState();
            var scene = engine.Entities.Create<X1CapsulePlayerScene>().Target; scene.Spawn(); Tick();
            scene.BeginAcquisition(route.Stage, player.Origin, player.Direction, player.Layer);
            Require(engine.PlayerArmorParts == ArmorParts.None, "X1 capture granted the reward before its overlay marker.");
            bool sawIncoming = false, sawOutgoing = false, sawCelebration = false, sawPulse = false;
            int completed = 0;
            for (int update = 1; update <= route.Updates; update++)
            {
                Tick(); frames++;
                var overlays = engine.Entities.OfType<X1ArmorCapsuleOverlayEffect>().Where(e => e.Alive && !e.MarkedToRemove).ToArray();
                sawIncoming |= overlays.Any(e => !e.Outbound); sawOutgoing |= overlays.Any(e => e.Outbound);
                sawCelebration |= scene.Phase == X1CapsulePlayerScene.ScenePhase.Celebration;
                sawPulse |= scene.PaletteState?.BeamResource is 0x162 or 0x164 or 0x166;
                particleUpdates += engine.Entities.OfType<X1ArmorCapsuleParticleEffect>().Count(e => e.Alive && !e.MarkedToRemove);
                if (update < 256) Require(engine.PlayerArmorParts == ArmorParts.None, "X1 reward preceded creation of the incoming overlay.");
                if (update == 404) Require(scene.GetPlayerPaletteName(player) == null, "X1 beam end retained the player palette.");
                if (scene.AcquisitionState?.Phase == X1ArmorCapsuleAcquisitionControl.Phase.Complete) completed = update;
                if (route.Stage == 2 && update is 100 or 300 or 480) Continue(4);
            }
            Require(completed == route.Updates && scene.Phase == X1CapsulePlayerScene.ScenePhase.Released,
                $"X1 stage{route.Stage} acquisition ended at {completed}, expected {route.Updates}.");
            Require(sawIncoming && sawOutgoing && sawCelebration && sawPulse, "X1 acquisition missed a presentation phase.");
            Require(engine.PlayerArmorParts == route.Part && engine.PlayerArmorEquipment.Get(route.Part)?.Game == OriginalGame.X1,
                "X1 acquisition did not grant precisely the source part.");
            Require(!player.InputLocked && !player.Invincible && player.GodMode, "X1 acquisition did not restore independent player flags.");
            scene.Kill(); Tick();

            void Continue(int updates)
            {
                string Observe() => JsonSerializer.Serialize(new { scene.Phase, scene.AcquisitionState, scene.WaitState,
                    scene.CelebrationState, scene.PaletteState, X = player.Origin.X.RawValue, Y = player.Origin.Y.RawValue,
                    Vx = player.Velocity.X.RawValue, Vy = player.Velocity.Y.RawValue, engine.RNG.Value, engine.PlayerArmorEquipment,
                    Particles = engine.Entities.OfType<X1ArmorCapsuleParticleEffect>().Where(e => e.Alive && !e.MarkedToRemove)
                        .Select(e => new { e.Index, e.ControlState, X = e.Origin.X.RawValue, Y = e.Origin.Y.RawValue, Owner = e.SceneOwner?.Index }).ToArray(),
                    Overlays = engine.Entities.OfType<X1ArmorCapsuleOverlayEffect>().Where(e => e.Alive && !e.MarkedToRemove)
                        .Select(e => new { e.Index, e.ControlState }).ToArray() });
                string before = Observe(); int id = scene.Index;
                using var saved = new MemoryStream();
                using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                for (int i = 0; i < updates; i++) Tick(); string expected = Observe();
                saved.Position = 0;
                using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                Mute(); player = engine.Player; scene = engine.Entities.OfType<X1CapsulePlayerScene>().Single(e => e.Index == id);
                Require(before == Observe(), "X1 acquisition state changed during full-state restore.");
                for (int i = 0; i < updates; i++) Tick();
                Require(expected == Observe(), "X1 acquisition/child/RNG continuation diverged after restore."); snapshots++;
                // Return to the sampled update so the outer source-timer check
                // still counts precisely one logical acquisition update per loop.
                saved.Position = 0;
                using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                Mute(); player = engine.Player; scene = engine.Entities.OfType<X1CapsulePlayerScene>().Single(e => e.Index == id);
            }
        }
        Require(particleUpdates > 0 && snapshots == 3, "X1 acquisition missed particle or save-state routes.");
        Require(cues.Count(e => e.Game == OriginalGame.X1 && e.Command == 0x4B) == 5 &&
            cues.Count(e => e.Game == OriginalGame.X1 && e.Command == 0x2D) == 4, "X1 acquisition/celebration sound count changed.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"),
            "X1 acquisition loaded assets during gameplay.");
        Require(engine.ROMPath == null, "X1 acquisition read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1CapsuleAcquisition = true, cases = 4, frames, snapshots,
            particleUpdates, sourceWalkouts = true, markerRewards = true, noLateRewardAfterAbort = true,
            noLateAssets = true, noRom = true, muted = true,
            scope = "Player/acquisition/beam/upgrade children hosted on a fixture. Placed body, terrain solids, emergence, camera and admission remain separate." }));
        return 0;
    }
}
