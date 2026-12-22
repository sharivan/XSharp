using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>The X3 weapon dispatcher claims a record before the first update.
/// The gun and parent-copy routines replace only the integer coordinates.</summary>
public abstract class X3BusterWeapon : BusterWeapon
{
    private EntityReference<SnesObjectPoolController> weaponPool;

    public override void Spawn()
    {
        base.Spawn();
        if (Engine.X3WeaponPool() is not { } slots) return;
        if (!slots.TryReserveUntilDeath(this, out var slot))
        {
            Kill();
            return;
        }
        weaponPool = Engine.Entities.GetReferenceTo(slots);
        Origin = slot.ApplyFractions(Origin);
    }

    protected Vector WithSlotFractions(Vector muzzle) => weaponPool?.Target != null
        ? muzzle.RoundToFloor() + (Origin - PixelOrigin) : muzzle;

    protected void PublishHitbox(ushort address)
    {
        if (weaponPool?.Target is { } slots)
            slots.Pool.WriteRetainedWord(Index, 0x20, address);
    }

    protected override void OnDeath()
    {
        weaponPool = null;
        base.OnDeath();
    }
}
