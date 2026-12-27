using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;

namespace XSharp.Engine;

// Read live controller/session state only. Import helpers, stage exit predicates
// and menu construction can read the initial BK2 state or mutate the inventory.
public abstract partial class BaseEngine
{
    internal object ObserveMovieSceneGlobals()
    {
        var game = CurrentGame;
        var x = Player;
        var session = GameManager?.Context;
        int? opening = Demo.Opening?.Brightness ?? Demo.X2Opening?.Brightness ?? Demo.X3Opening?.Brightness;
        var resources = CurrentResourceState;
        return new
        {
            logicCounter = game switch
            {
                OriginalGame.X1 => x?.X1LogicCounter,
                OriginalGame.X2 => ObserveMovieX2Clock(x),
                OriginalGame.X3 => x?.X3LogicCounter,
                _ => null
            },
            taskCounter = game switch
            {
                OriginalGame.X1 => Demo.X1TaskCounter,
                OriginalGame.X3 => x?.X3TaskCounter,
                _ => null
            },
            // Compare the logic update, before the one-update presentation delay.
            brightness = opening.HasValue ? System.Math.Min(SceneBrightness, opening.Value) : GameplayBrightness,
            healthCapacity = HealthCapacity.RawValue,
            resourceKey = game == OriginalGame.X1 && CurrentLevelPackage != null ?
                new[] { resources.ObjectTile, resources.BackgroundTile, resources.Palette } : null,
            chargeMapped = x != null && session is { SelectedWeaponId: null } &&
                (game == OriginalGame.X1 ? x.UsesX1Charge && x.OriginalX1ChargeRules :
                    x.UsesNativeCharge && x.NativeChargeGame == game),
            x2BaseCharge = game == OriginalGame.X2 && session is { SelectedWeaponId: null }
                ? x?.ObserveMovieX2BaseCharge() : null,
            inventory = session == null ? null : ObserveMovieInventory(game, session)
        };
    }

    // ILogicClockSource.GetTick falls back to the simulation clock. There is no
    // comparable X2 phase if the dispatcher is absent or the source is ambiguous.
    private byte? ObserveMovieX2Clock(Player x)
    {
        if (x == null) return null;
        var layout = EntityLayout(x);
        byte? value = null;
        foreach (var actor in Entities)
        {
            if (actor is not ILogicClockSource clock || !actor.Alive || actor.MarkedToRemove ||
                !ReferenceEquals(layout, EntityLayout(actor)))
                continue;
            if (value.HasValue) return null;
            value = clock.LogicCounter;
        }
        return value;
    }

    private object ObserveMovieInventory(OriginalGame game, SessionContext session)
    {
        var equipment = PlayerArmorEquipment;
        // Native Arms and Body bits are in the opposite order from ArmorParts.
        int armorMask = (equipment.Helmet != null ? 1 : 0) | (equipment.Arms != null ? 2 : 0) |
            (equipment.Body != null ? 4 : 0) | (equipment.Legs != null ? 8 : 0);
        int? chipMask = game != OriginalGame.X3 ? null :
            (equipment.Helmet?.Enhanced == true ? 1 : 0) | (equipment.Arms?.Enhanced == true ? 2 : 0) |
            (equipment.Body?.Enhanced == true ? 4 : 0) | (equipment.Legs?.Enhanced == true ? 8 : 0);

        string[] ids = game switch
        {
            OriginalGame.X1 => X1MenuWeaponIds,
            OriginalGame.X2 => X2MenuWeaponIds,
            OriginalGame.X3 => X3MenuWeaponIds,
            _ => throw new ArgumentOutOfRangeException(nameof(game))
        };
        var selected = SelectedSpecialWeapon;
        int? selectedWeaponOffset = session.SelectedWeaponId == null ? 0 : null;
        int weaponMask = 0;
        var weaponEnergy = new int[8][];
        for (int index = 0; index < 8; index++)
        {
            string id = ids[index];
            if (!session.WeaponEnergy.TryGetValue(id, out int energy))
                continue;
            weaponMask |= 1 << index;
            if (selected?.Id == id && selected.SourceGame == game)
                selectedWeaponOffset = 2 * (index + 1);
            if (specialWeapons.TryGetValue(id, out var weapon) && weapon.Definition.SourceGame == game)
                weaponEnergy[index] = [energy, weapon.Definition.EnergyUnitsPerPoint];
        }

        int[] subTanks = [-1, -1, -1, -1];
        if (game == OriginalGame.X1 && session.NativeX1Reserves is { } reserves)
        {
            for (int i = 0; i < 4; i++)
            {
                int raw = (int)(reserves.Bank.Packed >> (8 * i) & 255);
                if ((raw & 128) != 0) subTanks[i] = raw & 15;
            }
        }
        else
        {
            int slot = 0;
            foreach (string id in session.OrderedSubTanks().Take(4))
                subTanks[slot++] = session.GetSubTankEnergy(id);
        }
        return new
        {
            lives = session.Lives, heartTankCount = session.HeartTanks.Count,
            armorMask, chipMask, rideArmorMask = game == OriginalGame.X3 ? (int?)session.RideArmors : null,
            subTanks, weaponMask, weaponEnergy, selectedWeaponOffset
        };
    }
}
