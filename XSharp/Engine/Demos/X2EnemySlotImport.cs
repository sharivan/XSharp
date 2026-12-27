using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Engine;

/// <summary>Optional X2 content preserves vacant enemy and hostile projectile records at movie start.</summary>
public interface IX2EnemySlotImporter
{
    void RestoreVacantEnemySlots(ReadOnlySpan<byte> ram, Action<Enemy> retire);
}

/// <summary>Optional X2 owner of stage 04 scenery and linked enemy controllers.</summary>
public interface IX2VolcanoControllerImporter
{
    void RestoreVolcanoControllers(ReadOnlySpan<byte> ram, Action<Entity> spawn);
}

public abstract partial class BaseEngine
{
    private bool HasStationaryX2MovieCamera(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X2 || ram.Length != 8192 ||
            ram[0x1FAD] != CurrentStage || ram[0xD1] != 4 || ram[0xD2] != 4 ||
            ram[0x9D9] != 2 || (ram[0x9FF] & 127) == 0 || ram[0x1E58] != 1 || ram[0x1E59] != 2 ||
            Camera == null || Camera.Left.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5D..]) ||
            Camera.Top.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E60..]) ||
            !ram.Slice(0x1E5D, 2).SequenceEqual(ram.Slice(0x1E7A, 2)) ||
            !ram.Slice(0x1E60, 2).SequenceEqual(ram.Slice(0x1E7C, 2)))
            return false;
        return true;
    }

    // $00:DC59 and $00:DCA3 only scan bands exposed since the previous
    // scroll. At a stationary, fully initialized start, zero type-3 headers
    // prove that none of the in-view enemy placements owns a record. READY
    // still has pending scans. A partially occupied bank needs its own import.
    private bool EmptyX2EnemyBankAtRestoredCamera(ReadOnlySpan<byte> ram)
    {
        if (!HasStationaryX2MovieCamera(ram)) return false;

        // $00:DAE5 tests the complete header word, leaving stale selectors,
        // links and subpixels untouched in a free record.
        for (int address = 0x0D18; address < 0x10D8; address += 0x40)
            if (BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]) != 0)
                return false;
        return true;
    }

    internal void RestoreX2EnemySlots(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X2 || ram.Length != 8192)
            return;
        IX2EnemySlotImporter importer = null;
        foreach (var actor in Entities)
        {
            if (!actor.Alive || actor.MarkedToRemove || IsInterfaceEntity(actor) ||
                actor is not IX2EnemySlotImporter source)
                continue;
            if (importer != null) return;
            importer = source;
        }
        if (importer == null) return;
        if (EmptyX2EnemyBankAtRestoredCamera(ram))
        {
            // Retire the checkpoint's pending or live camera actors first.
            // Then even their former slots can inherit the saved fractions.
            foreach (var actor in Entities.OfType<Enemy>().Where(actor =>
                actor.SpawnOnNear && actor.UseX2CameraEventSlot && (actor.Spawning || actor.Alive) &&
                !actor.MarkedToRemove && !IsInterfaceEntity(actor)).ToArray())
                Retire(actor);
        }
        importer.RestoreVacantEnemySlots(ram, Retire);
        if (CurrentStage == 4 && importer is IX2VolcanoControllerImporter volcano)
            volcano.RestoreVolcanoControllers(ram, SpawnImportedActor);

        // The restored camera replaces the checkpoint before the first
        // gameplay tick. Remove displaced reservations before the new scan.
        void Retire(Enemy actor)
        {
            actor.RetireForProximity();
            if (removedEntities.Remove(actor)) RemoveEntity(actor);
        }
    }
}
