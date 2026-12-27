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

    internal void ResumeMembers(int admitted, bool retireNext)
    {
        memberIndex = admitted;
        retiring = retireNext;
    }

    internal void RetireEntrance() => RetireForProximity();

    private Breakable Find(string name)
        => Engine.Entities.GetEntitiesByTargetName(name)?.OfType<Breakable>().FirstOrDefault(b => b.SpawnWithGroup &&
            ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(b)));

    protected override void OnThink()
    {
        base.OnThink();
        // X3 $00:DF75 reserves the event during a room crossing, but
        // $00:DA23/$DB88 skips ordinary slots until $01:E241. Even the
        // retirement check must wait for the camera to reach the next room.
        if (!Enabled || Engine.Player is { DoorHoldsCameraTriggers: true }) return;
        names ??= Members.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (memberIndex < names.Length)
        {
            var block = Find(names[memberIndex++]);
            // A full pool consumes this attempt. Do not retry the same row.
            if (block == null || block.Alive || block.Spawning) return;
            if (block.GroupBroken)
                CameraEventSpawner.AdmitBrokenTerrain(block);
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
