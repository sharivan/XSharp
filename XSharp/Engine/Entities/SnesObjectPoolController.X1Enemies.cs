using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public sealed partial class SnesObjectPoolController
{
    // $82:8321 allocates the first free regular record. A dynamic enemy
    // has no placement, but still participates in slot order and tracing.
    // Callers using the integer-copy path inherit the previous fractions.
    public static bool TryCreateX1Enemy<T>(BaseEngine engine, Vector origin, out T actor,
        out ContentObjectSlotPool pool) where T : Enemy, new()
    {
        actor = null;
        pool = null;
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        SnesObjectPoolController slots = null;
        if (engine.UseOriginalObjectSlots && engine.CurrentGame == OriginalGame.X1)
        {
            slots = GetOrCreate(engine, 0x0E68, 64, 15, null, leaveRoomForActor: true);
            if (slots?.Pool is not { HasFree: true })
                return false;
        }
        if (!engine.Entities.TryCreate<T>(out var created))
            return false;
        actor = created.Target;
        actor.Origin = origin.RoundToFloor();
        if (slots == null)
            return true;
        if (!slots.TryReserveUntilDeath(actor, out var slot))
            throw new System.InvalidOperationException("The X1 regular slot changed during allocation.");
        actor.CameraEventSlotAddress = slot.Address;
        actor.Origin = slot.ApplyFractions(actor.Origin);
        pool = slots.Pool;
        return true;
    }
}
