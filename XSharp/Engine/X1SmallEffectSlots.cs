using System;
using System.Linq;
using XSharp.Engine.Entities;

namespace XSharp.Engine;

/// <summary>Reviewed users of the X1 small-effect pool. Slot identity controls
/// allocation order and alternating debris visibility, not the general entity ID.</summary>
public interface IX1SmallPoolEffect
{
    int NativeSlot { get; }
}

/// <summary>Small effects whose controllers write the two 8.8 speed words.
/// Stationary overlays and dust leave these bytes untouched.</summary>
public interface IX1MovingPoolEffect : IX1SmallPoolEffect { }

/// <summary>Only actors that actually write +$1E replace the previous slot's acceleration.</summary>
public interface IX1GravityPoolEffect : IX1MovingPoolEffect
{
    byte StoredGravity { get; }
}

public abstract partial class BaseEngine
{
    public bool EmitX1SmallEffect(byte kind, XSharp.Math.Fixed.Geometry.Vector origin, byte variant, byte attributes) =>
        Content.GetX1EffectEmitter(kind, preparedEntityAssets)?.Invoke(origin.RoundToFloor(), variant, attributes) == true;

    public byte RetainedX1EffectGravity(IX1MovingPoolEffect effect) =>
        UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && effect is Entity entity
            ? X1SmallEffects.Pool.ReadRetainedByte(entity.Index, 0x1E) : (byte)0;

    /// <summary>Centered X1 impact ($84:A467). Only the integer position
    /// is supplied by the caller. This variant does not play a death cue.</summary>
    public void SpawnX1ImpactExplosion(XSharp.Math.Fixed.Geometry.Vector origin)
    {
        CreateExplosionEffect(origin, XSharp.Engine.Entities.Effects.ExplosionEffectSound.NONE,
            XSharp.Engine.Content.OriginalGame.X1);
    }

    private SnesObjectPoolController X1SmallEffects =>
        SnesObjectPoolController.GetOrCreate(this, 0x1928, 32, 31);

    // $80:D380 visits the held pool without advancing ordinary effects.
    // $D39B resubmits only an already visible slot to $82:80B4. Once
    // clipped it cannot reappear until the owner runs again.
    private void CheckHeldX1EffectVisibility(Entity entity)
    {
        if (!UseOriginalObjectSlots || CurrentGame != XSharp.Engine.Content.OriginalGame.X1 ||
            entity is not Sprite { Visible: true, MarkedToRemove: false } effect || Camera is not { } camera)
            return;
        var view = WorldCameraLeftTop;
        if (Sprite.OutsideX1Viewport(effect.Origin.X.Floor() - view.X.Floor(), effect.Origin.Y.Floor() - view.Y.Floor(),
            camera.Width.Floor(), camera.Height.Floor()))
            effect.Visible = false;
    }

    // Only apply retained fractions when the source writes integer words.
    // Owners that merely occupy a slot still participate in the same scan.
    public void RetainX1SmallEffectPosition(Entity effect, int index)
    {
        if (UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
            X1SmallEffects.ReserveAtUntilDeath(effect, index);
    }

    /// <summary>Find the first free effect index before drawing RNG. The caller
    /// must publish NativeSlot and queue Spawn before requesting another slot.</summary>
    public int? FindFreeX1SmallEffectSlot(int capacity) => FindFreeX1SmallEffectSlot(capacity, -1);

    /// <summary>During X1 $81:F569..F5E0, the next record's first word
    /// temporarily contains a contact descriptor. Do not allocate it.</summary>
    public int? FindFreeX1SmallEffectSlot(int capacity, int excludedSlot)
    {
        if (capacity < 1 || capacity > Consts.MAX_ENTITIES)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        if (Entities.Count >= Consts.MAX_ENTITIES) return null;
        var occupied = Entities.Where(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)
            .OfType<IX1SmallPoolEffect>().Select(e => e.NativeSlot).ToHashSet();
        var pool = UseOriginalObjectSlots && CurrentGame == XSharp.Engine.Content.OriginalGame.X1
            ? Entities.OfType<SnesObjectPoolController>().FirstOrDefault(c => c.StartAddress == 0x1928)?.Pool
            : null;
        for (int slot = 0; slot < capacity; slot++)
            if (slot != excludedSlot && !occupied.Contains(slot) && (pool == null || slot >= 31 || pool.IsVacant(slot))) return slot;
        return null;
    }
}
