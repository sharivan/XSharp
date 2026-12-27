using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2EnemySlotImporter
{
    void IX2EnemySlotImporter.RestoreVacantEnemySlots(ReadOnlySpan<byte> ram, Action<Enemy> retire)
    {
        if (!Engine.UseOriginalObjectSlots || ram.Length != 8192) return;
        PrepareEarlyPools();
        if (!enemySlots.UsesNativeSlots || !projectileSlots.UsesNativeSlots) return;

        if (Engine.CurrentStage == 2 && ram[0x1FAD] == 2 && Engine.Camera is { } camera && !HasCroakerRecords(ram))
        {
            // $07:A6A7 uses $00:D813 on the body. The old checkpoint can
            // have already dispatched a different placement and its linked
            // $18 actor. Only release a verified absent, out-of-view pair.
            // The ordinary camera-loss and orphan flight paths stay separate.
            int x = camera.Left.Floor(), y = camera.Top.Floor();
            foreach (var body in Engine.Entities.OfType<CroakerHopper>().ToArray())
            {
                if (!body.SpawnOnNear || !body.SpawnOnCameraColumn || !body.Respawnable ||
                    !DisplacedRecord(body, ram, x, y))
                    continue;
                var child = body.Companion;
                if (child != null && (child.Orphaned || !DisplacedRecord(child, ram, x, y)))
                    continue;
                retire(body);
                if (child != null) retire(child);
            }
        }

        // $00:DAE5 and $00:DB1C allocate by the whole leading word.
        // A partial import may seed residual bytes only where both sides
        // are vacant. A complete pool import would reserve unknown actors.
        enemySlots.RestoreVacantRecords(ram);
        projectileSlots.RestoreVacantRecords(ram);
    }

    private static bool HasCroakerRecords(ReadOnlySpan<byte> ram)
    {
        for (int address = 0xD18; address < 0x10D8; address += 64)
            if (ram[address] != 0 && ram[address + 10] is 0x17 or 0x18)
                return true;
        return false;
    }

    private bool DisplacedRecord(Enemy actor, ReadOnlySpan<byte> ram, int cameraX, int cameraY) =>
        (actor.Alive || actor.Spawning) && !actor.MarkedToRemove &&
        enemySlots.TryGetOwnedSlot(actor.Index, out var slot) &&
        BinaryPrimitives.ReadUInt16LittleEndian(ram[slot.Address..]) == 0 &&
        X2ActorCulling.IsOutsideCamera(actor.Origin.X.Floor(), actor.Origin.Y.Floor(), cameraX, cameraY);
}
