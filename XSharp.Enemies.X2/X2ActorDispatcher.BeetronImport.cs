using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    private static bool IsWaitingBeetronLink(ReadOnlySpan<byte> row, bool second, int x, int y)
    {
        if (row[0] != 1 || row[1] != 1 || row[2] != 12 || row[3] != 0 ||
            row[10] != 0x10 || row[11] != 0 || row[22] != 0x32 ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[5..]) != x ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[8..]) != y)
            return false;
        int script = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]);
        return second
            ? row[19] is 1 or 2 && (row[23], script, row[15]) is (0x94, 0xE84D, 0) or (0x95, 0xE850, 128)
            : row[19] is >= 1 and <= 16 && row[23] == 0x8C && script == 0xE7F7 && row[15] == 128;
    }

    private void RestoreWaitingBeetron(ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        // Only $07:D170's completed, two-part setup is understood here.
        // Leave setup retries, active enemies and unrelated $10 records alone.
        static bool ValidLink(int address) =>
            address is >= 0x1818 and < 0x1D18 && (address - 0x1818) % 32 == 0;
        PrepareEarlyPools();
        if (!enemySlots.UsesNativeSlots) return;
        for (ushort address = 0x0D18; address < 0x10D8; address += 64)
        {
            var row = ram.Slice(address, 64);
            if (row[0] != 1 || row[1] != 0 || row[2] != 4 || row[3] != 0 ||
                row[10] != 0x22 || row[11] != 0 || row[22] != 0x32 || row[39] != 48 || row[0x34] != 2 ||
                BinaryPrimitives.ReadUInt16LittleEndian(row[0x20..]) != 0xC928 ||
                !enemySlots.IsVacant((address - 0x0D18) / 64))
                continue;

            int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
            ushort first = BinaryPrimitives.ReadUInt16LittleEndian(row[0x36..]);
            ushort second = BinaryPrimitives.ReadUInt16LittleEndian(row[0x38..]);
            if (first == second || !ValidLink(first) || !ValidLink(second) ||
                !IsWaitingBeetronLink(ram.Slice(first, 32), false, x, y) ||
                !IsWaitingBeetronLink(ram.Slice(second, 32), true, x, y))
                continue;

            var matches = Engine.Entities.OfType<Beetron>().Where(b => b.SpawnOnNear && b.SpawnOnCameraColumn &&
                b.Origin.X == x && b.Origin.Y == y).Take(2).ToArray();
            if (matches.Length != 1 || matches[0] is not { Alive: false, Spawning: false, MarkedToRemove: false } body)
                continue;
            var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
            if (!small.Pool.UsesNativeSlots || !small.Pool.IsVacant((first - 0x1818) / 32) ||
                !small.Pool.IsVacant((second - 0x1818) / 32) || Engine.Entities.Count > Consts.MAX_ENTITIES - 2)
                continue;

            if (!enemySlots.TryRestoreOwner(body.Index, address, row))
                throw new InvalidOperationException("Beetron reservation changed during import.");
            body.Origin = new SnesObjectSlot(address, row[4], row[7]).ApplyFractions(body.Origin);
            body.DeathEvent += ReleaseCameraEnemy;
            var front = RestoreLink(body, small, first, ram.Slice(first, 32), false);
            var rear = RestoreLink(body, small, second, ram.Slice(second, 32), true);
            body.PrepareContactWait(front, rear);
            spawn(body);
            spawn(front);
            spawn(rear);
        }
    }

    private X2BeetronCompanion RestoreLink(Beetron body, SnesObjectPoolController pool, ushort address,
        ReadOnlySpan<byte> row, bool second)
    {
        var child = Engine.Entities.Create<X2BeetronCompanion>().Target;
        if (!pool.TryRestoreUntilDeath(child, address, row))
            throw new InvalidOperationException("Beetron partner reservation changed during import.");
        child.Origin = new SnesObjectSlot(address, row[4], row[7]).ApplyFractions(body.Origin);
        child.Restore(body, second, row[23] == 0x95, row[19]);
        return child;
    }
}
