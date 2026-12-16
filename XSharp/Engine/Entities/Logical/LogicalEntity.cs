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

    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Enabled = true;
    }

    public void SetEnabled(bool value)
    {
        if (enabled == value)
            return;

        enabled = value;

        if (enabled)
            OnEnabled?.Invoke(this);
        else
            OnDisabled?.Invoke(this);
    }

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
