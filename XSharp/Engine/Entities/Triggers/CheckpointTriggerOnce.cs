using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

public enum CheckpointActivation
{
    Touch, PastX, AtOrBeforeX, PastY, AtOrBeforeY
}

[Entity("trigger_checkpoint_once")]
public class CheckpointTriggerOnce : Trigger
{
    private EntityReference<Checkpoint> checkpoint;
    private EntityReference<Checkpoint> lastCheckpoint = null;

    [Property]
    public Checkpoint Checkpoint
    {
        get => checkpoint;
        set => checkpoint = value;
    }

    public bool Triggered
    {
        get;
        private set;
    } = false;

    public Checkpoint LastCheckpoint => lastCheckpoint;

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

    [Property]
    public CheckpointActivation Activation
    {
        get => GetConfigurationValue(nameof(Activation), CheckpointActivation.Touch);
        set => SetConfigurationValue(nameof(Activation), value);
    }

    protected override bool AutomaticallyRetireOffscreen => Activation == CheckpointActivation.Touch;

    public CheckpointTriggerOnce()
    {
        TouchingKind = TouchingKind.VECTOR;
    }

    private void RememberCheckpoint()
    {
        Triggered = true;
        LastObjectTile = Engine.ObjectTile;
        LastBackgroundTile = Engine.BackgroundTile;
        LastPalette = Engine.Palette;
        lastCheckpoint = Engine.CurrentCheckpoint;
        LastCameraConstraintBox = Engine.CameraConstraintsBox;
    }

    protected override void OnThink()
    {
        base.OnThink();
        var mode = Activation;
        if (mode == CheckpointActivation.Touch || Triggered) return;
        if (Checkpoint == null || Engine.CurrentCheckpoint?.Point >= Checkpoint.Point)
        {
            Kill();
            return;
        }
        if (Enabled && Engine.Player is { Alive: true } player)
        {
            // Type 2/$0B compares the integer coordinate before testing the camera margin.
            bool vertical = mode is CheckpointActivation.PastY or CheckpointActivation.AtOrBeforeY;
            bool past = vertical ? player.Origin.Y.Floor() > Origin.Y.Floor() : player.Origin.X.Floor() > Origin.X.Floor();
            if (past == (mode is CheckpointActivation.PastX or CheckpointActivation.PastY))
            {
                RememberCheckpoint();
                Engine.RecordRespawnCheckpoint(Checkpoint);
                Kill();
                return;
            }
        }
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
            RetireForProximity();
    }

    protected override void OnStartTrigger(Entity obj)
    {
        base.OnStartTrigger(obj);

        if (!Triggered && obj is Player && Activation == CheckpointActivation.Touch && Checkpoint != null)
        {
            RememberCheckpoint();
            Engine.CurrentCheckpoint = Checkpoint;
            // Crossing the X1 checkpoint updates the respawn location.
            // The active camera locks survive until the next lock trigger.
            if (obj is Player { Physics: StrictMegaManXPhysicsProfile })
                Engine.CameraConstraintsBox = LastCameraConstraintBox;
        }
    }
}