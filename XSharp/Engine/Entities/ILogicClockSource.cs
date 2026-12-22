namespace XSharp.Engine.Entities;

/// <summary>An optional source-game logic clock, including an imported replay's initial phase.</summary>
public interface ILogicClockSource
{
    byte LogicCounter { get; }

    /// <summary>Use the phase restored for this layout, falling back to its own simulation clock.</summary>
    static long GetTick(Entity consumer)
    {
        var engine = Entity.Engine;
        var layout = engine.EntityLayout(consumer);
        foreach (var candidate in engine.Entities)
            if (candidate is ILogicClockSource clock && candidate.Alive && !candidate.MarkedToRemove &&
                ReferenceEquals(layout, engine.EntityLayout(candidate)))
                return clock.LogicCounter;
        return consumer.SimulationFrame;
    }
}

/// <summary>Optional X2 modules can restore the phase of $09CC before their first gameplay update.</summary>
public interface IX2LogicClockReceiver
{
    void AlignLogicClock(byte counter);
}
