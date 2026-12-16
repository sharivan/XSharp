using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

public enum BackgroundFollowMode { Unchanged, Half, Full, HalfX, HalfY, Hold }

[Entity("env_background_follow")]
public sealed class BackgroundFollow : LogicalEntity, IBackgroundScrollSource
{
    [Property] public string CheckpointModes { get; set; } = "";
    [Property] public bool RepeatHorizontally { get; set; }
    public bool ControlsBackground => Enabled;
    public Vector BackgroundCameraPosition { get; private set; }
    public BackgroundFollowMode Mode { get; private set; }
    public Vector Offset { get; private set; }
    public override bool UpdateAfterCamera => true;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        Reset();
    }

    [Input]
    public void Reset()
    {
        var checkpoint = Engine.CurrentCheckpoint;
        BackgroundCameraPosition = checkpoint?.BackgroundPos ?? default;
        Offset = checkpoint?.ForceBackground ?? default;
        int point = checkpoint?.Point ?? 0;
        var modes = CheckpointModes?.Split(',') ?? [];
        Mode = point < modes.Length && Enum.TryParse<BackgroundFollowMode>(modes[point], true, out var mode)
            && Enum.IsDefined(mode) && mode != BackgroundFollowMode.Unchanged ? mode : BackgroundFollowMode.Half;
    }

    public void Change(Vector offset, BackgroundFollowMode mode)
    {
        Offset = offset;
        if (mode != BackgroundFollowMode.Unchanged) Mode = mode;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Enabled && Engine.Camera != null)
            BackgroundCameraPosition = Advance(BackgroundCameraPosition, Engine.Camera.LeftTop, Offset, Mode);
    }

    internal static Vector Advance(Vector previous, Vector camera, Vector offset, BackgroundFollowMode mode)
    {
        if (mode == BackgroundFollowMode.Hold) return previous;
        int x = camera.X.Floor(), y = camera.Y.Floor();
        if (mode is BackgroundFollowMode.Half or BackgroundFollowMode.HalfX) x >>= 1;
        if (mode is BackgroundFollowMode.Half or BackgroundFollowMode.HalfY) y >>= 1;
        return new Vector(Track(previous.X.Floor(), x + offset.X.Floor(), 16, 256),
            Track(previous.Y.Floor(), y + offset.Y.Floor(), 16, 256));
    }

    internal static int Track(int previous, int target, int maxStep, int page)
    {
        if (maxStep <= 0) return target;
        int delta = target - previous;
        int distance = System.Math.Abs(delta);
        if (distance < maxStep) return target;
        if (page > 0 && distance >= page + maxStep / 2)
            return target - System.Math.Sign(delta) * page;
        return previous + System.Math.Sign(delta) * maxStep;
    }
}
