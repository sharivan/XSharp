using System.Linq;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Switches a named background between following the camera and two rising pages.</summary>
[Entity("env_background_transition")]
public sealed class BackgroundTransition : LogicalEntity
{
    [Property] public string Target { get; set; } = "";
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

        // X2 $04:DC71. Duplicate placements and westward exits can re-enter.
        // An upper exit to the east consumes this placement.
        int x = player.Origin.X.Floor();
        bool upper = player.Origin.Y.Floor() < MaximumY;
        if (x < MinimumX || previousBand == Band.None && Engine.Entities.OfType<BackgroundTransition>()
            .Any(other => other != this && other.Target == Target && (other.Alive || other.Spawning) &&
                !other.MarkedToRemove && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other))))
        {
            RetireForProximity();
            return;
        }
        if (upper && x >= MaximumX)
        {
            Kill();
            return;
        }

        // $04:DD40 remembers even a crossing rejected by the Y test.
        var band = x < FirstX ? Band.Left : x < SecondX ? Band.Middle : Band.Right;
        if (band == previousBand && phase == Phase.Complete) return;
        var background = FindBackground();
        if (background == null || !background.Enabled) return;
        if (band != previousBand)
        {
            previousBand = band;
            if (band == Band.Left || upper)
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
                background.Change(default, BackgroundFollowMode.Half);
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
