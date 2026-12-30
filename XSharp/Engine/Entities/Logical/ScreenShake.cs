using System;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>SNES-style stepped presentation shake. Collision and HUD coordinates stay unchanged.</summary>
[Entity("env_shake")]
public sealed class ScreenShake : LogicalEntity, ICameraShakeSource, IX2LogicClockReceiver
{
    private SteppedShakeControl clock = new();
    private bool visiblePulse;
    // Keep the existing positional entity snapshot layout. Like imported
    // palette colors, the source phase travels in the saved property map.
    [NotStartupable]
    public int ImportedLogicPhase
    {
        get => GetConfigurationValue(nameof(ImportedLogicPhase), -1);
        private set
        {
            if (value != ImportedLogicPhase) SetConfigurationValue(nameof(ImportedLogicPhase), value);
        }
    }

    [Property] public byte Duration { get; set; } = 32;
    [Property] public byte DurationVariationMask { get; set; }
    [Property] public byte Period { get; set; } = 1;
    [Property] public Vector Amplitude { get; set; } = new(2, 0);
    [Property] public int RepeatInterval { get; set; }
    [Property] public int ClockOffset { get; set; }
    [Property] public FixedSingle MaximumPlayerX { get; set; } = FixedSingle.MAX_VALUE;
    [Property] public bool AffectBackground { get; set; } = true;
    [Property] public bool StartOnSpawn { get; set; }
    [Property] public bool UseSourceLogicClock { get; set; }
    public bool CameraShakeActive => Enabled && clock.Active;
    public Vector CameraShakeOffset => Enabled && visiblePulse ? Amplitude : Vector.NULL_VECTOR;
    public bool ShakeBackground => AffectBackground;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }
    [Input] public void StartShake()
    {
        if (!Enabled) return;
        if (Period == 0) throw new ArgumentOutOfRangeException(nameof(Period));
        int duration = Duration + (DurationVariationMask == 0 ? 0 : Random.NextValue() & DurationVariationMask);
        clock.Begin((byte)System.Math.Min(255, duration), 1, Period);
        // X3 $07:BA91 requests the pulse before $00:E348 consumes its
        // first count. An immediate output delivered after OnThink must
        // include that count before drawing, even on a retrigger.
        if (Engine?.CurrentGame == Content.OriginalGame.X3 && Engine.EntityOutputs.DeliveringImmediateFrameOutput)
            AdvancePulse();
    }
    internal void RestorePulse(byte remaining, byte untilToggle, bool alternate)
    {
        clock.Restore(remaining, 1, Period, untilToggle, alternate);
        visiblePulse = clock.Offset != 0;
    }

    [Input] public void StopShake() { clock = new(); visiblePulse = false; }
    protected override void OnSpawn()
    {
        StopShake();
        ImportedLogicPhase = -1;
        KillOnOffscreen = false;
        base.OnSpawn();
    }
    protected override void FireSpawnOutput()
    {
        // Apply the default after Enabled is resolved, before synchronous map callbacks.
        if (StartOnSpawn) StartShake();
        base.FireSpawnOutput();
    }
    // Standalone maps can have the stage controllers without an enemy
    // dispatcher. Resume the imported phase on the same gameplay clock.
    void IX2LogicClockReceiver.AlignLogicClock(byte counter)
    {
        if (UseSourceLogicClock && !Engine.IsInterfaceEntity(this))
            ImportedLogicPhase = unchecked((byte)(counter - SimulationFrame));
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.HoldX2Scenery(this))
            AdvanceCycle();
        // READY has already run the second stationary visit, including
        // $00:E104, before the queued player joins the entity loop. During
        // the door and defeat holds the camera still owns one pulse.
        else if (Engine.Player is not { Spawning: true })
            AdvancePulse();
    }

    internal void AdvanceCycle(bool teleport = false)
    {
        if (!Enabled) return;
        if (RepeatInterval > 0 && Engine.Player is { MarkedToRemove: false } player &&
            (player.Alive || teleport && player.Spawning) &&
            player.Origin.X < MaximumPlayerX && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player)))
        {
            int phase = ImportedLogicPhase;
            long tick = !UseSourceLogicClock ? SimulationFrame :
                phase < 0 || Engine.IsInterfaceEntity(this) ? ILogicClockSource.GetTick(this) :
                unchecked((byte)(SimulationFrame + phase));
            if ((tick + ClockOffset) % RepeatInterval == 0) StartShake();
        }
        // The stage actor requests first; the following camera pass consumes
        // the initial decrement/toggle in this same simulation update.
        AdvancePulse();
    }

    internal void AdvancePulse()
    {
        clock.Advance();
        visiblePulse = clock.Offset != 0;
    }
}
