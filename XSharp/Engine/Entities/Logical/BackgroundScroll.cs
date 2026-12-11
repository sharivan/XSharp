using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Independent background movement plus configurable camera parallax.</summary>
[Entity("env_background_scroll")]
public sealed class BackgroundScroll : LogicalEntity, IBackgroundScrollSource
{
    private Vector scrollPosition;
    private Vector cameraPosition;
    [Property] public Vector Speed { get; set; } = new(1, 0);
    [Property] public Vector CameraScale { get; set; } = new(0, 0.5f);
    [Property] public Vector InitialScroll { get; set; }
    [Property] public Vector WrapSize { get; set; } = new(8192, 0);
    [Property] public bool CheckpointHorizontalOrigin { get; set; }
    [Property] public bool RepeatHorizontally { get; set; } = true;
    [Property] public bool SampleBeforeCameraUpdate { get; set; }
    public bool ControlsBackground => Enabled;
    public Vector BackgroundCameraPosition => scrollPosition + cameraPosition;
    public override bool UpdateAfterCamera => !SampleBeforeCameraUpdate;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }
    protected override void OnSpawn()
    {
        base.OnSpawn(); KillOnOffscreen = false; CheckTouchingEntities = false; Reset();
    }
    [Input] public void Reset()
    {
        scrollPosition = InitialScroll;
        if (CheckpointHorizontalOrigin && Engine.CurrentCheckpoint != null)
            scrollPosition += new Vector(Engine.CurrentCheckpoint.BackgroundPos.X, 0);
        SampleCamera();
    }
    protected override void OnThink()
    {
        base.OnThink(); if (!Enabled) return;
        SampleCamera();
        scrollPosition += Speed;
        scrollPosition = new(WrapSize.X > 0 ? ((scrollPosition.X % WrapSize.X) + WrapSize.X) % WrapSize.X : scrollPosition.X,
            WrapSize.Y > 0 ? ((scrollPosition.Y % WrapSize.Y) + WrapSize.Y) % WrapSize.Y : scrollPosition.Y);
    }
    private void SampleCamera() => cameraPosition = Engine.Camera == null ? Vector.NULL_VECTOR :
        new Vector(Engine.Camera.Left * CameraScale.X, Engine.Camera.Top * CameraScale.Y).RoundToFloor();
}
