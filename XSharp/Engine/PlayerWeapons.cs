using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private sealed record RegisteredSpecialWeapon(SpecialWeaponDefinition Definition, Func<Player, bool> Fire,
        Action<BaseEngine> Precache, Func<Player,bool> ChargedFire = null, Func<Player,bool,int> ShotCost = null);

    private readonly Dictionary<string, RegisteredSpecialWeapon> specialWeapons = new(StringComparer.Ordinal);

    // $01:8B99 serves both regular ice and drills. The charged controllers
    // attach to the current pose themselves during their first update.
    private Vector X3WeaponMuzzle(Player player, bool charged, out Direction direction)
    {
        if (!charged && PlayerProfile.SourceGame == OriginalGame.X3 &&
            X3BusterControl.TryGunOrigin(player.ArmAttachmentOrigin, player.X3ArmGunPose,
                player.X3ArmFacing == Direction.RIGHT, out var nativeGun))
        {
            direction = player.X3ArmFacing;
            return nativeGun;
        }
        direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        return player.SpecialWeaponGunOrigin;
    }

    // X2 $00:DB02 uses the same addresses as X3 in its own address space.
    internal SnesObjectPoolController X2WeaponPool() => SnesObjectPoolController.X2PlayerWeapons(this);
    internal bool HasX2ShotCapacity => Entities.Count < Consts.MAX_ENTITIES &&
        X2WeaponPool() is not { Pool.HasFree: false } && Entities.Count < Consts.MAX_ENTITIES;

    // $02:D8C6 scans nine 64-byte records. X1 uses part of this range for enemies.
    public SnesObjectPoolController X3WeaponPool() => UseOriginalObjectSlots
        ? SnesObjectPoolController.GetOrCreate(this, 0x10D8, 64, 9, OriginalGame.X3) : null;

    /// <summary>X3 $0A0D, observed by enemies before the weapon pass.
    /// The short saber and its wave occupy independent records. A short
    /// slash contributes even though it never blocks weapon selection.</summary>
    public int OutstandingX3Weapons
    {
        get
        {
            if (Player is not { } owner || Entities == null) return 0;
            int count = 0;
            for (var e = Entities.FirstEntity; e != null; e = e.next)
                if (e is Weapon shot && (shot.Alive || shot.Spawning) && !shot.MarkedToRemove &&
                    shot.Shooter == owner && (shot.BlocksWeaponSwitch || shot is X3SaberWeapon))
                    count++;
            return count;
        }
    }

    private bool IsEquipmentActionAvailable(SpecialWeaponDefinition definition)
    {
        if (definition.ArmorAbility is not { } requirement) return true;
        if (GameManager?.Context.ArmorEquipment == null && !PlayerArmor.SourceGame.HasValue && !PlayerProfile.SourceGame.HasValue)
            return false;
        var equipped = PlayerArmorEquipment.Get(requirement.Slot);
        return equipped?.Game == requirement.Game && (!requirement.Enhanced || equipped.Enhanced);
    }

    /// <summary>Register in host configuration. Fire returns true only after the weapon accepts a shot.
    /// Precache declares the assets and entity types that firing can use.</summary>
    public void RegisterSpecialWeapon(SpecialWeaponDefinition definition, Func<Player, bool> fire, Action<BaseEngine> precache = null)
        => RegisterSpecialWeapon(definition, new SpecialWeaponController(fire,precache));

    public void RegisterSpecialWeapon(SpecialWeaponDefinition definition, SpecialWeaponController controller)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(controller.Fire);
        definition.Validate();
        if (definition.ChargeGame.HasValue && controller.ChargedFire == null)
            throw new ArgumentException("A chargeable weapon needs a charged firing controller.");
        RequireAssetPrecache(definition.Id);
        if (!specialWeapons.TryAdd(definition.Id, new(definition, controller.Fire, controller.Precache, controller.ChargedFire, controller.ShotCost)))
            throw new InvalidOperationException($"Weapon '{definition.Id}' is already registered.");
        if (definition.ArmorAbility != null && IsEquipmentActionAvailable(definition))
            TryUnlockWeapon(definition.Id);
    }

    // X2 $08:BBDB tests the arms before the weapon slot. The equipment
    // actions have no charged cast but can carry the held charge clock.
    internal bool CarriesX2ArmCharge(SpecialWeaponDefinition weapon) =>
        weapon?.Id is ItemTracerWeaponId or GigaCrushWeaponId &&
        weapon.ArmorAbility?.Game == OriginalGame.X2 && PlayerArmorEquipment.Arms?.Game == OriginalGame.X2;

    internal bool UsesSpecialChargeClock
    {
        get
        {
            var selected = SelectedSpecialWeapon;
            return selected?.ChargeGame != null || CarriesX2ArmCharge(selected);
        }
    }

    public SpecialWeaponDefinition SelectedSpecialWeapon
    {
        get
        {
            // $04:AFC6 skips weapon switching while Zero owns the player.
            // Even a restored session carrying X's previous ID may only
            // dispatch Zero's own buster and saber.
            if (Player?.PlayingX3Zero == true) return null;
            var session = GameManager?.Context;
            return session?.SelectedWeaponId is { } id && session.WeaponEnergy.ContainsKey(id) &&
                specialWeapons.TryGetValue(id, out var weapon) && IsEquipmentActionAvailable(weapon.Definition) ? weapon.Definition : null;
        }
    }

    public IEnumerable<SpecialWeaponDefinition> UnlockedSpecialWeapons =>
        Player?.PlayingX3Zero == true ? [] : OrderWeaponsForMenu(specialWeapons.Values.Select(weapon => weapon.Definition)
            .Where(definition => GameManager?.Context.WeaponEnergy.ContainsKey(definition.Id) == true && IsEquipmentActionAvailable(definition)));

    // $84:AA10..AA18 sets bit 6 of the stage's own word even if X
    // also died. Keep both energy bytes and the current selection.
    private void RecordX1StageWeapon()
    {
        if (CurrentStage is < 1 or > 8 || GameManager?.Context is not { } session)
            return;
        string id = X1MenuWeaponIds[CurrentStage - 1];
        if (specialWeapons.TryGetValue(id, out var weapon) &&
            weapon.Definition is { SourceGame: OriginalGame.X1, ArmorAbility: null })
            session.WeaponEnergy.TryAdd(id, 0);
    }

    public bool TryUnlockWeapon(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return specialWeapons.TryGetValue(id, out var weapon) && IsEquipmentActionAvailable(weapon.Definition) && GameManager?.Context.WeaponEnergy
            .TryAdd(id, weapon.Definition.InitialEnergy ?? weapon.Definition.EnergyCapacity) == true;
    }

    public bool TrySelectWeapon(string id) => TrySelectWeaponCore(id, equipmentRemoved: false);

    private bool TrySelectWeaponCore(string id, bool equipmentRemoved)
    {
        if (id != null && Player?.PlayingX3Zero == true) return false;
        if (GameManager?.Context is not { } session)
            return false;
        if (id != null && (!specialWeapons.TryGetValue(id, out var selected) || !session.WeaponEnergy.ContainsKey(id) ||
            !IsEquipmentActionAvailable(selected.Definition)))
            return false;

        bool changed = session.SelectedWeaponId != id;
        if (changed && !AllowSimultaneousWeaponFamilies)
            RemovePreviousPlayerShots(equipmentRemoved);
        if (changed && (NativeHyperChargeSelected || nativeHyperChargeRegistered && id == HyperChargeWeaponId))
            Player?.ResetHyperCharge();
        if (session.SelectedWeaponId != id)
        {
            Player?.CancelSaberAction();
            if (Player is { } owner)
                owner.ChangeWeaponSelection(() => session.SelectedWeaponId = id, PreserveChargeOnWeaponSwitch,
                    id == null || CarriesX2ArmCharge(specialWeapons[id].Definition) ||
                    specialWeapons[id].Definition is { ChargeGame: not null, ArmorAbility: null } &&
                    PlayerArmorEquipment.Arms != null);
            else
                session.SelectedWeaponId = id;
        }
        // Charge cancellation/transfer runs around selection. Publish the new palette now,
        // including while gameplay is frozen behind a menu or console.
        if(changed&&Player is {} player&&!player.TakingDamage)player.PaletteName=NormalPlayerPalette;
        return true;
    }

    public int GetWeaponEnergy(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (!specialWeapons.TryGetValue(id, out var weapon) || GameManager?.Context is not { } session)
            return 0;
        return System.Math.Clamp(session.WeaponEnergy.GetValueOrDefault(id), 0, weapon.Definition.EnergyCapacity);
    }

    /// <summary>Sets an owned resource in its definition's units; fractional
    /// weapons expose their scale through EnergyUnitsPerPoint.</summary>
    public bool TrySetWeaponEnergy(string id, int energy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (!specialWeapons.TryGetValue(id, out var weapon) || GameManager?.Context is not { } session || !session.WeaponEnergy.ContainsKey(id))
            return false;
        if (energy < 0 || energy > weapon.Definition.EnergyCapacity)
            throw new ArgumentOutOfRangeException(nameof(energy));
        session.WeaponEnergy[id] = energy;
        return true;
    }

    internal void CycleSpecialWeapon(int direction, bool fromGameplay = true)
    {
        if (Player?.PlayingX3Zero == true) return;
        if (fromGameplay && !AllowSimultaneousWeaponFamilies && HasSwitchBlockingPlayerShot) return;
        string[] choices = UnlockedSpecialWeapons.Select(weapon => weapon.Id).Prepend(null).ToArray();
        int selected = Array.IndexOf(choices, SelectedSpecialWeapon?.Id);
        TrySelectWeapon(choices[(selected + direction + choices.Length) % choices.Length]);
    }

    internal bool TryFireSelectedWeapon(Player player)
        => TryFireSelectedWeapon(player,false);

    internal bool TryFireSelectedWeapon(Player player,bool charged)
    {
        if (SelectedSpecialWeapon is not { } weapon || GameManager?.Context is not { } session)
            return false;
        if (!CanEmitPlayerWeaponFamily(player, weapon.Id)) return false;
        int energy = GetWeaponEnergy(weapon.Id);
        var registration=specialWeapons[weapon.Id];
        var fire=charged?registration.ChargedFire:registration.Fire;
        if(fire==null) return false;
        int cost=registration.ShotCost?.Invoke(player,charged) ?? (weapon.NativeEnergyCosts ?
            GetNativeWeaponEnergyCost(weapon.SourceGame.Value, weapon.ShotCost,
                (weapon.ChargedShotCost ?? weapon.ShotCost) - weapon.ShotCost, charged) :
            charged?weapon.ChargedShotCost.Value:weapon.ShotCost);
        if(cost<0 || cost>weapon.EnergyCapacity) throw new InvalidOperationException("Invalid weapon cost callback.");
        if (energy < (weapon.MinimumShotEnergy ?? cost)) return false;
        var preceding = ActivePlayerWeapons(player).ToHashSet();
        if (!fire(player)) return false;
        if (weapon.SourceGame == OriginalGame.X3)
            PlayX3WeaponLaunch(weapon.Id, charged);
        foreach (var emitted in ActivePlayerWeapons(player).Where(emitted => !preceding.Contains(emitted)))
            emitted.InventoryFamily = weapon.Id;
        session.WeaponEnergy[weapon.Id] = System.Math.Max(0,energy-cost);
        return true;
    }

    // $04:B829 indexes $06:B3C4 with selection + (request == 4).
    // Negative entries leave sound to the weapon actors. Held bombs and
    // drills bypass this table and issue one command per admission.
    private void PlayX3WeaponLaunch(string id, bool charged)
    {
        byte? command = (id, charged) switch
        {
            (AcidBurstWeaponId, false) => 0x42,
            (AcidBurstWeaponId or RaySplasherWeaponId, true) => 0x01,
            (ParasiticBombWeaponId or GravityWellWeaponId or TornadoFangWeaponId, false) => 0x01,
            (SpinningBladeWeaponId, true) => 0x4F,
            (GravityWellWeaponId, true) => 0x47,
            (FrostShieldWeaponId, true) => 0x54,
            _ => null
        };
        if (command is byte cue)
            PlayNativeSound(OriginalGame.X3, cue, id, "Player");
    }

    internal int GetNativeWeaponEnergyCost(OriginalGame game, int basic, int extra = 0, bool charged = false) =>
        Gameplay.NativeWeaponEnergyCost.Calculate(game switch { OriginalGame.X1 => 1, OriginalGame.X2 => 2, OriginalGame.X3 => 3,
                _ => throw new ArgumentOutOfRangeException(nameof(game)) },
            basic, extra, charged, PlayerArmorEquipment.Helmet?.Game == game, PlayerArmorEquipment.Body?.Game == game);

    internal void StartWeaponEnergyRecovery(int amount)
    {
        if (amount <= 0 || SelectedSpecialWeapon is not { AcceptEnergyDrops: true } weapon || GetWeaponEnergy(weapon.Id) >= weapon.EnergyCapacity)
            return;
        string id = weapon.Id;
        Freeze(4, () => RecoverWeaponEnergyStep(id, amount));
    }

    private void RecoverWeaponEnergyStep(string id, int amount)
    {
        OnFreezeComplete = null;
        if (amount <= 0 || GameManager?.Context is not { } session || !session.WeaponEnergy.ContainsKey(id) ||
            !specialWeapons.TryGetValue(id, out var weapon) || !weapon.Definition.AcceptEnergyDrops)
            return;
        int energy = GetWeaponEnergy(id);
        if (energy >= weapon.Definition.EnergyCapacity)
            return;

        session.WeaponEnergy[id] = energy = (int) System.Math.Min(weapon.Definition.EnergyCapacity, (long) energy + weapon.Definition.EnergyUnitsPerPoint);
        PlayCollectionSound(CollectionAudioAction.WeaponEnergyFill);
        if (amount > 1 && energy < weapon.Definition.EnergyCapacity)
            Freeze(4, () => RecoverWeaponEnergyStep(id, amount - 1));
    }
}
