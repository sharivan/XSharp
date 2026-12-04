using XSharp.Interop;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;

namespace XSharp.Engine.Entities.Logical;

public delegate void LogicalLineToDistanceEvent(LogicalLineTo source, float distance);
public delegate void LogicalLineToVectorEvent(LogicalLineTo source, Vector2 vector);

/// <summary>A layout-local directed displacement sampler. Line is periodic;
/// the legacy OnChange outputs emit only changes to their own values.</summary>
[Entity("logic_line_to")]
public class LogicalLineTo : LogicalEntity
{
    private FixedSingle lastDistance;
    private Vector lastVector;
    private long nextSampleFrame;

    [Output] public event LogicalLineToVectorEvent Line;
    [Output] public event LogicalLineToDistanceEvent OnChangeDistance;
    [Output] public event LogicalLineToVectorEvent OnChangeVector;

    private Entity startEntity;
    private Entity endEntity;

    [Property]
    public Entity StartEntity { get => startEntity; set => SetStartEntity(value); }
    [Property]
    public Entity EndEntity { get => endEntity; set => SetEndEntity(value); }
    [Property]
    public Metric Metric { get; set; } = Metric.EUCLIDIAN;

    [Input]
    public void SetStartEntity(Entity entity)
    {
        startEntity = entity;
        nextSampleFrame = LifecycleFrame + 1;
    }

    [Input]
    public void SetEndEntity(Entity entity)
    {
        endEntity = entity;
        nextSampleFrame = LifecycleFrame + 1;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        ReadLine(out lastVector, out lastDistance);
        nextSampleFrame = LifecycleFrame + 1;
    }

    private bool ReadLine(out Vector vector, out FixedSingle distance)
    {
        // Unspecified endpoints use this entity, as Source Activate does.
        // Removed or cross-layout handles must never read a replacement actor.
        Entity start = StartEntity ?? this, end = EndEntity ?? this;
        var io = Engine.EntityOutputs;
        if (!io.Selector.CanTarget(start) || !io.Selector.CanTarget(end) ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(start)) ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(end)))
        {
            vector = Vector.NULL_VECTOR; distance = 0; return false;
        }
        vector = end.Origin - start.Origin;
        distance = start.Origin.DistanceTo(end.Origin, Metric);
        return true;
    }

    protected internal override void OnLayoutClockChanged(long previousFrame, long nextFrame)
    {
        base.OnLayoutClockChanged(previousFrame, nextFrame);
        nextSampleFrame = nextFrame + System.Math.Max(0, nextSampleFrame - previousFrame);
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (!Enabled || LifecycleFrame < nextSampleFrame) return;
        bool valid = ReadLine(out var vector, out var distance);
        // Source requests 0.01 seconds normally and 10 seconds for lost handles.
        // The engine's 60 Hz simulation quantizes the former to one update.
        nextSampleFrame = LifecycleFrame + (valid ? 1 : 10 * Consts.TICKRATE);
        bool distanceChanged = distance != lastDistance, vectorChanged = vector != lastVector;
        lastDistance = distance; lastVector = vector;
        Engine.EntityOutputs.RunWithContext(new(this, this, this), () =>
        {
            Line?.Invoke(this, vector.ToVector2());
            if (distanceChanged) OnChangeDistance?.Invoke(this, (float)distance);
            if (vectorChanged) OnChangeVector?.Invoke(this, vector.ToVector2());
        });
    }
}
