using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // The 40 small-effect slots retain the fractional position of the previous occupant.
    public T CreateX3SmallEffect<T>(Vector point) where T : SpriteEffect, new() =>
        CreateSmallPoolEffect<T>(point);

    // X2 $00:DA97 and X3 $02:D859 scan the same $1818..$1D17 range.
    internal T CreateSmallPoolEffect<T>(Vector point) where T : SpriteEffect, new()
    {
        if (Entities.Count >= Consts.MAX_ENTITIES) return null;
        var slots = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return null;
        var effect = Entities.Create<T>().Target;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(effect, out var slot))
                throw new InvalidOperationException("Small-effect slot changed during allocation.");
            point = slot.ApplyFractions(point);
        }
        effect.Origin = point;
        return effect;
    }

    public void EmitX3SmallExplosion(Vector point) => CreateX3SmallEffect<X3SmallExplosionEffect>(point)?.Spawn();

    /// <summary>Request an X3 impact and its cue, including when no visual slot is free.</summary>
    public void EmitX3SmallExplosion(Vector point, string owner)
    {
        EmitX3SmallExplosion(point);
        // $04:D6E0 and $02:DED5 queue cue $23 even when allocation fails.
        if (!PlayCommonSound(CommonAudioAction.EnemyExplosion, OriginalGame.X3, "Enemy explosion", owner))
            PlaySound(2, "Enemy Die (1)");
    }

    // X2 $2A:C734 writes only the two integer words. The short slot
    // supplies both fractions, then effect $0C/03 performs its own wet probe.
    public void EmitX2WaterBubble(Vector point, int layer)
    {
        var bubble = CreateSmallPoolEffect<X3WaterSplash>(point.RoundToFloor());
        if (bubble == null) return;
        bubble.Selector = 3;
        bubble.Layer = layer;
        bubble.Spawn();
    }

    public bool TryEmitX3WaterSplash(Vector point, int layer)
    {
        var splash = CreateX3SmallEffect<X3WaterSplash>(point);
        if (splash == null) return false;
        splash.Layer = layer;
        splash.Spawn();
        return true;
    }

    internal void EmitX3WeaponImpact(Vector contact, int layer)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3WeaponImpact impact = Entities.Create<X3WeaponImpact>();
        if (pool != null)
        {
            if (!pool.TryAllocate(impact.Index, out var slot))
                throw new System.InvalidOperationException("Weapon impact allocation changed.");
            impact.NativeSlot = slot;
        }
        impact.Origin = contact.RoundToFloor();
        impact.Layer = layer;
        impact.Spawn();
    }
}
