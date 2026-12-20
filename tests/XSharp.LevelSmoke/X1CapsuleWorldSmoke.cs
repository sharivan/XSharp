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

internal static class X1CapsuleWorldSmoke
{
    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }

    internal sealed class WalkoutCheck
    {
        private readonly HashSet<int> frames = new();
        private bool descending, pendingTouchdown;

        public int AnimatedFrames => frames.Count;

        public void Observe(XSharp.Engine.Entities.Player player, ArmorCapsule capsule)
        {
            var acquisition = capsule.X1ControlState?.Acquisition;
            bool walkingOut = acquisition is { Phase: X1ArmorCapsuleAcquisitionControl.Phase.Walkout,
                WalkoutEntry: 2, WalkoutRemaining: < 35 };
            if (pendingTouchdown)
                Require(player.Landed && player.Velocity.Y == 0 && player.Velocity.X > 0 &&
                    player.Walking && player.CurrentAnimation?.Animating == true,
                    $"X1 {capsule.Part} did not resume walking on the update after floor contact.");

            // Strict X1 latches floor contact while FALL still retains its vertical speed.
            // Allow only that transition and require animated walking on the very next tick.
            pendingTouchdown = walkingOut && descending && player.Physics.DeferFlatFloorContact &&
                player.Landed && player.Falling && player.Velocity.Y > 0 && player.Velocity.X > 0;
            descending = player.Falling && !player.Landed && player.Velocity.Y > 0;
            if (!walkingOut || !player.Landed || player.Velocity.X == 0 || pendingTouchdown) return;

            Require(player.Walking && player.CurrentAnimation?.Animating == true,
                $"X1 {capsule.Part} acquisition walkout slid: state={player.State}, animation={player.CurrentAnimation?.Name}, velocity={player.Velocity}, input={player.Keys}.");
            frames.Add(player.CurrentAnimation!.CurrentFrame);
        }

        public void Verify(ArmorCapsule capsule) =>
            Require(!pendingTouchdown && frames.Count > 1, $"X1 {capsule.Part} did not animate its grounded exit walk.");
    }

    internal static void ApproachCapsule(BaseEngine engine, ArmorCapsule capsule)
    {
        // Centering the camera immediately skips the entering 32-pixel column.
        int boundary = (capsule.Origin.X.Floor() & ~31) - 256;
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        const int halfWidth = 128;
        engine.Camera.SetOrigin(new Vector(boundary - 1 + halfWidth, capsule.Origin.Y), false);
        BaseEngine.RunSingleFrame();
        Require(!capsule.Alive && !capsule.Spawning, "Capsule spawned before its camera column.");
        engine.Camera.SetOrigin(new Vector(boundary + halfWidth, capsule.Origin.Y), false);
        BaseEngine.RunSingleFrame();
        engine.Camera.MoveToLeftTop(capsule.Origin - new Vector(128, 112), new Vector(32767, 32767));
    }

    internal static int ValidateNativePlacement(BaseEngine engine)
    {
        Require(engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && engine.CurrentLevel is 2 or 4 or 5 or 8,
            "Expected a supported native X1 capsule map.");
        var capsule = engine.Entities.OfType<ArmorCapsule>().Single();
        var expected = new X1ArmorCapsuleWorldControl(engine.CurrentLevel);
        Require(capsule.Game == XSharp.Engine.Content.OriginalGame.X1 && capsule.Part == expected.Part &&
            capsule.Origin == new Vector(expected.OriginX, expected.OriginY), "X1 source placement/reward changed.");
        Require(capsule.ResourcesCreated && capsule.SpriteSheetName == "X1/Capsule/ArmorCapsuleBodyX1" &&
            capsule.SpawnOnNear && capsule.Respawnable, "X1 placement lost its prepared art or proximity policy.");
        Require(capsule.RequireStrictX1Dash == (engine.CurrentLevel == 8), "Native boots capsule lost its configurable strict-player gate.");
        engine.Player.NoClip = true;
        engine.Player.Origin = capsule.Origin + new Vector(-60, 0);
        ApproachCapsule(engine, capsule);
        for (int i = 0; i < 180; i++) BaseEngine.RunSingleFrame();
        if (engine.CurrentLevel == 8 && (engine.PlayerProfile.Name != "x1-strict" || engine.CanPlayerDash))
        {
            Require(!capsule.Alive && capsule.X1ControlState == null, "An ineligible boots capsule spawned or initialized its body.");
            Console.WriteLine(JsonSerializer.Serialize(new { nativeX1CapsulePlacement = true, stage = 8,
                profile = engine.PlayerProfile.Name, canDash = engine.CanPlayerDash, hiddenAsConfigured = true, noRom = engine.ROMPath == null }));
            return 0;
        }
        Require(capsule.Alive && !capsule.MarkedToRemove && capsule.Visible && capsule.X1ControlState != null,
            "X1 authored capsule did not appear through camera proximity.");
        Require(engine.ROMPath == null, "X1 placement read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX1CapsulePlacement = true, stage = engine.CurrentLevel,
            sourcePosition = true, namedProperties = true, cameraApproach = true, visible = true,
            phase = capsule.X1ControlState?.Phase.ToString(), noRom = true, muted = true,
            scope = "Native map startup/proximity; Chameleon room defeat gate and rising debris presentation remain pending." }));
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
        foreach (var sequence in new[] { ArmorParts.Arms, ArmorParts.Legs })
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
            var capsule = engine.Entities.Create<ArmorCapsule>(new { Origin = origin, Game = XSharp.Engine.Content.OriginalGame.X1, Part = sequence,
                DialogueEntity = custom, KillOnOffscreen = false, CameraTarget = (Vector?)(engine.Camera.LeftTop + new Vector(16, 0)) }).Target;
            capsule.Spawn(); bool entered = false, savedLight = false, savedBeam = false, completed = false;
            bool sawWindow = false, sawCapture = false, sawCelebration = false;
            var walkout = new WalkoutCheck();
            for (int update = 0; update < 2400; update++)
            {
                Tick(); totalUpdates++;
                walkout.Observe(player, capsule);
                if (capsule.X1ControlState?.Phase == X1ArmorCapsuleWorldControl.Phase.Idle)
                    player.Origin = origin + new Vector(-30, 14);
                if (capsule.X1Dialogue is { } hud) { hud.InputOverride = Keys.START; sawWindow = true; }
                if (capsule.X1Dialogue is { } && engine.Entities.OfType<X1ArmorCapsuleHologramEffect>()
                    .Any(e => e.ControlState?.Phase == X1ArmorCapsuleHologramControl.Phase.Speaking))
                    Require(player.Direction == (sequence == ArmorParts.Arms ? Direction.LEFT : Direction.RIGHT),
                        "The native Light orientation requested the wrong player facing.");
                if (custom is { Active: true })
                {
                    Require(custom.SelectedLanguage == "pt-BR", "Custom capsule dialogue lost its selected language.");
                    sawWindow = true; custom.Next();
                }
                sawCapture |= capsule.Acquiring;
                sawCelebration |= capsule.PlayerScene?.Phase == X1CapsulePlayerScene.ScenePhase.Celebration;
                if (!savedLight && engine.Entities.OfType<X1ArmorCapsuleHologramEffect>()
                    .Any(e => e.ControlState?.Phase == X1ArmorCapsuleHologramControl.Phase.Materialize))
                { RoundTrip(); savedLight = true; }
                if (!entered && capsule.X1ControlState?.Phase == X1ArmorCapsuleWorldControl.Phase.Open &&
                    capsule.PlayerScene?.Phase == X1CapsulePlayerScene.ScenePhase.Released &&
                    !engine.Entities.OfType<X1ArmorCapsuleHologramEffect>().Any(e => e.Alive && !e.MarkedToRemove))
                {
                    Require(engine.CameraConstraintsBox == bounds, "X1 dialogue did not restore camera constraints.");
                    player.Origin = origin + new Vector(0.375, 14); player.StopMoving(); entered = true;
                }
                if (!savedBeam && capsule.X1ControlState?.Acquisition is { Phase: X1ArmorCapsuleAcquisitionControl.Phase.Charge, Remaining: 150 })
                { RoundTrip(); savedBeam = true; }
                if (capsule.X1ControlState?.Phase == X1ArmorCapsuleWorldControl.Phase.WaitForDespawn)
                { completed = true; break; }
            }
            Require(completed && entered && sawWindow && sawCapture && sawCelebration && savedLight && savedBeam,
                $"X1 {sequence} did not complete its placed scene: {JsonSerializer.Serialize(capsule.X1ControlState)}.");
            walkout.Verify(capsule);
            Require(engine.PlayerArmorParts == capsule.Part && !player.InputLocked && !player.Invincible && player.GodMode,
                "X1 world capsule lost its marker reward or restored the wrong player flags.");
            Require(engine.CameraConstraintsBox == bounds, "X1 acquisition changed restored camera constraints.");
            afterReward?.Invoke(capsule.Part);
            capsule.Kill(); custom?.Kill(); Tick();
            var owned = engine.Entities.Create<ArmorCapsule>(new { Origin = origin, Game = XSharp.Engine.Content.OriginalGame.X1, Part = sequence }).Target;
            owned.Spawn(); Tick();
            Require(!owned.Alive || owned.MarkedToRemove, "An owned X1 part capsule reappeared.");

            void RoundTrip()
            {
                string Observe() => JsonSerializer.Serialize(new { capsule.X1ControlState, capsule.Acquiring,
                    Scene = capsule.PlayerScene?.Phase, Wait = capsule.PlayerScene?.WaitState,
                    Palette = capsule.PlayerScene?.PaletteState, Celebration = capsule.PlayerScene?.CelebrationState,
                    X = player.Origin.X.RawValue, Y = player.Origin.Y.RawValue,
                    Vx = player.Velocity.X.RawValue, Vy = player.Velocity.Y.RawValue,
                    Contact = capsule.GetPlayerSolidContact(player), engine.RNG.Value, engine.PlayerArmorEquipment,
                    Light = engine.Entities.OfType<X1ArmorCapsuleHologramEffect>().Select(e => new { e.Index, e.ControlState }).ToArray(),
                    Particles = engine.Entities.OfType<X1ArmorCapsuleParticleEffect>().Select(e => new { e.Index, e.ControlState }).ToArray(),
                    Window = capsule.X1Dialogue?.WindowState, Text = capsule.X1Dialogue?.TextState });
                int id = capsule.Index; string before = Observe();
                using var saved = new MemoryStream();
                using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                for (int i = 0; i < 4; i++) Tick(); string expected = Observe();
                saved.Position = 0;
                using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
                Mute(); player = engine.Player; capsule = engine.Entities.OfType<ArmorCapsule>().Single(e => e.Index == id);
                custom = capsule.DialogueEntity;
                Require(before == Observe(), "X1 placed capsule changed on binary restore.");
                for (int i = 0; i < 4; i++) Tick();
                Require(expected == Observe(), "X1 placed capsule/children/RNG continuation diverged."); snapshots++;
            }
        }
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"),
            "X1 world capsule loaded assets during gameplay.");
        Require(engine.ROMPath == null, "X1 world capsule read a runtime ROM.");
        Console.WriteLine(JsonSerializer.Serialize(new { x1PlacedCapsules = true, customDialogue, cases = 2, totalUpdates, snapshots,
            nativeCollisionPasses = true, dialogueAndAcquisition = true, cameraRestored = true, noLateAssets = true,
            noRom = true, muted = true, scope = "Non-rising Arms/Legs body on a fixture; rising Body/Helmet and Hadouken remain separate." }));
        return 0;
    }
}
