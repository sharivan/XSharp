using System;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

public delegate void TriggerEvent(BaseTrigger source, Entity activator);

public abstract class BaseTrigger : Entity, IEnableDisable
{
    private Box hitbox = Box.EMPTY_BOX;

    [Output]
    public event TriggerEvent StartTriggerEvent;

    [Output]
    public event TriggerEvent TriggerEvent;

    // Keep TriggerEvent available to existing projects and CLR subscribers.
    [Output("OnTrigger"), XSharp.Serialization.NotSerializable]
    public event TriggerEvent Activated
    {
        add => TriggerEvent += value;
        remove => TriggerEvent -= value;
    }

    [Output]
    public event TriggerEvent StopTriggerEvent;

    [Output, XSharp.Serialization.NotSerializable]
    public event TriggerEvent OnStartTouchAll;

    [Output, XSharp.Serialization.NotSerializable]
    public event TriggerEvent OnEndTouchAll;

    [Output("OnTouching"), XSharp.Serialization.NotSerializable]
    public event TriggerEvent Occupied;

    [Output("OnNotTouching"), XSharp.Serialization.NotSerializable]
    public event TriggerEvent Vacant;

    // TouchTest queries the current contact list. Unlike a crossing, the trigger
    // itself is both the caller and the activator of the response.
    [Input]
    public void TouchTest()
    {
        if (!Enabled) return;
        if (touchingEntities.Count == 0) Vacant?.Invoke(this, this);
        else Occupied?.Invoke(this, this);
    }

    [Property]
    new public Box Hitbox
    {
        get => base.Hitbox;
        set => base.Hitbox = value;
    }

    [Property]
    public bool Enabled
    {
        get => CheckTouchingEntities;
        set
        {
            if (value == CheckTouchingEntities) return;
            CheckTouchingEntities = value;
            if (!value) ClearContacts();
        }
    }

    [Property]
    public bool StartDisabled
    {
        get => GetConfigurationValue(nameof(StartDisabled), false);
        set => SetConfigurationValue(nameof(StartDisabled), value);
    }

    [Input] public void Enable() => Enabled = true;
    [Input] public void Disable() => Enabled = false;
    [Input] public virtual void Toggle() => Enabled = !Enabled;

    // The contact bitmap includes both physical and input-generated occupants.
    // Save only the distinction in the existing optional configuration dictionary.
    [XSharp.Serialization.NotSerializable] private bool hasSimulatedContacts;
    [XSharp.Serialization.NotSerializable] private bool endingContacts;

    [NotStartupable]
    public int[] SimulatedContacts
    {
        get => GetConfigurationValue<int[]>(nameof(SimulatedContacts), []);
        private set
        {
            SetConfigurationValue(nameof(SimulatedContacts), value);
            hasSimulatedContacts = value.Length != 0;
        }
    }

    protected virtual bool AcceptsSimulatedContact(Entity actor) => actor is Player;

    [Input]
    public void StartTouch(EntityIOContext context)
    {
        // Source uses the caller, not the original activator of a chain.
        if (!Enabled || endingContacts || context.Caller is not { Alive: true, MarkedToRemove: false } actor ||
            actor == this || actor.releasingTriggerContacts || actor is Sprite { IsWorldGeometry: true } ||
            actor.Index < 0 || actor.Index >= Engine.Entities.Items.Count || Engine.Entities[actor.Index] != actor ||
            Engine.EntityLayout(actor) != Engine.EntityLayout(this) || !AcceptsSimulatedContact(actor))
            return;

        bool added = !touchingEntities.Contains(actor);
        if (added)
        {
            SimulatedContacts = [.. SimulatedContacts, actor.Index];
            touchingEntities.Add(actor);
        }
        ReportEntry(actor, added);
    }

    [Input]
    public void EndTouch(EntityIOContext context)
    {
        if (context.Caller is { Index: >= 0 } actor && actor.Index < Engine.Entities.Items.Count &&
            Engine.Entities[actor.Index] == actor)
            EndContactWith(actor);
    }

    internal bool IsSimulatedContact(Entity actor) => hasSimulatedContacts && Array.IndexOf(SimulatedContacts, actor.Index) >= 0;

    private void ForgetSimulatedContact(Entity actor) =>
        SimulatedContacts = Array.FindAll(SimulatedContacts, index => index != actor.Index);

    [Input]
    public void DisableAndEndTouch() => EndAllContacts(disable: true);

    internal void EndLayoutContacts() => EndAllContacts(disable: false);

    private void EndAllContacts(bool disable)
    {
        if (endingContacts) return;
        endingContacts = true;
        try
        {
            // An exit callback may remove others or disable this trigger.
            // Walk the remaining slots without admitting new simulated entries.
            for (int i = touchingEntities.TryGetFirstIndexNotNull(); i >= 0; i = touchingEntities.TryGetNextIndexNotNull(i + 1))
                if (touchingEntities[i] is { } actor)
                    EndContactWith(actor);
            if (disable) Disable();
            else ClearContacts(); // Also reset out-of-volume observations such as splitter sides.
        }
        finally { endingContacts = false; }
    }

    public uint Triggers
    {
        get;
        protected set;
    }

    public bool Once => MaxTriggers == 1;

    public uint MaxTriggers
    {
        get;
        protected set;
    } = 0;

