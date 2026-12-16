using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Repeating additive scenery with a staggered three-tone intensity envelope.</summary>
[Entity("env_scrolling_overlay")]
public sealed class ScrollingOverlay : LogicalEntity, ISceneOverlayEntity
{
    [Property] public string Image { get; set; }
    [Property] public Box ActivationBounds { get; set; }
    [Property] public Box AdditionalBounds { get; set; }
    [Property] public int ScrollStep { get; set; } = -2;
    [Property] public int StartDelay { get; set; } = 32;
    private int delay, rise, decay, previousX;
    private bool running, exiting;
    internal int Offset { get; private set; }
    internal bool Visible => running && rise > 0;
    internal int Intensity(int index) => System.Math.Max(1, 1 + System.Math.Max(0, rise - index) - decay);
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        running = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Enabled && Engine.Camera != null)
            Advance(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
    }

    internal void Advance(int x, int y)
    {
        bool Inside(Box b) => x >= b.Left && x < b.Right && y >= b.Top && y < b.Bottom;
        bool inside = Inside(ActivationBounds) || Inside(AdditionalBounds);
        if (!running)
        {
            if (!inside) return;
            running = true;
            exiting = false;
            delay = StartDelay;
            previousX = x;
            Offset = rise = decay = 0;
            return;
        }
        if (delay > 0)
        {
            previousX = x;
            delay--;
            return;
        }

        // $04:E2CE increments the three shades on updates 0, 4 and 5.
        // Once started, both ramps run to completion even on a boundary reversal.
        if (rise < 12) rise++;
        else if (!exiting) exiting = !inside;
        else if (++decay >= 16) running = false;
        Offset = unchecked((ushort)(Offset + x - previousX + ScrollStep));
        previousX = x;
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (Enabled && Visible)
            Engine.DrawSceneryOverlay(Image, Offset, Intensity(0), Intensity(4), Intensity(5));
    }
}
