#nullable enable annotations
using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public ArmorProfile PlayerArmor
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            RequireAssetPrecache(nameof(PlayerArmor));
            value.Validate();
            field = value;
        }
    } = ArmorProfile.Default;

    public ArmorParts PlayerArmorParts => GameManager?.Context.Armor ?? ArmorParts.None;
    public bool CanPlayerDash => PlayerArmor.CanDash(PlayerArmorParts, PlayerArmorEquipment);
    public ArmorLoadout PlayerArmorEquipment => GameManager?.Context.ArmorEquipment ??
        ArmorLoadout.FromParts(PlayerArmorParts, PlayerArmor.SourceGame ?? PlayerProfile.SourceGame ?? OriginalGame.X2);

    internal FixedSingle GetArmoredLadderSpeed(FixedSingle normalSpeed)
    {
        // An untyped legacy custom mask must keep its former physics. Native
        // profiles resolve that mask against their own family; explicit parts
        // retain their individual capability regardless of the base player.
        var equipment = GameManager?.Context.ArmorEquipment ??
            (PlayerArmor.SourceGame.HasValue || PlayerProfile.SourceGame.HasValue ? PlayerArmorEquipment : null);
        return PlayerArmor.LadderSpeed(equipment, normalSpeed);
    }

    /// <summary>Changes session equipment without loading assets during gameplay.</summary>
    public void EquipArmor(ArmorLoadout equipment)
    {
        ArgumentNullException.ThrowIfNull(equipment);
        equipment.Validate();
        var session = GameManager?.Context ?? throw new InvalidOperationException("No game session is loaded.");
        if (PlayerArmorEquipment.Arms != equipment.Arms)
            Player?.OnArmorEquipmentChanging();
        if (PlayerArmorEquipment.Body != equipment.Body)
            Player?.ResetBodyBarrier();
        if (PlayerArmorEquipment.Helmet != equipment.Helmet)
            Player?.ResetHelmetRecovery();
        if (PlayerArmorEquipment.Helmet != equipment.Helmet)
            Player?.ResetArmorTerrain();
        session.ArmorEquipment = equipment;
        SynchronizeArmorWeapons();
        Player?.RefreshEquipmentPalette();
    }

    public void EquipArmor(ArmorParts slot, ArmorPartEquipment? part)
    {
        EquipArmor(PlayerArmorEquipment.With(slot, part));
    }

    /// <summary>Pink-capsule policy: a chip requires the corresponding equipped X3 part.</summary>
    public bool TryEnhanceArmor(ArmorParts slot)
    {
        var part = PlayerArmorEquipment.Get(slot);
        if (GameManager == null || part?.Game != OriginalGame.X3 || part.Enhanced)
            return false;
        EquipArmor(slot, part with
        {
            Enhanced = true
        });
        return true;
    }

    /// <summary>An explicit mixed body uses its source game's mitigation rule.</summary>
    public FixedSingle ApplyPlayerArmorDamage(FixedSingle damage)
    {
        return GameManager?.Context.ArmorEquipment?.Body is { } body
        ? ArmorProfile.ForGame(body.Game).DamageTaken(ArmorParts.Body, damage)
        : PlayerArmor.DamageTaken(PlayerArmorParts, damage);
    }

    internal bool UsesX3HyperChipPalette => PlayerArmorEquipment is
        { Helmet: { Game: OriginalGame.X3, Enhanced: true }, Arms: { Game: OriginalGame.X3, Enhanced: true },
          Body: { Game: OriginalGame.X3, Enhanced: true }, Legs: { Game: OriginalGame.X3, Enhanced: true } } &&
        SelectedSpecialWeapon?.Id is null or HyperChargeWeaponId;

    internal string NormalPlayerPalette
    {
        get
        {
            if (Player?.PlayingX3Zero == true && precachedPalettesByName?.ContainsKey(XSharp.Engine.Entities.Player.X3ZeroBodySheet) == true)
                return XSharp.Engine.Entities.Player.X3ZeroBodySheet;
            if (SelectedSpecialWeapon?.PlayerPaletteName is { } weaponPalette)
                return weaponPalette;
            // $04:B70A..B719 overrides ordinary and Hyper Charge palettes.
            if (UsesX3HyperChipPalette && GetPaletteByName(X3CapsulePalettes.PlayerKey(0x1B8)) != null)
                return X3CapsulePalettes.PlayerKey(0x1B8);
            if (PlayerArmorParts.HasFlag(ArmorParts.Body) && PlayerArmor.BodyPaletteName is { } body)
                return body;
            if (PlayerProfile is { SourceGame: OriginalGame.X1, UsesLegacyVisualProjection: true } &&
                PlayerProfile.NormalPaletteName == Players.PlayerProfile.X1.NormalPaletteName &&
                precachedPalettesByName?.ContainsKey(XSharp.Engine.Entities.Player.X1BusterPalette) == true)
                return XSharp.Engine.Entities.Player.X1BusterPalette;
            if (PlayerProfile is { SourceGame: OriginalGame.X2, UsesLegacyVisualProjection: true } &&
                PlayerProfile.NormalPaletteName == Players.PlayerProfile.X2.NormalPaletteName &&
                precachedPalettesByName?.ContainsKey(X2BusterPalette) == true)
                return X2BusterPalette;
            return PlayerProfile.NormalPaletteName;
        }
    }

    public bool TryGrantArmor(ArmorParts part)
    {
        if (part is not (ArmorParts.Helmet or ArmorParts.Body or ArmorParts.Arms or ArmorParts.Legs))
            throw new ArgumentOutOfRangeException(nameof(part));
        if (GameManager?.Context is not { } session || session.Armor.HasFlag(part))
            return false;

        if (session.ArmorEquipment != null)
            EquipArmor(part, new(PlayerArmor.SourceGame ?? PlayerProfile.SourceGame ?? OriginalGame.X2));
        else
            session.Armor |= part;
        SynchronizeArmorWeapons();
        if (part == ArmorParts.Body)
            Player?.RefreshEquipmentPalette();
        return true;
    }
}
