using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private void RestoreOstrichSand(ReadOnlySpan<byte> ram, PaletteAnimation[] palettes,
        SnesObjectPoolController slots)
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 7 || ram.Length != 8192 ||
            ram[0x1FAD] != CurrentStage || ram[0x1FB2] != 0) return;
        var owners = palettes.Where(p => p.IsOstrichSand).Take(2).ToArray();
        if (owners.Length != 1) return;
        var actor = owners[0];
        if (ram[0x1F53] != 0)
        {
            actor.SandPhase = OstrichSandPhase.Complete;
            return;
        }

        // The initialized $32 record has replaced both placement words.
        // Require a unique owner, matching speeds and a valid $21 cursor.
        ushort address = 0;
        for (ushort i = 0x1818; i < 0x1D18; i += 32)
        {
            if (ram[i] == 0 || ram[i + 10] != 0x32) continue;
            if (address != 0) return;
            address = i;
        }
        if (address == 0) return;
        var row = ram.Slice(address, 32);
        if (row[1] > 1 || row[11] != 0) return;
        bool initialized = row[1] == 1;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - X2PaletteStarts[0x21];
        if (initialized)
        {
            if (BinaryPrimitives.ReadUInt16LittleEndian(row[26..]) != 1024 ||
                BinaryPrimitives.ReadUInt16LittleEndian(row[28..]) != 512 ||
                offset < 0 || offset % 3 != 0 || !actor.MatchesClock(offset / 3, row[19], row[15], row[24])) return;
        }
        else if (BinaryPrimitives.ReadUInt16LittleEndian(row[5..]) != actor.ProximitySpawnOrigin.X.Floor() ||
                 BinaryPrimitives.ReadUInt16LittleEndian(row[8..]) != actor.ProximitySpawnOrigin.Y.Floor()) return;

        if (slots != null)
        {
            bool owns = slots.Pool.TryGetOwnedSlot(actor.Index, out var previous);
            if ((!owns || previous.Address != address) && !slots.Pool.IsVacant((address - 0x1818) / 32)) return;
            if (owns) slots.ReleaseSlot(actor, actor.Origin);
            if (!slots.TryRestoreUntilDeath(actor, address, row)) return;
        }
        EnsureImportedSpawn(actor);
        if (actor.MarkedToRemove) return;
        actor.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
        actor.SandPhase = initialized && (ram[0xC1] & 4) != 0 ? OstrichSandPhase.Visible : OstrichSandPhase.Hidden;
        if (initialized) actor.RestoreClock(offset / 3, row[19], false, ram.Slice(0x30A, 6));
        else actor.Reset();
    }
}
