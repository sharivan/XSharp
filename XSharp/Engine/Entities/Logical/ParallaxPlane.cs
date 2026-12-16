using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A tiled plane behind the regular background, latched on player approach.</summary>
[Entity("env_parallax_plane")]
public sealed class ParallaxPlane : LogicalEntity, IBackgroundScrollSource
{
    [Property] public string Image { get; set; }
    [Property] public int BackdropRgb { get; set; } = -1;
    [Property] public int ActivationX { get; set; }
    [Property] public int StartDelay { get; set; }
    [Property] public int BackgroundFadeOutFrames { get; set; }
    [Property] public int FadeFrames { get; set; }
    [Property] public Vector CameraScale { get; set; } = new(.5f, .5f);
    [Property] public Vector CameraOffset { get; set; }
    [Property] public Vector InitialScroll { get; set; }
    [Property] public int MaxStep { get; set; }
    [Property] public int WrapCorrection { get; set; }
    [Property] public int BackgroundSwitchFrame { get; set; } = -1;
    [Property] public Vector BackgroundOffset { get; set; }
    [Property] public int BackgroundTileBank { get; set; } = -1;
    public bool ControlsBackground => Enabled && started && BackgroundSwitchFrame >= 0 &&
        StartDelay - delay >= BackgroundSwitchFrame;
    public Vector BackgroundCameraPosition { get; private set; }
    public bool RepeatHorizontally => false;
    [Property] public int BackgroundRiseDelay { get; set; }
    [Property] public int BackgroundRiseX { get; set; }
    [Property] public int BackgroundRisePixels { get; set; }
    [Property] public Vector RestoredBackgroundOffset { get; set; }

    private int riseWait;
    private int risePixels;
    private bool rising;
    private bool restored;
    private bool started;
    private int delay;
    internal int FadeRemaining { get; private set; }
    internal int Darkness => FadeRemaining == 0 ? 0 : (int)(32L * FadeRemaining / (FadeFrames + 1L));
    internal int BackgroundDarkness
    {
        get
        {
            if (!started || BackgroundFadeOutFrames <= 0) return 0;
            if (Active) return Darkness;
            return (int)System.Math.Min(31, 31L * (StartDelay - delay) / BackgroundFadeOutFrames);
        }
    }
    internal Vector Scroll { get; private set; }
    internal bool Active => started && delay == 0;
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        started = false;
    }

    // A scene controller can restore the regular BG2 target during the defeat effect.
    [Input]
    public void RestoreBackground()
    {
        if (Active && ControlsBackground && FadeRemaining == 0)
            restored = true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Enabled && Engine.Camera != null && Engine.Player is { Alive: true } player)
        {
            bool wasActive = Active;
            Advance(player.Origin.X.Floor(), Engine.Camera.LeftTop);
            if (!wasActive && Active && BackgroundTileBank >= 0)
                Engine.BackgroundTile = BackgroundTileBank;
        }
    }

    internal void Advance(int playerX, Vector camera)
    {
        if (!started)
        {
            if (playerX < ActivationX) return;
            started = true;
            delay = System.Math.Max(0, StartDelay);
            Scroll = InitialScroll;
            FadeRemaining = System.Math.Max(0, FadeFrames);
            BackgroundCameraPosition = Vector.NULL_VECTOR;
            riseWait = System.Math.Max(0, BackgroundRiseDelay);
            risePixels = 0;
            rising = restored = false;
        }
        else if (delay > 0)
            delay--;

        int Track(int previous, int target)
        {
            if (MaxStep <= 0) return target;
            int delta = target - previous;
            int distance = System.Math.Abs(delta);
            if (distance < MaxStep) return target;
            // $39:BE40 corrects a large discontinuity by one page on each axis.
            if (WrapCorrection > 0 && distance >= WrapCorrection + MaxStep / 2)
                return target - System.Math.Sign(delta) * WrapCorrection;
            return previous + System.Math.Sign(delta) * MaxStep;
        }

        Vector Follow(Vector previous, Vector offset) => new(
            Track(previous.X.Floor(), (camera.X * CameraScale.X + offset.X).Floor()),
            Track(previous.Y.Floor(), (camera.Y * CameraScale.Y + offset.Y).Floor()));

        if (Active && FadeRemaining == 0 && !restored && BackgroundRisePixels > 0)
        {
            if (riseWait > 0)
                riseWait--;
            else if (!rising)
                rising = playerX >= BackgroundRiseX;
            else if (risePixels < BackgroundRisePixels)
                risePixels++;
        }

        // BG2 resets at the end of the blackout wait, before BG3 becomes visible.
        if (ControlsBackground && StartDelay - delay > BackgroundSwitchFrame)
        {
            var offset = restored ? RestoredBackgroundOffset : BackgroundOffset + new Vector(0, risePixels);
            BackgroundCameraPosition = Follow(BackgroundCameraPosition, offset);
        }
        if (delay > 0 || restored) return;
        Scroll = Follow(Scroll, CameraOffset);
        if (FadeRemaining > 0) FadeRemaining--;
    }
}
