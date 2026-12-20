using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalEntityEvent(LogicalEntity source);

public abstract class LogicalEntity : Entity, IEnableDisable
{
    private bool enabled = true;

    [Output] public event LogicalEntityEvent OnEnabled;
    [Output] public event LogicalEntityEvent OnDisabled;

    [Property]
    public bool Enabled
    {
        get => enabled;
        set => SetEnabled(value);
    }

    protected LogicalEntity()
    {
    }

    protected override bool ContactsEnabledByDefault => false;

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected virtual bool StartsEnabled => true;

    protected override bool RestorePropertyOnSpawn(string name) =>
        name != nameof(Enabled) && base.RestorePropertyOnSpawn(name);

    protected override void OnSpawn()
    {
        // Establish initial state silently. Only runtime changes emit OnEnabled/OnDisabled.
        enabled = StartsEnabled && GetConfigurationValue(nameof(Enabled), true);
        base.OnSpawn();
    }

    protected override void OnDeath()
    {
        (Engine.EntityLayout(this)?.Outputs ?? Engine.LevelOutputs).CancelControllerInputs(this);
        base.OnDeath();
    }

    public void SetEnabled(bool value)
    {
        if (enabled == value)
            return;

        enabled = value;

        if (enabled)
        {
            OnEnabling();
            OnEnabled?.Invoke(this);
        }
        else
            OnDisabled?.Invoke(this);
    }

    // Complete the transition before synchronous OnEnabled listeners inspect or change it.
    protected virtual void OnEnabling() { }

    [Input]
    public virtual void Enable()
    {
        SetEnabled(true);
    }

    [Input]
    public void Disable()
    {
        SetEnabled(false);
    }

    [Input]
    public virtual void Toggle()
    {
        SetEnabled(!enabled);
    }
}
