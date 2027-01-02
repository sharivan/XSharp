using System;
using System.Linq;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A precached CGRAM sequence with explicit spatial activation; no ROM access during play.</summary>
[Entity("env_palette_animation")]
public sealed partial class PaletteAnimation : LogicalEntity
{
    private PaletteAnimationData data;
    private PaletteSequenceControl clock = new();
    // The existing placement dictionary preserves the positional save format.
    [NotStartupable]
    public ushort[] ImportedColors
    {
        get => GetConfigurationValue<ushort[]>(nameof(ImportedColors), null);
        private set
        {
            if (value != null || ImportedColors != null) SetConfigurationValue(nameof(ImportedColors), value);
        }
    }
    [XSharp.Serialization.NotSerializable] private Palette lastForeground, lastBackground;
    [XSharp.Serialization.NotSerializable] private int foregroundRevision, backgroundRevision;
    [Property] public string Program { get; set; }
    [Property] public string RequiredWeapon
    {
        get => GetConfigurationValue(nameof(RequiredWeapon), string.Empty);
        set => SetConfigurationValue(nameof(RequiredWeapon), value);
    }
    [Property] public string ExcludedWeapon
    {
        get => GetConfigurationValue(nameof(ExcludedWeapon), string.Empty);
        set => SetConfigurationValue(nameof(ExcludedWeapon), value);
    }
    [Property] public string AlternateProgram
    {
        get => GetConfigurationValue(nameof(AlternateProgram), string.Empty);
        set => SetConfigurationValue(nameof(AlternateProgram), value);
    }
    [Property] public string AlternateWeapon
    {
        get => GetConfigurationValue(nameof(AlternateWeapon), string.Empty);
        set => SetConfigurationValue(nameof(AlternateWeapon), value);
    }
    [Property] public Box ActivationBounds { get; set; } = new(0, 0, 32767, 32767);
    /// <summary>Optional lifetime region, independent of the animation's active region. Empty keeps the controller alive.</summary>
    [Property] public Box PresenceBounds
    {
        get => GetConfigurationValue(nameof(PresenceBounds), Box.EMPTY_BOX);
        set => SetConfigurationValue(nameof(PresenceBounds), value);
    }
    [Property] public bool GateByCamera { get; set; }
    [Property] public bool HorizontalOnly
    {
        get => GetConfigurationValue(nameof(HorizontalOnly), false);
        set => SetConfigurationValue(nameof(HorizontalOnly), value);
    }
    [Property] public int InitialDelay
    {
        get => GetConfigurationValue(nameof(InitialDelay), 0);
        set => SetConfigurationValue(nameof(InitialDelay), value);
    }
    /// <summary>Positive values advance a single pass every N pixels to the right of the origin.</summary>
    [Property] public int HorizontalStep
    {
        get => GetConfigurationValue(nameof(HorizontalStep), 0);
        set => SetConfigurationValue(nameof(HorizontalStep), value);
    }
    [Property] public int StartFrame
    {
        get => GetConfigurationValue(nameof(StartFrame), 0);
        set => SetConfigurationValue(nameof(StartFrame), value);
    }
    [Property] public bool InitializeImmediately { get; set; }
    [Property] public bool AdvanceOnInitialization
    {
        get => GetConfigurationValue(nameof(AdvanceOnInitialization), false);
        set => SetConfigurationValue(nameof(AdvanceOnInitialization), value);
    }
    [Property] public bool RequireLivingPlayer
    {
        get => GetConfigurationValue(nameof(RequireLivingPlayer), true);
        set => SetConfigurationValue(nameof(RequireLivingPlayer), value);
    }
    [Property] public bool RetireBeforeLeftBoundary { get; set; }
    [Property] public bool AffectForeground { get; set; } = true;
    [Property] public bool AffectBackground { get; set; } = true;
    [Property] public bool StartEnabled { get; set; } = true;
    /// <summary>Reserve a stage controller instead of a small effect in the bounded X1 or X2 profile.</summary>
    [Property]
    public bool UseControllerSlot
    {
        // Older packages identify the timed scenery program by its delayed
        // single pass. An explicit choice also allows custom looping controllers.
        get => GetConfigurationValue(nameof(UseControllerSlot),
            InitialDelay > 0 && data is { LoopFrame: -1 } && Engine?.CurrentGame == Content.OriginalGame.X2);
        set => SetConfigurationValue(nameof(UseControllerSlot), value);
    }
    [NotStartupable]
    public bool DeferCameraAdmission
    {
        get => GetConfigurationValue(nameof(DeferCameraAdmission), false);
        internal set => SetConfigurationValue(nameof(DeferCameraAdmission), value);
    }
    public int AnimationFrame => clock.Frame;
    public int Remaining => clock.Remaining;
    internal int CurrentColorCount => data != null && (uint)clock.Frame < data.Frames.Length
        ? data.Frames[clock.Frame].Colors.Length : 0;
    protected override bool AutomaticallyRetireOffscreen => false;

