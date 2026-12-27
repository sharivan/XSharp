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
    internal void AdvanceX2OpeningPalettes(int readyRemaining)
    {
        // READY dispatches small effects, but type 2 controllers start with
        // the player. The first tick of $04:DDB0 initializes the timer only.
        if (readyRemaining < StageReadySequence.Allocated)
            AdvanceOpeningPalettes(includeControllers: readyRemaining < -1);
    }

    private void RestoreX2Sunset(ReadOnlySpan<byte> ram, PaletteAnimation[] palettes, bool opening)
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 8 || ram.Length != 8192 || ram[0x1FAD] != 8)
            return;

        // $08:DE4A checks the separate bank of sixteen type 2 records.
        // Never replace a different owner or guess between duplicate slots.
        ushort address = 0;
        for (ushort offset = 0x1D18; offset < 0x1E18; offset += 16)
        {
            if (ram[offset] == 0 || ram[offset + 10] != 0x12) continue;
            if (address != 0) return;
            address = offset;
        }
        if (address == 0) return;

        var row = ram.Slice(address, 16);
        bool pending = row[1] == 0;
        if (pending && !opening || row[1] > 1 || (row[11] & 1) != 0) return;
        int start = row[11] / 2;
        int cursor = pending ? row[11] : row[6];
        if ((cursor & 1) != 0 || cursor < row[11] || cursor > 22) return;
        int timer = pending ? 0x12C0 : BinaryPrimitives.ReadUInt16LittleEndian(row[4..]);
        bool waiting = cursor == row[11];
        if (timer > (waiting ? 0x12C0 : 0x04B0)) return;

        // Initialization overwrites the three X bytes with timer and
        // directory cursor. Y and the selector still identify the placement.
        int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
        const string program = "animations/gator-sunset.json";
        var candidates = palettes.Where(p => p.Program == program && p.UseControllerSlot &&
            p.InitialDelay == 0x12C0 && p.StartFrame == start && p.HorizontalStep == 0 &&
            p.ProximitySpawnOrigin.Y.Floor() == y && (!pending || p.ProximitySpawnOrigin.X.Floor() == x))
            .Take(2).ToArray();
        if (candidates.Length != 1) return;
        var actor = candidates[0];
        int frame = waiting ? start : cursor / 2 - 1;
        if (!actor.MatchesClock(frame, 1201, 0xA0, 32) ||
            palettes.Any(p => p != actor && p.Program == program && (p.Alive || p.Spawning))) return;

        if (UseOriginalObjectSlots)
        {
            var slots = SnesObjectPoolController.GetOrCreate(this, 0x1D18, 16, 16, OriginalGame.X2);
            bool owns = slots.Pool.TryGetOwnedSlot(actor.Index, out var previous);
            if ((!owns || previous.Address != address) && !slots.Pool.IsVacant((address - 0x1D18) / 16)) return;
            if (owns) slots.ReleaseSlot(actor, actor.Origin);
            slots.Pool.RestoreVacantRecords(ram);
            if (!slots.TryRestoreUntilDeath(actor, address, row)) return;
        }
        EnsureImportedSpawn(actor);
        if (actor.MarkedToRemove) return;
        // $04:DDB0..DE23 tests zero before decrement. Once started, a
        // duration of one represents the final tick before the next write.
        if (waiting) actor.ResetDelay(timer);
        else actor.RestoreClock(frame, timer + 1, pending: false, colors: ram.Slice(0x3A0, 64));
    }
}
