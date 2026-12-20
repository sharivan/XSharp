using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

public enum GlobalStatus { Off, On, Dead }
internal readonly record struct GlobalEntry(GlobalStatus State, int Counter);

public delegate void GlobalCounterEvent(EnvironmentGlobal source, int value);

/// <summary>Named state and integer shared across maps in this engine session.</summary>
[Entity("env_global")]
public class EnvironmentGlobal : Entity
{
    [Property] public string GlobalState { get; set; }
    [Property] public bool InitializeOnSpawn { get; set; }
    [Property] public GlobalStatus InitialState { get; set; }
    [Property] public int Counter { get; set; }
    [Output("Counter")] public event GlobalCounterEvent OutCounter;

    protected override bool ContactsEnabledByDefault => false;

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (string.IsNullOrWhiteSpace(GlobalState))
        {
            Engine.LogWarning("Missing GlobalState. Removing env_global.", TargetName ?? "env_global");
            Kill();
            return;
        }

        if (!InitializeOnSpawn) return;
        if (TryGetOrCreate(InitialState, out var entry) && Counter != 0)
            Engine.LevelOutputs.Globals[GlobalState] = entry with { Counter = Counter };
    }

    private bool TryGetOrCreate(GlobalStatus initial, out GlobalEntry entry)
    {
        var globals = Engine.LevelOutputs.Globals;
        entry = default;
        if (string.IsNullOrWhiteSpace(GlobalState)) return false;
        if (globals.TryGetValue(GlobalState, out entry)) return true;
        if (globals.Count >= EntityOutputSystem.MaxGlobals || !System.Enum.IsDefined(initial))
        {
            Engine.LogWarning("Cannot create global state.", TargetName ?? "env_global");
            Kill();
            return false;
        }
        globals.Add(GlobalState, entry = new(initial, 0));
        return true;
    }

    private void SetState(GlobalStatus state)
    {
        if (TryGetOrCreate(state, out var entry))
            Engine.LevelOutputs.Globals[GlobalState] = entry with { State = state };
    }

    [Input] public void TurnOn() => SetState(GlobalStatus.On);
    [Input] public void TurnOff() => SetState(GlobalStatus.Off);
    [Input] public void Remove() => SetState(GlobalStatus.Dead);

    [Input]
    public void Toggle()
    {
        if (!TryGetOrCreate(GlobalStatus.Off, out var entry)) return;
        switch (entry.State)
        {
            case GlobalStatus.On: TurnOff(); break;
            case GlobalStatus.Off: TurnOn(); break;
        }
    }

    // Counter inputs create missing entries in the ON state, even for a read.
    [Input]
    public void SetCounter(int value)
    {
        if (TryGetOrCreate(GlobalStatus.On, out var entry))
            Engine.LevelOutputs.Globals[GlobalState] = entry with { Counter = value };
    }

    [Input]
    public void AddToCounter(int delta)
    {
        if (TryGetOrCreate(GlobalStatus.On, out var entry))
            Engine.LevelOutputs.Globals[GlobalState] = entry with { Counter = unchecked(entry.Counter + delta) };
    }

    [Input]
    public void GetCounter()
    {
        if (TryGetOrCreate(GlobalStatus.On, out var entry))
            OutCounter?.Invoke(this, entry.Counter);
    }
}
