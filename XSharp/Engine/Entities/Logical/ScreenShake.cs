using System;
using System.Linq;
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
    [Input] public void StopShake() { clock = new(); visiblePulse = false; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); clock = new(); visiblePulse = false; KillOnOffscreen = false; CheckTouchingEntities = false;
        if (StartOnSpawn) StartShake();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled) return;
        long tick = UseSourceLogicClock ? Engine.Entities.OfType<ILogicClockSource>()
            .Where(source => source is Entity { Alive: true, MarkedToRemove: false }).FirstOrDefault()?.LogicCounter ?? SimulationFrame : SimulationFrame;
        if (RepeatInterval > 0 && (tick + ClockOffset) % RepeatInterval == 0 &&
            Engine.Player is { Alive: true } player && player.Origin.X < MaximumPlayerX)
            StartShake();
        // The stage actor requests first; the following camera pass consumes
        // the initial decrement/toggle in this same simulation update.
        clock.Advance();
        visiblePulse = clock.Offset != 0;
    }
}
