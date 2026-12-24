using System.Collections.Generic;
﻿using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

public enum SplitterTriggerOrientation
{
    HORIZONTAL,
    VERTICAL
}

public enum SplitterTriggerDirection
{
    FORWARD,
    BACKWARD
}

public delegate void SplitterTriggerEvent(SplitterTrigger source, Entity activator, SplitterTriggerDirection direction);

[Entity("trigger_splitter")]
public class SplitterTrigger : BaseTrigger
{
    [Output]
    public event SplitterTriggerEvent SplitterTriggerEvent;

    [Output, XSharp.Serialization.NotSerializable]
    public event TriggerEvent OnForward;

    [Output, XSharp.Serialization.NotSerializable]
    public event TriggerEvent OnBackward;

    [Property]
    public SplitterTriggerOrientation Orientation
    {
        get; set;
    } = SplitterTriggerOrientation.VERTICAL;

    public static readonly Box DefaultBounds = new(-128, -112, 256, 224);

    public SplitterTrigger() : this(DefaultBounds) { }

    protected SplitterTrigger(Box localBounds)
    {
        Hitbox = localBounds;
        TouchingKind = TouchingKind.VECTOR;
    }

    protected virtual void OnSplitterTriggerEvent(Entity target, SplitterTriggerDirection side)
    {
        SplitterTriggerEvent?.Invoke(this, target, side);
        if (!IsCurrentCrossing(target, side)) return;
        if (side == SplitterTriggerDirection.FORWARD)
            OnForward?.Invoke(this, target);
        else
            OnBackward?.Invoke(this, target);
    }

    // LastOrigin may be overwritten by collision corrections between observations.
    // Native dynamic splitters retain their last observed side in local state $02.
    private readonly Dictionary<int, SplitterTriggerDirection> observedSides = [];

    /// <summary>Last side recorded for an activator during this spawn, before any further movement.</summary>
    public SplitterTriggerDirection? LastObservedSide(Entity entity) =>
        Alive && !Spawning && entity != null && observedSides.TryGetValue(entity.Index, out var side) ? side : null;

    // ClearContacts and EndTouch discard the observation. Even if a handler
    // immediately re-enables this line, the next entry needs its own baseline.
    protected bool IsCurrentCrossing(Entity target, SplitterTriggerDirection side) =>
        !MarkedToRemove && !target.MarkedToRemove && observedSides.TryGetValue(target.Index, out var current) &&
        current == side && IsCurrentTriggerPair(target) && Engine.EntityLayout(this) == Engine.EntityLayout(target);

    private SplitterTriggerDirection SideOf(Entity target)
    {
        var point = target.GetVector(TouchingVectorKind).RoundToFloor();
        bool backward = Orientation == SplitterTriggerOrientation.HORIZONTAL
            ? point.Y < PixelOrigin.Y : point.X < PixelOrigin.X;
        return backward ? SplitterTriggerDirection.BACKWARD : SplitterTriggerDirection.FORWARD;
    }

    protected override void OnSpawn()
    {
        observedSides.Clear();
        base.OnSpawn();
    }

    protected override void ClearContacts()
    {
        base.ClearContacts();
        observedSides.Clear();
    }

    protected virtual bool ObserveOutsideTouch(Entity entity) => false;

    protected override void OnStartTrigger(Entity entity)
    {
        if (!ObserveOutsideTouch(entity))
            observedSides[entity.Index] = SideOf(entity);
        base.OnStartTrigger(entity);
    }

    protected override void OnStopTrigger(Entity entity)
    {
        if (!ObserveOutsideTouch(entity))
            observedSides.Remove(entity.Index);
        base.OnStopTrigger(entity);
    }

    protected override void OnTrigger(Entity entity)
    {
        base.OnTrigger(entity);
        if (!ObserveOutsideTouch(entity) && !MarkedToRemove && !entity.MarkedToRemove &&
            observedSides.ContainsKey(entity.Index) && Engine.EntityLayout(this) == Engine.EntityLayout(entity))
            ObserveSide(entity);
    }

    internal void ForgetObservedSide(Entity entity) => observedSides.Remove(entity.Index);

    internal void RestoreObservedSide(Entity entity, SplitterTriggerDirection side) =>
        observedSides[entity.Index] = side;

    protected void ObserveSide(Entity entity)
    {
        var side = SideOf(entity);
        bool changed = observedSides.TryGetValue(entity.Index, out var previous) && previous != side;
        observedSides[entity.Index] = side;
        if (changed)
            OnSplitterTriggerEvent(entity, side);
    }
}
