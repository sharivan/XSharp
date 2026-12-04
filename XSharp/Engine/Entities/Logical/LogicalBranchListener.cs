using System.Collections.Generic;
using System.Linq;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalBranchListenerEvent(LogicalBranchListener source);

[Entity("logic_branch_listener")]
public class LogicalBranchListener : LogicalEntity
{
    [Output]
    public event LogicalBranchListenerEvent OnAllTrue;

    [Output]
    public event LogicalBranchListenerEvent OnAllFalse;

    [Output]
    public event LogicalBranchListenerEvent OnMixed;

    [Property]
    public LogicalBranch Branch01
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch02
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch03
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch04
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch05
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch06
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch07
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch08
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch09
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch10
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch11
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch12
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch13
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch14
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch15
    {
        get;
        set;
    }

    [Property]
    public LogicalBranch Branch16
    {
        get;
        set;
    }

    public LogicalBranchListener()
    {
    }

    private LogicalBranch GetBranch(int index)
    {
        return index switch
        {
            1 => Branch01,
            2 => Branch02,
            3 => Branch03,
            4 => Branch04,
            5 => Branch05,
            6 => Branch06,
            7 => Branch07,
            8 => Branch08,
            9 => Branch09,
            10 => Branch10,
            11 => Branch11,
            12 => Branch12,
            13 => Branch13,
            14 => Branch14,
            15 => Branch15,
            16 => Branch16,
            _ => null,
        };
    }

    private int lastState;

    private IEnumerable<LogicalBranch> Branches => Enumerable.Range(1, 16)
        .Select(GetBranch).Where(branch => branch != null && Engine.EntityOutputs.Selector.CanTarget(branch))
        .Distinct();

    internal bool Observes(LogicalBranch branch) => Enumerable.Range(1, 16)
        .Any(index => ReferenceEquals(GetBranch(index), branch));

    protected override void OnSpawn()
    {
        base.OnSpawn();
        lastState = 0;
    }

    [Input]
    public void SetValue(bool value)
    {
        if (!Enabled) return;
        foreach (var branch in Branches.ToArray()) branch.SetValue(value);
    }

    [Input]
    public void ToggleBranches()
    {
        if (!Enabled) return;
        foreach (var branch in Branches.ToArray()) branch.ToggleValue();
    }

    [Input]
    public void ToggleTest()
    {
        if (!Enabled) return;
        foreach (var branch in Branches.ToArray()) branch.ToggleTest();
        Test();
    }

    [Input]
    public void Test() => Evaluate(force: true);

    [Input("_OnLogicBranchChanged")]
    public void OnBranchChanged() => Evaluate(force: false);

    [Input("_OnLogicBranchRemoved")]
    public void OnBranchRemoved() => Evaluate(force: false);

    private void Evaluate(bool force)
    {
        if (!Enabled) return;
        bool anyTrue = false, anyFalse = false;
        // Reading a branch is not its Test input: do not fire its own outputs,
        // and do not interpret a disabled branch as an undefined boolean.
        foreach (var branch in Branches)
        {
            if (branch.Value) anyTrue = true;
            else anyFalse = true;
        }
        int next = anyTrue && !anyFalse ? 1 : anyFalse && !anyTrue ? 2 : 3;
        if (!force && next == lastState) return;
        lastState = next;
        if (next == 1) OnAllTrue?.Invoke(this);
        else if (next == 2) OnAllFalse?.Invoke(this);
        else OnMixed?.Invoke(this);
    }
}
