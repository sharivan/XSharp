namespace XSharp.Engine.Entities;

/// <summary>Authored weapon names, independent of original ROM actor columns.
/// Custom/scripting weapons can publish the same identity contract.</summary>
public readonly record struct WeaponAttackIdentity(string Weapon, string Variant = "normal");
public interface IWeaponAttackIdentity
{
    WeaponAttackIdentity AttackIdentity { get; }
}
