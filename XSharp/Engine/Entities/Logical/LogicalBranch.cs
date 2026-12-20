using System.Linq;
using XSharp.Engine.IO;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalBranchEvent(LogicalBranch source);

[Entity("logic_branch")]
public class LogicalBranch : LogicalEntity
{
    private bool value = false;

    [Output]
    public event LogicalBranchEvent OnTrue;

    [Output]
    public event LogicalBranchEvent OnFalse;

    [Property]
    public bool Value
    {
        get => value;
        set => SetValue(value);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // A disabled input rejects changes, but must retain the map's configured value.
        value = GetConfigurationValue(nameof(Value), value);
    }

    [Input]
    public ThreeStateResult SetValue(bool value)
    {
        if (!Enabled)
            return ThreeStateResult.UNDEFINED;

        if (this.value != value)
        {
            this.value = value;
            NotifyListeners("_OnLogicBranchChanged");
        }
        return value ? ThreeStateResult.TRUE : ThreeStateResult.FALSE;
    }

    [Input]
    public ThreeStateResult SetValueTest(bool value)
    {
        if (!Enabled)
            return ThreeStateResult.UNDEFINED;

        SetValue(value);
        return Test();
    }

    [Input]
    public ThreeStateResult ToggleValue()
    {
        if (!Enabled)
            return ThreeStateResult.UNDEFINED;

        return SetValue(!value);
    }

    [Input]
    public ThreeStateResult ToggleTest()
    {
        if (!Enabled)
            return ThreeStateResult.UNDEFINED;

        ToggleValue();
        return Test();
    }

    [Input]
    public ThreeStateResult Test()
    {
        if (!Enabled)
            return ThreeStateResult.UNDEFINED;

        if (value)
            OnTrue?.Invoke(this);
        else
            OnFalse?.Invoke(this);

        return value ? ThreeStateResult.TRUE : ThreeStateResult.FALSE;
    }

    // Source's Toggle input changes the boolean, not the enable state.
    [Input]
    public override void Toggle() => ToggleValue();

    private void NotifyListeners(string input)
    {
        // Resolve typed references on changes only. No CLR subscriptions or
        // per-frame polling need rebuilding after an entity/I/O state restore.
        if (!Alive || Spawning) return;
        var io = Engine.EntityOutputs;
        foreach (var listener in Engine.Entities.OfType<LogicalBranchListener>().Where(listener =>
            io.Selector.CanTarget(listener) && (listener.Alive || listener.Spawning) &&
            ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(listener)) && listener.Observes(this)).ToArray())
            io.EnqueueInput("!self", input, EntityIOValue.Void, 0, new(listener, this, this));
    }

    protected override void OnDeath()
    {
        NotifyListeners("_OnLogicBranchRemoved");
        base.OnDeath();
    }
}
