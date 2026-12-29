using System.Linq;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A native arrival may own an unmodified camera intro in its
/// own stage. An authored intro or an unavailable owner keeps its pan.</summary>
public interface ICameraIntroArrival : IStageArrival
{
    bool TryClaim(CameraIntro intro);
}

/// <summary>Pan before READY, then start gameplay from a different checkpoint.</summary>
[Entity("logic_camera_intro")]
public sealed class CameraIntro : LogicalEntity
{
    [Property] public int StartPoint { get; set; }
    [Property] public int DestinationPoint { get; set; } = 1;
    [Property] public int PixelsPerFrame { get; set; } = 2;
    [Property] public bool AllowSkip { get; set; } = true;
    public bool Playing { get; private set; }
    private int cameraX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    internal bool TryBegin()
    {
        if (!Alive || !Enabled || MarkedToRemove || Engine.IsInterfaceEntity(this) ||
            Engine.CurrentCheckpoint?.Point != StartPoint ||
            DestinationPoint == StartPoint || DestinationPoint < 0 || DestinationPoint >= Engine.Checkpoints.Count ||
            PixelsPerFrame <= 0)
            return false;
        if (!Engine.Editing)
            foreach (var owner in Engine.Entities)
                if (owner.Alive && !owner.MarkedToRemove && !Engine.IsInterfaceEntity(owner) &&
                    owner is ICameraIntroArrival scene && scene.TryClaim(this))
                    return false;
        cameraX = Engine.CurrentCheckpoint.CameraPos.X.Floor();
        Playing = true;
        return true;
    }

    internal static int Step(int current, int destination, int speed)
        => current + System.Math.Clamp(destination - current, -speed, speed);

    protected override void OnThink()
    {
        base.OnThink();
        if (!Playing || Engine.IsInterfaceEntity(this)) return;
        Checkpoint destination = Engine.Checkpoints[DestinationPoint];
        int target = destination.CameraPos.X.Floor();
        cameraX = Step(cameraX, target, PixelsPerFrame);
        if (cameraX != target && Enabled && !(AllowSkip && Engine.IntroSkipRequested))
        {
            Engine.Camera.LeftTop = new Vector(cameraX, Engine.CurrentCheckpoint.CameraPos.Y);
            return;
        }
        Playing = false;
        Engine.CurrentCheckpoint = destination;
        Engine.Camera.LeftTop = destination.CameraPos;
        foreach (var driver in Engine.Entities.OfType<BackgroundFollow>())
            if (!Engine.IsInterfaceEntity(driver)) driver.Reset();
        foreach (var scanner in Engine.Entities.OfType<CameraEventSpawner>())
            if (!Engine.IsInterfaceEntity(scanner)) scanner.RestartScan();
        Kill();
        Engine.ShowReadyHUD();
    }
}
