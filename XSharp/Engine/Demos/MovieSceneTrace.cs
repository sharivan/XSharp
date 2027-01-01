using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Demos;

/// <summary>
/// One diagnostic JSON line at the imported state and after every BK2 input.
/// This is a managed observation, not a complete SNES state mapping.
/// </summary>
public sealed class MovieSceneTrace
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private static readonly string[] Unmapped =
    [
        "partial savestate import", "native actor identity and inactive slots",
        "actor-specific memory", "presentation overrides", "remaining global state",
        "PPU tile priorities and per-piece OAM order"
    ];

    private readonly BaseEngine engine;
    private readonly DemoMovie movie;
    private readonly string movieSha256;
    private readonly Stream output;
    private readonly Dictionary<int, (Entity Owner, int Generation, string Key)> identities = [];
    private readonly Dictionary<Sprite, BaseEngine.MovieDraw> drawQueues = new(ReferenceEqualityComparer.Instance);
    private int frame;

    private MovieSceneTrace(BaseEngine engine, DemoMovie movie, string movieSha256, Stream output)
    {
        this.engine = engine;
        this.movie = movie;
        this.movieSha256 = movieSha256;
        this.output = output;
    }

    /// <summary>Validate the decoded start before either stage selection or replay can advance the host.</summary>
    public static BizHawkStart RequireStartup(DemoMovie movie)
    {
        ArgumentNullException.ThrowIfNull(movie);
        if (movie.FrameCount == 0)
            throw new InvalidDataException("A movie trace requires at least one input.");
        if (movie is { Source: DemoSource.BizHawk, Start: DemoStart.CoreState, BizHawk: { } state })
            return state;

        throw new InvalidDataException(movie.Start switch
        {
            DemoStart.PowerOn => "Unsupported BizHawk power-on start. The trace host cannot run reset and title logic through to gameplay.",
            DemoStart.SaveRam => "A BizHawk save RAM start lacks the core state required to trace a stage.",
            DemoStart.CoreState => "The trace importer could not decode the embedded BizHawk core state.",
            DemoStart.XSharpSnapshot => "An XSharp snapshot cannot supply the BizHawk core state required for tracing.",
            _ => "The recording contains inputs only. Tracing requires a supported BizHawk core state."
        });
    }

    /// <summary>Select the pre-import package checkpoint from the original core state.</summary>
    public static int StartupCheckpoint(BizHawkStart start)
    {
        ArgumentNullException.ThrowIfNull(start);
        if (start.LoadingCheckpoint)
            return 0;
        int address = start.Game switch
        {
            OriginalGame.X1 => 0x1F81,
            OriginalGame.X2 => 0x1FB4,
            OriginalGame.X3 => 0x1FB5,
            _ => throw new InvalidDataException("Unknown checkpoint layout.")
        };
        return start.LowRam.Span[address];
    }

    /// <summary>
    /// Requires a muted, scripted host in the corresponding stage. Optional
    /// stage startup runs before the import and consumes no movie inputs.
    /// Reads only the supplied BK2. The caller owns the UTF-8 JSONL output stream.
    /// Returns the number of states written, including frame zero.
    /// </summary>
    public static int Replay(BaseEngine engine, string moviePath, Stream output, int startupLimit = 0)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(output);
        if (!output.CanWrite)
            throw new ArgumentException("The movie trace requires a writable stream.", nameof(output));
        using var file = File.OpenRead(moviePath);
        string hash = Convert.ToHexStringLower(SHA256.HashData(file));
        file.Position = 0;
        var movie = Bk2MovieFile.Read(file);
        var start = RequireStartup(movie);
        if (engine.Demo.Active)
            throw new InvalidOperationException("Stop the active demo before tracing a movie.");
        if (engine.CurrentGame != start.Game || engine.CurrentStage != start.Stage)
            throw new InvalidDataException($"Expected {start.Game} stage {start.Stage}.");
        WaitForStand(engine, startupLimit);
        // No capture, controller substitution, prefix, or state alignment after import.
        engine.Demo.StartPartialPlayback(movie);
        try
        {
            return WriteFrames(engine, movie, hash, output);
        }
        finally
        {
            engine.Demo.StopPlayback();
        }
    }

    // $80:9BCC..9BF0 enters the display controller on the normal Intro
    // route. $80:F090 is implemented for the starting inventory only.
    public static bool SupportsX1IntroPassword(BizHawkStart start)
    {
        ArgumentNullException.ThrowIfNull(start);
        if (start.Game != OriginalGame.X1 || start.Stage != 0 || start.HealthCapacity != 16)
            return false;
        var ram = start.LowRam.Span;
        if (ram[0x1F7B] != 0 || ram[0x1FA0] != 0x16 || (ram[0x1F7E] & 0x80) != 0 ||
            ram[0x1F99] != 0 || ram[0x1F9C] != 0)
            return false;
        for (int i = 0; i < 4; i++)
            if ((ram[0x1F83 + i] & 0x80) != 0)
                return false;
        for (int i = 0; i < 8; i++)
            if ((ram[0x1F88 + 2 * i] & 0x40) != 0)
                return false;
        return true;
    }

    internal static void WaitForStand(BaseEngine engine, int startupLimit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(startupLimit);
        var samples = new System.Text.StringBuilder();
        for (int tick = 0; ; tick++)
        {
            var x = engine.Player;
            if (x is { Alive: true, Dying: false, State: PlayerState.STAND })
                return;
            // Keep a bounded record of the checkpoint bootstrap on failure.
            // Do not sample contacts or run any extra updates for diagnostics.
            if (tick == startupLimit || tick <= 400 && tick % 10 == 0 || tick % 120 == 0 && tick <= 2400)
                samples.AppendLine(FormattableString.Invariant(
                    $"tick={tick} engine={engine.FrameCounter} checkpoint={engine.CurrentCheckpoint?.Point} ready={engine.ReadyHUD?.Alive} alive={x?.Alive} hp={x?.Health} state={x?.State} anim={x?.CurrentAnimationName}@{x?.CurrentAnimation?.CurrentFrame} pos={x?.Origin} speed={x?.Velocity} collision={x?.CheckCollisionWithWorld} locked={x?.InputLocked} camera={engine.Camera?.LeftTop} bounds={engine.CameraConstraintsBox}"));
            if (tick == startupLimit)
                throw new InvalidDataException($"Player did not reach a standing state within {startupLimit} startup ticks before movie import.{Environment.NewLine}{samples}");
            engine.AdvanceMovieLogic();
        }
    }

    internal static int WriteFrames(BaseEngine engine, DemoMovie movie, string hash, Stream output)
    {
        var demo = engine.Demo;
        if (demo.Mode != DemoMode.Playback || demo.Position != 0 || demo.FrameCount != movie.FrameCount ||
            demo.CapturedHolds != 0 || demo.CapturedScriptedInputs != 0)
            throw new InvalidDataException("Expected an unassisted movie at input zero.");

        var trace = new MovieSceneTrace(engine, movie, hash, output);
        trace.WriteState(null);
        engine.DemoFrameCompleted += trace.AfterInput;
        try
        {
            for (int expected = 1; expected <= movie.FrameCount; expected++)
            {
                engine.AdvanceMovieLogic();
                if (trace.frame != expected || demo.Position != expected ||
                    demo.Mode != (expected == movie.FrameCount ? DemoMode.Completed : DemoMode.Playback))
                    throw new InvalidDataException($"Expected one completed update for movie input {expected}.");
            }
            return trace.frame + 1;
        }
        finally
        {
            engine.DemoFrameCompleted -= trace.AfterInput;
        }
    }

    private void AfterInput(DemoFrame sample)
    {
        // DemoFrame uses a zero-based input index. The initial state occupies
        // row zero in the export, including when the first input is neutral.
        if (frame >= movie.FrameCount || sample.MovieFrame != frame || engine.Demo.Position != frame + 1 ||
            sample.Input != movie[frame] || sample.EngineFrame != engine.FrameCounter)
            throw new InvalidDataException($"Unexpected input or completion order at movie frame {frame + 1}.");
        frame++;
        WriteState(sample.Input);
    }

    // Registry indices are reused. Keep an identity through visibility changes,
    // and issue a new generation even for same-class replacement in one update.
    private string Identity(Entity actor)
    {
        if (actor == null) return null;
        int index = actor.Index;
        identities.TryGetValue(index, out var previous);
        if (ReferenceEquals(previous.Owner, actor))
            return previous.Key;
        int generation = previous.Generation + 1;
        string key = FormattableString.Invariant($"entity:{index}:{generation}");
        identities[index] = (actor, generation, key);
        return key;
    }

    private static int[] Raw(Vector point) => [point.X.RawValue, point.Y.RawValue];

    private static int[] Edges(Box box) =>
        [box.Left.RawValue, box.Top.RawValue, box.Right.RawValue, box.Bottom.RawValue];

    private static object AnimationState(Sprite sprite, Animation animation)
    {
        if (animation == null) return null;
        int index = animation.CurrentFrame;
        var sequence = animation.FrameSequenceName == null ? null :
            sprite.SpriteSheet?.GetFrameSequence(animation.FrameSequenceName);
        int? cell = null, remaining = null;
        if (sequence != null && (uint)index < (uint)sequence.Count)
        {
            // The atlas expands durations into consecutive references. This is
            // the sheet clock. A native pose countdown can differ on the same tick.
            cell = sequence[index].Index;
            int end = index + 1;
            while (end < sequence.Count && ReferenceEquals(sequence[index], sequence[end])) end++;
            remaining = end - index;
        }
        return new
        {
            sequence = animation.FrameSequenceName, frame = index, timer = remaining, cell,
            name = animation.Name, visible = animation.Visible, animating = animation.Animating,
            mirrored = animation.Mirrored, flipped = animation.Flipped, offset = Raw(animation.Offset)
        };
    }

    private static object MovementPose(Player.X1RequestPose? pose, byte? ticks) =>
        pose is { } p ? new { p.Image, p.Sequence, p.Index, ticks } : null;

    // Movement and rendering change owners on different updates. A queued
    // child is a request, not a live movement source or a prepared image.
    internal static string X1CapsuleDispatch(BaseEngine engine, Player player)
    {
        if (!player.Alive || player.NoClip || player.StageExitActive || player.IsCaptured || player.MountedVehicle != null ||
            player.Dying || player.TakingDamage || player.CrossingBossDoor || player.EncounterHeld || player.X1SavedController.HasValue ||
            player.State is PlayerState.SPAWN or PlayerState.SPAWN_END ||
            player.InputLocked && player.ForcedState == PlayerState.STAND && player.Standing)
            return null;

        if (engine.GetPlayerControlSource(player) is { } source)
        {
            if (source is not X1CapsulePlayerScene scene) return null;
            return scene.Phase switch
            {
                X1CapsulePlayerScene.ScenePhase.Waiting or X1CapsulePlayerScene.ScenePhase.AcquisitionWait =>
                    scene.WaitState?.Phase.ToString(),
                X1CapsulePlayerScene.ScenePhase.Celebration when scene.CelebrationState is { Entry: -1 } =>
                    "CelebrationRequest",
                X1CapsulePlayerScene.ScenePhase.Celebration or X1CapsulePlayerScene.ScenePhase.IdleInitialization =>
                    scene.Phase.ToString(),
                _ => null
            };
        }
        foreach (var entity in engine.Entities)
            if (entity is X1CapsulePlayerScene { Spawning: true, Alive: false, MarkedToRemove: false } pending &&
                ReferenceEquals(pending.PlayerOwner, player))
                return "Queued";
        return null;
    }

    internal static object SelectedX1CapsulePose(BaseEngine engine, Player player)
    {
        if (!player.InputLocked || engine.SelectPlayerPoseEffect(player) is not { } selected ||
            selected.Owner is not X1CapsulePlayerScene scene || scene.Presentation is not { } pose)
            return null;
        return new { pose.Image, pose.Ticks, selected.Frames.Sheet, selected.Frames.Base };
    }

    private object X3CapsuleDispatch(Player player)
    {
        if (engine.GetPlayerControlSource(player) is not ArmorCapsule
            { Game: OriginalGame.X3, WaitState: { } wait, CameraEventSlotAddress: >= 0xD18 and < 0x10D8 } capsule)
            return null;
        return new { phase = wait.Phase.ToString(), timer = capsule.WaitProtection };
    }

    private object PlayerControllerState(Player x)
    {
        var dash = x.HorizontalDashPresentation;
        var airDash = x.ArmorAirDashState;
        return new
        {
            controller = (int)x.State, controllerName = x.State.ToString(), controllerVelocity = Raw(x.ControllerVelocity),
            x.InputLocked, x.Freezed, x.Shooting, x.ChargedBusterActive, x.WallJumpAge,
            physicalKeys = (int)x.PhysicalKeys, keys = (int)x.Keys, lastKeys = (int)x.LastKeys,
            mounted = x.MountedVehicle?.Index,
            charge = x.NativeBusterChargeState, x1Charge = x.X1BusterChargeState,
            arm = x.NativeArmFiringState,
            x2ArmorFollowers = x.X2Followers == null ? null : MovieSceneActors.X2Armor(x, Identity(x)),
            x3ArmorFollowers = x.X3Followers == null ? null : MovieSceneActors.X3Armor(x, Identity(x)),
            x2Scene = engine.CurrentGame == OriginalGame.X2 ? x.X2ScenePresentation : null,
            x2BodyScript = engine.CurrentGame == OriginalGame.X2 ? x.X2BodyScript : null,
            x2Dispatch = engine.CurrentGame == OriginalGame.X2 ? new
            {
                horizontal = engine.Demo.PlayerDispatched && x.Physics is MegaManX2PhysicsProfile &&
                    x.Alive && !x.NoClip && !x.Dying && !x.IsCaptured && x.MountedVehicle == null
                    ? new { x.MagneticResistance, terrainSides = (int?)x.X2TerrainSides } : null,
                cachedFrame = engine.Demo.PlayerDispatched ? x.X2Followers?.CachedFrame : null,
                framePending = engine.Demo.PlayerDispatched ? x.X2Followers?.FramePending : null,
                heartHold = engine.DispatchingX2HeartTank,
                airBurner = engine.GetPlayerControlSource(x) is Entities.Weapons.X2SpeedBurnerWeapon
                    { DispatchingAirBurner: true },
                dashPhase = airDash.Phase.ToString(), dashGame = airDash.Game.ToString(), airDash.Upward
            } : null,
            armorImage = x.TryGetNativeArmorPose(out var armor, out var armorTicks) ? (int?)armor.Image : null,
            x2ArmorTicks = armor.Game == OriginalGame.X2 ? armorTicks : null,
            x3ArmorTicks = armor.Game == OriginalGame.X3 ? armorTicks : null,
            x1 = x.Physics is StrictMegaManXPhysicsProfile ? new
            {
                capsule = SelectedX1CapsulePose(engine, x), capsuleDispatch = X1CapsuleDispatch(engine, x),
                victory = x.X1VictoryPresentation, scripted = x.X1ScriptedAction,
                heartHold = engine.AcquiringX1HeartTank, savedControllerName = x.X1SavedController?.ToString(),
                kickSubstate = x.X1WallKickSubstate, timers = x.X1MovementClocks,
                wallSide = (int)x.WallSlideDirection, wallFacing = (int?)x.X1WallFacing,
                busterTimer = x.X1BusterPoseTimer, ladderTicks = x.X1LadderClockOverride,
                preWalkTicks = x.X1PreWalkTicks, preWalkFiring = x.X1PreWalkFiringPresentation,
                recoil = x.X1RecoilPresentation, recoilFacing = (int?)x.X1RecoilFacing, dashTicks = dash?.Ticks
            } : null,
            dashImage = dash?.Image, dashSequence = x.HorizontalDashSequence,
            dashTicks = x.Physics is MegaManX2PhysicsProfile ? dash?.Ticks : null,
            x3DashTicks = x.Physics is MegaManX3PhysicsProfile ? dash?.Ticks : null,
            x3Dispatch = engine.CurrentGame == OriginalGame.X3 ? new
            {
                heartHold = engine.DispatchingX3HeartTank,
                healthHold = engine.DispatchingX3HealthRecovery,
                capsule = X3CapsuleDispatch(x),
                dashPhase = airDash.Phase.ToString(), dashGame = airDash.Game.ToString(), airDash.Upward
            } : null,
            x3Recoil = x.X3RecoilPresentation,
            request = MovementPose(x.MovementRequestPresentation, x.X1MovementRequestTicks ?? x.X2MovementRequestTicks ?? x.X3MovementRequestTicks),
            wall = MovementPose(x.WallSlidePresentation, x.X1WallSlideTicks ?? x.X2WallSlideTicks ?? x.X3WallSlideTicks),
            stand = x.X1StandPresentation ?? x.TiredStandPresentation ?? x.X2StandingBusterPresentation ?? x.X3StandingShotPresentation,
            air = x.AirPresentation, landing = (object)x.X1LandingPresentation ?? x.X2LandingPresentation ?? x.X3LandingPresentation,
            ladderTicks = x.X2LadderClockOverride, ladderRequest = x.X2LadderRequestPresentation,
            groundRequest = x.X2GroundRequestPresentation,
            preWalkTicks = x.X2PreWalkTicks, x3PreWalkTicks = x.X3PreWalkTicks,
            walkIndex = x.WalkingPresentationIndex, walkTicks = x.WalkingPresentationTicks
        };
    }

    private object Draw(Sprite sprite)
    {
        if (sprite == null || !drawQueues.TryGetValue(sprite, out var draw))
            return null;
        // X2 $D88C reads +$12 separately from map priority and insertion
        // order. Keep an unclassified sprite distinct from a list-zero draw.
        if (engine.CurrentGame == OriginalGame.X2 && draw.Group == "actors" &&
            sprite is not Player && sprite.Alive && !sprite.Spawning && !sprite.MarkedToRemove && sprite.Visible)
            return new { draw.Group, draw.Layer, draw.Order, x2Queue = sprite.ReleasedQueue };
        return draw;
    }

    private object Actor(Entity actor, MovieSceneActors.Frame actors = null)
    {
        if (actor == null) return null;
        var sprite = actor as Sprite;
        var state = actor.StateCount > 0 && actor.CurrentStateID >= 0
            ? actor.GetStateByID(actor.CurrentStateID) : null;
        return new
        {
            type = actor.GetType().FullName, index = actor.Index, slot = actor.CameraEventSlotAddress,
            ownedSlots = actors?.OwnedSlots(actor), nativeActor = actors?.State(actor),
            position = Raw(actor.Origin), velocity = sprite == null ? null : Raw(sprite.Velocity),
            visible = sprite?.Visible, health = sprite?.Health.RawValue,
            draw = Draw(sprite),
            state = new
            {
                id = actor.CurrentStateID, sub = state?.CurrentSubStateID,
                direction = (int)actor.Direction, parent = actor.Parent?.Index,
                alive = actor.Alive, dead = actor.Dead, spawning = actor.Spawning,
                removing = actor.MarkedToRemove, respawnable = actor.Respawnable,
                hiddenNext = sprite?.InvisibleOnNextFrame, invincible = sprite?.Invincible,
                player = actor is Player x ? PlayerControllerState(x) : null
            },
            timers = new
            {
                age = actor.FrameCounter, spawn = actor.SpawnFrame, death = actor.DeathFrame,
                kill = actor.frameToKill, state = state?.FrameCounter, sub = state?.CurrentSubState?.FrameCounter,
                invincibility = sprite?.RemainingInvincibilityFrames
            },
            animation = AnimationState(sprite, sprite?.CurrentAnimation),
            layers = sprite is { MultiAnimation: true } ? sprite.Animations.Select(a => AnimationState(sprite, a)) : null
        };
    }

    internal static Box? X1CameraRequest(IEnumerable<Entity> entities, Box published, Camera camera)
    {
        Box? requested = null;
        foreach (var entity in entities)
        {
            if (!entity.Alive || entity.MarkedToRemove ||
                entity is not IHorizontalCameraPin { RequestedCameraLeft: { } target } pin)
                continue;
            // Region controllers still own both vertical edges. An opening
            // request can be wider than the viewport before a later pin.
            var right = pin.RequestedCameraRight ?? target + camera.Width;
            if (requested is { } prior && (prior.Left != target || prior.Right != right))
                throw new InvalidDataException("Multiple active controllers claim different horizontal camera pins.");
            requested = new Box(target, published.Top, right - target, published.Height);
        }
        return requested;
    }

    private object CameraState(Camera camera)
    {
        if (camera == null) return null;
        var limits = engine.Entities.OfType<NativeCameraBoundsController>()
            .FirstOrDefault(c => c.Alive && !c.MarkedToRemove);
        Box? requested = limits?.TraceRequestedBounds;
        if (engine.CurrentGame == OriginalGame.X1)
            requested ??= X1CameraRequest(engine.Entities, engine.CameraConstraintsBox, camera);
        var follow = camera.FollowSnapshot;
        return new
        {
            // The X1 and X2 scroll registers include the post-clamp pulse. Keep
            // the tracking position independent of the foreground and render cache.
            position = Raw(camera.LeftTop), foreground = Raw(engine.ObserveForegroundScroll()),
            velocity = Raw(camera.Velocity),
            bounds = Edges(engine.CameraConstraintsBox),
            requestedBounds = requested.HasValue ? Edges(requested.Value) : null,
            target = Identity(camera.FocusOn),
            state = new
            {
                size = Raw(camera.Size), origin = Raw(camera.Origin), previousScroll = Raw(camera.PreviousScroll),
                unconstrained = engine.NoCameraConstraints || camera.NoConstraints,
                x1DoorScroll = engine.CurrentGame == OriginalGame.X1 && !engine.NoCameraConstraints &&
                    camera.NoConstraints && camera.X1DoorScrollActive,
                focus = (engine.CameraFocusScreenBounds ?? camera.NativeFocusScreenBounds) is { } focus ? Edges(focus) : null
            },
            transition = new
            {
                moving = camera.Moving, speed = camera.SmoothSpeed.RawValue, distance = Raw(follow.Distance),
                pendingRequest = limits?.HasPendingBoundsRequest, pulse = follow.Pulse.RawValue,
                requestedTop = follow.RequestedTop?.RawValue, requestedBottom = follow.RequestedBottom?.RawValue,
                top = follow.Top?.RawValue, bottom = follow.Bottom?.RawValue,
                left = follow.Left << 16, right = follow.Right << 16
            }
        };
    }

    // READY belongs to the stage task, outside the entity collection.
    // Read the accepted input state, independently of video presentation.
    internal static object ObserveReady(IStageReady task, Vector center)
    {
        if (task is not { HasReady: true })
            return null;
        return new
        {
            slot = task is X1StageOpening ? X1StageOpening.ReadyAddress : StageReadySequence.X2X3Address,
            initialized = task.Remaining < StageReadySequence.Allocated, task.Enabled,
            position = Raw(center), delay = StageReadySequence.HiddenTicks(task.Remaining),
            image = task.Image, remaining = task.Ticks, cursor = task.Script,
            flags = task.Remaining == StageReadySequence.Terminal ? 0x80 : 0
        };
    }

    private object ReadyTask(Camera camera)
    {
        if (camera == null || engine.Demo.ReadyRemaining <= 0)
            return null;
        IStageReady task = engine.CurrentGame switch
        {
            OriginalGame.X1 => engine.Demo.Opening,
            OriginalGame.X2 => engine.Demo.X2Opening,
            OriginalGame.X3 => engine.Demo.X3Opening,
            _ => null
        };
        return ObserveReady(task, camera.LeftTop + (camera.Size * XSharp.Math.Fixed.FixedSingle.HALF).RoundToFloor());
    }

    private void WriteState(Keys? keys)
    {
        var player = engine.Player;
        var camera = engine.Camera;
        var entities = new Dictionary<string, object>(engine.Entities.Count, StringComparer.Ordinal);
        var triggers = new Dictionary<string, object>(StringComparer.Ordinal);
        var actors = new MovieSceneActors.Frame(engine);
        engine.ObserveMovieDrawQueues(drawQueues);
        // Include dormant placements, pending spawns, hidden sprites and logical
        // controllers. The live set and the draw lists are both narrower.
        foreach (var actor in engine.Entities)
        {
            string key = Identity(actor);
            if (ReferenceEquals(player, actor) || ReferenceEquals(camera, actor))
                continue;
            entities.Add(key, Actor(actor, actors));
            if (actor is BaseTrigger trigger)
                triggers.Add(key, new
                {
                    enabled = trigger.Enabled, contacts = trigger.TouchingEntities.Select(e => e?.Index).Order().ToArray()
                });
        }
        if (entities.Count + (player == null ? 0 : 1) + (camera == null ? 0 : 1) != engine.Entities.Count)
            throw new InvalidDataException($"Inconsistent managed entity inventory at movie frame {frame}.");

        var row = new
        {
            frame, complete = false, assisted = false, unmapped = Unmapped,
            movieSha256, inputs = movie.FrameCount, input = (int?)keys, core = movie.Core,
            player = Actor(player), entities, camera = CameraState(camera),
            other = new
            {
                rng = engine.RNG.Value,
                globals = engine.ObserveMovieSceneGlobals(),
                timing = new
                {
                    engineFrame = engine.FrameCounter, paused = engine.Paused, ready = engine.Demo.ReadyRemaining,
                    readyTask = ReadyTask(camera),
                    x1MainTaskPending = engine.PendingX1MainTask,
                    dispatched = engine.Demo.PlayerDispatched, freeze = engine.Freezing, freezeClock = engine.FreezingFrameCounter,
                    freezeFrames = engine.FreezingFrames, spriteFreeze = engine.FreezingSprites,
                    spriteFreezeClock = engine.FreezingSpritesFrameCounter, spriteFreezeFrames = engine.FreezingSpritesFrames
                },
                level = new
                {
                    game = engine.CurrentGame.ToString(), stage = engine.CurrentStage,
                    checkpoint = engine.CurrentCheckpoint?.Point ?? engine.IntroPasswordScreen?.StageCheckpoint,
                    player = engine.PlayerProfile.Name, physics = engine.PlayerPhysics.Name, buster = engine.PlayerBuster.Name,
                    originalSlots = engine.UseOriginalObjectSlots, x1TransferTiming = engine.UseX1TransferTiming
                },
                triggers
            }
        };
        JsonSerializer.Serialize(output, row, Json);
        output.WriteByte((byte)'\n');
    }
}
