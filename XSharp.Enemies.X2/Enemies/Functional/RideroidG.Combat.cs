using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class RideroidG : IX2BusterTarget
{
    [NamedSnapshotOnly] private long resistanceThrough = -1;

    // $03:9D5C installs a temporary contact descriptor at $06:CDA8,
    // $06:CDAC or $06:CDB0. $08:D865 keeps equality on both axes.
    internal static bool FistTouches(Vector origin, int signedReach, Box victim)
    {
        int radius = System.Math.Abs(signedReach) == 37 ? 13 : 9;
        int x = origin.X.Floor() + signedReach;
        int y = origin.Y.Floor() + 4;
        var target = victim.RoundOriginToFloor();
        return target.Width > 0 && target.Height > 0 &&
            x - radius <= target.Right && target.Left <= x + radius &&
            y - 7 <= target.Bottom && target.Top <= y + 7;
    }

    // $03:985A makes one weapon query, after the pilot's action.
    ushort? IX2BusterTarget.DeferredBusterSlot(Weapon shot) =>
        motion != null && Engine.Player?.MountedVehicle is RabbitRideArmor armor
            ? armor.DeferredBusterSlot(this, shot) : null;

    public override bool ReflectCrystalHunter => !ArmorOnly;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (motion != null && damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } weapon)
        {
            // $03:9850 calls $00:D859 before $08:D7A8 reads +0E. A
            // retained pilot outside this window leaves the weapon alone.
            if (cameraPriority != 0 && !X2ActorCulling.IsInsideDrawWindow(
                Origin.X.Floor(), Origin.Y.Floor(), Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
                return false;

            // Both rows use the reflection handler at column $07. A numeric
            // zero still acknowledges the shot without reporting a fresh hit.
            if (weapon.NativeWeaponIndex == 7)
            {
                if (attacker is Weapon shot)
                {
                    shot.ReflectionSoundGame = SoundGame;
                    shot.Reflect();
                }
                damage = 0;
                return false;
            }
            if (WeaponDamage(weapon.NativeWeaponIndex, FrameCounter <= resistanceThrough) == 0)
            {
                if (attacker is Weapon shot)
                    NotifyBlockedWeapon(shot);
                else if (attacker is RabbitRideArmor armor)
                    armor.NotifySurvivingPunchContact();
                damage = 0;
                return false;
            }
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (motion != null && damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } weapon &&
            WeaponDamage(weapon.NativeWeaponIndex, FrameCounter <= resistanceThrough) is int amount)
            return amount;
        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        // $03:989D writes six, then $03:9D8D decrements immediately. Five
        // more receiver visits use row five. A positive hit restarts it.
        if (motion?.Mounted == true && Health > 0 && damage > 0 &&
            attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 })
            resistanceThrough = FrameCounter + 5;

        // $03:985E exits on lethal damage. Surviving hits still reach
        // $03:98B7 and check the independent hull contact this visit.
        if (motion != null && Health > 0 && attacker is RabbitRideArmor { PunchActive: true } armor)
            armor.ResolveBodyContact(this);
    }

    // $08:DAB9 selects $06:F4C8 (row 3) or $06:F430 (row 5).
    internal static int? WeaponDamage(int column, bool resistant)
    {
        if (column is < 0 or >= 38 or 7)
            return null;
        if (resistant)
            return column switch { 4 => 8, 29 => 1, _ => 0 };
        return column switch
        {
            0 or 16 => 3,
            1 or 6 or 12 or 13 or 14 or 17 or 22 or 28 => 5,
            2 or 29 or 33 => 10,
            3 => 8,
            4 or 15 => 48,
            5 or 11 => 4,
            8 => 2,
            9 or 24 or 27 or 30 => 15,
            10 => 25,
            18 or 31 or 32 or 34 => 30,
            19 => 50,
            20 or 21 or 23 or 35 => 1,
            25 => 16,
            26 => 32,
            36 => 7,
            37 => 127,
            _ => null
        };
    }
}
