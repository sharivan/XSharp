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
    }

    protected override void OnStartTouch(Entity entity)
    {
        (entity.contactTriggers ??= new()).Set(Index);
        bool first = OnStartTouchAll != null && touchingEntities.Count == 1;
        base.OnStartTouch(entity);
        if (first) OnStartTouchAll?.Invoke(this, entity);

        if (Enabled)
            OnStartTrigger(entity);
    }

    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);

        if (RepeatWhileTouching) TryTrigger(entity);
    }

    protected virtual bool RepeatWhileTouching => true;
    protected virtual bool Activate(Entity entity) => true;

    protected void TryTrigger(Entity entity)
    {
        if (Enabled && (MaxTriggers == 0 || Triggers < MaxTriggers) && Activate(entity))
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
        entity.contactTriggers?.Reset(Index);
        bool last = OnEndTouchAll != null && touchingEntities.Count == 0;
        base.OnEndTouch(entity);
        if (last) OnEndTouchAll?.Invoke(this, entity);

        if (Enabled)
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