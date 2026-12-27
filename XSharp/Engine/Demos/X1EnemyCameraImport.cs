using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private static bool IsX1CameraEnemy(Entity entity) =>
        entity is Enemy && entity is not IX1StageObject && entity.UseX1CameraEventSlot;

    // X1 $80:DC4B and $80:DC92 scan the bands exposed since the preceding
    // scroll. A stationary in-game camera with no enemy records must wait
    // for re-entry. READY and a partially occupied bank need separate imports.
    private bool RestoreEmptyX1EnemyBankAtCamera(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X1 || ram.Length != 8192 ||
            ram[0x1F7A] != CurrentStage || ram[0xD2] != 4 || ram[0xD3] != 4 ||
            ram[0xBA9] != 2 || (ram[0xBCF] & 127) == 0 || ram[0x1E48] != 1 || ram[0x1E49] != 2 ||
            Camera == null || Camera.Left.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E4D..]) ||
            Camera.Top.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E50..]) ||
            !ram.Slice(0x1E4D, 2).SequenceEqual(ram.Slice(0x1E6A, 2)) ||
            !ram.Slice(0x1E50, 2).SequenceEqual(ram.Slice(0x1E6C, 2)))
            return false;

        // $82:8321 reads the complete header word. A free slot can still
        // retain the former selector, event link and position fractions.
        for (int address = 0x0E68; address < 0x1228; address += 64)
            if (BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]) != 0)
                return false;

        // Release checkpoint reservations without running their AI. Restore
        // saved storage again for slots still owned during the first pass.
        foreach (var actor in Entities.OfType<Enemy>().Where(actor =>
            actor.SpawnOnNear && IsX1CameraEnemy(actor) && (actor.Spawning || actor.Alive) &&
            !actor.MarkedToRemove && !IsInterfaceEntity(actor)).ToArray())
        {
            actor.RetireForProximity();
            if (removedEntities.Remove(actor)) RemoveEntity(actor);
        }
        SnesObjectPoolController.GetOrCreate(this, 0x0E68, 64, 15).Pool.RestoreVacantRecords(ram);
        return true;
    }
}
