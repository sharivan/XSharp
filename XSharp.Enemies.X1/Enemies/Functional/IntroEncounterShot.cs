using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// Vile's $16 and Zero's $1C occupy different banks but both write the
// integer muzzle words before the first projectile dispatch. Keep the
// actual allocating bank. Neither shot is a camera-event placement.
internal abstract class IntroEncounterShot : Sprite
{
    private EntityReference<SnesObjectPoolController> bank;

    internal bool TryReserve(SnesObjectPoolController slots, out SnesObjectSlot slot)
    {
        if (!slots.TryReserveUntilDeath(this, out slot))
            return false;
        if (Engine.CurrentGame == OriginalGame.X1 && slots.Pool.UsesNativeSlots)
        {
            bank = slots;
            Velocity = new Vector(
                FixedSingle.FromSubpixels(unchecked((short)slots.Pool.ReadRetainedWord(Index, 0x1A))),
                FixedSingle.FromSubpixels(-unchecked((short)slots.Pool.ReadRetainedWord(Index, 0x1C))));
            OnReserve(slots.Pool);
        }
        return true;
    }

    protected abstract void OnReserve(ContentObjectSlotPool pool);

    protected ContentObjectSlotPool ShotRecord =>
        bank?.Target is { Pool.UsesNativeSlots: true } slots && slots.Pool.TryGetOwnedSlot(Index, out _)
            ? slots.Pool : null;

    protected override void OnDeath()
    {
        // Following X or waiting on impact does not change the speed words.
        if (Alive && ShotRecord is { } pool)
        {
            pool.WriteRetainedWord(Index, 0x1A, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            pool.WriteRetainedWord(Index, 0x1C, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
        }
        bank = null;
        base.OnDeath();
    }
}
