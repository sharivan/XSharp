using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // The 40 small-effect slots retain the fractional position of the previous occupant.
    public T CreateX3SmallEffect<T>(Vector point) where T : SpriteEffect, new() =>
        CreateSmallPoolEffect<T>(point);

    // X2 $00:DA97 and X3 $02:D859 scan the same $1818..$1D17 range.
    internal T CreateSmallPoolEffect<T>(Vector point, Weapon source = null) where T : Entity, new()
    {
        if (Entities.Count >= Consts.MAX_ENTITIES) return null;
        // A foreign buster trail must coexist with the X1 stage objects
        // at $1628..$1927. Keep ordinary stage and effect pool checks intact.
        OriginalGame? space = CurrentGame == OriginalGame.X1 && source is NativeX3Buster ? OriginalGame.X3 : null;
        var slots = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40, space) : null;
        if (slots is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return null;
        var effect = Entities.Create<T>().Target;
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(effect, out var slot))
                throw new InvalidOperationException("Small-effect slot changed during allocation.");
            if (source != null) StoreX3TrailOwner(slots.Pool, effect, source);
            if (effect is X3DashDust or X3GroundDashSpark or X2RecoilSpark or X3RecoilSpark or X3SmallExplosionEffect
                or X3WallSlideDust or X3WallKickFlash or X3ArmOrbTrail)
                effect.CameraEventSlotAddress = slot.Address;
            if (effect is X3BusterTrailEffect)
            {
                effect.CameraEventSlotAddress = slot.Address;
                slots.Pool.WriteRetainedByte(effect.Index, 0x12, 2);
            }
            if (effect is X3FloorExplosion burst)
                burst.InheritedQueue = slots.Pool.ReadRetainedByte(burst.Index, 0x12);
            point = slot.ApplyFractions(point);
        }
        effect.Origin = point;
        return effect;
    }

    // $01:C518 and $01:BD8E write the shot's direct page into the
    // newly admitted effect. $02:D928 preserves this word on release.
    private void StoreX3TrailOwner(ContentObjectSlotPool effects, Entity trail, Weapon source)
    {
        if (SnesObjectPoolController.FindX3PlayerWeapons(this) is { } weapons &&
            weapons.Pool.TryGetOwnedSlot(source.Index, out var owner))
            effects.WriteRetainedWord(trail.Index, 0x0C, owner.Address);
    }

    // $07:F6C8 consumes the upper byte only after successful allocation.
    public void EmitX3FloorBurst(Vector origin)
    {
        for (int x = -32; x <= 32; x += 16)
        {
            var effect = CreateX3SmallEffect<X3FloorExplosion>(origin.RoundToFloor() + (x, 32));
            if (effect == null) continue;
            effect.Origin += (0, (RNG.NextValue() >> 8) & 7);
            effect.Spawn();
        }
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

    public void EmitX3WeaponImpact(Vector contact, int layer, bool afterCamera = false)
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
        impact.AfterCamera = afterCamera;
        impact.Spawn();
    }
}
