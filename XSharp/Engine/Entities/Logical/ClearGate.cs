using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

[Entity("logic_clear_gate")]
public sealed class ClearGate : LogicalEntity
{
    [Property] public int TopMap { get; set; }
    [Property] public int MiddleMap { get; set; }
    [Property] public int BottomMap { get; set; }
    [Property] public int CameraRight { get; set; }
    [Property] public int RespawnPoint { get; set; } = -1;

    private int delay;
    private int row;

    public ClearGate()
    {
        SpawnOnNear = true;
        Respawnable = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        delay = row = 0;
    }

    private bool Occupied()
    {
        foreach (var actor in Engine.Entities)
        {
            if (Engine.IsInterfaceEntity(actor)) continue;
            if (actor is SnesObjectPoolController { StartAddress: 0x0E68, SlotSize: 64, Capacity: 15 } slots
                && slots.Pool.FreeCount < slots.Capacity)
                return true;
            if (actor is Enemy && (actor.Alive || actor.Spawning) && !actor.MarkedToRemove)
                return true;
        }
        return false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.IsInterfaceEntity(this)) return;
        var bounds = Engine.CameraConstraintsBox;
        if (delay == 0)
        {
            if (RespawnPoint >= 0 && Engine.CurrentCheckpoint?.Point >= RespawnPoint)
            {
                int left = ((int)Origin.X.Floor() + 16) & ~15;
                Engine.CameraConstraintsBox = new Box(left, bounds.Top, bounds.Right - left, bounds.Height);
                Kill();
                return;
            }
            if (!Occupied()) delay = 60;
            return;
        }
        if (--delay > 1) return;

        var position = Origin + new Vector(0, row * 16);
        // The map and checkpoint are already committed on the visit
        // before the new explosion is drawn and the camera can advance.
        if (delay == 1)
        {
            int map = row switch { 0 => TopMap, 1 => MiddleMap, _ => BottomMap };
            Engine.World.ForegroundLayout.SetMapLocal(position,
                Engine.ResolveLevelMap("ForegroundTilemap", map));
            if (row == 2 && RespawnPoint >= 0 && RespawnPoint < Engine.Checkpoints.Count)
                Engine.RecordRespawnCheckpoint(Engine.Checkpoints[RespawnPoint]);
            return;
        }
        Engine.SpawnExplosion(position);
        if (++row < 3)
        {
            delay = 10;
            return;
        }
        if (CameraRight > bounds.Left)
            Engine.CameraConstraintsBox = new Box(bounds.Left, bounds.Top, CameraRight - bounds.Left, bounds.Height);
        Kill();
    }
}
