using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher : IX2RightodControllerImporter
{
    // Stage 02 has one type-1 $21 and one type-3 $2B at $29:DCE7 and
    // $29:DCF5. A dynamically hatched Rightod uses type-3 $27 instead.
    void IX2RightodControllerImporter.RestoreRightodControllers(ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!Engine.UseOriginalObjectSlots || ram.Length != 8192 || ram[0x1FAD] != 2) return;

        static ushort Unique(ReadOnlySpan<byte> memory, ushort start, int end, ushort stride, byte selector)
        {
            ushort found = 0;
            for (ushort slot = start; slot < end; slot += stride)
            {
                if (memory[slot] == 0 || memory[slot + 10] != selector) continue;
                if (found != 0) return 0;
                found = slot;
            }
            return found;
        }

        static FixedSingle Retained(ReadOnlySpan<byte> value) =>
            FixedSingle.FromPixelsAndSubPixels(BinaryPrimitives.ReadInt16LittleEndian(value[1..]), value[0]);
        static Vector RecycledOrigin(ReadOnlySpan<byte> slot) => (Retained(slot[4..]), Retained(slot[7..]));

        // The original stage has one placement of each kind. An older
        // map may lack both. Do not create a second copy of a live marker
        // or import a timer into a marker moved by the author.
        T? Pending<T>(Vector position) where T : Entity, new()
        {
            T? existing = null;
            foreach (var actor in Engine.Entities.OfType<T>())
            {
                if (existing != null || actor.Alive || actor.Spawning || actor.MarkedToRemove ||
                    !actor.SpawnOnNear || actor.Origin.RoundToFloor() != position.RoundToFloor()) return null;
                existing = actor;
            }
            if (existing != null) return existing;
            return Engine.Entities.Count < Consts.MAX_ENTITIES ? Engine.Entities.Create<T>().Target : null;
        }

        ushort observer = Unique(ram, 0x1818, 0x1D18, 32, 0x21);
        if (observer != 0 && ram[observer + 1] == 1 && ram[0x1F60] == 0)
        {
            var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            var slot = ram.Slice(observer, 32);
            if (small.Pool.UsesNativeSlots && small.Pool.IsVacant((observer - 0x1818) / 32) &&
                Pending<X2RightodObserver>(RecycledOrigin(slot)) is { } actor)
            {
                if (!small.TryRestoreUntilDeath(actor, observer, slot))
                    throw new InvalidOperationException("Rightod observer allocation changed during import.");
                actor.Origin = RecycledOrigin(slot);
                spawn(actor);
            }
        }

        ushort lightning = Unique(ram, 0xD18, 0x10D8, 64, 0x2B);
        if (lightning == 0) return;
        var record = ram.Slice(lightning, 64);
        // $02:C87F writes this descriptor. Import only the reviewed wait.
        if (record[1] != 2 || record[2] != 0 || record[3] is not (0 or 2) ||
            record[3] == 2 && (record[0x33] is 0 or > 120 || record[0x34] != 0 || record[0x36] != 0) ||
            record[0x37] > 1 || BinaryPrimitives.ReadUInt16LittleEndian(record[0x20..]) != 0xCD6A)
            return;
        PrepareEarlyPools();
        if (!enemySlots.UsesNativeSlots || !enemySlots.IsVacant((lightning - 0xD18) / 64) ||
            Pending<X2RightodLightning>(RecycledOrigin(record)) is not { } bolt)
            return;
        if (!enemySlots.TryRestoreOwner(bolt.Index, lightning, record))
            throw new InvalidOperationException("Rightod lightning allocation changed during import.");
        bolt.Origin = RecycledOrigin(record);
        bolt.Restore(lightning, record[3], record[0x33], record[0x37] != 0);
        bolt.DeathEvent += ReleaseCameraEnemy;
        spawn(bolt);
    }
}
