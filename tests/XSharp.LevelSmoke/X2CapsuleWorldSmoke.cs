using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X2CapsuleWorldSmoke
{
    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }
    internal static int ValidateNativePlacement(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X2 && engine.CurrentLevel is 1 or 6 or 7 or 8,
            "Expected a supported native X2 capsule map.");
        var capsule = engine.Entities.OfType<ArmorCapsule>().Single();
        var source = new X2ArmorCapsuleWorldControl(engine.CurrentLevel);
        Require(capsule.Game == XSharp.Engine.Content.OriginalGame.X2 && capsule.Part == source.Part &&
            capsule.Origin == new Vector(source.OriginX, source.OriginY), "X2 source placement/reward changed.");
        Require(capsule.ResourcesCreated && capsule.SpriteSheetName == "X2/Capsule/ArmorCapsuleBodyX2" &&
            capsule.SpawnOnNear && capsule.Respawnable, "X2 placement lost art or proximity registration.");
        Require(capsule.InitialCameraMinimumX == (engine.CurrentLevel == 7 ? (XSharp.Math.Fixed.FixedSingle?)5696 : null),
            "The rising X2 capsule lost its authored camera minimum.");
        engine.Player.NoClip = true; engine.Player.Origin = capsule.Origin + new Vector(-60, 0);
        engine.Camera.NoConstraints = true;
        engine.Camera.MoveToLeftTop(capsule.Origin - new Vector(128, 112), new Vector(32767, 32767));
        for (int i = 0; i < 180; i++) BaseEngine.RunSingleFrame();
        Require(capsule.Alive && !capsule.MarkedToRemove && capsule.Visible && capsule.X2ControlState != null,
            "The exported X2 capsule did not appear through camera proximity.");
        Require(engine.ROMPath == null, "X2 placement read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX2CapsulePlacement = true, stage = engine.CurrentLevel,
            sourcePosition = true, namedProperties = true, cameraApproach = true, visible = true,
            phase = capsule.X2ControlState?.Phase.ToString(), noRom = true, muted = true,
            scope = "Exported native map startup/proximity; complete original room/task parity remains separate." }));
        return 0;
    }
    internal static int Run(BaseEngine engine, Action<Keys> input, bool customDialogue = false, Action<ArmorParts>? afterReward = null)
    {
        void Mute()
        { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true; }
        void Tick() { input(Keys.NONE); BaseEngine.RunSingleFrame(); }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); engine.EquipArmor(ArmorLoadout.Empty); engine.PlayerGodMode = true;
        string inventory = engine.GameManager.CaptureState(); var anchor = engine.Player.Origin;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), palettes = Cached("precachedPalettes");
        int snapshots = 0, totalUpdates = 0;
        foreach (var sequence in new[] { ArmorParts.Body, ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs })
        {
            engine.GameManager.RestoreState(inventory); engine.EquipArmor(ArmorLoadout.Empty);
            var player = engine.Player; player.NoClip = player.InputLocked = player.Invincible = false;
            player.Origin = anchor; player.StopMoving(); player.SetStandState();
            var origin = player.Origin.RoundToFloor() + new Vector(48, -46);
            var bounds = engine.CameraConstraintsBox;
            XSharp.Engine.Entities.HUD.Dialogue? custom = null;
            if (customDialogue)
            {
                engine.Language = "pt-BR";
                custom = engine.Entities.Create<XSharp.Engine.Entities.HUD.Dialogue>(new
                    { File = "Dialogs/CapsuleExample.md", FramesPerCharacter = 0 }).Target;
                custom.Spawn();
            }
            var capsule = engine.Entities.Create<ArmorCapsule>(new { Origin = origin, Game = XSharp.Engine.Content.OriginalGame.X2, Part = sequence,
                DialogueEntity = custom, KillOnOffscreen = false, CameraTarget = (Vector?)(engine.Camera.LeftTop + new Vector(16, 0)) }).Target;
            capsule.Spawn(); bool entered = false, savedLight = false, savedBeam = false, completed = false;
            bool sawWindow = false, sawCapture = false, sawCelebration = false;
            for (int update = 0; update < 2400; update++)
            {
                Tick(); totalUpdates++;
                if (capsule.X2ControlState?.Phase == X2ArmorCapsuleWorldControl.Phase.Idle)
                    player.Origin = origin + new Vector(-30, 14);
                if (capsule.X2Dialogue is { } hud) { hud.InputOverride = Keys.START; sawWindow = true; }
                if (capsule.X2Dialogue is { } && engine.Entities.OfType<X2ArmorCapsuleHologramEffect>()
                    .Any(e => e.ControlState?.Phase == X2ArmorCapsuleHologramControl.Phase.Speaking))
                    Require(player.Direction == (sequence == ArmorParts.Helmet ? Direction.LEFT : Direction.RIGHT),
                        "The native Light orientation requested the wrong player facing.");
                if (custom is { Active: true })
                {
                    Require(custom.SelectedLanguage == "pt-BR", "Custom capsule dialogue lost its selected language.");
                    sawWindow = true; custom.Next();
                }
                sawCapture |= capsule.Acquiring;
                sawCelebration |= capsule.X2PlayerScene?.Phase == X2CapsulePlayerScene.ScenePhase.Celebration;
                if (!savedLight && engine.Entities.OfType<X2ArmorCapsuleHologramEffect>()
                    .Any(e => e.ControlState?.Phase == X2ArmorCapsuleHologramControl.Phase.Materialize))
                { RoundTrip(); savedLight = true; }
                if (!entered && capsule.X2ControlState?.Phase == X2ArmorCapsuleWorldControl.Phase.Open &&
                    capsule.X2PlayerScene?.Phase == X2CapsulePlayerScene.ScenePhase.Released &&
                    !engine.Entities.OfType<X2ArmorCapsuleHologramEffect>().Any(e => e.Alive && !e.MarkedToRemove))
                {
                    Require(engine.CameraConstraintsBox == bounds, "X2 dialogue did not restore camera constraints.");
                    player.Origin = origin + new Vector(0.375, 14); player.StopMoving(); entered = true;
                }
                if (!savedBeam && capsule.X2ControlState?.Acquisition is { Phase: X2ArmorCapsuleAcquisitionControl.Phase.Charge, Remaining: 150 })
                { RoundTrip(); savedBeam = true; }
                if (capsule.X2ControlState?.Phase == X2ArmorCapsuleWorldControl.Phase.WaitForDespawn)
                { completed = true; break; }
            }
            Require(completed && entered && sawWindow && sawCapture && sawCelebration && savedLight && savedBeam,
                $"X2 {sequence} did not complete its placed scene: {JsonSerializer.Serialize(capsule.X2ControlState)}.");
            Require(engine.PlayerArmorParts == capsule.Part && !player.InputLocked && !player.Invincible && player.GodMode,
                "X2 world capsule lost its marker reward or restored the wrong player flags.");
            Require(engine.CameraConstraintsBox == bounds, "X2 acquisition changed restored camera constraints.");
            Console.WriteLine(JsonSerializer.Serialize(new { x2CapsuleCase = sequence.ToString(), completed, savedLight, savedBeam, sawCelebration }));
            afterReward?.Invoke(capsule.Part);
            capsule.Kill(); custom?.Kill(); Tick();
            var owned = engine.Entities.Create<ArmorCapsule>(new { Origin = origin, Game = XSharp.Engine.Content.OriginalGame.X2, Part = sequence }).Target;
            owned.Spawn(); Tick();
            Require(!owned.Alive || owned.MarkedToRemove, "An owned X2 part capsule reappeared.");

            void RoundTrip()
            {
                string Observe() => JsonSerializer.Serialize(new { capsule.X2ControlState, capsule.Acquiring,
                    Scene = capsule.X2PlayerScene?.Phase, Wait = capsule.X2PlayerScene?.WaitState,
                    Palette = capsule.X2PlayerScene?.PaletteState, Celebration = capsule.X2PlayerScene?.CelebrationState,
                    X = player.Origin.X.RawValue, Y = player.Origin.Y.RawValue,
                    Vx = player.Velocity.X.RawValue, Vy = player.Velocity.Y.RawValue,
                    Contact = capsule.GetPlayerSolidContact(player), engine.RNG.Value, engine.PlayerArmorEquipment,
                    Light = engine.Entities.OfType<X2ArmorCapsuleHologramEffect>().Select(e => new { e.Index, e.ControlState }).ToArray(),
                    Particles = engine.Entities.OfType<X2ArmorCapsuleParticleEffect>().Select(e => new { e.Index, e.ControlState }).ToArray(),
                    Window = capsule.X2Dialogue?.WindowState, Text = capsule.X2Dialogue?.TextState });
                int id = capsule.Index; string before = Observe();
                using var saved = new MemoryStream();
                using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                for (int i = 0; i < 4; i++) Tick(); string expected = Observe();
                saved.Position = 0;
                using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                Mute(); player = engine.Player; capsule = engine.Entities.OfType<ArmorCapsule>().Single(e => e.Index == id);
                custom = capsule.DialogueEntity;
                Require(before == Observe(), "X2 placed capsule changed on binary restore.");
                for (int i = 0; i < 4; i++) Tick();
                Require(expected == Observe(), "X2 placed capsule/children/RNG continuation diverged."); snapshots++;
            }
        }
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"),
            "X2 world capsule loaded assets during gameplay.");
        Require(engine.ROMPath == null, "X2 world capsule read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x2PlacedCapsules = true, customDialogue, cases = 4, totalUpdates, snapshots,
            nativeCollisionPasses = true, dialogueAndAcquisition = true, cameraRestored = true, noLateAssets = true,
            noRom = true, muted = true, scope = "All four ordinary X2 scenes on a fixture. Native stage geometry and scene-pool scheduling remain separate." }));
        return 0;
    }
}
