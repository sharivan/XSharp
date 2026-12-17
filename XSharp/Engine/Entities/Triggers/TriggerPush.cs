using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_push")]
public class TriggerPush : BaseTrigger
{
    [Property] public Vector Push { get; set; }
    [Property] public bool OnlyMoving { get; set; }

    [Input] public void Enable() => Enabled = true;
    [Input] public void Disable() => Enabled = false;

    protected override bool CheckTouching(Entity entity)
    {
        if (entity is not Player player)
            return false;

        // Adjacent fields share an edge. Test the origin once, including only the low edges.
        var bounds = Hitbox;
        var point = player.Origin;
        return point.X >= bounds.Left && point.X < bounds.Right &&
               point.Y >= bounds.Top && point.Y < bounds.Bottom;
    }

    private void ApplyPush(Entity entity)
    {
        if (entity is not Player player || player.NoClip || player.Dying || player.PlayerSpawning ||
            player.Teleporting || player.CrossingBossDoor || player.IsCaptured || player.MountedVehicle != null ||
            player.Static || (OnlyMoving && player.Velocity == Vector.NULL_VECTOR))
            return;

        player.AddExternalVelocity(Push);
    }

    protected override void OnStartTrigger(Entity entity)
    {
        ApplyPush(entity);
        base.OnStartTrigger(entity);
    }

    protected override void OnTrigger(Entity entity)
    {
        ApplyPush(entity);
        base.OnTrigger(entity);
    }
}