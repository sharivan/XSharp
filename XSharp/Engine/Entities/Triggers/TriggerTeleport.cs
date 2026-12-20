using System.IO;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

public abstract class TeleportTrigger : ContactTrigger
{
    protected sealed override bool RepeatWhileTouching => false;

    protected sealed override bool Activate(Entity entity)
    {
        if (entity is Player { MountedVehicle: not null } ||
            !TryGetExit(entity, out var point, out bool preserveVelocity))
            return false;

        entity.Origin = point;
        entity.LastOrigin = entity.Origin;
        if (!preserveVelocity && entity is Sprite sprite)
        {
            sprite.Velocity = Vector.NULL_VECTOR;
            sprite.ResetExternalVelocity();
        }
        return true;
    }

    protected abstract bool TryGetExit(Entity entity, out Vector point, out bool preserveVelocity);
}

[Entity("trigger_teleport")]
public class TriggerTeleport : TeleportTrigger
{
    [Property] public string Target { get; set; }
    [Property] public Vector? Destination { get; set; }
    [Property] public bool PreserveVelocity { get; set; }
    private bool warned;

    // Use the existing configuration dictionary to keep older positional snapshots readable.
    [Property]
    public string Landmark
    {
        get => GetConfigurationValue<string>(nameof(Landmark), null);
        set => SetConfigurationValue(nameof(Landmark), value);
    }

    protected override bool TryGetExit(Entity entity, out Vector point, out bool preserveVelocity)
    {
        point = default;
        preserveVelocity = PreserveVelocity;
        var selector = Engine.EntityOutputs.Selector;
        // Source resolves the destination and landmark with the toucher as both
        // caller and activator. Outputs still originate from the trigger.
        var context = new EntityIOContext(this, entity, entity);
        Vector? destination = Destination;
        if (!string.IsNullOrWhiteSpace(Target))
        {
            try
            {
                destination = selector.FindFirst(Target, context)?.Origin;
            }
            catch (InvalidDataException error)
            {
                Warn(error.Message);
                return false;
            }
        }
        if (!destination.HasValue)
        {
            Warn($"No destination for '{Target}'.");
            return false;
        }

        point = destination.Value;
        if (!string.IsNullOrWhiteSpace(Landmark))
        {
            // An absent optional landmark falls back to the ordinary absolute exit.
            try
            {
                var marker = selector.FindFirst(Landmark, context);
                if (marker != null)
                {
                    point += entity.Origin - marker.Origin;
                    preserveVelocity = true;
                }
                else Warn($"No landmark for '{Landmark}'. Using the absolute destination.");
            }
            catch (InvalidDataException error)
            {
                Warn(error.Message);
            }
        }
        return true;
    }

    private void Warn(string reason)
    {
        if (!warned) Engine.LogWarning($"trigger_teleport '{TargetName}': {reason}", "Entity I/O");
        warned = true;
    }
}

[Entity("trigger_teleport_relative")]
public sealed class TriggerTeleportRelative : TeleportTrigger
{
    [Property] public Vector TeleportOffset { get; set; }

    protected override bool TryGetExit(Entity entity, out Vector point, out bool preserveVelocity)
    {
        point = Hitbox.Center + TeleportOffset;
        preserveVelocity = false;
        return true;
    }
}

[Entity("info_teleport_destination")]
public class TeleportDestination : LogicalEntity
{
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
    }
}

[Entity("info_landmark")]
public sealed class TeleportLandmark : TeleportDestination
{
}
