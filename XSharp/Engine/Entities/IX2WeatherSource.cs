using System;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 stage weather. A candidate is not the applied scene byte.</summary>
public interface IX2WeatherSource
{
    byte? AppliedWeather { get; }
    void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter);

    // During READY the small pool runs without an ordinary world update.
    void AdvanceOpeningWeather() { }

    static byte? Read(Entity consumer)
    {
        var engine = Entity.Engine;
        if (engine?.Entities == null)
            return null;
        var layout = engine.EntityLayout(consumer);
        foreach (var actor in engine.Entities)
            if (actor is IX2WeatherSource source && actor.Alive && !actor.MarkedToRemove &&
                ReferenceEquals(layout, engine.EntityLayout(actor)))
                return source.AppliedWeather;
        return null;
    }
}
