using System.Globalization;
using System.Reflection;
using System.IO.Compression;
using XSharp.Engine.Entities.Enemies;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

internal static partial class Program
{
    // Exercise the real packaged level and spawn queue separately from scored playback.
    private static int CheckIntroReload(ReplayEngine engine)
    {
        foreach (ushort checkpoint in new ushort[] { 0, 1, 0 })
        {
            engine.ReloadLevel(0, checkpoint);
            RequireMutedOutput(engine);
            Require(engine.LevelAssetsPrecached, "Intro precache did not finish");
            var carrier = engine.Entities.OfType<XSharp.Enemies.X1.RoadAttackerCarrier>().Single();
            var type = carrier.GetType();
            var show = type.GetMethod("ShowDialogue", Private)!;
            int count = engine.PrecachedDialogueCount;
            foreach (var (name, pages) in new[] { ("Warning", 1), ("Farewell", 8) })
            {
                var text = type.GetField(name, BindingFlags.Static | BindingFlags.NonPublic)!.GetRawConstantValue();
                show.Invoke(carrier, [text]);
                BaseEngine.RunSingleFrame();
                var panel = engine.Entities.OfType<XSharp.Engine.Entities.HUD.Dialogue>().Single(d => d.Active);
                Require(panel.PageCount == pages && engine.PrecachedDialogueCount == count, "Unexpected dialogue or late load");
                panel.Close();
                panel.Kill();
                BaseEngine.RunSingleFrame();
            }
            Console.WriteLine($"Intro checkpoint {checkpoint}: both dialogues opened from cache");
        }
        return 0;
    }

