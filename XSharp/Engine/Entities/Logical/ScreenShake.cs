using System;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>SNES-style stepped presentation shake. Collision and HUD coordinates stay unchanged.</summary>
[Entity("env_shake")]
public sealed class ScreenShake : LogicalEntity, ICameraShakeSource
{
    private SteppedShakeControl clock = new();
    private bool visiblePulse;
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
        KillOnOffscreen = false;
        base.OnSpawn();
    }
    protected override void FireSpawnOutput()
    {
        // Apply the default after Enabled is resolved, before synchronous map callbacks.
        if (StartOnSpawn) StartShake();
        base.FireSpawnOutput();
    }
    private long SourceTick()
    {
        var layout = Engine.EntityLayout(this);
        foreach (var candidate in Engine.Entities)
            if (candidate is ILogicClockSource clockSource && candidate.Alive && !candidate.MarkedToRemove &&
                ReferenceEquals(layout, Engine.EntityLayout(candidate)))
                return clockSource.LogicCounter;
        return SimulationFrame;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled) return;
        if (RepeatInterval > 0 && Engine.Player is { Alive: true, MarkedToRemove: false } player &&
            player.Origin.X < MaximumPlayerX && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player)))
        {
            long tick = UseSourceLogicClock ? SourceTick() : SimulationFrame;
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