    // X2 type 1 $33 shares the $1818 pass with dash and enemy effects.
    // A newly admitted copy still occupies its slot while the player runs.
    private bool UsesX2SmallSlot => CameraEventSlotAddress is >= 0x1818 and < 0x1D18 &&
        Engine.CurrentGame == Content.OriginalGame.X2 && SpawnOnCameraColumn &&
        !InitializeImmediately && InitialDelay == 0 && HorizontalStep == 0;
    [NotStartupable]
    public bool DynamicX2Small
    {
        get => GetConfigurationValue(nameof(DynamicX2Small), false);
        private set => SetConfigurationValue(nameof(DynamicX2Small), value);
    }

    // $00:CF2F traverses the bank once. A magnetic field can create a
    // palette actor in a lower slot whose initialization must wait until
    // the next pass. The first color write follows initialization.
    internal void ScheduleX2SmallPalette(int ownerAddress)
    {
        DynamicX2Small = true;
        if (CameraEventSlotAddress < ownerAddress)
        {
            UseControllerSlot = false;
            InitialDelay = 1;
        }
    }

    public override bool InitializeInCurrentUpdate =>
        DynamicX2Small && InitialDelay == 0 || IsOstrichSand || base.InitializeInCurrentUpdate;
    public override bool UpdateAfterCamera => DynamicX2Small || UsesX2SmallSlot || IsOstrichSand;
    public override int ControllerPriority => UpdateAfterCamera
        ? CameraEventSlotAddress == 0 ? 200 : 200 + (CameraEventSlotAddress - 0x1818) / 32
        : base.ControllerPriority;
    [Precache] internal static void Precache() { }

