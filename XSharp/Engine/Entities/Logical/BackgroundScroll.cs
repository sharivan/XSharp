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
        base.OnSpawn(); KillOnOffscreen = false; Reset();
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
        base.OnThink();
        if (!Engine.HoldX2Scenery(this)) AdvanceScroll();
    }

    internal void RestoreScroll(Vector independent, Vector parallax)
    {
        scrollPosition = independent;
        cameraPosition = parallax;
    }

    internal void AdvanceScroll()
    {
        if (!Enabled) return;
        SampleCamera();
        scrollPosition = Step(scrollPosition, Speed, WrapSize);
    }

    public static Vector Step(Vector position, Vector speed, Vector wrap)
    {
        position += speed;
        return new(wrap.X > 0 ? ((position.X % wrap.X) + wrap.X) % wrap.X : position.X,
            wrap.Y > 0 ? ((position.Y % wrap.Y) + wrap.Y) % wrap.Y : position.Y);
    }
    private void SampleCamera() => cameraPosition = Engine.Camera == null ? Vector.NULL_VECTOR :
        Parallax(Engine.Camera.LeftTop, CameraScale);

    public static Vector Parallax(Vector camera, Vector scale) =>
        new Vector(camera.X * scale.X, camera.Y * scale.Y).RoundToFloor();
}
