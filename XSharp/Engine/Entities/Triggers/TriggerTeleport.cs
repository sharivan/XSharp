using System.IO;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_teleport")]
public class TriggerTeleport : ContactTrigger
{
    [Property] public string Target { get; set; }
    [Property] public Vector? Destination { get; set; }
    [Property] public bool PreserveVelocity { get; set; }
    private bool warned;

    protected override bool RepeatWhileTouching => false;

    protected override bool Activate(Entity entity)
    {
        Vector? point = Destination;
        if (!string.IsNullOrWhiteSpace(Target))
        {
            try
            {
                point = Engine.EntityOutputs.Selector.FindFirst(Target, new(this, entity, this))?.Origin;
            }
            catch (InvalidDataException error)
            {
                return Report(error.Message);
            }
        }
        if (!point.HasValue)
            return Report($"No destination for '{Target}'.");
        if (entity is Player { MountedVehicle: not null }) return false;

        entity.Origin = point.Value;
        entity.LastOrigin = entity.Origin;
        if (!PreserveVelocity && entity is Sprite sprite)
        {
            sprite.Velocity = Vector.NULL_VECTOR;
            sprite.ResetExternalVelocity();
        }
        return true;
    }

    private bool Report(string reason)
    {
        if (!warned) Engine.LogWarning($"trigger_teleport '{TargetName}': {reason}", "Entity I/O");
        warned = true;
        return false;
    }
}

[Entity("info_teleport_destination")]
public sealed class TeleportDestination : LogicalEntity
{
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
    }
}