    protected override bool RestorePropertyOnSpawn(string name) =>
        name != nameof(Enabled) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        Triggers = 0;
        if (StartDisabled || !GetConfigurationValue(nameof(Enabled), true)) Disable();
        base.OnSpawn();
    }

    // Disabled volumes do not see departures. Re-enabling starts a fresh contact.
    protected virtual void ClearContacts()
    {
        if (hasSimulatedContacts) SimulatedContacts = [];
        if (touchingEntities.Count == 0) return;
        foreach (var actor in touchingEntities)
            actor.contactTriggers?.Reset(Index);
        touchingEntities.Clear();
    }

    protected override void OnCleanup()
    {
        ClearContacts();
        base.OnCleanup();
    }

    internal void RestoreContactIndex(EntityFactory factory)
    {
        for (int i = touchingEntities.TryGetFirstIndexNotNull(); i >= 0; i = touchingEntities.TryGetNextIndexNotNull(i + 1))
        {
            if (i < factory.Items.Count && factory[i] is { } actor)
                (actor.contactTriggers ??= new()).Set(Index);
            else
                touchingEntities.Remove(i); // An older snapshot can retain an already freed slot.
        }
        if (SimulatedContacts is { Length: > 0 } simulated)
            SimulatedContacts = Array.FindAll(simulated, index => index >= 0 && index < factory.Items.Count &&
                factory[index] is { } actor && touchingEntities.Contains(actor));
    }

    protected override void OnStartTouch(Entity entity)
    {
        // Physical contact takes over an existing simulated entry without a
        // second OnStartTouch. Run the physical action for the first time.
        if (IsSimulatedContact(entity))
            ForgetSimulatedContact(entity);
        else
            ReportEntry(entity, true);
        if (CanContinueTrigger(entity, requireContact: true))
            OnStartTrigger(entity);
    }

    // Synchronous touch handlers can empty and refill the volume, even with
    // the same actor. Only the current occupancy may report first/last.
    [XSharp.Serialization.NotSerializable]
    private uint occupancyGeneration;

    private void ReportEntry(Entity entity, bool added)
    {
        if (added)
            (entity.contactTriggers ??= new()).Set(Index);
        bool first = added && touchingEntities.Count == 1;
        if (first) occupancyGeneration++;
        uint generation = occupancyGeneration;
        base.OnStartTouch(entity);
        if (first && generation == occupancyGeneration && Enabled && !MarkedToRemove && !entity.MarkedToRemove &&
            IsCurrentTriggerPair(entity) && touchingEntities.Contains(entity))
            OnStartTouchAll?.Invoke(this, entity);
    }

    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);

        if (RepeatWhileTouching && CanContinueTrigger(entity, requireContact: true)) TryTrigger(entity);
    }

    // A callback can reload the map or restore a snapshot. The same slot
    // indices and contact flags can then refer to entirely new instances.
    protected bool IsCurrentTriggerPair(Entity actor) => Factory.IsCurrent(this) && Factory.IsCurrent(actor);

    // A synchronous callback may end the contact and immediately enable the
    // volume again. A new simulated entry cannot resume a physical action.
    protected bool CanContinueTrigger(Entity actor, bool requireContact) =>
        Enabled && !MarkedToRemove && !actor.MarkedToRemove && IsCurrentTriggerPair(actor) &&
        (!requireContact || IsTouching(actor) && !IsSimulatedContact(actor));

    protected bool CanAffectGameplay(Entity actor) =>
        !Engine.IsInterfaceEntity(this) && !Engine.IsInterfaceEntity(actor);

    protected Player GameplayPlayer => Engine.Player is { Alive: true, MarkedToRemove: false } player &&
        !Engine.IsInterfaceEntity(player) ? player : null;

    protected virtual bool RepeatWhileTouching => true;
    protected virtual bool Activate(Entity entity) => true;

    protected void TryTrigger(Entity entity)
    {
        if (Enabled && !MarkedToRemove && !entity.MarkedToRemove &&
            (MaxTriggers == 0 || Triggers < MaxTriggers) && Activate(entity))
        {
            Triggers++;
            OnTrigger(entity);
        }
    }

    internal void EndContactWith(Entity entity)
    {
        if (touchingEntities.Contains(entity) && touchingEntities.Remove(entity))
            OnEndTouch(entity);
    }

    protected override void OnEndTouch(Entity entity)
    {
        bool simulated = IsSimulatedContact(entity);
        if (simulated)
            ForgetSimulatedContact(entity);
        entity.contactTriggers?.Reset(Index);
        bool last = OnEndTouchAll != null && touchingEntities.Count == 0;
        uint generation = occupancyGeneration;
        base.OnEndTouch(entity);
        if (last && generation == occupancyGeneration && touchingEntities.Count == 0)
            OnEndTouchAll?.Invoke(this, entity);
        if (Enabled && !simulated)
            OnStopTrigger(entity);
    }

    protected virtual void OnStartTrigger(Entity entity)
    {
        StartTriggerEvent?.Invoke(this, entity);
    }

    protected virtual void OnTrigger(Entity entity)
    {
        TriggerEvent?.Invoke(this, entity);
    }

    protected virtual void OnStopTrigger(Entity entity)
    {
        StopTriggerEvent?.Invoke(this, entity);
    }

    protected override Box GetHitbox()
    {
        return hitbox;
    }

    protected override void SetHitbox(Box hitbox)
    {
        this.hitbox = hitbox;
    }
}