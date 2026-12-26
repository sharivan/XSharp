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
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Entities.OfType<Hotarion>().Any(e => (e.Alive || e.Spawning) && !e.MarkedToRemove)) Kill();
    }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public void CollectWindows(PowerPlantWindows windows, int targetWidth, int targetHeight)
    {
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Hotarion { Alive: true, MarkedToRemove: false } light ||
                light.OriginalControl is not { Alive: true, LightPhase: 2 or 4 } control) continue;
            windows.Add(control.Left, control.RightEdge, control.LightingActive, light.ShadowOpacity,
                Engine.Camera.Width.Floor(), Engine.Camera.Height.Floor(), targetWidth, targetHeight);
        }
    }
}
