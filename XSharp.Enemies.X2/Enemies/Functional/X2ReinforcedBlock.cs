using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>Weapon row $15 at $06:F6B5 is shared by the ice columns
/// and Wheel Gator's barrier. Neither is a Spin Wheel drill target.</summary>
internal abstract class X2ReinforcedBlock : X2RoomEnemy, IX2BusterTarget
{
    private long lastContact;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool ReflectCrystalHunter => true;
    protected override bool UsesSingleHitFlash => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        lastContact = -1;
        if (Engine.GetPaletteByName(Sheet) != null) PaletteName = Sheet;
    }

    ushort? IX2BusterTarget.DeferredBusterSlot(Weapon shot) =>
        AcceptShots && Engine.Player?.MountedVehicle is RabbitRideArmor armor
            ? armor.DeferredBusterSlot(this, shot) : null;

    // The Rabbit pass arbitrates a buster competing with its live fist.
    protected void CheckFirstWeapon()
    {
        if (lastContact != Engine.FrameCounter && FirstX2Weapon() is { } shot &&
            ((IX2BusterTarget)this).DeferredBusterSlot(shot) == null)
            shot.Hit(this);
    }

    // The ordinary and charged Speed Burner still have IDs $0E and $17.
    // The underwater conversion changes the actual ID to $23.
    internal static int WeaponResponse(byte id) => id switch
    {
        0x04 => 16,
        0x19 or 0x23 => 1,
        0x1A => 2,
        0x24 => 7,
        0x25 => 127,
        _ => 128
    };

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!AcceptShots || damage <= 0 || lastContact == Engine.FrameCounter) return false;
        if (attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2, NativeWeaponIndex: < 38 } weapon)
            return false;
        lastContact = Engine.FrameCounter;
        int value = WeaponResponse(weapon.NativeWeaponIndex);
        if (value == 128)
        {
            if (attacker is Weapon shot)
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
            damage = 0;
            return false;
        }
        damage = value;
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected RabbitRideArmor? OverlappingArmor()
    {
        var bounds = Hitbox.RoundOriginToFloor();
        foreach (var armor in Engine.Entities.OfType<RabbitRideArmor>())
        {
            if (!armor.Alive || armor.MarkedToRemove) continue;
            var hull = armor.Hitbox.RoundOriginToFloor();
            if (hull.Width > 0 && hull.Height > 0 && hull.Left <= bounds.Right && bounds.Left <= hull.Right &&
                hull.Top <= bounds.Bottom && bounds.Top <= hull.Bottom)
                return armor;
        }
        return null;
    }

    protected override void OnExplode() { }
}
