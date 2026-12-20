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

    [Output]
    public event TriggerEvent StopTriggerEvent;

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

    protected override void OnSpawn()
    {
        Triggers = 0;
        if (StartDisabled) Disable();
        base.OnSpawn();
    }

    // Disabled volumes do not see departures. Re-enabling starts a fresh contact.
    protected virtual void ClearContacts() => touchingEntities.Clear();

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);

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

    protected override void OnEndTouch(Entity entity)
    {
        base.OnEndTouch(entity);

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