    // A deck fragment can reserve a slot, move and retire before TraceScene
    // sees any live entity. Keep the final position and speeds for verification.
    private static byte[]? ReleasedEffects(ReplayEngine engine)
    {
        var bank = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1928 && c.Pool.UsesNativeSlots);
        if (bank == null)
            return null;
        var bytes = new byte[bank.Capacity * 12];
        for (int i = 0; i < bank.Capacity; ++i)
        {
            var slot = bank.Pool.VacantRecord(i);
            if (slot.IsEmpty)
                continue;
            int offset = i * 12;
            bytes[offset] = 1;
            slot.Slice(4, 6).CopyTo(bytes.AsSpan(offset + 1));
            slot.Slice(26, 5).CopyTo(bytes.AsSpan(offset + 7));
        }
        return bytes;
    }

    private static object? TraceOpening(ReplayEngine engine)
    {
        if (engine.Demo.Opening is not { } task)
            return null;
        var camera = engine.WorldCameraLeftTop.RoundToFloor();
        return new
        {
            phase = task.Phase, step = task.Step,
            slot = engine.Demo.PlayerDispatched ? 2 : 0,
            cameraX = camera.X.Floor(), cameraY = camera.Y.Floor(),
            logic = engine.Player.X1LogicCounter, rng = engine.RNG.Value,
            brightness = task.ForcedBlank ? 0x80 : engine.GameplayBrightness,
            ready = !task.HasReady ? null : task.Initialized
                ? new int[] { 10, 1, task.DelayTicks, task.Enabled ? 0x81 : 0, task.Ticks, task.Script, 0x19, 0x80 | task.Image }
                : new int[] { 10, 0, 0, 0, 0, 0, 0, 0 }
        };
    }

    private static void TraceScene(StreamWriter trace, ReplayEngine engine, int clip, int frame, byte? upload, List<int> carrierSounds)
    {
        // Include logical entities and invisible actors. Preserve pending births
        // and removals separately from the live set, irrespective of visibility.
        var events = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1D08 && c.Pool.UsesNativeSlots);
        var enemies = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x0E68 && c.Pool.UsesNativeSlots);
        var small = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1928 && c.Pool.UsesNativeSlots);
        var enemyShots = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1428 && c.Pool.UsesNativeSlots);
        var shots = engine.Entities.OfType<SnesObjectPoolController>()
            .FirstOrDefault(c => c.StartAddress == 0x1228 && c.Pool.UsesNativeSlots);
        var entities = engine.Entities.Where(e => e.Alive || e.Spawning || e.MarkedToRemove)
            .Select(e => new
            {
                type = e.GetType().Name, e.Index, e.Alive, e.Spawning, e.MarkedToRemove,
                cameraEventSlot = events != null && events.Pool.TryGetOwnedSlot(e.Index, out var ownedEvent)
                    ? (int?)ownedEvent.Address : null,
                checkpointEvent = e is XSharp.Engine.Entities.Triggers.CheckpointTriggerOnce point ? new
                {
                    target = point.Checkpoint?.Point, activation = point.Activation.ToString(), point.Triggered
                } : null,
                stunSlot = e is XSharp.Enemies.X1.IntroStunShot && enemyShots != null &&
                    enemyShots.Pool.TryGetOwnedSlot(e.Index, out var ownedStun) ? (int?)ownedStun.Address : null,
                stunAttached = e is XSharp.Enemies.X1.IntroStunShot stun && stun.Attached,
                cameraRegion = e is XSharp.Engine.Entities.Triggers.CameraLockTrigger region ? new
                {
                    left = region.Hitbox.Left.Floor(), right = region.Hitbox.Right.Floor(),
                    top = region.Hitbox.Top.Floor(), bottom = region.Hitbox.Bottom.Floor(),
                    maxY = region.MaximumY?.Floor(), scrollY = engine.WorldCameraLeftTop.Y.Floor()
                } : null,
                splitter = e is XSharp.Engine.Entities.Triggers.ChangeDynamicPropertyTrigger line ? new
                {
                    side = line.LastObservedSide(engine.Player)?.ToString(), orientation = line.Orientation.ToString(),
                    property = line.Property.ToString(), line.Forward, line.Backward
                } : null,
                highwayMarker = e is XSharp.Engine.Entities.Logical.HighwayLight && small != null &&
                    small.Pool.TryGetOwnedSlot(e.Index, out var marker) ? new
                {
                    address = (int)marker.Address, x = small.Pool.ReadRetainedWord(e.Index, 5),
                    y = small.Pool.ReadRetainedWord(e.Index, 8), kind = small.Pool.ReadRetainedByte(e.Index, 10),
                    placement = small.Pool.ReadRetainedWord(e.Index, 12)
                } : null,
                effectSlot = (e as IX1SmallPoolEffect)?.NativeSlot,
                shotSlot = e is XSharp.Engine.Entities.Weapons.BusterWeapon or XSharp.Enemies.X1.IntroRescueShot &&
                    shots != null &&
                    shots.Pool.TryGetOwnedSlot(e.Index, out var ownedShot) ? (int?)ownedShot.Address : null,
                smoke = e is XSharp.Engine.Entities.Effects.X1ExpandingSmoke puff
                    ? new { puff.Image, puff.Remaining, puff.Cursor, puff.Flags, Mirrored = puff.CurrentAnimation?.Mirrored } : null,
                armorTrail = e is XSharp.Enemies.X1.IntroArmorTrail trail
                    ? new { trail.Jump, trail.Image, trail.Remaining, trail.Cursor, trail.Flags } : null,
                stand = e is Player idle && idle.X1StandPresentation is { } standPose
                    ? new { image = standPose.Image, ticks = standPose.Ticks, sequence = standPose.Sequence,
                        index = standPose.Index, cursor = standPose.Cursor } : null,
                request = e is Player mover && mover.X1RequestPresentation is { } requestPose
                    ? new { image = requestPose.Image, sequence = requestPose.Sequence, index = requestPose.Index } : null,
                carrier = e is XSharp.Enemies.X1.RoadAttackerCarrier ship ? new
                {
                    slot = enemies != null && enemies.Pool.TryGetOwnedSlot(ship.Index, out var ownedCarrier)
                        ? (int?)ownedCarrier.Address : null,
                    startup = ship.Startup, engineTimer = ship.EngineTimer, retired = ship.Retired, phase = ship.Motion?.Phase,
                    step = ship.Motion?.Step, turn = ship.Motion?.TurnTimer, drop = ship.Motion?.DropTimer,
                    horizontal = ship.Motion?.Horizontal, bob = ship.Motion?.Bob, finished = ship.Motion?.Finished
                } : null,
                rescueShot = e is XSharp.Enemies.X1.IntroRescueShot blast ? new
                {
                    phase = blast.ShotPhase, step = blast.ShotStep, image = blast.ShotImage, ticks = blast.ShotTicks
                } : null,
                vilePose = e is XSharp.Enemies.X1.RoadAttackerPassenger armor ? new
                {
                    image = armor.PoseImage, ticks = armor.PoseTicks, right = armor.Direction == Direction.RIGHT,
                    pilot = armor.PilotCell, flash = armor.MuzzleActive, offset = armor.PoseRecoil
                } : null,
                air = e is Player airPlayer && airPlayer.X1AirPresentation is { } air
                    ? new { image = air.Image, ticks = air.Ticks, sequence = air.Sequence, index = air.Index } : null,
                pulse = e is XSharp.Engine.Entities.Effects.X1HurtPulse pulse
                    ? new { pulse.Image, pulse.Remaining, pulse.Cursor, pulse.Flags } : null,
                walk = e is Player walker && walker.X1WalkingPresentationIndex is int pose
                    ? new { index = pose, ticks = walker.X1WalkingPresentationTicks,
                        shooting = walker.CurrentAnimation.FrameSequenceName == "ShootWalking" } : null,
                highwayLight = e is XSharp.Engine.Entities.Logical.HighwayLight light ? light.Control : null,
                bombCarrier = e is XSharp.Engine.Entities.Enemies.BombBeen.BombBeen { Spawning: false } carrier ? new
                {
                    phase = carrier.OriginalPhase, image = carrier.OriginalImage, remaining = carrier.OriginalRemaining,
                    salvo = carrier.OriginalSalvo, history = carrier.OriginalHistory, left = carrier.OriginalAimLeft
                } : null,
                bomb = e is XSharp.Engine.Entities.Enemies.BombBeen.BombBeenBomb bomb ? new
                {
                    phase = bomb.OriginalPhase, image = bomb.OriginalImage,
                    stage = bomb.OriginalFuseStage, remaining = bomb.OriginalFuseRemaining
                } : null,
                charge = e is XSharp.Engine.Entities.Effects.ChargingEffect charge
                    ? new { charge.Level, charge.NativeParticleImage } : null,
                recovery = e is XSharp.Engine.Entities.Items.Item { UseX1RecoveryMotion: true } drop ? new
                {
                    drop.Collected, drop.InvisibleOnNextFrame, drop.DurationFrameCounter, draws = engine.SpriteDraws(drop)
                } : null,
                sourceShot = (e as XSharp.Engine.Entities.Effects.X1LemonImpact)?.SourceShot,
                vileFlash = e is XSharp.Enemies.X1.IntroArmorFlash flash ? new
                {
                    flash.AnimationState.ScriptAddress, flash.AnimationState.Frame,
                    flash.AnimationState.Remaining, flash.AnimationState.Flags
                } : null,
                crusherAnimation = e switch
                {
                    XSharp.Enemies.X1.CrusherChain link => link.AnimationState,
                    XSharp.Enemies.X1.CrusherBurst burst => burst.AnimationState,
                    _ => null
                },
                crusherDebris = e is XSharp.Enemies.X1.CrusherDebris debris ? new
                {
                    debris.Variant, Image = debris.Motion?.Image, Timer = debris.Motion?.Timer,
                    XSharp.Enemies.X1.CrusherDebrisMotion.Gravity
                } : null,
                beeRotor = e is XSharp.Bosses.X1.BeeBladerRotor rotor ? new
                {
                    rotor.OwnerAddress, rotor.Motion.Phase, rotor.Motion.Image, rotor.Motion.SoundTimer, rotor.Motion.Gravity
                } : null,
                spiky = e is Spiky { OriginalControl: { } wheel } ? new
                {
                    wheel.Phase, wheel.Subphase, wheel.SlopePhase, wheel.Grade, wheel.Contact, wheel.Below,
                    wheel.Side, wheel.Airborne, wheel.Gravity, wheel.DeathCounter, wheel.Horizontal, wheel.Upward,
                    wheel.Right, wheel.Alive, wheel.Visible, wheel.Destruction, wheel.SuppressDrop, wheel.Animation
                } : null,
                gunVolt = e is XSharp.Engine.Entities.Enemies.GunVolt.GunVolt gun ? gun.OriginalControl : null,
                highway = e is XSharp.Enemies.X1.HighwayCollapse { Motion: { } road } ? new
                {
                    road.Mode, road.Delay
                } : null,
                highwayImpactDebris = e is XSharp.Bosses.X1.HighwayImpactDebris { Motion: { } fragment } ? new
                {
                    fragment.Kind, fragment.Variant, fragment.Attributes, fragment.Image, fragment.Sheet,
                    fragment.Timer, fragment.Gravity, fragment.Cursor, fragment.AnimationFlags, fragment.Visible
                } : null,
                highwayEffect = e is XSharp.Enemies.X1.HighwayCollapseEffect { Motion: { } fx } effect ? new
                {
                    effect.Imported, fx.Sheet, fx.Attributes, fx.Palette, fx.Debris, fx.Variant, fx.Image, fx.Timer, fx.Visible, fx.Gravity, fx.Cursor, fx.AnimationFlags
                } : null,
                ball = e is XSharp.Enemies.X1.BallDeVoux { Motion: { } roll } ? new
                {
                    mode = roll.Mode, remaining = roll.Animation.Remaining
                } : null,
                bee = e is XSharp.Bosses.X1.BeeBlader { Motion: { } m } ? new
                {
                    phase = (int)m.Phase, m.Step, m.Timer, m.Recoil
                } : null,
                portrait = e is XSharp.Enemies.X1.IntroDialoguePortrait p ? new
                {
                    slot = p.Slot, speaker = (int)p.Control.Speaker, phase = p.Control.Phase,
                    image = p.Control.Image, remaining = p.Control.Remaining,
                    cursor = p.Control.Cursor, flags = p.Control.Flags
                } : null,
                traffic = e is XSharp.Enemies.X1.HighwayCar car ? new
                {
                    assembly = 0x3A + (int)car.Model, image = car.Image,
                    remaining = car.Remaining, order = car.DrawBehindPlayer ? 4 : -2,
                    model = car.CurrentAnimation?.FrameSequenceName, palette = car.PaletteName,
                    draws = engine.SpriteDraws(car)
                } : null,
                e.CurrentStateID, e.FrameCounter, x = e.Origin.X.RawValue, y = e.Origin.Y.RawValue,
                sprite = e is Sprite s ? new
                {
                    s.Visible, s.CurrentAnimationIndex, frame = s.CurrentAnimation?.CurrentFrame,
                    zeroSequence = s is XSharp.NPCs.X1.Zero ? s.CurrentAnimation?.Name : null,
                    roadDirection = s is XSharp.Enemies.X1.RoadAttacker or XSharp.Enemies.X1.RoadAttackerBody ? s.Direction.ToString() : null,
                    roadPalette = s is XSharp.Enemies.X1.RoadAttacker or XSharp.Enemies.X1.RoadAttackerBody ? s.OriginalObjectPalette : null,
                    roadOrder = s is XSharp.Enemies.X1.RoadAttacker or XSharp.Enemies.X1.RoadAttackerBody ? engine.SubmissionOrder(s) : null,
                    busterDraws = engine.BusterDraws(s), beeOrder = engine.BeeOrder(s),
                    crusherOrder = s is XSharp.Enemies.X1.Crusher ? engine.SubmissionOrder(s) : null,
                    beePalette = s is XSharp.Bosses.X1.BeeBlader or XSharp.Bosses.X1.BeeBladerRotor or XSharp.Bosses.X1.BeeBladerShot ? s.PaletteName : null,
                    vx = s.Velocity.X.RawValue, vy = -s.Velocity.Y.RawValue, hp = s.Health.RawValue
                } : null,
                phase = e switch
                {
                    Jamminger j => (byte?)j.OriginalControl.Phase,
                    Spiky spiky => spiky.OriginalControl.Phase,
                    XSharp.Bosses.X1.BeeBladerShot shot => shot.RoundPhase,
                    _ => null
                },
                subphase = e is Jamminger actor ? (byte?)actor.OriginalControl.Subphase : null
            });
        var player = engine.Player;
        var carriers = engine.Entities.OfType<XSharp.Enemies.X1.RoadAttackerCarrier>()
            .Where(c => c.Alive && !c.MarkedToRemove);
        var control = carriers.Select(c => c.GetRescueControl(player)).SingleOrDefault(c => c != null);
        var pose = carriers.Select(c => c.GetPlayerPose(player)).SingleOrDefault(p => p.HasValue);
        var rescuePlayer = control == null ? null : new
        {
            mode = control.Mode.ToString(), step = control.Step, captured = player.IsCaptured, held = player.EncounterHeld,
            assembly = control.Assembly, image = control.Image, remaining = control.Remaining, flags = control.Flags
        };
        var screen = engine.IntroPasswordScreen;
        var password = screen == null ? null : new
        {
            screen.Age, screen.Phase, screen.Brightness, screen.ForcedBlank, screen.Ready,
            screen.AcceptsInput, screen.Finished, screen.MusicRequested,
            choices = Enumerable.Range(0, XSharp.Engine.Menus.X1PasswordScreen.Count).Select(i => (int)screen.Choice(i)),
            slots = engine.Entities.OfType<XSharp.Engine.Entities.HUD.X1PasswordSlotHUD>()
                .Where(slot => screen.Ready && slot.Alive && !slot.MarkedToRemove)
                .OrderBy(slot => slot.Slot).Select(slot => new
                {
                    digit = slot.Digit, figure = slot.Figure, flipped = slot.Flipped, palette = slot.PaletteIndex,
                    digitX = slot.DigitPosition.X, digitY = slot.DigitPosition.Y,
                    figureX = slot.FigurePosition.X, figureY = slot.FigurePosition.Y
                })
        };
        trace.WriteLine(JsonSerializer.Serialize(new
        {
            clip, frame, upload, carrierSounds, opening = TraceOpening(engine), gameplayTick = engine.FrameCounter, rescuePlayer, password,
            rescuePose = pose.HasValue ? new { sheet = pose.Value.Sheet, cell = pose.Value.Base } : null,
            dialogue = engine.Entities.OfType<XSharp.Enemies.X1.RoadAttackerCarrier>()
                .Where(c => c.Alive && !c.MarkedToRemove && c.WindowState != null)
                .Select(c => new { window = c.WindowState, text = c.TextState }).SingleOrDefault(),
            engine.HighwayGraphicsSample,
            engine.GameplayBrightness, exitPhase = player?.VictoryPhase.ToString(),
            exitWait = player?.VictoryTimer, releasedEffects = clip <= 1 ? ReleasedEffects(engine) : null, entities
        }));
    }

    // --intro <capture root> <level> <empty output> <first clip> <last clip>
    // The first scene anchors the player once. No subsequent state, actor or
    // cadence information is fed back into the simulation at clip boundaries.
    private static int IntroSeries(ReplayEngine engine, string root, string output, int first, int last, int paceUntil, bool snapshots, bool mainClock)
    {
        Require(first >= 0 && last >= first && last <= 6, "Invalid Intro clip range");
        // Native checkpoint 2 in the carrier sequence has no exported starting
        // point. The host warmed checkpoint 1, then imports the actual pose.
        Require(engine.CurrentLevel == 0 && (paceUntil == 0 || first < paceUntil), "Unsupported Intro stage or clock range");
        using var writer = new StreamWriter(Path.Combine(output, "engine.csv"));
        writer.WriteLine("clip,frame,x65536,y65536,vx65536,vy65536,state,hp,cameraX,cameraY,rng,alive,actors");
        using var trace = new StreamWriter(new GZipStream(File.Create(Path.Combine(output, "scene.jsonl.gz")),
            CompressionLevel.Fastest));
        engine.ObserveIntroSprites = true;
        // Exercise the user-facing path for continuous runs. Snapshot runs
        // deliberately keep independent, per-clip playback sessions.
        bool continuous = first < last && !snapshots;
        int consumed = 0;
        if (continuous)
        {
            string PathFor(int i) => "\"" + Path.Combine(root, i.ToString(CultureInfo.InvariantCulture), "source.bk2") + "\"";
            var continuations = Enumerable.Range(first + 1, last - first).Select(PathFor);
            engine.Console.Enqueue($"playdemo {PathFor(first)} partial {string.Join(' ', continuations)}");
            engine.Console.AdvanceFrame();
            Require(engine.Demo.Mode == DemoMode.Playback && engine.Demo.Position == 0, "Continuous Intro import failed");
        }
        byte[]? previous = null;
        for (int clip = first; clip <= last; clip++)
        {
            string dir = Path.Combine(root, clip.ToString(CultureInfo.InvariantCulture));
            using var meta = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "metadata.json")));
            var source = meta.RootElement;
            var moviePath = Path.Combine(dir, "source.bk2");
            var scenePath = Path.Combine(dir, "scene.bin");
            var movie = Bk2MovieFile.Read(moviePath);
            var scene = File.ReadAllBytes(scenePath);
            Require(movie.BizHawk is { Game: OriginalGame.X1, Stage: 0 } &&
                Hash(moviePath) == source.GetProperty("movie_sha256").GetString() &&
                Hash(scenePath) == source.GetProperty("scene_sha256").GetString() &&
                scene.Length == 8192 * (movie.FrameCount + 1) &&
                movie.BizHawk.LowRam.Span.SequenceEqual(scene.AsSpan(0,8192)), $"Invalid Intro snapshot {clip}");
            Require(previous == null || previous.AsSpan().SequenceEqual(scene.AsSpan(0,8192)), "Broken Intro boundary");
            previous = scene[^8192..];
            if (!continuous)
            {
                if (clip == first)
                    engine.Demo.StartPartialPlayback(movie);
                else
                    engine.Demo.StartInputPlayback(movie);
            }

            int frame = 1;
            var carrierSounds = new List<int>();
            void RecordSound(XSharp.Engine.Sound.NativeSoundRequest request)
            {
                if (request.Game == OriginalGame.X1 && request.Context == "Common" &&
                    request.Source == typeof(XSharp.Enemies.X1.RoadAttackerCarrier).FullName &&
                    request.Command is 0x18 or 0x19)
                    carrierSounds.Add(request.Command);
            }
            void RecordSample(byte? upload = null)
            {
                RequireMutedOutput(engine);
                Require(engine.Demo.Position == consumed + frame, $"Input not consumed at {clip}/{frame}");
                TraceScene(trace, engine, clip, frame, upload ?? engine.PendingX1MusicCommand, carrierSounds);
                carrierSounds.Clear();
                var p = engine.Player;
                var view = engine.WorldCameraLeftTop.RoundToFloor();
                var actors = engine.Entities.OfType<Sprite>().Where(s => (s.Alive || s.Spawning) && !s.MarkedToRemove &&
                    s is not XSharp.Engine.Entities.HUD.HUD && s != p).Select(s =>
                    $"{s.GetType().Name}:{s.Origin.X.Floor()}:{s.Origin.Y.Floor()}");
                writer.WriteLine(string.Join(',', clip, frame, p?.Origin.X.RawValue, p?.Origin.Y.RawValue,
                    p?.ControllerVelocity.X.RawValue, -p?.ControllerVelocity.Y.RawValue,
                    p is { EncounterHeld: true, Standing: true } ? "ENCOUNTER_HOLD" : p?.State.ToString(),
                    p?.Health.Floor(), view.X.Floor(), view.Y.Floor(), engine.RNG.Value, p?.Alive ?? false,
                    string.Join(';', actors)));
            }

            void ConsumeHeldInput() =>
                Require(engine.Demo.TryResolveInput(XSharp.Engine.Keys.NONE, out _), "Missing held input");

            // Only the diagnostic clock has reference video timing. Observe the
            // live actors while the original call is blocked, without stepping
            // controllers, copying RAM into entities or delaying audio output.
            void DuringUpload(OriginalGame game, byte command)
            {
                if (game != OriginalGame.X1 || clip >= paceUntil)
                    return;
                int offset = frame * 8192;
                var stack = scene.AsSpan(offset + 0x100, 64);
                int at = stack.IndexOf(stackalloc byte[] { command, 0xAC, 0x87 });
                if (at < 0 || at + 9 > stack.Length || scene[offset + 0x1F26] == 0)
                    return;
                // The transfer overwrites the command byte. The two return
                // addresses and the saved direct page survive until RTS.
                var signature = stack.Slice(at + 1, 8);
                byte clock = scene[offset + 0xB9C];
                while (frame < movie.FrameCount && scene[offset + 8192 + 0xB9C] == clock &&
                       scene.AsSpan(offset + 0x100, 64).IndexOf(signature) >= 0)
                {
                    RecordSample(command);
                    ConsumeHeldInput();
                    frame++;
                    offset += 8192;
                }
            }

            // Standalone arrival imports must be checked before any controller
            // gets a chance to correct the pose, slot ownership or camera.
            if (clip == first)
            {
                frame = 0;
                RecordSample();
                frame++;
            }
            var restored = new HashSet<byte>();
            bool restoredMainTask = false, restoredDeck = false, restoredDebris = false;
            var restoredGroups = new HashSet<int>();
            bool restoredPoll = false, restoredTail = false;
            var restoredPassword = new HashSet<byte>();
            var restoredPortraits = new HashSet<(int Speaker, byte Phase)>();
            void RoundTrip()
            {
                var host = (IDemoStateHost)engine;
                var state = host.CaptureDemoState();
                engine.Demo.StopPlayback();
                host.RestoreDemoState(state);
                engine.Demo.StartInputPlayback(movie, frame);
            }
            engine.NativeSoundRequested += RecordSound;
            engine.NativeMusicRequested += DuringUpload;
            try
            {
                for (; frame <= movie.FrameCount; frame++)
                {
                    // Departure handlers still run when the stage clock stops.
                    int offset = frame * 8192;
                    bool exiting = scene[offset + 0x1F9B] == 4 &&
                        (scene[offset + 0xBA9] == 0 || scene[offset + 0xBAA] is 0x1A or 0x18);
                    // Supply only outstanding main-task boundaries. An engine
                    // wait must consume the input itself, exactly once.
                    if (engine.Demo.PlayerDispatched &&
                        (mainClock && !engine.PendingX1MainTask && scene[offset-8192+0xB9D] == 0xFF ||
                         clip < paceUntil && !exiting && scene[offset+0xB9C] == scene[offset-8192+0xB9C]))
                        ConsumeHeldInput();
                    else
                        BaseEngine.RunSingleFrame();
                    RecordSample();
                    // Separate save/load regression. The autonomous comparison
                    // never restores state after the one-time movie import.
                    if (snapshots && engine.Entities.OfType<XSharp.Enemies.X1.IntroDialoguePortrait>()
                        .Any(p => p.Alive && !p.MarkedToRemove && restoredPortraits.Add(((int)p.Control.Speaker, p.Control.Phase))))
                        RoundTrip();
                    if (snapshots && engine.IntroPasswordScreen is { } screen && restoredPassword.Add(screen.Phase))
                    {
                        var layouts = engine.Stage.Layouts.Select(layout => layout.Name).Order().ToArray();
                        RoundTrip();
                        Require(engine.IntroPasswordScreen?.Age == screen.Age, "Lost the password menu on restore");
                        Require(layouts.SequenceEqual(engine.Stage.Layouts.Select(layout => layout.Name).Order()),
                            "Restoring the password reintroduced gameplay layouts");
                    }
                    if (snapshots && engine.PendingX1MusicCommand is byte command && restored.Add(command))
                    {
                        RoundTrip();
                        Require(engine.PendingX1MusicCommand == command && engine.UseX1TransferTiming,
                            "Snapshot lost the pending music command");
                        Console.WriteLine($"Restored suspended music command ${command:X2}");
                    }
                    if (snapshots && engine.PendingX1MainTask && !restoredMainTask)
                    {
                        RoundTrip();
                        Require(engine.PendingX1MainTask, "Snapshot lost the pending main task");
                        restoredMainTask = true;
                        Console.WriteLine("Restored pending main task");
                    }
                    if (snapshots && !restoredDeck && engine.PendingX1MainTask &&
                        engine.Entities.OfType<XSharp.Bosses.X1.BeeBladerDeck>().Any(e => e.Alive))
                    {
                        RoundTrip();
                        Require(engine.PendingX1MainTask, "Lost a deck wait while restoring");
                        restoredDeck = true;
                    }
                    if (snapshots && !restoredDebris &&
                        engine.Entities.OfType<XSharp.Bosses.X1.HighwayImpactDebris>().Any(e => e.Alive && !e.MarkedToRemove))
                    {
                        RoundTrip();
                        restoredDebris = true;
                    }
                    if (snapshots && engine.HighwayGraphicsSample is { Busy: true, Group: 7 } &&
                        engine.PendingX1MainTask && !restoredPoll)
                    {
                        RoundTrip();
                        Require(engine.PendingX1MainTask, "Lost the main task suspended at a decoder poll");
                        restoredPoll = true;
                    }
                    else if (snapshots && restoredPoll && !restoredTail)
                    {
                        Require(!engine.PendingX1MainTask && engine.HighwayGraphicsSample.Busy,
                            "The resumed task did not reach the decoder tail");
                        RoundTrip();
                        restoredTail = true;
                    }
                    else if (snapshots && engine.HighwayGraphicsSample is { Busy: true, Group: > 0 } sample &&
                        restoredGroups.Add(sample.Group))
                    {
                        RoundTrip();
                        Console.WriteLine($"Restored graphics queue {sample.Group}");
                    }
                }
                if (snapshots && clip <= 1)
                    Require(restoredDeck && restoredDebris, "Missing falling deck or impact snapshot");
                if (snapshots && clip == 0)
                    Require(restoredMainTask && restoredGroups.IsSupersetOf([1, 2, 3, 4]), "Missing highway snapshots");
                if (snapshots && clip == 2)
                    Require(restoredMainTask && restoredGroups.IsSupersetOf([5, 6]), "Missing road collapse snapshots");
                if (snapshots && clip == 4)
                    Require(restoredMainTask && restoredGroups.Contains(7) && restoredPoll && restoredTail,
                        "Missing Road Attacker or decoder snapshots");
                if (snapshots && clip == 6)
                {
                    Require(restored.SetEquals([0x23, 0x24, 0x25, 0x26]), "Missing suspended controller snapshots");
                    Require(restoredPassword.SetEquals([0, 2, 4]), "Missing password scene snapshots");
                }
            }
            finally
            {
                engine.NativeSoundRequested -= RecordSound;
                engine.NativeMusicRequested -= DuringUpload;
            }
            if (continuous)
            {
                consumed += movie.FrameCount;
                Require(engine.Demo.Mode == (clip == last ? DemoMode.Completed : DemoMode.Playback),
                    $"Unexpected playback boundary at segment {clip}");
            }
            if (!continuous || clip == last)
                engine.Demo.StopPlayback();
            // The recording ends on the password. Exercise dismissal separately
            // from the recorded inputs and never include it in scored playback.
            if (snapshots && clip == 6)
            {
                Require(engine.IntroPasswordScreen is { AcceptsInput: true } && engine.Player == null,
                    "The Intro must end on the password layout");
                if (first == 6)
                {
                    var layouts = engine.Stage.Layouts.Select(layout => layout.Name).Order().ToArray();
                    int count = engine.Entities.Count();
                    engine.RecreateGraphicsDevice();
                    Require(engine.Entities.Count() == count &&
                        layouts.SequenceEqual(engine.Stage.Layouts.Select(layout => layout.Name).Order()),
                        "Resetting graphics recreated gameplay HUDs during the password");
                }
                // An update to the session while X does not exist must survive
                // the actual spawn after READY, not just the initial level load.
                engine.GameManager.Context.Lives = 7;
                engine.Input = XSharp.Engine.Keys.START;
                BaseEngine.RunSingleFrame();
                Require(engine.IntroPasswordScreen?.Phase == 6, "Start did not dismiss the password");
                engine.Input = XSharp.Engine.Keys.NONE;
                for (int i = 0; i < 40 && engine.IntroPasswordScreen != null; i++)
                    BaseEngine.RunSingleFrame();
                Require(engine.IntroPasswordScreen == null && engine.CurrentCheckpoint?.Point == 0 &&
                    engine.LevelAssetsPrecached && engine.Player != null && engine.Stage.Gameplay.Active,
                    "The password did not return to the configured level");
                for (int i = 0; i < 420 && !engine.Player.Alive; i++)
                    BaseEngine.RunSingleFrame();
                Require(engine.Player.Alive && engine.Player.Lives == 7,
                    $"Password dismissal lost session lives (alive={engine.Player.Alive}, lives={engine.Player.Lives})");
                RequireMutedOutput(engine);
            }
            writer.Flush();
            Console.WriteLine($"Intro {clip} through {movie.FrameCount}, player={engine.Player?.Origin}");
        }
        return 0;
    }
}
