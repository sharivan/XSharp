using System;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 stage weather. A candidate is not the applied scene byte.</summary>
public interface IX2WeatherSource
{
    byte? AppliedWeather { get; }
    void RequestClimate(byte code) { }
    bool MovesAir => false;
    bool LightningBlocked => false;
    void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter);

    // During READY the small pool runs without an ordinary world update.
    void AdvanceOpeningWeather() { }

    // The positive small slot runs on pickup and skips every restricted
    // pass including release. The shared logic counter continues.
    void ObserveHeartTankPass(bool restricted) { }

    static byte? Read(Entity consumer) => Find(consumer)?.AppliedWeather;

    static Entity AtAddress(ushort address)
    {
        var engine = Entity.Engine;
        foreach (var actor in engine.Entities)
            if (actor.CameraEventSlotAddress == address && actor is IX2WeatherSource &&
                actor.Alive && !actor.MarkedToRemove && !engine.IsInterfaceEntity(actor))
                return actor;
        return null;
    }

    static IX2WeatherSource Find(Entity consumer)
    {
        var engine = Entity.Engine;
        if (engine?.Entities == null)
            return null;
        var layout = engine.EntityLayout(consumer);
        foreach (var actor in engine.Entities)
            if (actor is IX2WeatherSource source && actor.Alive && !actor.MarkedToRemove &&
                ReferenceEquals(layout, engine.EntityLayout(actor)))
                return source;
        return null;
    }
}

/// <summary>The optional X2 enemy dispatcher owns the projectile and
/// enemy pools used by the automatic weather controller.</summary>
public interface IX2WeatherEffects
{
    void StartWind(Entity owner, ushort slot);
    Entity RequestStormTransfer();

    static bool AdmitOwner(Entity owner)
    {
        var engine = Entity.Engine;
        var effects = Find(owner);
        if (effects == null) return true;
        ushort address = 0;
        if (engine.UseOriginalObjectSlots)
        {
            var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
            if (!slots.TryReserveUntilDeath(owner, out var slot)) return false;
            address = owner.CameraEventSlotAddress = slot.Address;
        }
        effects.StartWind(owner, address);
        return true;
    }

    static IX2WeatherEffects Find(Entity owner)
    {
        var engine = Entity.Engine;
        var layout = engine.EntityLayout(owner);
        foreach (var actor in engine.Entities)
            if (actor is IX2WeatherEffects source && (actor.Alive || actor.Spawning) && !actor.MarkedToRemove &&
                ReferenceEquals(layout, engine.EntityLayout(actor)))
                return source;
        return null;
    }
}
