using System.Collections.Generic;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_hurt")]
public class TriggerHurt : ContactTrigger
{
    private readonly Dictionary<int, long> nextDamage = [];

    /// <summary>Health units per pulse. The receiver handles armor and immunity.</summary>
    [Property] public FixedSingle Damage { get; set; } = 1;
    [Property] public double DamageInterval { get; set; } = 0.5;

    protected override void OnSpawn()
    {
        nextDamage.Clear();
        base.OnSpawn();
    }

    protected override void ClearContacts()
    {
        base.ClearContacts();
        nextDamage.Clear();
    }

    protected override bool Activate(Entity entity)
    {
        if (Damage <= 0 || entity is not Sprite victim ||
            nextDamage.TryGetValue(entity.Index, out long next) && FrameCounter < next)
            return false;

        nextDamage[entity.Index] = FrameCounter + RefireFrames(DamageInterval);
        // Use the same environmental damage path as spikes.
        var before = victim.Health;
        victim.Hurt(victim, Damage);
        return victim.Health < before;
    }

    protected override void OnStopTrigger(Entity entity)
    {
        nextDamage.Remove(entity.Index);
        base.OnStopTrigger(entity);
    }
}
