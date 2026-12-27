using XSharp.Engine;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal byte TubamailCount { get; private set; }

    internal void SpawnGeneratedTubamail(TubamailS generator)
    {
        // $08:F844 increments the shared count before $00:DAE5. A failed
        // reservation has no child to run the decrement at $08:F9FD.
        unchecked { TubamailCount++; }
        if (!enemySlots.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;

        var child = Engine.Entities.Create<Tubamail>().Target;
        if (!enemySlots.TryAllocate(child.Index, out var slot))
            throw new InvalidOperationException("Tubamail child allocation changed.");
        // $08:F85C/F865 replace only the integer coordinates. $00:D1C6
        // still visits higher-address slots on this same enemy pass.
        child.Origin = slot.ApplyFractions(generator.Origin + (0, -4));
        child.SetupOnRelease = LinkedEnemyPriority(child) > generator.ControllerPriority;
        child.DeathEvent += RetireGeneratedTubamail;
        child.Spawn();
    }

    private void RetireGeneratedTubamail(Entity actor)
    {
        actor.DeathEvent -= RetireGeneratedTubamail;
        unchecked { TubamailCount--; }
        enemySlots.Release(actor.Index, actor.Origin);
    }
}
