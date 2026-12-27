using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

public sealed partial class PlayerWeaponController : IX2DustEmitter
{
    void IX2DustEmitter.EmitRisingDust(Vector origin)
    {
        if (!EnableNativeDust || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;

        // $07:AB7F calls $00:DA97 before either $08:CB42. A rejected
        // allocation leaves the random stream untouched.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        NativeWallSlideDust dust = Engine.Entities.Create<NativeWallSlideDust>();
        if (!pool.TryAllocate(dust.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during rising dust emission.");
        int x = origin.X.Floor() + (Engine.RNG.NextValue() & 15) - 8;
        int y = origin.Y.Floor() + (Engine.RNG.NextAccumulatorValue() & 31) - 16;
        dust.Origin = (x, y);
        dust.AssignSlot(slot, rising: true);
        dust.Spawn();
    }
}
