using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;

namespace XSharp.Engine;

/// <summary>Encounter contribution to the live X2 background hold ($1EAA).</summary>
public interface IX2BackgroundHold
{
    bool BackgroundHeld { get; }
}

public abstract partial class BaseEngine
{
    public const string GigaCrushWeaponId = "giga_crush";
    private bool nativeGigaCrushRegistered;
    internal void PrepareNativeArmorWeapons()
    {
        PrepareNativeHyperCharge();
        PrepareNativeItemTracer();
        if (!specialWeapons.ContainsKey(GigaCrushWeaponId))
        {
            RegisterSpecialWeapon(LoadArmorAbilityAsset("Profiles/NativeWeapons/x2-giga-crush.json"),
                player => player.TryBeginGigaCrush(), engine =>
                {
                    engine.PrecacheEntityAssets<X2GigaCrushWeapon>();
                    engine.PrecacheEntityAssets<X2GigaAmbientEffect>();
                    engine.PrecacheEntityAssets<SnesObjectPoolController>();
                });
            nativeGigaCrushRegistered = true;
        }
        SynchronizeArmorWeapons();
    }
    private bool UsesX2Body => PlayerArmorEquipment.Body?.Game == OriginalGame.X2 &&
        (GameManager?.Context.ArmorEquipment != null || PlayerArmor.SourceGame == OriginalGame.X2 || PlayerProfile.SourceGame == OriginalGame.X2);
    internal bool CanUseNativeGigaCrush => nativeGigaCrushRegistered && UsesX2Body;
    internal void SynchronizeArmorWeapons()
    {
        SynchronizeHyperCharge();
        SynchronizeItemTracer();
        if (nativeGigaCrushRegistered && UsesX2Body)
            TryUnlockWeapon(GigaCrushWeaponId);
        foreach (var grant in specialWeapons.Values)
            if (grant.Definition.ArmorAbility != null && IsEquipmentActionAvailable(grant.Definition))
                TryUnlockWeapon(grant.Definition.Id);
        // Keep stored resources when a part is removed, but do not leave its
        // ability selected or visible as an independently owned weapon.
        if (GameManager?.Context.SelectedWeaponId is { } id && specialWeapons.TryGetValue(id, out var action) &&
            !IsEquipmentActionAvailable(action.Definition))
            TrySelectWeaponCore(null, equipmentRemoved: true);
    }

    // $08:9E96, $08:A012 and $08:A0BD read the stage and $1EAA anew.
    // Only look up the live background on the three selector writes.
    internal bool UseExtendedGigaWindows(byte phase, byte radius)
    {
        if (phase is not (0x1A or 0x0E) && (phase != 8 || radius + 16 <= byte.MaxValue))
            return true;
        if (CurrentGame != OriginalGame.X2 || CurrentStage is 7 or 8)
            return true;
        if (Boss is { Alive: true, MarkedToRemove: false } and IX2BackgroundHold { BackgroundHeld: true })
            return false;
        return BackgroundLayout.FindScroll() is not BackgroundFollow { TransitionHeld: true };
    }

    internal bool CanAllocateGigaWeapon => Entities.Count < Consts.MAX_ENTITIES &&
        (!UseOriginalObjectSlots || Entities.OfType<Weapon>().Count(weapon => (weapon.Alive || weapon.Spawning) && !weapon.MarkedToRemove && weapon.Shooter == Player) < 9);
    internal X2GigaCrushWeapon SpawnGigaBlast(Player owner)
    {
        if (!CanAllocateGigaWeapon)
            return null;
        X2GigaCrushWeapon blast = Entities.Create<X2GigaCrushWeapon>(new
        {
            PlayerOwner = owner
        });
        blast.Spawn();
        return blast;
    }
    internal void AbsorbGigaCrushProjectile(Sprite attacker)
    {
        if (!nativeGigaCrushRegistered || !UsesX2Body || GameManager?.Context is not { } session ||
            !session.WeaponEnergy.ContainsKey(GigaCrushWeaponId) || attacker is not INativeProjectileContact
            { ProjectileGame: OriginalGame.X2 } projectile)
            return;
        var energy = new X2GigaCrushEnergy();
        energy.Restore((ushort) GetWeaponEnergy(GigaCrushWeaponId));
        energy.Absorb(projectile.NativeProjectileId, true);
        session.WeaponEnergy[GigaCrushWeaponId] = energy.Energy;
        if (energy.FullSoundRequested)
            PlayNativeSound(OriginalGame.X2, 0x18, "Giga Crush fully charged", "Player");
    }

    internal void EmitGigaAmbient(Player player, bool initial)
    {
        if (Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var pool = SnesObjectPoolController.GetOrCreate(this, 0xB48, 32, 12).Pool;
        for (int i = initial ? 3 : 1; i >= 0; i--)
        {
            if (!pool.HasFree || Entities.Count >= Consts.MAX_ENTITIES)
                return;
            X2GigaAmbientEffect effect = Entities.Create<X2GigaAmbientEffect>();
            if (!pool.TryAllocate(effect.Index, out var slot))
                throw new System.InvalidOperationException("Giga small allocation changed during emission.");
            effect.NativeSlot = slot;
            // Original A1E2 draws the type only after successful allocation.
            // The small dispatcher later initializes each star's XY in slot order.
            effect.Subtype = initial ? (byte) i : X2GigaAmbientControl.RandomSubtype(RNG.NextValue());
            effect.Layer = player.Layer;
            effect.Spawn();
            if (FreezingSprites)
                freezingSpriteExceptions.Add(effect);
        }
    }

    internal void FreezeGigaWorld(Player player, X2GigaCrushWeapon blast)
    {
        var exceptions = Entities.OfType<X2GigaAmbientEffect>().Where(effect => effect.Alive || effect.Spawning).Cast<Sprite>()
            .Append(player);
        if (blast != null)
            exceptions = exceptions.Append(blast);
        FreezeSprites(exceptions.ToArray());
    }

    internal void ReleaseGigaAmbient(X2GigaAmbientEffect effect)
    {
        Entities.OfType<SnesObjectPoolController>().FirstOrDefault(pool => pool.StartAddress == 0xB48)?.Pool.Release(effect.Index, effect.Origin);
    }
}