    // $00:DA97 creates an effect in the actor pass. Its first small
    // visit arms it immediately. Only the next visit tests the gate.
    public static void LaunchX2SmallProgram(string program, PaletteAnimationData definition, Vector origin, Box bounds)
    {
        if (Engine.CurrentGame != Content.OriginalGame.X2 ||
            !SnesObjectPoolController.TryGetEffectPool(Engine, 0x1818, 32, 40, out var pool) ||
            !Engine.Entities.TryCreate<PaletteAnimation>(out var created)) return;

        var actor = created.Target;
        actor.DynamicX2Small = true;
        actor.Program = program;
        actor.Prepare(definition);
        actor.ActivationBounds = bounds;
        actor.Origin = origin;
        if (pool != null)
        {
            var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!slots.TryReserveUntilDeath(actor, out var slot))
                throw new InvalidOperationException("The checked X2 palette slot became unavailable.");
            actor.CameraEventSlotAddress = slot.Address;
            actor.Origin = slot.ApplyFractions(origin);
        }
        actor.Spawn();
    }

    internal void Prepare(PaletteAnimationData definition)
    {
        definition.Validate();
        definition.ValidateStart(StartFrame, InitialDelay, HorizontalStep);
        data = definition;
    }
    [Input]
    public void Reset() => ResetDelay(InitialDelay);

    internal void ResetDelay(int remaining)
    {
        ImportedColors = null;
        if (HorizontalStep > 0) clock.ResetHorizontal(StartFrame);
        else clock.Reset(StartFrame, remaining);
        lastForeground = lastBackground = null;
    }
    protected override bool StartsEnabled => GetConfigurationValue(nameof(StartEnabled), StartEnabled);

    protected override bool RestorePropertyOnSpawn(string name) =>
        (name != nameof(Origin) || CameraEventSlotAddress is < 0x1818 or >= 0x1D18)
        && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (IsOstrichSand && Engine.UseOriginalObjectSlots && CameraEventSlotAddress == 0)
        {
            var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!slots.Pool.TryGetOwnedSlot(Index, out var slot) && !slots.TryReserveUntilDeath(this, out slot))
            {
                RetireForProximity();
                return;
            }
            CameraEventSlotAddress = slot.Address;
            Origin = slot.ApplyFractions(ProximitySpawnOrigin);
        }
        if (!string.IsNullOrWhiteSpace(AlternateProgram))
        {
            bool acquired = Engine.HasStageWeapon(AlternateWeapon);
            data = Engine.LevelPalettePrograms[acquired ? AlternateProgram : Program];
        }
        KillOnOffscreen = false;
        Reset();
        // X2 $01:F1C6 and X3 $02:FE77 both return after initialization.
        // Only the next dispatch tests the gate and writes the first colors.
        if (SpawnOnCameraColumn && (Engine.CurrentGame == Content.OriginalGame.X2 || DeferCameraAdmission) &&
            !InitializeImmediately && InitialDelay == 0 && HorizontalStep == 0)
            clock.Reset(StartFrame, 1);
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if ((!string.IsNullOrWhiteSpace(RequiredWeapon) && !Engine.HasStageWeapon(RequiredWeapon)) ||
            (!string.IsNullOrWhiteSpace(ExcludedWeapon) && Engine.HasStageWeapon(ExcludedWeapon)))
        {
            // $02:D902 consumes this placement until the next level load.
            Respawnable = false;
            Kill();
            return;
        }
        if (!IsOstrichSand && !UsesX2SmallSlot && HasDuplicate(false))
            Kill();
    }

    /// <summary>Retire matching small effects without changing the last colors they published.</summary>
    public static void StopSmallProgram(Entity receiver, string program)
    {
        if (string.IsNullOrEmpty(program)) return;
        foreach (var effect in Engine.Entities.OfType<PaletteAnimation>())
            if (effect.Alive && !effect.MarkedToRemove && !effect.UseControllerSlot && effect.Program == program &&
                ReferenceEquals(Engine.EntityLayout(receiver), Engine.EntityLayout(effect)))
            {
                effect.Respawnable = false;
                effect.Kill();
            }
    }

    private bool HasDuplicate(bool smallSlotOnly) => Engine.Entities.OfType<PaletteAnimation>().Any(e =>
        e != this && e.Alive && !e.MarkedToRemove && e.Program == Program &&
        (!smallSlotOnly || e.CameraEventSlotAddress is >= 0x1818 and < 0x1D18) &&
        ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(e)));

    protected override void OnThink()
    {
        base.OnThink();
        // $01:F1C6 scans occupied peers in slot order, even if the other
        // program has yet to initialize. A restored active clock skips setup.
        if (UsesX2SmallSlot && FrameCounter == 0 && clock.Remaining == -1 && HasDuplicate(true))
        {
            Kill();
            return;
        }
        AdvanceSequence();
    }

    // X3 $00:CD7C temporarily borrows a gameplay effect record. The
    // selector in +$0B describes a menu part while +$01 is latched.
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x3PauseSelector;
    [XSharp.Serialization.NamedSnapshotOnly] private Vector x3StageOrigin;
    internal byte? X3PauseSelector => x3PauseSelector;

    internal void HoldX3PauseRecord(byte selector, Vector origin)
    {
        if (!x3PauseSelector.HasValue) x3StageOrigin = Origin;
        x3PauseSelector = selector;
        Origin = origin;
    }

    internal void ReleaseX3PauseRecord()
    {
        if (!x3PauseSelector.HasValue) return;
        Origin = x3StageOrigin;
        x3StageOrigin = default;
        x3PauseSelector = null;
    }

    internal void AdvanceSequence()
    {
        if (!Enabled || data == null || MarkedToRemove || x3PauseSelector.HasValue) return;
        // X3 $33 checks $1F5F bit 7 before testing the bounds or
        // decrementing the clock. A restore can replace colors while held.
        if (DeferCameraAdmission && Engine.Boss is { Alive: true, MarkedToRemove: false, PausesX3PaletteCycles: true })
            return;
        if (IsOstrichSand)
        {
            AdvanceOstrichSand();
            return;
        }
        int step = HorizontalStep;
        if (step > 0)
        {
            var target = Engine.Player;
            if (!GateByCamera && target == null || RequireLivingPlayer && (target is not { Alive: true } || target.Health <= 0))
                return;
            var x = GateByCamera ? Engine.Camera.LeftTop.X : target.Origin.X;
            bool wrote = clock.AdvanceHorizontal(data, StartFrame, step, x.Floor() - Origin.X.Floor(), out bool finished);
            if (wrote) ImportedColors = null;
            if (clock.Started) ApplyFrame(wrote);
            if (finished) Kill();
            return;
        }
        if (clock.Remaining == -1 && InitialDelay == 0)
        {
            clock.Reset(StartFrame, 0);
            return;
        }
        var player = Engine.Player;
        // The original $33 gate sees a living checkpoint record before X's
        // first dispatch. Sandbox creates X early but positions him at teleport.
        bool waitingForSpawn = SpawnOnCameraColumn && !UseControllerSlot &&
            player is { Alive: false, Dead: false } && Engine.ReadyHUD is { Alive: true, AllowsCheckpointPaletteUpdate: true };
        bool lifeGate = !RequireLivingPlayer || waitingForSpawn || player is { Alive: true } && player.Health > 0;
        var point = GateByCamera ? Engine.Camera.LeftTop :
            waitingForSpawn ? Engine.PlayerSpawnOrigin : player?.Origin ?? Vector.NULL_VECTOR;
        if (HorizontalOnly && clock.Started && !lifeGate)
            return;
        var retirementLeft = PresenceBounds != Box.EMPTY_BOX ? PresenceBounds.Left : ActivationBounds.Left;
        if (clock.Started && RetireBeforeLeftBoundary && point.X < retirementLeft) { RetireForProximity(); return; }
        bool inside = point.X >= ActivationBounds.Left && point.X < ActivationBounds.Right &&
            (GateByCamera || HorizontalOnly || point.Y >= ActivationBounds.Top && point.Y < ActivationBounds.Bottom);
        bool running = inside && lifeGate;
        bool initializing = !clock.Started;
        bool changed = clock.Advance(data, initializing && InitializeImmediately || running);
        if (initializing && clock.Started && AdvanceOnInitialization && running)
            changed |= clock.Advance(data, true);
        if (!clock.Started) return;
        if (PresenceBounds != Box.EMPTY_BOX && !PresenceBounds.Contains(point))
        {
            if (RetireBeforeLeftBoundary && point.X < retirementLeft) RetireForProximity();
            else Kill();
            return;
        }
        if (changed) ImportedColors = null;
        // LevelEntityLoader marks native X3 effect $33 placements with DeferCameraAdmission.
        // $02:FEE1 returns while the gate is closed. A resource change can still
        // replace either palette. Remember the new binding without painting the
        // paused frame over it, including on re-entry before the next timer expiry.
        ApplyFrame(changed, bindOnly: !changed && !running && DeferCameraAdmission);
    }

    internal bool MatchesClock(int frame, int remaining, int destination, int count) =>
        data != null && (uint)frame < data.Frames.Length && remaining > 0 && remaining <= data.Frames[frame].Duration &&
        data.FirstColor * 2 == destination && data.Frames[frame].Colors.Length == count;

    internal void RestoreClock(int frame, int remaining, bool pending, ReadOnlySpan<byte> colors = default)
    {
        if (remaining == 0)
        {
            Reset();
            // A newly allocated controller consumes its first dispatch
            // entering the spatial gate, before testing the player.
            if (pending) clock.Reset(StartFrame, 1);
            return;
        }
        clock.Restore(data, frame, remaining);
        ImportedColors = null;
        if (!colors.IsEmpty)
        {
            // Keep the actual shared colors until this program writes again.
            // Never mutate a prepared sequence shared with another placement.
            var current = new ushort[data.Frames[frame].Colors.Length];
            for (int i = 0; i < current.Length; i++)
                current[i] = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(colors[(i * 2)..]);
            if (!current.AsSpan().SequenceEqual(data.Frames[frame].Colors))
                ImportedColors = current;
        }
        ApplyFrame(true);
    }

    internal void RestoreFirstFrame()
    {
        if (data == null) return;
        ImportedColors = null;
        clock.Reset(0, 0);
        ApplyFrame(true);
    }

    internal bool IsPaletteCurrent(Palette palette, bool background) => background
        ? lastBackground == palette && backgroundRevision == palette.LevelColorRevision
        : lastForeground == palette && foregroundRevision == palette.LevelColorRevision;

    internal void BindRestoredPalette(Palette palette, bool background)
    {
        if (background || Engine.ForegroundPalette == Engine.BackgroundPalette || Engine.EntityLayout(this) != null)
        {
            lastBackground = palette;
            backgroundRevision = palette.LevelColorRevision;
        }
        if (!background)
        {
            lastForeground = palette;
            foregroundRevision = palette.LevelColorRevision;
        }
    }

    private void ApplyFrame(bool changed, bool bindOnly = false)
    {
        var foreground = Engine.ForegroundPalette;
        var background = Engine.BackgroundPalette;
        if (Engine.EntityLayout(this) is { } layout)
            foreground = background = layout.AnimationPalette;
        if (!bindOnly && AffectForeground && (changed || foreground != lastForeground || foregroundRevision != foreground?.LevelColorRevision))
            Apply(foreground);
        if (!bindOnly && AffectBackground && (!AffectForeground || background != foreground) &&
            (changed || background != lastBackground || backgroundRevision != background?.LevelColorRevision))
            Apply(background);
        lastForeground = foreground;
        lastBackground = background;
        foregroundRevision = foreground?.LevelColorRevision ?? 0;
        backgroundRevision = background?.LevelColorRevision ?? 0;
    }
    private void Apply(Palette palette)
    {
        if (palette == null) return;
        var raw = ImportedColors ?? data.Frames[clock.Frame].Colors;
        // Preserve every transparent tile-bank entry. CGRAM itself has no alpha.
        Span<Color> colors = stackalloc Color[raw.Length];
        for (int i = 0; i < raw.Length; i++)
            colors[i] = new((byte)((raw[i] & 31) << 3), (byte)((raw[i] >> 5 & 31) << 3),
                (byte)((raw[i] >> 10 & 31) << 3), (byte)(((data.FirstColor + i) & 15) == 0 ? 0 : 255));
        palette.SetColors(data.FirstColor, colors);
    }
}
