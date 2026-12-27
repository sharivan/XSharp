using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Color = XSharp.Graphics.Color;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class X3CapsuleWorldSmoke
{
    private static void Require(bool test, string message) { if (!test) throw new InvalidOperationException(message); }
    internal static int ValidateNativePlacement(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X3 && engine.CurrentLevel is >= 1 and <= 8 or 10, "Expected a supported native X3 capsule level.");
        var capsules = engine.Entities.OfType<ArmorCapsule>().ToArray();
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
        // Keep interaction suppressed, but exercise the production camera touch
        // path instead of explicitly spawning the authored entity in this test.
        engine.Player.NoClip = true;
        engine.Player.Origin = capsule.Origin + new Vector(-60, 0);
        engine.Camera.NoConstraints = true;
        engine.Camera.MoveToLeftTop(capsule.Origin - new Vector(128, 112), new Vector(32767, 32767));
        bool hiddenHyperGate = capsule.HyperChip;
        if (hiddenHyperGate)
        {
            for (int i = 0; i < 12; i++) BaseEngine.RunSingleFrame();
            Require(!capsule.Alive && !capsule.Spawning, "Hidden Hyper Chip ignored its inventory/health gate.");
            //Admission belongs to native initialization/camera entry. A failed
            //entry does not continuously respawn a stationary off-list object.
            engine.Player.Origin = capsule.Origin + new Vector(-1024, 0);
            engine.Camera.MoveToLeftTop(capsule.Origin - new Vector(1152, 112), new Vector(32767, 32767));
            for (int i = 0; i < 12; i++) BaseEngine.RunSingleFrame();
            PrepareHyperInventory(engine);
            Require(engine.InspectX3HyperChipCapsule() == ArmorCapsuleAdmission.Available, "Hyper Chip fixture did not satisfy inventory admission.");
            engine.Player.Origin = capsule.Origin + new Vector(-60, 0);
            engine.Camera.MoveToLeftTop(capsule.Origin - new Vector(128, 112), new Vector(32767, 32767));
        }
        for (int i = 0; i < 12; i++) BaseEngine.RunSingleFrame();
        Require(capsule.Alive && !capsule.MarkedToRemove && capsule.Visible,
            $"Native capsule did not appear on camera approach: alive={capsule.Alive}, spawning={capsule.Spawning}, removed={capsule.MarkedToRemove}, visible={capsule.Visible}, admission={capsule.ControlState?.Admission}.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativeX3CapsulePlacement = true, stage = engine.CurrentLevel,
            sequence = capsule.Sequence.ToString(), namedProperties = true, sourcePosition = true,
            preparedPalette = true, proximity = true, cameraApproach = true, visible = true, hiddenHyperGate, noRom = true, muted = true,
            scope = "Production package startup, named placement and natural camera-triggered spawn; this does not play through the original capsule room." }));
        return 0;
    }
    private static void PrepareHyperInventory(BaseEngine engine)
    {
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            engine.EquipArmor(part, new(OriginalGame.X3));
        var context = engine.GameManager.Context;
        for (int i = 0; i < 8; i++) context.HeartTanks.Add("hyper-fixture/heart/" + i);
        for (int i = 0; i < 4; i++) context.SubTanks.Add("hyper-fixture/tank/" + i);
        context.RideArmors = RideArmorModels.Chimera | RideArmorModels.Kangaroo | RideArmorModels.Hawk | RideArmorModels.Frog;
        engine.HealthCapacity = 32; engine.Player.Health = 32;
    }
    internal static int Run(BaseEngine engine, string? capture, X3CapsuleSequence sequence, bool refuse,
        bool mixed = false, double? entryVelocity = null, bool captureEntry = false, bool captureWait = false, bool faceLeft = false, bool abortAudio = false, bool validateAudio = false)
    {
        void Mute() { for (int i = 0; i < 8; i++) if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel channel) channel.Muted = true; }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        Mute(); var player = engine.Player; player.NoClip = false; player.InputLocked = true;
        var music = engine.GetSoundChannelByIndex(3);
        //The older imported Sponge fixture has no music declaration. Supply a
        //real, precached looping native track for the explicit audio scenario.
        if (validateAudio && !music.Playing) engine.PlayOST("$capsule.audio-stage-fixture");
        var stageMusic = music.Stream.Source;
        long musicLoop = music.Stream.LoopPoint, musicStop = music.Stream.StopPoint;
        float userVolume = music.Volume;
        Require(!validateAudio || stageMusic != null && music.Playing, "Audio capsule fixture needs continuing stage music.");
        if (faceLeft) player.Direction = Direction.LEFT;
        var binding = new X3ArmorCapsuleWorldControl((int)sequence);
        Require(!refuse || binding.Enhanced, "Only chip capsules have a missing-part refusal.");
        bool hyper = sequence == X3CapsuleSequence.HyperChip;
        var rewardParts = hyper ? new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs } : new[] { binding.Part };
        if (hyper)
        {
            Require(!refuse, "The hidden Hyper Chip has no ordinary refusal scene.");
            PrepareHyperInventory(engine);
            Require(engine.InspectX3HyperChipCapsule() == ArmorCapsuleAdmission.Available, "Complete Hyper Chip inventory was not admitted.");
        }
        else engine.EquipArmor(binding.Part, binding.Enhanced && !refuse ? new(OriginalGame.X3) : null);
        if (mixed)
        {
            Require(sequence == X3CapsuleSequence.Legs && !refuse, "Mixed presentation probe uses the blue Legs capsule.");
            engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X1));
            engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X1));
        }
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds"), palettes = Cached("precachedPalettes");
        using var paletteStream = Assembly.Load("XSharp.Assets.X3").GetManifestResourceStream("Capsules/X3/ArmorCapsulePalettesX3.json")
            ?? throw new InvalidOperationException("The host's actual X3 asset assembly is missing capsule palettes.");
        using var palettePacket = JsonDocument.Parse(paletteStream);
        var pulseResources = new HashSet<ushort>();
        void CheckColors(string name, ushort resource, int destination, bool authoredPlayer = false)
        {
            var row = palettePacket.RootElement.GetProperty("Programs").EnumerateArray().Single(p => p.GetProperty("Resource").GetInt32() == resource)
                .GetProperty("Writes").EnumerateArray().Single(w => w.GetProperty("Destination").GetInt32() == destination);
            var actual = engine.GetPaletteByName(name);
            Require(actual != null, "A scene palette was not precached: " + name);
            for (int i = 1; i < 16; i++)
            {
                int raw = row.GetProperty("Colors")[i].GetInt32();
                int Expand(int v) => authoredPlayer ? v << 3 : (v << 3) | (v >> 2);
                var expected = new Color(Expand(raw & 31), Expand(raw >> 5 & 31), Expand(raw >> 10 & 31), 255);
                int target = authoredPlayer ? i switch { 1 => 13, 13 => 1, _ => i } : i;
                Require(actual.GetColor(target) == expected, $"Wrong prepared {name} color{target}.");
            }
        }
        var oldBounds = engine.CameraConstraintsBox;
        // Keep the base above the map floor so world support cannot hide a
        // missing capsule solid or accidentally satisfy the grounding check.
        var origin = player.Origin.RoundToFloor() + new Vector(48, -46);
        var capsule = engine.Entities.Create<ArmorCapsule>(new
        { Origin = origin, Sequence = sequence, KillOnOffscreen = false,
            CameraTarget = binding.ChangesCameraBounds ? (Vector?)(engine.Camera.LeftTop + new Vector(16, 0)) : null }).Target;
        capsule.Spawn();
        bool entered = false, particle = false, saved = false, hologramSaved = false;
        bool celebrated = false, crystalVisible = false, celebrationSaved = false, themeLooping = false;
        bool airborneEntry = false, settledDuringAcquisition = false, settlingSaved = false;
        bool capturedPose = false;
        bool waitSaved = false;
        bool fadeOutSeen = false, fadeInSeen = false, themeMasked = false, fadeOutSaved = false, fadeInSaved = false;
        var waitImages = new HashSet<byte>();
        var waitPhases = new HashSet<X3PlayerWaitControl.Phase>();
        int stationaryWaitUpdates = 0, waitInitializations = 0, waitReleases = 0;
        void Step()
        {
            var priorWait = capsule.WaitState;
            var priorOrigin = player.Origin;
            var priorSpeed = player.Velocity;
            if (priorWait is { } before) waitPhases.Add(before.Phase);
            BaseEngine.RunSingleFrame();
            Require(!validateAudio || ReferenceEquals(music.Stream.Source, stageMusic) && music.Playing && music.Volume == userVolume &&
                music.Stream.LoopPoint == musicLoop && music.Stream.StopPoint == musicStop,
                "Capsule audio replaced/stopped stage music or changed its user volume/loop.");
            foreach (var h in engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Where(h => h.Alive && !h.MarkedToRemove))
            {
                if (ReferenceEquals(h.CapsuleOwner, capsule) && capsule.WaitState.HasValue)
                {
                    bool mirrored = sequence is X3CapsuleSequence.BodyChip or X3CapsuleSequence.HyperChip;
                    Require(h.Direction == (mirrored ? Direction.RIGHT : Direction.LEFT) &&
                        player.Direction == (mirrored ? Direction.LEFT : Direction.RIGHT),
                        "The waiting player and hologram must face each other.");
                }
                fadeOutSeen |= h.MusicFadeState is { Direction: 1, Delay: 0 } && !h.ThemeOccupiesMusicVoices && h.StageMusicGain is > 0 and < 1;
                fadeInSeen |= h.MusicFadeState is { Direction: 255 };
                if (h.ThemeOccupiesMusicVoices)
                {
                    Require(music.TransitionGain == 0, "All-voice capsule theme did not mask the continuing stage music.");
                    Require(engine.GetSoundChannelByIndex(5).TransitionGain == 1, "Music fade attenuated the capsule effect voices.");
                    themeMasked = true;
                }
            }
            if (capsule.WaitState is { } after) waitPhases.Add(after.Phase);
            if (!capsule.Acquiring && capsule.WaitState is { Phase: X3PlayerWaitControl.Phase.Air or X3PlayerWaitControl.Phase.Grounded or X3PlayerWaitControl.Phase.Reinitialize })
            {
                // Reading the accepted simulation image never advances it.
                byte image = capsule.WaitImage ?? throw new InvalidOperationException("Missing active wait image.");
                var pose = capsule.GetPlayerPose(player) ?? throw new InvalidOperationException("Native wait has no prepared player presentation.");
                int offset = image switch { 0 => 0, 1 => 5, 2 => 10, 27 => 15, _ => throw new InvalidOperationException("Unexpected ordinary wait image.") };
                Require(pose.Base == offset + (engine.PlayerArmorEquipment.Helmet != null ? 1 : 0), "Wait presentation ignored its source image.");
                if (mixed) Require(pose.Sheet == "X1/Capsule/CapsuleWaitX1" && pose.ArmsSheet == "X2/Capsule/CapsuleWaitX2" &&
                    pose.BodySheet == "X1/Capsule/CapsuleWaitX1", "Wait presentation replaced mixed source layers.");
                waitImages.Add(image);
            }
            if (priorWait?.Phase == X3PlayerWaitControl.Phase.Pending && capsule.WaitState is { Phase: X3PlayerWaitControl.Phase.Air or X3PlayerWaitControl.Phase.Grounded } initialized)
            {
                Require(player.RequestedPhysicsOrigin == priorOrigin, "Wait initialization moved the player before its motion update.");
                Require(player.Velocity == (initialized.Phase == X3PlayerWaitControl.Phase.Air ? Vector.NULL_VECTOR : priorSpeed),
                    "Wait initialization cleared grounded speed or retained airborne speed.");
                waitInitializations++;
            }
            if (priorWait?.Phase == X3PlayerWaitControl.Phase.Grounded && capsule.WaitState?.Phase == X3PlayerWaitControl.Phase.Grounded)
            {
                Require(player.RequestedPhysicsOrigin == priorOrigin && player.Velocity == priorSpeed && player.Standing,
                    "Grounded wait did not separate retained speed from stationary motion.");
                stationaryWaitUpdates++;
            }
            if (priorWait?.Phase == X3PlayerWaitControl.Phase.Releasing && capsule.WaitState?.Phase == X3PlayerWaitControl.Phase.Done)
            {
                Require(player.RequestedPhysicsOrigin == priorOrigin && player.Velocity == Vector.NULL_VECTOR && player.Standing,
                    "Wait release did not retain its neutral player update.");
                waitReleases++;
            }
            crystalVisible |= engine.Entities.OfType<X3CapsuleCrystalEffect>().Any(e => e.Visible && e.Alive && !e.MarkedToRemove);
            bool poseReady = captureWait ? capsule.WaitState is { Phase: X3PlayerWaitControl.Phase.Grounded, Entry: 2 } : captureEntry
                ? capsule.ControlState?.Acquisition is { Phase: X3ArmorCapsuleAcquisitionControl.Phase.Charge, Remaining: 220 }
                : engine.Entities.OfType<X3CapsuleCrystalEffect>().Any(e => e.Visible && e.Alive && !e.MarkedToRemove);
            if (capture != null && !capturedPose && poseReady)
            {
                using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
                SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
                capturedPose = true;
            }
        }
        void RoundTrip(int frames)
        {
            int index = capsule.Index;
            string Observe() => JsonSerializer.Serialize(new { capsule.ControlState, capsule.PlayerControlled, capsule.WaitState, capsule.PaletteControl, capsule.CelebrationState,
                capsule.PaletteName, playerPalette = player.Palette?.Name,
                playerX = (double)player.Origin.X, playerY = (double)player.Origin.Y,
                playerVx = (double)player.Velocity.X, playerVy = (double)player.Velocity.Y,
                player.State, player.Static, player.Landed, player.InputLocked,
                musicGain = engine.GetSoundChannelByIndex(3).TransitionGain,
                capsuleContact = capsule.GetPlayerSolidContact(player),
                holograms = engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Select(e => new { e.Index, e.ControlState, e.PaletteName, e.MusicFadeState, e.StageMusicGain, e.ThemeOccupiesMusicVoices }),
                overlays = engine.Entities.OfType<X3ArmorCapsuleOverlayEffect>().Select(e => new { e.Index, e.ControlState, e.PaletteName }),
                particles = engine.Entities.OfType<X3ArmorCapsuleParticleEffect>().Select(e => new { e.Index, e.ControlState, e.PaletteName }),
                crystals = engine.Entities.OfType<X3CapsuleCrystalEffect>().Select(e => new { e.Index, e.ControlState, e.PaletteName }),
                windows = engine.Entities.OfType<XSharp.Engine.Entities.HUD.X3CapsuleDialogueHUD>().Select(e => new { e.Index, e.WindowState, e.TextState }) });
            string before = Observe();
            using var snapshot = new MemoryStream();
            using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
            for (int i = 0; i < frames; i++) Step();
            string after = Observe(); ushort rng = engine.RNG.Value;
            snapshot.Position = 0;
            using (var reader = new BinaryReader(snapshot, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
            Mute(); player = engine.Player; music = engine.GetSoundChannelByIndex(3);
            stageMusic = music.Stream.Source; capsule = engine.Entities.OfType<ArmorCapsule>().Single(e => e.Index == index);
            Require(before == Observe(), "World capsule state changed on restore.");
            for (int i = 0; i < frames; i++) Step();
            Require(after == Observe() && rng == engine.RNG.Value,
                "World capsule/hologram callbacks or particle RNG diverged after restore.");
        }
        for (int tick = 0; tick < 3000; tick++)
        {
            if (abortAudio && themeMasked)
            {
                capsule.Kill(); Step();
                Require(music.TransitionGain == 1 && music.Playing, "Removed capsule left the stage music suppressed.");
                Require(!engine.GetSoundChannelByIndex(5).Playing, "Removed capsule left its looping theme playing.");
                Console.WriteLine(JsonSerializer.Serialize(new { capsuleAudioAbort = true, sourceAndLoopPreserved = true,
                    themeStopped = true, stageGainRestored = true, noRom = engine.ROMPath == null, muted = true }));
                return 0;
            }
            if (!fadeOutSaved && engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Any(h => h.MusicFadeState is { Direction: 1, Delay: 0 }))
            { RoundTrip(4); fadeOutSaved = true; }
            if (!fadeInSaved && engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Any(h => h.MusicFadeState is { PendingCommand: 0xF5 }))
            { RoundTrip(3); fadeInSaved = true; }
            if (!waitSaved && capsule.WaitState is { Phase: X3PlayerWaitControl.Phase.Air or X3PlayerWaitControl.Phase.Grounded })
            { RoundTrip(6); waitSaved = true; }
            if (entryVelocity.HasValue && capsule.Acquiring)
                Require(!player.Static, "Capsule froze the player's air pose instead of allowing floor contact.");
            if (capsule.ControlState?.Acquisition is { Phase: X3ArmorCapsuleAcquisitionControl.Phase.Warmup, Remaining: 14 } && !settlingSaved)
            { RoundTrip(6); settlingSaved = true; }
            if (capsule.ControlState?.Acquisition is { Phase: X3ArmorCapsuleAcquisitionControl.Phase.Charge, Remaining: <= 220 })
            {
                Require(player.Landed && player.Standing, "Player did not settle into the grounded idle pose during acquisition.");
                Require(player.SpriteCollider.Landed, "The map floor masked missing capsule-base support.");
                Require((double)player.Origin.X == origin.X.Floor() + (entryVelocity.HasValue ? 0.375 : 0),
                    "Capsule did not center the integer X while retaining the player's subpixel.");
                settledDuringAcquisition = true;
            }
            if (capsule.ControlState?.Phase is X3ArmorCapsuleWorldControl.Phase.WaitForCamera or
                X3ArmorCapsuleWorldControl.Phase.OpeningStart or X3ArmorCapsuleWorldControl.Phase.Opening)
                Require(capsule.PlayerControlled && player.InputLocked, "Outer contact failed to lock the player before hologram creation.");
            var theme = engine.GetSoundChannelByIndex(5).Stream;
            if (theme.Playing && theme.Source?.Names.Contains("Native/X3/Common/5B") == true)
            {
                Require(theme.Looping, "Capsule dialogue theme is finite.");
                var metadata = theme.Source.Metadata;
                Require(metadata?.Loop != null && metadata.AudioFrames / (double)metadata.SampleRate > 18,
                    "Capsule theme still uses the truncated15-second capture.");
                Require(theme.LoopPoint == metadata!.Loop.StartFrame * theme.Source.Stream.BlockAlign &&
                    theme.StopPoint == metadata.Loop.EndFrameExclusive * theme.Source.Stream.BlockAlign,
                    "Capsule theme did not apply its native intro/end points.");
                themeLooping = true;
            }
            crystalVisible |= engine.Entities.OfType<X3CapsuleCrystalEffect>().Any(e => e.Visible && e.Alive && !e.MarkedToRemove);
            if (capsule.CelebrationState is { Entry: >= 0, Finished: false })
            {
                celebrated = true; Require(capsule.GetPlayerPose(player) != null, "Native celebration has no prepared player layers.");
                if (mixed)
                {
                    var pose = capsule.GetPlayerPose(player)!.Value;
                    Require(pose.Sheet == "X1/Capsule/CapsuleCelebrationX1" && pose.ArmsSheet == "X2/Capsule/CapsuleCelebrationX2" &&
                        pose.BodySheet == "X1/Capsule/CapsuleCelebrationX1" && pose.LegsSheet == "X3/Capsule/ArmorCapsulePlayerX3",
                        "Mixed equipment was replaced by a single source family's celebration.");
                }
                if (!celebrationSaved && capsule.CelebrationState is { Entry: 0, Remaining: 1 })
                { RoundTrip(11); celebrationSaved = true; }
            }
            if (capsule.PaletteControl is { } colors)
            {
                string scene = $"X3/Capsule/Palette/80/{colors.SceneResource:X3}";
                foreach (var child in engine.Entities.OfType<X3ArmorCapsuleHologramEffect>()
                    .Where(e => e.Alive && !e.MarkedToRemove && ReferenceEquals(e.CapsuleOwner, capsule)))
                    Require(child.PaletteName == scene, "A beam pulse recolored the hologram's independent bank.");
                foreach (var child in engine.Entities.OfType<X3ArmorCapsuleOverlayEffect>()
                    .Where(e => e.Alive && !e.MarkedToRemove && ReferenceEquals(e.CapsuleOwner, capsule)))
                    Require(child.PaletteName == scene, "Reward overlay lost its scene-bank write.");
                if (colors.BeamResource is { } resource)
                {
                    string beam = $"X3/Capsule/Palette/F0/{resource:X3}";
                    Require(capsule.PaletteName == beam, "Capsule ignored its pulse palette.");
                    foreach (var child in engine.Entities.OfType<X3ArmorCapsuleParticleEffect>()
                        .Where(e => e.Alive && !e.MarkedToRemove && ReferenceEquals(e.CapsuleOwner, capsule)))
                        Require(child.PaletteName == beam, "An existing or newly allocated particle lost the pulse bank.");
                    if (pulseResources.Add(resource))
                    {
                        CheckColors(beam, resource, 0xF0);
                        string x = $"X3/Capsule/Palette/Player/{resource:X3}";
                        CheckColors(x, resource, 0x90, true);
                        Require(!capsule.PlayerControlled || player.Palette?.Name == x, "Player equipment refresh masked the acquisition pulse.");
                    }
                }
            }
            if (capsule.ControlState?.Phase == X3ArmorCapsuleWorldControl.Phase.Idle)
                player.Origin = origin + new Vector(-30, 14);
            if (capsule.Dialogue is { } hud) hud.InputOverride = Keys.START;
            if (!hologramSaved && engine.Entities.OfType<X3ArmorCapsuleHologramEffect>()
                .Any(e => e.ControlState?.Phase == X3ArmorCapsuleHologramControl.Phase.Materialize))
            { RoundTrip(60); hologramSaved = true; }
            if (!refuse && !entered && capsule.ControlState?.Phase == X3ArmorCapsuleWorldControl.Phase.Open &&
                !capsule.PlayerControlled && !engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Any(e => e.Alive && !e.MarkedToRemove))
            {
                player.Origin = origin + (entryVelocity.HasValue ? new Vector(0.375, -5.75) : new Vector(0, 14));
                if (entryVelocity.HasValue)
                {
                    player.State = PlayerState.FALL;
                    player.Velocity = (0, entryVelocity.Value);
                    airborneEntry = !player.Landed;
                    Require(airborneEntry, "Airborne entry probe started on the floor.");
                }
                entered = true;
            }
            particle |= engine.Entities.OfType<X3ArmorCapsuleParticleEffect>().Any(e => e.Alive && !e.MarkedToRemove);
            if (!saved && capsule.ControlState?.Acquisition?.Phase == X3ArmorCapsuleAcquisitionControl.Phase.Charge)
            {
                RoundTrip(11); saved = true;
            }
            if (capsule.ControlState?.Phase == X3ArmorCapsuleWorldControl.Phase.WaitForDespawn && !capsule.PlayerControlled &&
                !engine.Entities.OfType<X3ArmorCapsuleHologramEffect>().Any(e => e.Alive && !e.MarkedToRemove)) break;
            Require(tick < 2999, $"World capsule did not complete: {JsonSerializer.Serialize(capsule.ControlState)}, owned={capsule.PlayerControlled}, entered={entered}.");
            Step();
        }
        Require(hologramSaved, "World capsule skipped hologram callback continuation.");
        Require(fadeOutSeen && fadeInSeen && themeMasked && fadeOutSaved && fadeInSaved,
            "Capsule skipped music fade, effect masking or audio state continuation.");
        Require(music.TransitionGain == 1, "Stage music gain did not recover after the hologram retired.");
        Require(waitSaved && waitInitializations > 0 && stationaryWaitUpdates > 0 && waitReleases > 0,
            "World capsule did not exercise wait initialization, grounded motion, release and state continuation.");
        Require(new byte[] { 0, 1, 2, 27 }.All(waitImages.Contains), "World wait skipped idle, blink or air presentation.");
        Require(themeLooping, "World capsule never started its looping dialogue theme.");
        Require(refuse || celebrated && crystalVisible && celebrationSaved, "Capsule skipped celebration/crystal/continuation.");
        Require(refuse || entered && particle && saved, "World capsule skipped entry, particles or full-state continuation.");
        Require(refuse || settledDuringAcquisition && settlingSaved, "Acquisition did not retain grounded motion/state continuation.");
        Require(!entryVelocity.HasValue || airborneEntry, "Airborne entry was not exercised.");
        Require(refuse || pulseResources.Count == 4, "World capsule did not use all four native pulse selectors.");
        Require(player.Palette?.Name == player.PaletteName, "Capsule left a player palette override after release.");
        CheckColors("X3/Capsule/Palette/80/0A0", 0xA0, 0x80);
        foreach (var part in rewardParts)
        {
            Require(refuse == !engine.GameManager.OwnsArmorUpgrade(OriginalGame.X3, part, binding.Enhanced),
                "World capsule reward inventory did not match admission.");
            Require(refuse || engine.PlayerArmorEquipment.Get(part) is { Game: OriginalGame.X3 } equipment &&
                equipment.Enhanced == binding.Enhanced, "World capsule did not equip its reward.");
        }
        if (hyper)
        {
            CheckColors("X3/Capsule/Palette/Player/1B8", 0x1B8, 0x90, true);
            Require(player.PaletteName == "X3/Capsule/Palette/Player/1B8", "Hyper Chip did not restore the golden player palette.");
            Require(engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId) == 0x1C00, "Hyper Chip did not fill its resource.");
        }
        Require(!capsule.PlayerControlled && player.InputLocked, "World capsule did not restore the original player input lock.");
        Require(engine.CameraConstraintsBox == oldBounds, "World capsule changed stage camera bounds.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds") && palettes == Cached("precachedPalettes"), "World capsule loaded late assets.");
        Require(!(captureEntry || captureWait) || capture == null || capturedPose, "The selected entry/wait pose was not captured.");
        if (capture != null && !capturedPose)
        {
            using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        capsule.Kill(); BaseEngine.RunSingleFrame();
        var acquired = engine.Entities.Create<ArmorCapsule>(new { Origin = origin, Sequence = sequence }).Target;
        acquired.Spawn(); BaseEngine.RunSingleFrame();
        Require(refuse || acquired.MarkedToRemove || !acquired.Alive, "Collected capsule reappeared.");
        Require(engine.ROMPath == null, "World capsule acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new { worldX3Capsule = true, sequence = sequence.ToString(), refusal = refuse, dialogue = true,
            waitInitializations, stationaryWaitUpdates, waitReleases, waitContinuation = waitSaved,
            waitImages, nativeWaitPresentation = true, faceLeft,
            fadeOutSeen, fadeInSeen, themeMasked, fadeOutSaved, fadeInSaved, stageMusicPreserved = validateAudio,
            backgroundTrack = stageMusic?.RelativePath,
            waitPhases = waitPhases.Select(p => p.ToString()),
            particles = particle, reward = !refuse, binaryStateAndRngContinuation = saved, hologramCallbackContinuation = hologramSaved,
            collectedCapsuleHidden = !refuse, hyperChip = hyper, goldenPlayerPalette = hyper,
            pulseSelectors = pulseResources.Count, preparedPaletteColors = true, sceneBankIsolation = true,
            celebration = celebrated, mixedArmor = mixed, airborneEntry, settledDuringAcquisition, settlingContinuation = settlingSaved,
            crystal = crystalVisible, celebrationContinuation = celebrationSaved, loopingTheme = themeLooping,
            noLateAssets = true, noRom = true, muted = true,
            physicsProfile = player.Physics.Name,
            scope = "Functional placed capsule with native wait presentation/motion, solid contacts, celebration, looping theme and optional music-control checks; original PPU/scheduling equivalence, general sweeps, auxiliary bank and instruction-scheduled/per-voice APU mixing remain pending." }));
        return 0;
    }
}
