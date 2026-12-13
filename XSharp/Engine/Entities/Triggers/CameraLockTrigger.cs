using System.Collections.Generic;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_camera_lock")]
public class CameraLockTrigger : BaseTrigger
{
    protected override bool TracksMountedPlayer => true;

    private List<Vector> constraints;

    public IEnumerable<Vector> Constraints => constraints;

    /// <summary>Absolute left world boundary. Null preserves the existing or legacy-extension value.</summary>
    [Property] public FixedSingle? MinimumX { get; set; }
    /// <summary>Absolute right world boundary, including the viewport width in native imports.</summary>
    [Property] public FixedSingle? MaximumX { get; set; }
    /// <summary>Absolute top world boundary. Null leaves this edge unchanged.</summary>
    [Property] public FixedSingle? MinimumY { get; set; }
    /// <summary>Absolute bottom world boundary, including the viewport height in native imports.</summary>
    [Property] public FixedSingle? MaximumY { get; set; }

    /// <summary>Reapply bounds while the player remains inside. Disable for entry only.</summary>
    [Property] public bool ReapplyWhileTouching { get; set; } = true;

    private void ApplyLimits()
    {
        var edges = (MinimumX.HasValue ? CameraConstraintEdges.Left : 0) |
            (MaximumX.HasValue ? CameraConstraintEdges.Right : 0) |
            (MinimumY.HasValue ? CameraConstraintEdges.Top : 0) |
            (MaximumY.HasValue ? CameraConstraintEdges.Bottom : 0);
        Engine.SetCameraConstraints(ConstraintOrigin, constraints,
            new CameraConstraintRequest(MinimumX ?? 0, MaximumX ?? 0, MinimumY ?? 0, MaximumY ?? 0, edges));
    }

    public Vector ConstraintOrigin => Hitbox.Center;

    public int ConstraintCount => constraints.Count;

    public CameraLockTrigger()
    {
        TouchingKind = TouchingKind.VECTOR;

        constraints = [];
    }

    protected override void OnStartTrigger(Entity obj)
    {
        base.OnStartTrigger(obj);
        if (obj is Player)
            ApplyLimits();
    }

    protected override void OnTrigger(Entity obj)
    {
        base.OnTrigger(obj);

        if (ReapplyWhileTouching && obj is Player)
            ApplyLimits();
    }

    public void AddConstraint(Vector constraint)
    {
        constraints.Add(constraint);
    }

    public void AddConstraints(IEnumerable<Vector> constraints)
    {
        this.constraints.AddRange(constraints);
    }

    public void AddConstraints(params Vector[] constraints)
    {
        this.constraints.AddRange(constraints);
    }

    public Vector GetConstraint(int index)
    {
        return constraints[index];
    }

    public bool ContainsConstraint(Vector constraint)
    {
        return constraints.Contains(constraint);
    }

    public void ClearConstraints()
    {
        constraints.Clear();
    }
}