using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Partial imports can meet a live checkpoint enemy that has no
    // decoder yet. Never evict it or steal another recorded actor's slot.
    private ushort ImportAddress(SnesObjectPoolController slots, ushort requested, ReadOnlySpan<byte> ram,
        int? recordCount = null)
    {
        if (slots.Pool.IsVacant((requested - slots.StartAddress) / slots.SlotSize)) return requested;
        for (int i = 0; i < (recordCount ?? slots.Capacity); i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            if (!slots.Pool.IsVacant(i) || BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]) != 0)
                continue;
            LogWarning($"{CurrentGame} slot {requested:X4} is occupied. Restoring in free slot {address:X4}.", "BizHawk");
            return address;
        }
        LogWarning($"{CurrentGame} slot {requested:X4} is occupied and there is no common vacancy.", "BizHawk");
        return 0;
    }

    // X2 US $08:C956 reads the two-byte header via $05:8000.
    // The first program begins at $8096, after 75 directory words.
    internal static ReadOnlySpan<ushort> X2PaletteStarts =>
    [
        0x8098, 0x80A6, 0x80B4, 0x80C2, 0x80D3, 0x813F, 0x813F, 0x8150,
        0x8161, 0x8178, 0x818F, 0x81A6, 0x81BD, 0x821D, 0x81CE, 0x8178,
        0x81A6, 0x81BD, 0x8303, 0x832C, 0x8240, 0x8251, 0x825F, 0x826D,
        0x827B, 0x8289, 0x8297, 0x82A8, 0x80F0, 0x8101, 0x8112, 0x811D,
        0x8128, 0x833D, 0x837B, 0x837B, 0x837B, 0x8398, 0x81DF, 0x81F0,
        0x8201, 0x8212, 0x834B, 0x835C, 0x836A, 0x83AC, 0x83BD, 0x83CE,
        0x83DF, 0x83F6, 0x8480, 0x848E, 0x848E, 0x8412, 0x8423, 0x8431,
        0x843F, 0x8453, 0x8461, 0x82B6, 0x82CA, 0x82DE, 0x8407, 0x84C1,
        0x84F0, 0x846F, 0x851F, 0x8530, 0x8550, 0x849C, 0x84AA, 0x8251,
        0x82F2, 0x8561, 0x8572,
    ];

    // X2 $00:DC59/$00:DCA3 scan newly exposed bands. An established
    // READY view with no $33 owner has already passed its initial scan.
    // The camera restart must leave these placements available to re-enter.
    private bool EmptyX2ReadyPaletteBank(ReadOnlySpan<byte> ram)
    {
        if (CurrentGame != OriginalGame.X2 || ram.Length != 8192 || ram[0x1FAD] != CurrentStage ||
            ram[0xD3] != 1 || X2StageOpening.ReadRemaining(ram) <= 0 ||
            ram[0x1E58] != 1 || ram[0x1E59] != 2 || Camera == null ||
            Camera.Left.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5D..]) ||
            Camera.Top.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E60..]))
            return false;
        for (int slot = 0x1818; slot < 0x1D18; slot += 32)
            if (ram[slot] != 0 && ram[slot + 10] == 0x33)
                return false;
        return true;
    }

    private static bool IsX2SmallPalettePlacement(Entity entity) =>
        entity is PaletteAnimation { UseControllerSlot: false, Respawnable: true, Program: { } program } &&
        program.StartsWith("animations/palette-", StringComparison.Ordinal);

    internal void RestoreX2Palettes(ReadOnlySpan<byte> ram, bool opening = false)
    {
        var palettes = Entities.OfType<PaletteAnimation>().Where(p => !p.MarkedToRemove && !IsInterfaceEntity(p)).ToArray();
        if (palettes.Length == 0) return;
        var slots = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40) : null;
        slots?.Pool.RestoreVacantRecords(ram);
        RestoreMoviePalettes(ram, palettes, slots, X2PaletteStarts, restoreColors: true, opening: opening);
        RestoreOstrichSand(ram, palettes, slots);
        RestoreX2Sunset(ram, palettes, opening);
    }

    // $04:BC2D reads the program directory at $05:8000. These are the
    // first instruction offsets (after both header bytes) for X3 US.
    internal static ReadOnlySpan<ushort> X3PaletteStarts =>
    [
        0x8373, 0x8390, 0x83AD, 0x8190, 0x81A1, 0x81BE, 0x81F1, 0x81CF,
        0x81CF, 0x81E0, 0x81A1, 0x8202, 0x8269, 0x824A, 0x827A, 0x8269,
        0x824A, 0x8373, 0x83CD, 0x83CD, 0x83EA, 0x8407, 0x8449, 0x8418,
        0x8407, 0x8390, 0x8213, 0x823C, 0x824A, 0x825B, 0x823C, 0x824A,
        0x82AB, 0x82EB, 0x8438, 0x8308, 0x82C8, 0x8339, 0x832B, 0x80D2,
        0x80F5, 0x8118, 0x813B, 0x816D, 0x84BC, 0x84CD, 0x84DE, 0x84EF,
        0x8500, 0x8511, 0x8522, 0x8533, 0x8544, 0x8466, 0x8497, 0x8474,
        0x84A8, 0x8497, 0x8594, 0x85B7, 0x85B7, 0x85C5, 0x8555, 0x8572,
        0x8577, 0x857C, 0x8650, 0x865E, 0x866C, 0x8602, 0x8613, 0x8618,
        0x861D, 0x862E, 0x863F, 0x8719, 0x8727, 0x873E, 0x8755, 0x86CF,
        0x86E0, 0x80F5, 0x813B, 0x816D, 0x828B, 0x828B, 0x85F1, 0x84A8,
        0x8339, 0x8213, 0x8581, 0x8581, 0x8581, 0x8586, 0x83EA, 0x86F1,
        0x86F1, 0x86FC, 0x8356, 0x8586, 0x867D, 0x86A6, 0x867D, 0x86A6,
    ];

    private void RestoreMoviePalettes(ReadOnlySpan<byte> ram, PaletteAnimation[] palettes,
        SnesObjectPoolController slots, ReadOnlySpan<ushort> starts, bool restoreColors, bool opening = false,
        int recordCount = 40)
    {
        var matches = new System.Collections.Generic.Dictionary<PaletteAnimation, (ushort Source, int Frame)>();
        for (ushort source = 0x1818; source < 0x1818 + 32 * recordCount; source += 32)
        {
            var row = ram.Slice(source, 32);
            int id = row[11];
            if (row[0] == 0 || row[10] != 0x33 || row[1] is not (0 or 2 or 4) || id >= starts.Length)
                continue;
            int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
            int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
            string program = $"animations/palette-{id:X2}.json";
            var actor = palettes.FirstOrDefault(p => !p.IsOstrichSand && p.Program == program &&
                p.ProximitySpawnOrigin.X.Floor() == x && p.ProximitySpawnOrigin.Y.Floor() == y);
            if (actor == null || matches.ContainsKey(actor)) continue;
            int frame = 0;
            if (row[1] == 4)
            {
                int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[20..]) - starts[id];
                if (offset < 0 || offset % 3 != 0) continue;
                frame = offset / 3;
                if (!actor.MatchesClock(frame, row[19], row[15], row[24])) continue;
            }
            matches.Add(actor, (source, frame));
            if (slots != null && actor.CameraEventSlotAddress != 0) slots.ReleaseSlot(actor, actor.Origin);
        }

        // The initial checkpoint can have admitted a different placement of
        // the same program. Its duplicate check would kill the recorded one.
        foreach (var previous in palettes)
        {
            if ((!previous.Alive && !previous.Spawning) || previous.IsOstrichSand || matches.ContainsKey(previous)) continue;
            // A standing host can have crossed additional camera bands while
            // teleporting. Return those placements to the scanner on rewind.
            bool rewind = opening && previous.SpawnOnCameraColumn && previous.Respawnable;
            if (!rewind && !matches.Keys.Any(p => p.Program == previous.Program)) continue;
            previous.Kill();
            spawnedEntities.Remove(previous);
            if (removedEntities.Remove(previous)) RemoveEntity(previous);
        }

        foreach (var (actor, state) in matches)
        {
            var row = ram.Slice(state.Source, 32);
            if (slots != null)
            {
                ushort address = ImportAddress(slots, state.Source, ram, recordCount);
                if (address == 0 || !slots.TryRestoreUntilDeath(actor, address, row)) continue;
            }
            EnsureImportedSpawn(actor);
            if (actor.MarkedToRemove) continue;
            // Spawn reapplies the map placement, which has no saved subpixels.
            actor.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
            // X2 $08:C956 initializes the shared color buffer. Another writer may
            // have changed this range since the last instruction ran.
            var colors = restoreColors && row[1] == 4 ? ram.Slice(0x300 + row[15], row[24] * 2) : default;
            actor.RestoreClock(state.Frame, row[1] == 4 ? row[19] : 0, row[1] == 0, colors);
        }
    }
}
