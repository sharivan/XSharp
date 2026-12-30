using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    // $07:AE4A clears the new body's count, including on a reused record.
    internal void ResetSolarCount(SoleSolar plant)
    {
        if (enemySlots != null && enemySlots.TryGetOwnedSlot(plant.Index, out _))
            enemySlots.WriteRetainedByte(plant.Index, 0x3E, 0);
    }

    internal int? SolarCount(SoleSolar plant) =>
        enemySlots != null && enemySlots.TryGetOwnedSlot(plant.Index, out _)
            ? enemySlots.ReadRetainedByte(plant.Index, 0x3E) : null;

    internal void TrackSolarShot(SoleSolar plant, SoleSolarSeeker seeker)
    {
        if (enemySlots == null || !enemySlots.TryGetOwnedSlot(plant.Index, out var slot))
            return;
        // $07:B147 records the raw parent address. Only a successful
        // request reaches the increment at $07:B183.
        seeker.ParentAddress = slot.Address;
        byte count = enemySlots.ReadRetainedByte(plant.Index, 0x3E);
        enemySlots.WriteRetainedByte(plant.Index, 0x3E, unchecked((byte)(count + 1)));
        seeker.DeathEvent += ReleaseSolarShot;
    }

    private void ReleaseSolarShot(Entity actor)
    {
        // $02:D91B debits the address even after the plant has gone.
        actor.DeathEvent -= ReleaseSolarShot;
        enemySlots.DecrementRetainedCounter(((SoleSolarSeeker)actor).ParentAddress, 0x3E);
    }
}
