using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X1CapsulePlayerSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string? capture)
    {
        static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound) sound.Muted = true; }
        void Tick(Keys keys = Keys.NONE) { input(keys); BaseEngine.RunSingleFrame(); }
        int Cached(string field) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        Mute(); var player = engine.Player; player.NoClip = false;
        Require(player.Landed, "X1 capsule player smoke needs the normal grounded spawn.");
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), palettes = Cached("precachedPalettes"), cases = 0;
        var cues = new List<NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        bool restoredAir = false, restoredPose = false;
        var loadouts = new[] { ArmorLoadout.Empty,
            new ArmorLoadout { Helmet = new(OriginalGame.X1), Arms = new(OriginalGame.X1), Body = new(OriginalGame.X1), Legs = new(OriginalGame.X1) },
            new ArmorLoadout { Helmet = new(OriginalGame.X1), Arms = new(OriginalGame.X2), Body = new(OriginalGame.X3), Legs = new(OriginalGame.X1) } };
        bool mixedAvailable = engine.GetSpriteSheetByName("X3/Capsule/ArmorCapsulePlayerX3") != null &&
            engine.GetSpriteSheetByName("X2/Capsule/CapsuleCelebrationX2") != null;
        int routes = mixedAvailable ? 3 : 2;
        foreach (var equipment in loadouts.Take(routes))
        {
            engine.EquipArmor(equipment); player.InputLocked = player.Invincible = false;
            var scene = engine.Entities.Create<X1CapsulePlayerScene>(new { PlayerOwner = player }).Target; scene.Spawn();
            Tick(); var stationary = player.Origin;
            for (int i = 0; i < 10; i++) Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH | Keys.SHOT);
            Require(player.Origin == stationary && player.Standing, "X1 wait accepted physical input or moved on the floor.");
            scene.ApplyPaletteResource(0x164);
            Require(scene.GetPlayerPaletteName(player) == "X1/Capsule/Palette/Player/164" &&
                ReferenceEquals(player.Palette, engine.GetPaletteByName("X1/Capsule/Palette/Player/164")),
                "X1 palette effect did not select the prepared player pulse.");
            Require(scene.GetPlayerPose(player)?.Sheet.StartsWith("X1/") == true, "X1 wait used another base family.");
            player.Origin += new Vector(FixedSingle.FromSubpixels(3), -48);
            player.Velocity = (2, -4); var fraction = player.Origin.X - player.Origin.X.Floor();
            scene.CaptureAt(player.Origin.X.Floor() + 1);
            Require(player.Origin.X - player.Origin.X.Floor() == fraction, "X1 capture cleared the player's X fraction.");
            int airTicks = 0;
            do
            {
                Require(++airTicks < 100, "X1 wait did not settle on the map floor."); Tick();
                if (!restoredAir && airTicks == 10)
                {
                    Continue(8); restoredAir = true;
                }
            } while (scene.WaitState?.Phase != X1PlayerWaitControl.Phase.Grounded || !player.Landed);
            Require(player.Standing && scene.GetPlayerPose(player) != null, "X1 airborne capture did not reach the native ground pose.");
            scene.ApplyPaletteResource(0x160); scene.RestorePlayerPalette();
            Require(scene.GetPlayerPaletteName(player) == null && scene.PaletteState?.BeamResource == 0x160,
                "X1 beam end failed to release player palette ownership independently.");
            scene.RequestCelebration();
            for (int tick = 1; tick <= 70; tick++)
            {
                Tick();
                if (!restoredPose && tick == 12) { Continue(4); restoredPose = true; }
                if (tick == 10) Require(engine.Entities.OfType<X1CapsuleCrystalEffect>().Any(e => e.Alive || e.Spawning), "X1 crystal was not created on the celebration marker.");
                if (cases == routes - 1 && tick == 12 && capture != null)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
                    using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
                    SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                }
            }
            Require(scene.CelebrationState?.Finished == true, "X1 celebration failed to return to ordinary control.");
            Require(engine.PlayerArmorEquipment == equipment, "X1 player scene granted or changed equipment.");
            scene.BeginWalkout(); var beforeWalk = player.Origin;
            scene.SetWalkoutInput(Keys.RIGHT, Keys.RIGHT);
            var walkingFrames = new HashSet<int>();
            for (int i = 0; i < 12; i++)
            {
                Tick(Keys.LEFT); scene.SetWalkoutInput(Keys.RIGHT, Keys.NONE);
                if (i >= 2)
                {
                    Require(player.Walking && player.CurrentAnimation?.Animating == true,
                        $"X1 walkout slid without walking: state={player.State}, animation={player.CurrentAnimation?.Name}, frame={player.CurrentAnimation?.CurrentFrame}, moving={player.Velocity}.");
                    walkingFrames.Add(player.CurrentAnimation!.CurrentFrame);
                }
            }
            Require(walkingFrames.Count > 1, "X1 walkout did not advance its walking frames.");
            Require(player.Origin.X > beforeWalk.X, "X1 forced walkout input did not replace physical input.");
            scene.Release(); Require(!player.InputLocked && !player.Invincible, "X1 scene did not restore prior player flags.");
            scene.Kill(); Tick(); cases++;

            void Continue(int updates)
            {
                string Observe() => JsonSerializer.Serialize(new { scene.Phase, scene.WaitState, scene.CelebrationState, scene.PaletteState,
                    X = player.Origin.X.RawValue, Y = player.Origin.Y.RawValue, Vx = player.Velocity.X.RawValue,
                    Vy = player.Velocity.Y.RawValue, Rng = engine.RNG.Value,
                    Crystals = engine.Entities.OfType<X1CapsuleCrystalEffect>().Where(e => e.Alive && !e.MarkedToRemove).Select(e => e.ControlState).ToArray() });
                string before = Observe(); int id = scene.Index;
                using var saved = new MemoryStream();
                using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                for (int i = 0; i < updates; i++) Tick(); string expected = Observe();
                saved.Position = 0; using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                Mute(); player = engine.Player; scene = engine.Entities.OfType<X1CapsulePlayerScene>().Single(s => s.Index == id);
                Require(before == Observe(), "X1 scene state changed on restoration.");
                for (int i = 0; i < updates; i++) Tick(); Require(expected == Observe(), "X1 scene/RNG continuation diverged.");
            }
        }
        Require(restoredAir && restoredPose, "X1 player scene missed a save continuation route.");
        // The console's live sv_god projection must not restart the entity's
        // temporary immunity timer when the full engine snapshot is restored.
        var immunityTimer = typeof(XSharp.Engine.Entities.Sprite).GetField("invincibilityFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var immunityDuration = typeof(XSharp.Engine.Entities.Sprite).GetField("invincibilityFrames", BindingFlags.NonPublic | BindingFlags.Instance)!;
        engine.Console.Enqueue("sv_cheats 1; sv_god 1"); engine.Console.Flush();
        player.MakeInvincible(60, true);
        for (int i = 0; i < 5; i++) Tick();
        int beforeImmunityTick = (int)immunityTimer.GetValue(player)!;
        using (var savedImmunity = new MemoryStream())
        {
            using (var writer = new BinaryWriter(savedImmunity, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            for (int i = 0; i < 8; i++) Tick();
            engine.PlayerGodMode = false;
            savedImmunity.Position = 0;
            using (var reader = new BinaryReader(savedImmunity, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        }
        Mute(); player = engine.Player;
        Require(player.Invincible && (int)immunityDuration.GetValue(player)! == 60 &&
            (int)immunityTimer.GetValue(player)! == beforeImmunityTick && player.GodMode && engine.Console.Variables["sv_god"].Bool,
            "Console restoration overwrote the player's temporary invincibility state.");
        Require(cues.Count(c => c.Game == OriginalGame.X1 && c.Command == 0x2D) == cases, "X1 celebration cue was lost or repeated.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"), "X1 scene loaded late assets.");
        Require(engine.ROMPath == null, "X1 player scene read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1CapsulePlayer = true, cases, nativeWait = true, airborneCapture = true,
            celebrationAndCrystal = true, paletteOwnership = true, temporaryImmunityRestoration = true, persistentGodRestoration = true, mixedArmor = mixedAvailable, saveAndRngContinuation = true, noLateAssets = true, noRom = true, muted = true,
            scope = "Player-pass scene bridge and scene-local palettes; full body, beam and camera integration remain separate." }));
        return 0;
    }
}
