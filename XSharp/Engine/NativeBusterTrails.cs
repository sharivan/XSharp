using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal EntityReference<X3BusterTrailEffect> EmitX3BusterTrail(BusterWeapon source, byte ordinal, bool compound, Vector origin)
    {
        if (Entities.Count >= Consts.MAX_ENTITIES || UseOriginalObjectSlots &&
            Entities.OfType<X3BusterTrailEffect>().Count(effect => !effect.MarkedToRemove && (effect.Alive || effect.Spawning)) >= 16)
            return null;
        // Both $01:910E and $01:C6D8 search the forty mixed effects after
        // testing the separate $0A82 limit. Copy only the gun's whole pixels.
        var trail = CreateSmallPoolEffect<X3BusterTrailEffect>(origin.RoundToFloor(), source);
        if (trail == null) return null;
        trail.Ordinal = ordinal;
        trail.Compound = compound;
        // The shot can leave the factory before this queued spawn runs. Keep
        // only a live reference, never a raw source replayed by PostSpawn.
        trail.Emitter = source;
        trail.DefaultDirection = source.Direction;
        trail.Layer = source.Layer;
        trail.Spawn();
        return Entities.GetReferenceTo<X3BusterTrailEffect>(trail);
    }
    // Keep the established projectile binary layout unchanged. New visual
    // emission counters live in an optional save extension, not inserted fields.
    private string CaptureNativeBusterTrails()
    {
        var state = Entities.OfType<NativeX3Buster>().Where(shot => shot.TrailSequence != 0 && !shot.MarkedToRemove && (shot.Alive || shot.Spawning))
            .ToDictionary(shot => shot.Index, shot => shot.TrailSequence);
        return state.Count == 0 ? null : JsonSerializer.Serialize(state);
    }
    private void RestoreNativeBusterTrails(string json)
    {
        var shots = Entities.OfType<NativeX3Buster>().ToDictionary(shot => shot.Index);
        var state = json == null ? new System.Collections.Generic.Dictionary<int, byte>() :
            JsonSerializer.Deserialize<System.Collections.Generic.Dictionary<int, byte>>(json) ?? throw new InvalidDataException("Missing buster trail state.");
        if (state.Keys.Any(index => !shots.TryGetValue(index, out var shot) || shot.WeaponId != 3 || shot.MarkedToRemove))
            throw new InvalidDataException("Buster trail counter references an incompatible projectile.");
        foreach (var shot in shots.Values)
            shot.TrailSequence = state.TryGetValue(shot.Index, out byte sequence) ? sequence : (byte) 0;
    }
}
