using System.Linq;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

public enum BackgroundBandMode
{
    // Existing projects use X bands and remember crossings rejected by the height gate.
    GatedHorizontal,
    // MinimumY is the lower limit for the controller's lifetime.
    Horizontal,
    // MinimumY divides half-speed tracking from the rising pages.
    Vertical
}

/// <summary>Switches a named background between following the camera and two rising pages.</summary>
[Entity("env_background_transition")]
public sealed class BackgroundTransition : LogicalEntity
{
    [Property] public string Target { get; set; } = "";
    [field: NamedSnapshotOnly]
    [Property] public BackgroundBandMode BandMode { get; set; }
    [field: NamedSnapshotOnly]
    [Property] public int MinimumY { get; set; }
    [Property] public int MinimumX { get; set; }
    [Property] public int FirstX { get; set; }
    [Property] public int SecondX { get; set; }
    [Property] public int MaximumX { get; set; }
    [Property] public int MaximumY { get; set; }
    [Property] public int HiddenTicks { get; set; } = 20;
    [Property] public Vector FirstPage { get; set; }
    [Property] public Vector SecondPage { get; set; }
    [Property] public int RisePixels { get; set; } = 256;
    [Property] public int RiseStep { get; set; } = 16;
    // The receiver advances an existing rise before this frame's command.
    // Custom layouts can declare the marker before its receiver.
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 1;

    private enum Band { None, Left, Middle, Right }
    private enum Phase { Start, Waiting, FirstRise, SecondRise, Complete }
    private Band previousBand;
    private Phase phase;
    private int remaining;

    public BackgroundTransition()
    {
        SpawnOnNear = true;
        Respawnable = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        previousBand = Band.None;
        phase = Phase.Start;
    }

    private BackgroundFollow FindBackground()
    {
        if (string.IsNullOrEmpty(Target)) return null;
        return Engine.Entities.GetEntitiesByTargetName(Target)?.OfType<BackgroundFollow>()
            .FirstOrDefault(b => b.Alive && !b.MarkedToRemove &&
                ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(b)));
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.IsInterfaceEntity(this) || Engine.Player is not { Alive: true, MarkedToRemove: false } player ||
            !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player))) return;

        // Duplicate entrances rearm. X2 $03:F619 and $03:F6F9 check the
        // controller kind, so both axes may drive the same background.
        int x = player.Origin.X.Floor();
        int y = player.Origin.Y.Floor();
        bool gated = BandMode == BackgroundBandMode.GatedHorizontal;
        if (gated && x < MinimumX || previousBand == Band.None && Engine.Entities.OfType<BackgroundTransition>()
            .Any(other => other != this && other.Target == Target && other.BandMode == BandMode && (other.Alive || other.Spawning) &&
                !other.MarkedToRemove && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other))))
        {
            RetireForProximity();
            return;
        }
        // $03:F63A exits without rearming or changing the shared layer.
        bool upper = y < MaximumY;
        if (gated && upper && x >= MaximumX || BandMode == BackgroundBandMode.Horizontal && y < MinimumY)
        {
            Kill();
            return;
        }

        var band = BandMode == BackgroundBandMode.Vertical
            ? y < MinimumY ? Band.Left : Band.Middle
            : x < FirstX ? Band.Left : x < SecondX ? Band.Middle : Band.Right;
        if (band == previousBand && phase == Phase.Complete) return;
        var background = FindBackground();
        if (background == null || !background.Enabled) return;
        if (band != previousBand)
        {
            previousBand = band;
            // Only $04:DD40 remembers a crossing rejected by the Y test.
            if (!gated || band == Band.Left || upper)
            {
                if (band == Band.Middle)
                {
                    background.Hide();
                    background.RiseTo(FirstPage, RisePixels, RiseStep);
                    phase = Phase.FirstRise;
                    return;
                }
                phase = Phase.Start;
            }
        }

        switch (phase)
        {
            case Phase.Start:
                background.Hide();
                // $03:F66A clears a pending rise. $03:F734 leaves it latched.
                background.Change(gated ? default : background.Offset, BackgroundFollowMode.Half,
                    clearPendingRise: BandMode == BackgroundBandMode.Horizontal);
                remaining = HiddenTicks;
                phase = Phase.Waiting;
                if (remaining > 0) return;
                break;
            case Phase.Waiting:
                if (--remaining > 0) return;
                break;
            case Phase.FirstRise:
                if (background.Rising) return;
                background.RiseTo(SecondPage, RisePixels, RiseStep);
                phase = Phase.SecondRise;
                return;
            case Phase.SecondRise:
                if (background.Rising) return;
                break;
            default:
                return;
        }
        background.Show();
        phase = Phase.Complete;
    }
}
