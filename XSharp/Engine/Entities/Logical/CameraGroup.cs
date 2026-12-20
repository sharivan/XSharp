using System;
using System.Linq;
using XSharp.Engine.Entities.Objects;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Logical;

/// <summary>A camera-band placement that brings in one named member per update.
/// Several entrances can reference the same ordered group.</summary>
[Entity("logic_camera_group")]
public sealed class CameraGroup : LogicalEntity
{
    [Property] public int MinimumScrollX { get; set; }
    [Property] public int MaximumScrollX { get; set; }
    [Property] public string Members { get; set; } = "";
    [NotSerializable] private string[] names;
    private int memberIndex;
    private bool retiring;

    public CameraGroup()
    {
        SpawnOnNear = Respawnable = true;
    }

    public override bool CanSpawnFromProximity()
        => base.CanSpawnFromProximity() && !Engine.Entities.OfType<CameraGroup>()
            .Any(other => other != this && other.Members == Members && (other.Alive || other.Spawning) &&
                !other.MarkedToRemove && ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(other)));

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        names = null;
        memberIndex = 0;
        retiring = false;
    }

    private Breakable Find(string name)
        => Engine.Entities.GetEntitiesByTargetName(name)?.OfType<Breakable>().FirstOrDefault(b => b.SpawnWithGroup &&
            ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(b)));

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled) return;
        names ??= Members.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (memberIndex < names.Length)
        {
            var block = Find(names[memberIndex++]);
            // A full pool consumes this attempt. Do not retry the same row.
            if (block == null || block.Alive || block.Spawning) return;
            if (block.GroupBroken)
            {
                // 03:C837 still needs a free slot to reach the flag check at 07:BAC5.
                if (!block.UseX3CameraEventSlot || CameraEventSpawner.X3EnemySlots.Pool.HasFree)
                    block.RestoreBroken();
            }
            else if ((!block.Dead || block.KilledOnOffscreen) && CameraEventSpawner.TryReserveX3Enemy(block))
                block.Spawn();
            return;
        }
        if (retiring)
        {
            foreach (var name in names)
                Find(name)?.LeaveCameraGroup();
            RetireForProximity();
            return;
        }
        int scroll = Engine.Camera.Left.Floor();
        retiring = scroll < MinimumScrollX || scroll >= MaximumScrollX;
    }
}
