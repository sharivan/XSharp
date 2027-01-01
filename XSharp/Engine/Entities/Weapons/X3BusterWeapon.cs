using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>The X3 weapon dispatcher claims a record before the first update.
/// The gun and parent-copy routines replace only the integer coordinates.</summary>
public abstract class X3BusterWeapon : BusterWeapon
{
    private EntityReference<SnesObjectPoolController> weaponPool;
    private protected SnesObjectPoolController ShotSlots => weaponPool?.Target;
    [XSharp.Serialization.NotSerializable] private byte? storedArmImage;

    internal void SpawnFromArm(byte image)
    {
        storedArmImage = image;
        Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        // Both stored shots reserve a slot during input. X3 $01:8B99 reads
        // the integrated player coordinates when the weapon pass runs.
        if (storedArmImage is byte image && InitialDirection is { } facing && Shooter is Player player)
            Origin = player.X3WeaponLaunch(Origin, facing, image).Origin;
        storedArmImage = null;
    }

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

    // Shared by the nine original X3 player-shot records. Only initialize
    // this field when the weapon actually dispatches, never on reservation.
    protected byte SlotContactInhibitor
    {
        get => weaponPool?.Target?.Pool.ReadRetainedByte(Index, 0x30) ?? 0;
        set => weaponPool?.Target?.Pool.WriteRetainedByte(Index, 0x30, value);
    }

    protected void PublishHitbox(ushort address)
    {
        if (weaponPool?.Target is { } slots)
            slots.Pool.WriteRetainedWord(Index, 0x20, address);
    }

    protected void RetainShotVelocity()
    {
        // $02:D933 clears the lifecycle bytes, leaving both speed words.
        // A canceled reservation never ran the weapon initializer.
        if (Alive && ShotSlots is { Pool.UsesNativeSlots: true } slots && slots.Pool.TryGetOwnedSlot(Index, out _))
        {
            slots.Pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            slots.Pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
    }

    protected override void OnDeath()
    {
        weaponPool = null;
        base.OnDeath();
    }
}
