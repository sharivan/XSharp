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
        MaxTriggers = 1;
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
                TryTrigger(player);
                if (Triggered) Kill();
                return;
            }
        }
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
            RetireForProximity();
    }

    // Axis markers are evaluated by OnThink, even outside their editor rectangle.
    protected override bool CheckTouching(Entity entity) =>
        Activation == CheckpointActivation.Touch && entity is Player && base.CheckTouching(entity);

    protected override bool RepeatWhileTouching => false;

    protected override void OnStartTrigger(Entity entity)
    {
        base.OnStartTrigger(entity);
        TryTrigger(entity);
    }

    protected override bool Activate(Entity entity)
    {
        if (Triggered || entity is not Player player || Checkpoint == null)
            return false;

        RememberCheckpoint();
        if (Activation != CheckpointActivation.Touch)
            Engine.RecordRespawnCheckpoint(Checkpoint);
        else
        {
            Engine.CurrentCheckpoint = Checkpoint;
            // X1 retains the active lock until the next camera trigger.
            if (player.Physics is StrictMegaManXPhysicsProfile)
                Engine.CameraConstraintsBox = LastCameraConstraintBox;
        }
        return true;
    }
}
