using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IRideChaserEffects
{
    void IRideChaserEffects.BreakVehicle(Vector origin) => BreakChaser(origin, null);

    void IRideChaserEffects.Burst(Vector origin) => SpawnSilentExplosion(origin);

    // $02:A6B2 and $02:AA73. A full batch keeps prior allocations.
    // The sixteen randomized subtypes each cost one draw after admission.
    // Launch velocities are chosen by $01:F068 in the later small pass.
    internal static void BreakChaser(Vector origin, Direction? pilot)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        int requests = pilot.HasValue ? 22 : 19;
        for (int i = 0; i < requests && pool.HasFree && Engine.Entities.TryCreate<X2EnemyDebris>(out var created); i++)
        {
            var fragment = created.Target;
            if (!pool.TryAllocate(fragment.Index, out var slot))
                throw new InvalidOperationException("The checked Cheval debris slot became unavailable.");
            fragment.AssignNativeSlot(slot);
            fragment.FragmentSubtype = (byte) (i switch
            {
                < 3 => 0xA4 - i,
                < 19 => 0xA0 + (Engine.RNG.NextValue() & 1),
                _ => 0xF9 - (i - 19)
            });
            fragment.Origin = slot.ApplyFractions(origin);
            fragment.Spawn();
            fragment.Direction = i < 19 ? Direction.RIGHT : pilot.Value;
        }
    }
}
