using System;
using XSharp.Engine.Games;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private ArmorProfile playerArmor = ArmorProfile.Default;

    public ArmorProfile PlayerArmor
    {
        get => playerArmor;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            RequireAssetPrecache(nameof(PlayerArmor));
            value.Validate();
            playerArmor = value;
        }
    }

    public ArmorParts PlayerArmorParts => GameManager?.Context.Armor ?? ArmorParts.None;
    internal string NormalPlayerPalette => PlayerArmorParts.HasFlag(ArmorParts.Body)
        ? PlayerArmor.BodyPaletteName ?? PlayerProfile.NormalPaletteName
        : PlayerProfile.NormalPaletteName;

    public bool TryGrantArmor(ArmorParts part)
    {
        if (part is not (ArmorParts.Helmet or ArmorParts.Body or ArmorParts.Arms or ArmorParts.Legs))
            throw new ArgumentOutOfRangeException(nameof(part));
        if (GameManager?.Context is not { } session || session.Armor.HasFlag(part))
            return false;

        session.Armor |= part;
        if (part == ArmorParts.Body) Player?.RefreshEquipmentPalette();
        return true;
    }
}
