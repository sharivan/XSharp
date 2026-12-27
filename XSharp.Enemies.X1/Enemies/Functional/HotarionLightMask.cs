using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Both fireflies share the stage color window. Neither one owns a
/// black overlay or an independent fixed color.</summary>
public sealed class HotarionLightMask : Entity, IPowerPlantWindowSource
{
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal X1HotarionWindowScratch? Scratch { get; private set; }

    internal X1HotarionWindowScratch GetScratch()
    {
        if (Scratch != null) return Scratch;

        // Legacy saves retained each published pair but no last-writer identity.
        // Use ordinary same-priority slot order only when the shared bytes are
        // missing. Current snapshots can retain a writer that already retired.
        var last = Engine.Entities.OfType<Hotarion>()
            .Where(e => e.Alive && !e.MarkedToRemove &&
                e.OriginalControl is { Alive: true, LightPhase: 2 or 4 })
            .MaxBy(e => e.Index);
        return Scratch = new X1HotarionWindowScratch(last?.OriginalControl);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn(); CheckTouchingEntities = false; KillOnOffscreen = SpawnOnNear = Respawnable = false;
    }
    // The NMI delivers the previous update's HDMA tables, including the last
    // pair owned by a firefly that will retire during the actor dispatch.
    // Keep unscaled edges so redraws can use a different render target.
    private const int Rows = 224;
    private const int PairSize = 2 * Rows + 1; // left, right, opacity
    [XSharp.Serialization.NamedSnapshotOnly] private byte[]? displayedPairs;
    [XSharp.Serialization.NamedSnapshotOnly] private int pairCount;
    [XSharp.Serialization.NamedSnapshotOnly] private bool displayedGate;

    private IEnumerable<Hotarion> Sources() => Engine.Entities.OfType<Hotarion>()
        .Where(light => light.Alive && !light.MarkedToRemove &&
            light.OriginalControl is { Alive: true, LightPhase: 2 or 4 });

    protected override bool OnPreThink()
    {
        if (!base.OnPreThink()) return false;
        displayedPairs ??= new byte[2 * PairSize];
        pairCount = 0;
        displayedGate = false;
        foreach (var light in Sources())
        {
            var control = light.OriginalControl;
            int offset = pairCount++ * PairSize;
            if (offset + PairSize > displayedPairs.Length)
                Array.Resize(ref displayedPairs, offset + PairSize);
            control.Left.AsSpan(0, Rows).CopyTo(displayedPairs.AsSpan(offset));
            control.RightEdge.AsSpan(0, Rows).CopyTo(displayedPairs.AsSpan(offset + Rows));
            displayedPairs[offset + 2 * Rows] = light.ShadowOpacity;
            displayedGate |= control.LightingActive;
        }
        return true;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (pairCount == 0 && !Engine.Entities.OfType<Hotarion>().Any(e => (e.Alive || e.Spawning) && !e.MarkedToRemove))
            Kill();
    }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public void CollectWindows(PowerPlantWindows windows, int targetWidth, int targetHeight)
    {
        int width = Engine.Camera.Width.Floor(), height = Engine.Camera.Height.Floor();
        if (displayedPairs == null)
        {
            // Before the first dispatch, or when an older snapshot has no
            // presentation state, only the current CPU pairs are available.
            foreach (var light in Sources())
            {
                var control = light.OriginalControl;
                windows.Add(control.Left, control.RightEdge, control.LightingActive, light.ShadowOpacity,
                    width, height, targetWidth, targetHeight);
            }
            return;
        }

        if (pairCount == 0) return;
        // $87:A749 also writes $2130 directly on entry. $87:A970 only clears
        // its shadow on exit, so the gate cannot close until the next NMI.
        bool gate = displayedGate || Sources().Any(light => light.OriginalControl.LightingActive);
        for (int pair = 0; pair < pairCount; pair++)
        {
            int offset = pair * PairSize;
            windows.Add(displayedPairs.AsSpan(offset, Rows), displayedPairs.AsSpan(offset + Rows, Rows),
                gate, displayedPairs[offset + 2 * Rows], width, height, targetWidth, targetHeight);
        }
    }
}
