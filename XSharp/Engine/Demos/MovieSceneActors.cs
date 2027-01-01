using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

/// <summary>Optional content can expose its own read-only, integer movie diagnostics.</summary>
public interface IMovieActorState
{
    object DescribeMovieActor();
}

/// <summary>An optional dispatcher can report privately owned slots without exposing the mutable pools.</summary>
public interface IMovieActorSource
{
    object? DescribeMovieActor(Entity actor);
}

internal static partial class MovieSceneActors
{
    // Pool's getter initializes a missing pool with the current compatibility
    // settings. Reading the existing backing field avoids doing that during
    // diagnostics and leaves both positional and named snapshot layouts intact.
    private static readonly FieldInfo PoolStorage = typeof(SnesObjectPoolController)
        .GetField("<Pool>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new MissingFieldException(nameof(SnesObjectPoolController), nameof(SnesObjectPoolController.Pool));

    internal static ContentObjectSlotPool InitializedPool(SnesObjectPoolController controller) =>
        (ContentObjectSlotPool)PoolStorage.GetValue(controller);

    internal sealed class Frame
    {
        private readonly OriginalGame game;
        private readonly ContentObjectSlotPool[] pools;
        private readonly IMovieActorSource[] sources;

        internal Frame(BaseEngine engine)
        {
            game = engine.CurrentGame;
            pools = engine.Entities.OfType<SnesObjectPoolController>()
                .Where(c => c.BelongsToGame(game)).Select(InitializedPool)
                .Where(p => p is { UsesNativeSlots: true }).ToArray();
            sources = engine.Entities.OfType<IMovieActorSource>().ToArray();
        }

        internal List<ushort> OwnedSlots(Entity actor)
        {
            List<ushort> owned = null;
            if (actor.Alive || actor.Spawning)
                foreach (var pool in pools)
                    if (pool.TryGetOwnedSlot(actor.Index, out var slot))
                        (owned ??= []).Add(slot.Address);
            return owned;
        }

        internal object State(Entity actor) =>
            actor.Alive || actor.Spawning ? Describe(game, actor, sources, pools) : null;
    }

    internal static object Describe(OriginalGame game, Entity actor, IMovieActorSource[] sources = null,
        ContentObjectSlotPool[] pools = null)
    {
        object result = (actor as IMovieActorState)?.DescribeMovieActor();
        if (sources != null)
            foreach (var source in sources)
                if (source.DescribeMovieActor(actor) is { } value)
                {
                    if (result != null)
                        throw new InvalidOperationException($"Multiple movie state providers for {actor.GetType().Name}.");
                    result = value;
                }
        return result ?? (game switch
        {
            OriginalGame.X1 => X1(actor, pools),
            OriginalGame.X2 => X2(actor),
            OriginalGame.X3 => X3(actor),
            _ => null
        });
    }

    // Mirror the program directory and units in MoviePaletteImport.RestoreMoviePalettes.
    private static object Palette(PaletteAnimation actor, ReadOnlySpan<ushort> starts, bool x2 = false)
    {
        const string prefix = "animations/palette-";
        string name = actor.Program;
        if (string.IsNullOrEmpty(name) || !string.IsNullOrWhiteSpace(actor.AlternateProgram) ||
            name.Length != prefix.Length + 7 || !name.StartsWith(prefix, StringComparison.Ordinal) ||
            !name.EndsWith(".json", StringComparison.Ordinal) ||
            !byte.TryParse(name.AsSpan(prefix.Length, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var id) ||
            id >= starts.Length)
            return null;
        bool running = actor.Remaining > 0 && (!x2 || !actor.Spawning);
        int? instruction = running ? starts[id] + 3 * actor.AnimationFrame : null;
        int? remaining = running ? actor.Remaining : null;
        if (!x2)
            return new { program = id, instruction, remaining };

        // X2 $01:F1C6 checks duplicates before $01:F1F7 enters the gate.
        // The pending reset has a negative count. A zero count waits for
        // the first in-bounds visit at $01:F202 to start the program.
        int phase = actor.Spawning || actor.Remaining < 0 ? 0 : running ? 4 : 2;
        return new { program = id, phase, instruction, remaining };
    }

    private static int? ObservedSide(SplitterTrigger trigger) =>
        trigger.LastObservedSide(BaseEngine.Engine?.Player) switch
        {
            SplitterTriggerDirection.FORWARD => 0,
            SplitterTriggerDirection.BACKWARD => 2,
            _ => null
        };

    private static object DynamicPropertyState(ChangeDynamicPropertyTrigger trigger) => new
    {
        dispatch = 0x15 + (trigger.Orientation == SplitterTriggerOrientation.HORIZONTAL ? 3 : 0) + (int)trigger.Property,
        trigger.Forward, trigger.Backward, side = ObservedSide(trigger)
    };

    private static object X2(Entity actor) => actor switch
    {
        // The BG2 registers are independent of actor pool ownership. A
        // scripted source may take priority while this follower stays alive.
        BackgroundFollow follow => new
        {
            follow.Enabled, follow.BackgroundVisible, follow.Rising, mode = follow.Mode.ToString(),
            selected = ReferenceEquals(World.BackgroundLayout.FindScroll(), follow),
            scroll = new[] { follow.BackgroundCameraPosition.X.RawValue, follow.BackgroundCameraPosition.Y.RawValue },
            offset = new[] { follow.Offset.X.RawValue, follow.Offset.Y.RawValue }
        },
        Entities.Items.LifeUp { X2PlacedLife: true, CameraEventSlotAddress: not 0 } life => new
        {
            dispatch = 4,
            marker = new[] { life.ProximitySpawnOrigin.X.RawValue, life.ProximitySpawnOrigin.Y.RawValue },
            phase = life.X2Phase, movement = life.X2Movement, launched = life.X2Launched,
            attached = life.X2Attached, floor = life.X2HealthFloorContact, ceiling = life.X2HealthCeilingContact
        },
        // Only initialized native controllers identify a shot. Direct or
        // mixed-profile uses of BusterLemon can retain generic motion.
        BusterLemon { X2OriginalState: { } state } pellet => new
        {
            dispatch = state.Id, facingRight = pellet.Direction == Direction.RIGHT, controller = state
        },
        X2StoredBuster charge when charge.OriginalState.Id is 1 or 3 => new
        {
            dispatch = charge.OriginalState.Id, facingRight = charge.Direction == Direction.RIGHT, controller = charge.OriginalState
        },
        X2PurpleBuster { HasArmState: true } arm => new
        {
            dispatch = arm.NativeWeaponIndex, facingRight = arm.Direction == Direction.RIGHT,
            coreIndex = arm.Core?.Index, launchCoreAddress = arm.LaunchCoreAddress,
            arm.PoseIndex, controller = arm.OriginalState
        },
        X2WaterBand when BaseEngine.Engine?.Player is { X2WaterActive: true } water =>
            new { dispatch = 0x20, water.WaterReference },
        X3WaterSplash { Selector: 3 } bubble =>
            new { dispatch = 0x0C, bubble.Selector, bubble.BreathPhase },
        X2SpeedBurnerWeapon { Charged: true } burner => new
        {
            pool = "weapon", dispatch = burner.NativeWeaponIndex,
            facingRight = burner.Direction == Direction.RIGHT, controller = burner.AuraState
        },
        X2CrystalHunterWeapon crystal when crystal.Alive => CrystalHunter(crystal),
        X2StrikeChainWeapon hook when hook.Control.Alive => StrikeChain(hook),
        X2StrikeChainSegment link when link.Alive => StrikeChain(link),
        X2LemonImpact spark when spark.Alive => new
        {
            facingRight = spark.Direction == Direction.RIGHT, producer = spark.SourceShot,
            controller = new
            {
                animationRemaining = spark.OriginalAnimation.Remaining,
                animationFlags = spark.OriginalAnimation.Flags,
                animationFrame = spark.OriginalAnimation.Frame,
                animationScript = spark.OriginalAnimation.Address
            }
        },
        ChargingEffect { HasX2ParticleSlot: true } particles => new
        {
            particleStage = particles.NativeParticleStage,
            particleImage = particles.NativeParticleImage,
            facingRight = particles.Direction == Direction.RIGHT
        },
        Entities.Objects.X2SinkingPlatform platform => new
        {
            phase = platform.Phase.ToString(), platform.PeriodicTicks, platform.DrawRequested,
            velocity = new[] { platform.StoredVelocity.X.RawValue, platform.StoredVelocity.Y.RawValue }
        },
        Entities.Objects.X2VerticalDoor door => new
        {
            door.StartsBossBattle, door.KeepsSlotOffscreen, phase = door.Phase.ToString()
        },
        ChangeDynamicPropertyTrigger trigger => DynamicPropertyState(trigger),
        CheckpointTriggerOnce marker when marker.Activation != CheckpointActivation.Touch => new
        {
            activation = marker.Activation.ToString(), target = marker.Checkpoint?.Point
        },
        // $04:DDB0. The cursor advances past the current write. Negative
        // Remaining is the initial delay, positive values include this tick.
        PaletteAnimation p when p.CameraEventSlotAddress is >= 0x1D18 and < 0x1E18 => new
        {
            start = 2 * p.StartFrame,
            cursor = 2 * (p.AnimationFrame + (p.Remaining > 0 ? 1 : 0)),
            timer = p.Remaining > 0 ? p.Remaining - 1 : -p.Remaining
        },
        PaletteAnimation { IsOstrichSand: true } p => new
        {
            dispatch = 0x32, program = 0x21, phase = p.Remaining > 0 ? 1 : 0,
            instruction = p.Remaining > 0 ? BaseEngine.X2PaletteStarts[0x21] + 3 * p.AnimationFrame : (int?)null,
            remaining = p.Remaining > 0 ? p.Remaining : (int?)null,
            visible = p.SandPhase == OstrichSandPhase.Visible
        },
        PaletteAnimation p => Palette(p, BaseEngine.X2PaletteStarts, x2: true),
        _ => null
    };
}
