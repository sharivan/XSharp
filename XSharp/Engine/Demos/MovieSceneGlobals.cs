using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Engine.World;

namespace XSharp.Engine;

// Read live controller/session state only. Import helpers, stage exit predicates
// and menu construction can read the initial BK2 state or mutate the inventory.
public abstract partial class BaseEngine
{
    internal readonly record struct MovieDraw(string Group, int Layer, int Order);

    // Read the lists used by DrawWorldActors and the HUD pass. A dormant sprite
    // can have a valid Layer and Priority without belonging to either queue.
    internal void ObserveMovieDrawQueues(Dictionary<Sprite, MovieDraw> result)
    {
        result.Clear();
        Read(sprites, "actors");
        Read(huds, "hud");

        void Read<T>(List<T>[] queues, string fallback) where T : Sprite
        {
            if (queues == null) return;
            for (int layer = 0; layer < queues.Length; layer++)
            {
                var queue = queues[layer];
                if (queue == null) continue;
                for (int order = 0; order < queue.Count; order++)
                {
                    var sprite = queue[order];
                    string group = IsInterfaceEntity(sprite) ? "interface" :
                        sprite.IsWorldGeometry ? "geometry" : liveStage?.EntityLayer(sprite) ?? fallback;
                    int plane = group == "actors" && layer == 0 ? sprite.ObjectPlane : layer;
                    result.Add(sprite, new(group, plane, order));
                }
            }
        }
    }

    internal object ObserveX2DirectBackground()
    {
        if (CurrentGame != OriginalGame.X2 || CurrentCheckpoint is not { } checkpoint || Camera == null ||
            BackgroundLayout.FindScroll() != null ||
            BackgroundLayout.X2DirectPosition(checkpoint, Camera.LeftTop) is not { } position)
            return null;
        return new
        {
            mode = "Half",
            scroll = new[] { position.X.RawValue, position.Y.RawValue },
            offset = new[] { checkpoint.ForceBackground.X.RawValue, checkpoint.ForceBackground.Y.RawValue }
        };
    }

    internal object ObserveMovieSceneGlobals()
    {
        var game = CurrentGame;
        var x = Player;
        var password = game == OriginalGame.X1 ? IntroPasswordScreen : null;
        var session = GameManager?.Context;
        int? opening = Demo.Opening?.Brightness ?? Demo.X2Opening?.Brightness ?? Demo.X3Opening?.Brightness;
        var resources = CurrentResourceState;
        var selected = SelectedSpecialWeapon;
        int? offset = null;
        var inventory = session == null ? null : ObserveMovieInventory(game, session, selected, out offset);
        return new
        {
            logicCounter = game switch
            {
                OriginalGame.X1 => x?.X1LogicCounter ?? password?.StageClock,
                OriginalGame.X2 => ObserveMovieX2Clock(x),
                OriginalGame.X3 => x?.X3LogicCounter,
                _ => null
            },
            taskCounter = game switch
            {
                OriginalGame.X1 => Demo.X1TaskCounter,
                OriginalGame.X2 => Demo.X2TaskCounter,
                OriginalGame.X3 => x?.X3TaskCounter,
                _ => null
            },
            // Compare the logic update, before the one-update presentation delay.
            brightness = password != null ? password.Brightness :
                opening.HasValue ? System.Math.Min(SceneBrightness, opening.Value) : GameplayBrightness,
            x1Password = password == null ? null : ObserveMoviePassword(password),
            healthCapacity = HealthCapacity.RawValue,
            resourceKey = game == OriginalGame.X1 && CurrentLevelPackage != null ?
                new[] { resources.ObjectTile, resources.BackgroundTile, resources.Palette } : null,
            x2ResourceRequest = game == OriginalGame.X2 && CurrentLevelPackage != null ?
                new[] { resources.ObjectTile, resources.BackgroundTile, resources.Palette } : null,
            x3ResourceRequest = game == OriginalGame.X3 && CurrentLevelPackage != null ?
                new[] { resources.ObjectTile, resources.BackgroundTile, resources.Palette } : null,
            x2DirectBackground = ObserveX2DirectBackground(),
            x2DisplayPost = game == OriginalGame.X2 ? Demo.X2DisplayPost : null,
            chargeMapped = CanObserveMovieCharge(x, game, selected, offset),
            x2BaseCharge = game == OriginalGame.X2 && session is { SelectedWeaponId: null }
                ? x?.ObserveMovieX2BaseCharge() : null,
            inventory
        };
    }

