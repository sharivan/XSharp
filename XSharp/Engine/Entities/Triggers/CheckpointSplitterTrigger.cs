using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_checkpoint_splitter")]
public class CheckpointSplitterTrigger : SplitterTrigger
{
    private EntityReference<Checkpoint> checkpoint;
    private EntityReference<Checkpoint> lastCheckpoint = null;

    [Property]
    public Checkpoint Checkpoint
    {
        get => checkpoint;
        set => checkpoint = Engine.Entities.GetReferenceTo(value);
    }

    [Property]
    public SplitterTriggerDirection CheckpointDirection
    {
        get;
        set;
    } = SplitterTriggerDirection.FORWARD;

    public Checkpoint LastCheckpoint
    {
        get => lastCheckpoint;
        private set => lastCheckpoint = Engine.Entities.GetReferenceTo(value);
    }

    public Box LastCameraConstraintBox
    {
        get;
        private set;
    }

    public int LastObjectTile
    {
        get;
        private set;
    }

    public int LastBackgroundTile
    {
        get;
        private set;
    }

    public int LastPalette
    {
        get;
        private set;
    }

    protected override void OnSpawn()
    {
        lastCheckpoint = null;
        base.OnSpawn();
    }

    protected override void OnSplitterTriggerEvent(Entity obj, SplitterTriggerDirection direction)
    {
        base.OnSplitterTriggerEvent(obj, direction);

        if (obj is not Player || Checkpoint == null || !IsCurrentCrossing(obj, direction) || !CanAffectGameplay(obj)) return;

        if (direction == CheckpointDirection)
        {
            if (Engine.CurrentCheckpoint == Checkpoint) return;
            LastObjectTile = Engine.ObjectTile;
            LastBackgroundTile = Engine.BackgroundTile;
            LastPalette = Engine.Palette;
            LastCheckpoint = Engine.CurrentCheckpoint;
            LastCameraConstraintBox = Engine.CameraConstraintsBox;
            Engine.CurrentCheckpoint = Checkpoint;
            return;
        }

        // A reverse-first crossing has no saved state. Do not roll back a
        // newer checkpoint installed by another trigger, either.
        var previous = LastCheckpoint;
        lastCheckpoint = null;
        if (previous == null || Engine.CurrentCheckpoint != Checkpoint) return;
        Engine.SetCheckpoint(previous, LastObjectTile, LastBackgroundTile, LastPalette);
        Engine.CameraConstraintsBox = LastCameraConstraintBox;
    }
}