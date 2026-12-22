using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Repeating scenery with additive or half-additive three-tone animation.</summary>
[Entity("env_scrolling_overlay")]
public sealed class ScrollingOverlay : LogicalEntity, ISceneOverlayEntity
{
    [Property] public string Image { get; set; }
    [Property] public Box ActivationBounds { get; set; }
    [Property] public Box AdditionalBounds { get; set; }
    [Property] public int ScrollStep { get; set; } = -2;
    [Property] public int StartDelay { get; set; } = 32;
    [Property] public bool Snowfall { get; set; }
    [Property] public Box SustainBounds { get; set; }
    [Property] public Box PresenceBounds { get; set; }
    [Property] public int VerticalStep { get; set; }
    [Property] public int FirstTone { get; set; }
    [Property] public int SecondTone { get; set; }
    [Property] public int ThirdTone { get; set; }

    private enum SnowPhase { Waiting, Loading, Darkening, Rising, Steady, Fading, Restoring }
    private SnowPhase phase;
    private bool stopped;
    private int delay, rise, decay, previousX, previousY;
    internal int VerticalOffset { get; private set; }
    internal int Darkness => phase switch
    {
        SnowPhase.Darkening => delay >> 3,
        SnowPhase.Restoring => delay >> 3,
        _ => 0
    };
    private bool running, exiting;
    internal int Offset { get; private set; }
    public bool Visible => Snowfall
        ? phase is SnowPhase.Rising or SnowPhase.Steady or SnowPhase.Fading
        : running && rise > 0;
    internal int Intensity(int index) => System.Math.Max(1, 1 + System.Math.Max(0, rise - index) - decay);
    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    [Precache] internal static void Precache() { }

    public override bool CanSpawnFromProximity()
    {
        if (stopped || !base.CanSpawnFromProximity()) return false;
        // $04:D3E8 rejects a second instance in the same event group.
        if (Snowfall && !string.IsNullOrEmpty(TargetName))
            foreach (var other in Engine.Entities)
                if (other is ScrollingOverlay { Snowfall: true } overlay && overlay != this &&
                    overlay.TargetName == TargetName && (overlay.Alive || overlay.Spawning))
                    return false;
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        running = false;
        phase = SnowPhase.Waiting;
        delay = StartDelay;
        VerticalOffset = Offset = rise = decay = 0;
    }

    [Input]
    public void StopSnowfall()
    {
        if (!Snowfall) return;
        stopped = true;
        if (Alive || SpawnOnNear) Unplace();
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
        if (Snowfall)
        {
            AdvanceSnow(x, y, Inside(ActivationBounds), Inside(SustainBounds), Inside(PresenceBounds));
            previousX = x;
            previousY = y;
            return;
        }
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

    // X3 $03:C205..C391. A stop request is sampled only while waiting
    // or steady. Even a reversal during loading completes both color ramps.
    private void AdvanceSnow(int x, int y, bool inside, bool sustain, bool present)
    {
        if (Visible)
        {
            Offset = unchecked((ushort)(Offset + x - previousX + ScrollStep));
            VerticalOffset = unchecked((ushort)(VerticalOffset + y - previousY + VerticalStep));
        }
        switch (phase)
        {
            case SnowPhase.Waiting:
                if (stopped || !present)
                {
                    if (stopped) Kill();
                    else RetireForProximity();
                    return;
                }
                if (!inside || --delay > 0) return;
                phase = SnowPhase.Loading;
                delay = 3; // Selectors 1, 2, 3 are already resident. No emulated DMA stalls.
                break;
            case SnowPhase.Loading:
                if (--delay == 0) phase = SnowPhase.Darkening;
                break;
            case SnowPhase.Darkening:
                if (++delay == 64)
                {
                    rise = decay = 0;
                    phase = SnowPhase.Rising;
                }
                break;
            case SnowPhase.Rising:
                if (++rise == 30) phase = SnowPhase.Steady;
                break;
            case SnowPhase.Steady:
                if (stopped || !sustain) phase = SnowPhase.Fading;
                break;
            case SnowPhase.Fading:
                if (++decay == 30)
                {
                    phase = SnowPhase.Restoring;
                    delay = 63;
                }
                break;
            case SnowPhase.Restoring:
                if (--delay < 0)
                {
                    phase = SnowPhase.Waiting;
                    delay = 60;
                }
                break;
        }
    }

    internal Color SnowTone(int target)
    {
        int Component(int shift) => System.Math.Max(1,
            System.Math.Min((target >> shift) & 31, 1 + rise) - decay) * 255 / 31;
        return new Color(Component(0), Component(5), Component(10), 128);
    }

    public void RenderSceneOverlay(IRenderTarget target)
    {
        if (!Enabled || !Visible) return;
        if (Snowfall)
            Engine.DrawSnowOverlay(Image, Offset, VerticalOffset, SnowTone(FirstTone), SnowTone(SecondTone), SnowTone(ThirdTone));
        else
            Engine.DrawSceneryOverlay(Image, Offset, Intensity(0), Intensity(4), Intensity(5));
    }
}