    // The original gameplay slots now have different owners. Read the
    // controller and its actual live HUDs without creating a layout or
    // consuming input, RNG, or presentation ticks.
    private object ObserveMoviePassword(X1PasswordScreen screen) => new
    {
        screen.Age, screen.Phase, screen.ForcedBlank, screen.Brightness, screen.Ready,
        screen.AcceptsInput, screen.MusicRequested, screen.Finished,
        choices = Enumerable.Range(0, X1PasswordScreen.Count).Select(i => (int)screen.Choice(i)).ToArray(),
        slots = Entities.OfType<X1PasswordSlotHUD>()
            .Where(slot => screen.Ready && slot.Alive && !slot.MarkedToRemove)
            .OrderBy(slot => slot.Slot)
            .Select(slot => new
            {
                slot.Slot, slot.Index, slot.Digit, slot.Figure, slot.Flipped, palette = slot.PaletteIndex,
                digitX = slot.DigitPosition.X, digitY = slot.DigitPosition.Y,
                figureX = slot.FigurePosition.X, figureY = slot.FigurePosition.Y
            }).ToArray()
    };

    private bool CanObserveMovieCharge(Player player, OriginalGame game, SpecialWeaponDefinition selected, int? offset)
    {
        if (player == null || !offset.HasValue) return false;
        if (game == OriginalGame.X1)
            return offset == 0 && player.UsesX1Charge && player.OriginalX1ChargeRules;
        if (!player.UsesNativeCharge || player.NativeChargeGame != game) return false;
        if (offset == 0) return true;

        // Ordinary armed specials and the two X2 tools share the buster
        // clock. Hyper Charge uses a separate controller.
        return PlayerArmorEquipment.Arms?.Game == game && (selected.ArmorAbility == null
            ? selected.ChargeGame == game : CarriesX2ArmCharge(selected));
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

    // The native selector also addresses equipment actions beyond the eight
    // Maverick words. A custom weapon reusing an action ID has no such slot.
    private static bool MatchesMovieArmorAction(OriginalGame game, SpecialWeaponDefinition weapon) =>
        weapon.ArmorAbility is { } part && part.Game == game && (game, weapon.Id, part.Slot, part.Enhanced) is
            (OriginalGame.X2, GigaCrushWeaponId, ArmorParts.Body, false) or
            (OriginalGame.X2, ItemTracerWeaponId, ArmorParts.Helmet, false) or
            (OriginalGame.X3, HyperChargeWeaponId, ArmorParts.Arms, true);

    private object ObserveMovieInventory(OriginalGame game, SessionContext session,
        SpecialWeaponDefinition selected, out int? selectedWeaponOffset)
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
        selectedWeaponOffset = session.SelectedWeaponId == null ? 0 : null;
        if (selected?.SourceGame == game)
        {
            int index = Array.IndexOf(ids, selected.Id);
            if (index >= 0 && (index < 8 ? selected.ArmorAbility == null : MatchesMovieArmorAction(game, selected)))
                selectedWeaponOffset = 2 * (index + 1);
        }

        int weaponMask = 0;
        var weaponEnergy = new int[8][];
        for (int index = 0; index < 8; index++)
        {
            string id = ids[index];
            if (!session.WeaponEnergy.TryGetValue(id, out int energy))
                continue;
            weaponMask |= 1 << index;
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
