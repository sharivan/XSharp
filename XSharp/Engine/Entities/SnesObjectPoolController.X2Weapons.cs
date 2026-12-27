using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities;

public sealed partial class SnesObjectPoolController
{
    /// <summary>$08:D79A stops on the first eligible contact, including a
    /// reflection. Numbered X2 weapons take priority over unnumbered ones,
    /// which keep their entity order. A query never creates a pool.</summary>
    public static Weapon? FirstX2PlayerWeapon(Enemy target, bool includeOtherWeapons = false,
        Func<Weapon, bool>? overlaps = null)
    {
        var player = Engine.Player;
        if (player == null) return null;
        Weapon? selected = null;
        int first = int.MaxValue;
        for (var actor = Engine.Entities.FirstEntity; actor != null; actor = actor.next)
        {
            if (actor is not Weapon shot || !shot.Alive || shot.MarkedToRemove || shot.Shooter != player ||
                !includeOtherWeapons && shot is not INativeWeaponAttack
                    { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 }) continue;
            int order = ushort.MaxValue;
            if (X2PlayerWeaponOwner(shot) is { } slots && slots.Pool.TryGetOwnedSlot(shot.Index, out var slot))
                order = slot.Address;
            if (order >= first || !(overlaps?.Invoke(shot) ?? shot.CanHit(target))) continue;
            selected = shot;
            first = order;
            if (order == 0x10D8) break;
        }
        return selected;
    }
}
