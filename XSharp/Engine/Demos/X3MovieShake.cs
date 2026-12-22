using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

// The source camera stores two independent clocks. A movie can start after
// the source actor died, or with no corresponding placement in this level.
internal sealed class X3MovieShake : LogicalEntity, ICameraShakeSource
{
    private SteppedShakeControl horizontal = new();
    private SteppedShakeControl vertical = new();
    private long horizontalStart = -1, verticalStart = -1;
    // $00:DFC6 consumes $1E89 after actors have tested it. Run before
    // small effects can sample the displayed camera for this update.
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => int.MinValue;
    internal bool HorizontalActive => horizontal.Active;

    public bool CameraShakeActive => horizontal.Active || vertical.Active;
    public Vector CameraShakeOffset => new(horizontal.Offset, vertical.Offset);

    // $04:D577/$04:D599 overwrite just one clock. The camera consumes
    // its first tick on this update, independent of actor dispatch order.
    internal void StartImpact(bool horizontalAxis, byte duration)
    {
        var clock = horizontalAxis ? horizontal : vertical;
        clock.Begin(duration, 3, 1);
        clock.Advance();
        if (horizontalAxis) horizontalStart = Engine.FrameCounter;
        else verticalStart = Engine.FrameCounter;
    }

    internal void Restore(int axis, ReadOnlySpan<byte> ram)
    {
        var control = axis == 0 ? horizontal : vertical;
        control.Restore(ram[0x1E89 + axis], ram[0x1E92 + axis], ram[0x1E8E + axis],
            ram[0x1E90 + axis], (ram[0x1E94 + axis] & 128) != 0);
    }

    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnThink()
    {
        base.OnThink();
        AdvancePulse(skipStartedAxes: true);
    }

    internal void AdvancePulse(bool skipStartedAxes = false)
    {
        if (!skipStartedAxes || Engine.FrameCounter != horizontalStart) horizontal.Advance();
        if (!skipStartedAxes || Engine.FrameCounter != verticalStart) vertical.Advance();
        if (!horizontal.Active && !vertical.Active) Kill();
    }
}

public abstract partial class BaseEngine
{
    // A zero display offset can be the alternate phase of an active pulse.
    public bool X3HorizontalImpactActive => Entities.OfType<X3MovieShake>().Any(e =>
        (e.Alive || e.Spawning) && !e.MarkedToRemove && !IsInterfaceEntity(e) && e.HorizontalActive);

    public void BeginX3ImpactShake(bool horizontal) => BeginX3ImpactShake(horizontal, 32);

    public void BeginX3ImpactShake(bool horizontal, byte duration)
    {
        var shake = Entities.OfType<X3MovieShake>().FirstOrDefault(e =>
            (e.Alive || e.Spawning) && !e.MarkedToRemove && !IsInterfaceEntity(e));
        if (shake == null)
        {
            if (!Entities.TryCreate<X3MovieShake>(out var reference)) return;
            shake = reference.Target;
            shake.Spawn();
        }
        shake.StartImpact(horizontal, duration);
    }

    // $00:DFC6 runs $00:E317 and $00:E348 before saving scroll. Keep the
    // already shifted foreground position for display only, not collision.
    internal Vector RestoreX3CameraShake(ReadOnlySpan<byte> ram)
    {
        foreach (var old in Entities.OfType<X3MovieShake>().Where(e => !IsInterfaceEntity(e)).ToArray())
        {
            old.Kill();
            if (old.MarkedToRemove && removedEntities.Remove(old)) RemoveEntity(old, force: true);
        }
        var terrain = Entities.OfType<ScreenShake>().FirstOrDefault(e =>
            e.TargetName == "terrain_shake" && !e.MarkedToRemove && !IsInterfaceEntity(e));
        terrain?.StopShake();
        X3MovieShake residual = null;
        for (int axis = 0; axis < 2; axis++)
        {
            byte duration = ram[0x1E89 + axis], period = ram[0x1E8E + axis], countdown = ram[0x1E90 + axis];
            if ((ram[0x1E88] & (1 << axis)) == 0 || duration == 0 || period == 0 ||
                countdown == 0 || countdown > period) continue;
            // Reuse the exported receiver so that a second block restarts this
            // clock instead of adding a second vertical displacement.
            if (axis == 1 && terrain is { Enabled: true } && terrain.Period == period &&
                terrain.Amplitude == new Vector(0, ram[0x1E93]) && duration <= terrain.Duration)
            {
                EnsureImportedSpawn(terrain);
                terrain.RestorePulse(duration, countdown, (ram[0x1E95] & 128) != 0);
                continue;
            }
            if (residual == null)
            {
                if (!Entities.TryCreate<X3MovieShake>(out var reference)) break;
                residual = reference.Target;
                SpawnImportedActor(residual);
            }
            residual.Restore(axis, ram);
        }
        RefreshEntityCameraShake();
        return (terrain?.CameraShakeOffset ?? Vector.NULL_VECTOR) +
            (residual?.CameraShakeOffset ?? Vector.NULL_VECTOR);
    }
}
