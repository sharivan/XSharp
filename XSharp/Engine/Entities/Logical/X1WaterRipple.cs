using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

// Launch Octopus, type 1 $27. One controller feeds HDMA channel five
// across the checkpoint boundary. A second placement cannot restart it.
[Entity]
public sealed class X1WaterRipple : LogicalEntity, IX1CameraEffectPlacement, IX1SmallPoolEffect
{
    public int NativeSlot { get; private set; } = -1;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    internal int Visit { get; private set; }

    internal static void PlaceMarker(BaseEngine engine, Vector position)
    {
        var ripple = engine.Entities.Create<X1WaterRipple>(new { Origin = position, SpawnOnCameraColumn = true }).Target;
        ripple.Place(respawnable: false);
    }

    public bool TryReserveEffectSlot()
    {
        if (NativeSlot >= 0 || Alive || Spawning || MarkedToRemove ||
            Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot)
            return false;
        NativeSlot = slot;
        Engine.RetainX1SmallEffectPosition(this, slot);
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Visit = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || !Enabled) return;
        if (Visit == 0)
        {
            foreach (var entity in Engine.Entities)
                if (entity is X1WaterRipple { Alive: true, MarkedToRemove: false, Visit: > 0 })
                {
                    Kill();
                    return;
                }
        }
        Visit = Visit % 64 + 1;
    }

    // $80:F50E, $86:DFA1. The first 760 background lines are plain.
    // Past that split repeat a sixteen-line indirect list, with its
    // initial index adjusted when the split has scrolled above the view.
    internal static bool CopyOffsets(int top, int visit, Span<short> offsets)
    {
        if (visit <= 0 || top + offsets.Length <= 760) return false;
        ReadOnlySpan<byte> wave = [0, 0, 1, 1, 2, 2, 3, 3, 2, 2, 1, 1, 0, 0, 0, 0];
        int first = System.Math.Max(0, 760 - top);
        offsets[..first].Clear();
        int phase = (visit - 1) / 4 + top - 760;
        for (int line = first; line < offsets.Length; line++)
            offsets[line] = wave[(phase + line) & 15];
        return true;
    }
}
