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
    // MinimumY divides camera tracking from the rising pages.
    Vertical
}

public enum BackgroundInitialBand { None, Following, Rising }

/// <summary>Switches a named background between following the camera and two rising pages.</summary>
[Entity("env_background_transition")]
public sealed class BackgroundTransition : LogicalEntity
{
    [Property] public string Target { get; set; } = "";
    [field: NamedSnapshotOnly]
    [Property] public BackgroundBandMode BandMode { get; set; }
    [field: NamedSnapshotOnly]
    [Property] public int MinimumY { get; set; }
    [field: NamedSnapshotOnly]
    [Property] public BackgroundInitialBand InitialBand { get; set; }
    [field: NamedSnapshotOnly]
    [Property] public bool RiseAbove { get; set; }
    [field: NamedSnapshotOnly]
    [Property] public bool HideDuringRise { get; set; } = true;
    [field: NamedSnapshotOnly]
    [Property] public BackgroundFollowMode FollowMode { get; set; } = BackgroundFollowMode.Half;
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

    internal BackgroundFollow FindBackground()
    {
        if (string.IsNullOrEmpty(Target)) return null;
        return Engine.Entities.GetEntitiesByTargetName(Target)?.OfType<BackgroundFollow>()
            .FirstOrDefault(b => b.Alive && !b.MarkedToRemove &&
                ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(b)));
    }

    private bool HasDuplicate() => Engine.Entities.OfType<BackgroundTransition>()
        .Any(other => other != this && other.Target == Target && other.BandMode == BandMode &&
            (other.Alive || other.Spawning) && !other.MarkedToRemove &&
            ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other)));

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
        bool vertical = BandMode == BackgroundBandMode.Vertical;
        // A vertical marker can limit its lifetime to an X interval. The
        // power plant rearms at the left exit and consumes at the right.
        bool window = vertical && MaximumX > MinimumX;
        if (((gated || window) && x < MinimumX) || (previousBand == Band.None && HasDuplicate()))
        {
            RetireForProximity();
            return;
        }
        // $03:F63A exits without rearming or changing the shared layer.
        bool upper = y < MaximumY;
        if (((gated && upper || window) && x >= MaximumX) ||
            (BandMode == BackgroundBandMode.Horizontal && y < MinimumY))
        {
            Kill();
            return;
        }

        Band band;
        if (vertical)
        {
            // The two airport entrances remember opposite sides of the crossing.
            // A matching first sample must leave the checkpoint state untouched.
            if (previousBand == Band.None && InitialBand != BackgroundInitialBand.None)
            {
                previousBand = InitialBand == BackgroundInitialBand.Rising ? Band.Middle : Band.Left;
                phase = Phase.Complete;
            }
            band = (y < MinimumY) == RiseAbove ? Band.Middle : Band.Left;
        }
        else
            band = x < FirstX ? Band.Left : x < SecondX ? Band.Middle : Band.Right;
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
                    if (HideDuringRise) background.Hide();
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
                // $03:F66A clears a pending rise. $03:F734 leaves it latched.
                background.TransitionHeld = false; // $04:DCD7
                background.Change(gated ? default : background.Offset, FollowMode,
                    clearPendingRise: BandMode == BackgroundBandMode.Horizontal);
                // Immediate tracking preserves the mask, even if a rise was
                // interrupted while hidden ($88:EC21).
                if (HiddenTicks <= 0)
                {
                    phase = Phase.Complete;
                    return;
                }
                background.Hide();
                remaining = HiddenTicks;
                phase = Phase.Waiting;
                return;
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
                if (!HideDuringRise)
                {
                    phase = Phase.Complete;
                    return;
                }
                background.TransitionHeld = true; // $04:DD3B -> $00:E011
                break;
            default:
                return;
        }
        background.Show();
        phase = Phase.Complete;
    }
}
