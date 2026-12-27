using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

internal static class X2SinkingPlatformImport
{
    internal static void Restore(BaseEngine engine, ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!engine.UseOriginalObjectSlots || engine.CurrentGame != OriginalGame.X2) return;
        var placements = engine.Entities.OfType<X2SinkingPlatform>().ToArray();
        if (placements.Length == 0) return;
        var objects = X2SinkingPlatform.StageObjects(engine);
        for (int i = 0; i < objects.Capacity; i++)
        {
            ushort address = (ushort)(objects.StartAddress + i * objects.SlotSize);
            var record = ram.Slice(address, objects.SlotSize);
            if (record[0] != 1 || record[1] is not (0 or 2 or 4) || record[2] != 0 || record[3] != 0 ||
                record[10] != 0x12 || record[11] != 0 || !objects.Pool.IsVacant(i))
                continue;

            bool pending = record[1] == 0;
            // $02:DF80 sets the descriptor, animation group and stationary
            // speeds. No partial import of a rider or descending platform.
            if (!pending && (record[22] != 0x52 || BinaryPrimitives.ReadUInt32LittleEndian(record[26..]) != 0 ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[32..]) != 0xE6BA ||
                (record[44] & 127) != 0 || record[47] is 0 or > 191))
                continue;

            int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
            var marker = new Vector(x, pending ? y : y - X2SinkingPlatform.SetupOffset);
            var matches = placements.Where(p => p.ProximitySpawnOrigin == marker).Take(2).ToArray();
            if (matches.Length != 1 ||
                matches[0] is not { Alive: false, Spawning: false, MarkedToRemove: false } platform ||
                !objects.TryRestoreUntilDeath(platform, address, record))
                continue;

            var phase = pending ? X2SinkingPlatform.PlatformPhase.Pending :
                record[1] == 2 ? X2SinkingPlatform.PlatformPhase.Waiting : X2SinkingPlatform.PlatformPhase.Releasing;
            platform.AdoptSlot(objects,
                new Vector(FixedSingle.FromSubpixels(x * 256 + record[4]), FixedSingle.FromSubpixels(y * 256 + record[7])),
                phase, pending ? 0 : record[47], (record[14] & 128) != 0);
            if (pending)
                platform.Spawn();
            else
                spawn(platform);
        }
    }
}
