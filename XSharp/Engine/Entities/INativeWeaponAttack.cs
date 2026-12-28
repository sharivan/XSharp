using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

/// <summary>Content-owned attacks can identify the original weapon-table column without a core dependency on their assembly.</summary>
public interface INativeWeaponAttack
{
    OriginalGame WeaponGame
    {
        get;
    }
    byte NativeWeaponIndex
    {
        get;
    }
    /// <summary>Custom weapon profiles may retain their configured damage instead of native table entries.</summary>
    bool UsesOriginalWeaponDamage => true;
}

/// <summary>Marks buster shots across both native adapters. Other attacks can
/// reuse column numbers without being treated as buster pellets.</summary>
public interface IBusterAttack : INativeWeaponAttack { }
