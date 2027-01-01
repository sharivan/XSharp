using System.Collections.Generic;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[System.Flags]
public enum PushExclusions
{
    None = 0,
    WallJump = 1,
    WallSlide = 2,
    GroundArmFiring = 4,
    Ladder = 8
}

[Entity("trigger_push")]
public class TriggerPush : EntryTrigger
{
    [XSharp.Serialization.NotSerializable]
    private List<(Player Player, Vector Delta)> pendingDisplacements;

    protected internal override bool UpdateBeforePlayerMotion => !UpdateAfterCamera;
    public override bool UpdateAfterCamera => DisplaceAfterCamera && !PushOnce;

    /// <summary>Sample continuous pushes after camera movement and displace directly, bypassing the velocity sweep.</summary>
    [Property]
    public bool DisplaceAfterCamera
    {
        get => GetConfigurationValue(nameof(DisplaceAfterCamera), false);
        set => SetConfigurationValue(nameof(DisplaceAfterCamera), value);
    }

    [Property] public Vector Push { get; set; }
    [Property] public bool OnlyMoving { get; set; }

    /// <summary>Apply a single impulse to stored velocity instead of a continuous external force.</summary>
    [Property]
    public bool PushOnce
    {
        get => GetConfigurationValue(nameof(PushOnce), false);
        set => SetConfigurationValue(nameof(PushOnce), value);
    }

    [Property]
    public PushExclusions ExcludedStates
    {
        get => GetConfigurationValue(nameof(ExcludedStates), PushExclusions.None);
        set => SetConfigurationValue(nameof(ExcludedStates), value);
    }

    protected override bool AcceptsActor(Entity entity) => entity is Player;

    protected override bool CheckTouching(Entity entity)
    {
        if (!Enabled || entity is not Player player)
            return false;

        // Adjacent fields share an edge. Test the origin once, including only the low edges.
        var bounds = Hitbox;
        var point = player.Origin;
        return point.X >= bounds.Left && point.X < bounds.Right &&
               point.Y >= bounds.Top && point.Y < bounds.Bottom && PassesFilter(player);
    }

    protected override bool Activate(Entity entity)
    {
        if ((PushOnce && Triggers != 0) || entity is not Player player || Push == Vector.NULL_VECTOR || player.Health <= 0 ||
            player.NoClip || player.Dying || player.PlayerSpawning || player.StageExitActive ||
            player.CrossingBossDoor || player.IsCaptured || player.MountedVehicle != null ||
            player.Static || (OnlyMoving && player.Velocity == Vector.NULL_VECTOR))
            return false;

        var excluded = ExcludedStates;
        if (((excluded & PushExclusions.WallJump) != 0 && player.State == PlayerState.WALL_JUMP) ||
            ((excluded & PushExclusions.WallSlide) != 0 && player.WallSliding) ||
            ((excluded & PushExclusions.GroundArmFiring) != 0 && player.IsGroundArmFiring) ||
            ((excluded & PushExclusions.Ladder) != 0 && player.OnLadder))
            return false;

        if (PushOnce) player.Velocity += Push;
        else if (DisplaceAfterCamera) (pendingDisplacements ??= []).Add((player, Push));
        else player.AddExternalVelocity(Push);
        return true;
    }

    protected override void OnFrame()
    {
        pendingDisplacements?.Clear();
        base.OnFrame();
    }

    protected override void OnPostThink()
    {
        // Sample all adjacent volumes before any of them moves the player into another strip.
        if (pendingDisplacements is { Count: > 0 })
        {
            foreach (var (player, delta) in pendingDisplacements)
                if (player.Alive && !player.MarkedToRemove && !player.StageExitActive && player.MountedVehicle == null &&
                    Engine.EntityLayout(player) == Engine.EntityLayout(this))
                    player.Origin += delta;
            pendingDisplacements.Clear();
        }
        base.OnPostThink();
    }

    protected override void OnTrigger(Entity entity)
    {
        // Retain the caller for queued outputs, just like trigger_once.
        if (PushOnce) Disable();
        base.OnTrigger(entity);
    }
}
