using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Partial imports can meet a live checkpoint enemy that has no
    // decoder yet. Never evict it or steal another recorded actor's slot.
    private ushort X3ImportAddress(SnesObjectPoolController slots, ushort requested, ReadOnlySpan<byte> ram)
    {
        if (slots.Pool.IsVacant((requested - slots.StartAddress) / slots.SlotSize)) return requested;
        for (int i = 0; i < slots.Capacity; i++)
        {
            ushort address = (ushort)(slots.StartAddress + i * slots.SlotSize);
            if (!slots.Pool.IsVacant(i) || BinaryPrimitives.ReadUInt16LittleEndian(ram[address..]) != 0)
                continue;
            LogWarning($"X3 slot {requested:X4} is occupied. Restoring in free slot {address:X4}.", "BizHawk");
            return address;
        }
        LogWarning($"X3 slot {requested:X4} is occupied and there is no common vacancy.", "BizHawk");
        return 0;
    }

    private void RetireImportedTerrain(Breakable block)
    {
        block.LeaveCameraGroup();
        // The group can request the same placement before the next
        // removal pass. Finish the checkpoint lifetime before sample 0.
        if (block.MarkedToRemove && removedEntities.Remove(block)) RemoveEntity(block);
    }

    // Restore the controller as well as its children. The entrance can be
    // far outside the movie's initial viewport, beyond the first scan.
    private Dictionary<string, (byte Type, int Row)> RestoreX3Groups(ReadOnlySpan<byte> ram)
    {
        var rows = new Dictionary<string, (byte, int)>(StringComparer.OrdinalIgnoreCase);
        var groups = Entities.OfType<CameraGroup>().Where(g => !IsInterfaceEntity(g)).ToArray();
        var controllers = new List<(CameraGroup Group, string[] Names, X3TerrainGroupStart State)>();
        var slots = UseOriginalObjectSlots && groups.Length != 0
            ? SnesObjectPoolController.GetOrCreate(this, 0x1D18, 16, 16, OriginalGame.X3)
            : null;
        foreach (var group in groups)
        {
            var names = (group.Members ?? string.Empty).Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var origin = group.ProximitySpawnOrigin;
            var state = X3TerrainGroupStart.Read(ram, origin.X.Floor(), origin.Y.Floor(), names.Length);
            if (state.Address == 0 || group.MarkedToRemove)
            {
                if (group.Alive || group.Spawning) group.RetireEntrance();
                if (group.MarkedToRemove && removedEntities.Remove(group)) RemoveEntity(group);
                continue;
            }
            if (group.CameraEventSlotAddress != 0) slots?.ReleaseSlot(group, group.Origin);
            controllers.Add((group, names, state));
        }

        slots?.Pool.RestoreVacantRecords(ram);
        foreach (var (group, names, state) in controllers)
        {
            if (slots != null)
            {
                ushort address = X3ImportAddress(slots, state.Address, ram);
                if (address == 0 || !slots.TryRestoreUntilDeath(group, address, ram.Slice(state.Address, 16)))
                {
                    if (group.Alive || group.Spawning) group.RetireEntrance();
                    continue;
                }
            }
            EnsureImportedSpawn(group);
            group.ResumeMembers(state.Admitted, state.Retiring);
            for (int i = 0; i < names.Length; i++)
                rows[names[i]] = (state.EnemyType, i < state.Admitted ? state.FirstRow + names.Length - 1 - i : -1);
        }
        return rows;
    }

    private void EnsureImportedSpawn(Entity actor)
    {
        if (actor.Alive) return;
        if (!actor.Spawning) actor.Spawn();
        spawnedEntities.Remove(actor);
        CompleteEntitySpawn(actor);
    }

    internal void RestoreX3Terrain(ReadOnlySpan<byte> ram)
    {
        if (CurrentGame != OriginalGame.X3) return;
        var lifts = Entities.OfType<VerticalLift>().Where(l => l.SpawnOnCameraColumn &&
            l.SpawnOnNear && !IsInterfaceEntity(l)).ToArray();
        var slots = UseOriginalObjectSlots && lifts.Length > 0 ? CameraEventSpawner.X3EnemySlots : null;
        var records = new List<(VerticalLift Lift, X3LiftStart State)>();
        // Breakables and lifts share the same pool. Free checkpoint slots
        // before either decoder tries to restore a different owner.
        foreach (var lift in lifts)
        {
            var home = lift.ProximitySpawnOrigin;
            var state = X3LiftStart.Read(ram, home.X.Floor(), home.Y.Floor(), lift.Travel);
            if (state.Address == 0 || state.Pending || lift.MarkedToRemove)
                RetireImportedLift(lift);
            else if (lift.CameraEventSlotAddress != 0)
                slots?.ReleaseSlot(lift, lift.Origin);
            if (state.Address != 0) records.Add((lift, state));
        }

        RestoreX3Blocks(ram);
        slots?.Pool.RestoreVacantRecords(ram);
        foreach (var (lift, state) in records)
        {
            var row = ram.Slice(state.Address, 64);
            if (slots != null)
            {
                ushort address = X3ImportAddress(slots, state.Address, ram);
                if (address == 0 || !slots.TryRestoreUntilDeath(lift, address, row))
                {
                    RetireImportedLift(lift);
                    continue;
                }
            }
            if (state.Pending) lift.Spawn();
            else EnsureImportedSpawn(lift);
            lift.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
            lift.LastOrigin = lift.Origin;
            lift.RestoreTrip(state.Moving, state.Returning, state.Delay, state.SupportingPlayer, state.Retiring);
        }
    }

    private void RetireImportedLift(VerticalLift lift)
    {
        if (lift.Alive || lift.Spawning) lift.RetireImportedLift();
        if (lift.MarkedToRemove && removedEntities.Remove(lift)) RemoveEntity(lift);
    }

    // 07:BA7A latches the flag on a fresh break. On an already destroyed
    // placement 07:BAC5 writes the map without replaying the weapon hit.
    private void RestoreX3Blocks(ReadOnlySpan<byte> ram)
    {
        int flags = BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1FE0..]);
        var blocks = Entities.OfType<Breakable>().Where(b => b.SpawnWithGroup &&
            b.DestructionMask != 0 && !IsInterfaceEntity(b)).ToArray();
        if (blocks.Length == 0) return;
        var members = RestoreX3Groups(ram);
        var slots = UseOriginalObjectSlots ? CameraEventSpawner.X3EnemySlots : null;
        var records = new List<(Breakable Block, X3TerrainStart State, bool Broken)>();

        // Release checkpoint owners before assigning recorded addresses.
        // The same two members can occupy each other's slots in the movie.
        foreach (var block in blocks)
        {
            bool latched = (flags & block.DestructionMask) != 0;
            var origin = block.ProximitySpawnOrigin;
            bool grouped = members.TryGetValue(block.TargetName ?? "", out var member);
            var state = grouped && member.Row < 0 ? default :
                X3TerrainStart.Read(ram, origin.X.Floor(), origin.Y.Floor(), latched,
                    member.Type, grouped ? member.Row : -1);
            if (!latched && state.Address == 0)
            {
                RetireImportedTerrain(block);
                continue;
            }
            bool broken = latched || state.PatchUpdates > 0;
            if (broken) block.LeaveCameraGroup();
            else if (state.Pending || block.MarkedToRemove) RetireImportedTerrain(block);
            else if (block.CameraEventSlotAddress != 0) slots?.ReleaseSlot(block, block.Origin);
            records.Add((block, state, broken));
        }
        slots?.Pool.RestoreVacantRecords(ram);
        foreach (var (block, state, broken) in records)
        {
            if (broken) block.RestoreBroken(state.PatchUpdates);
            if (state.Address == 0) continue;
            var record = ram.Slice(state.Address, 64);
            if (slots != null)
            {
                ushort address = X3ImportAddress(slots, state.Address, ram);
                if (address == 0)
                {
                    if (!broken) RetireImportedTerrain(block);
                    continue;
                }
                if (broken)
                {
                    if (!slots.Pool.TryRestoreOwner(block.Index, address, record)) continue;
                    block.CameraEventSlotAddress = address;
                    block.HoldTerrainSlot(state.SlotUpdates);
                }
                else if (!slots.TryRestoreUntilDeath(block, address, record)) continue;
            }
            var slot = new SnesObjectSlot(state.Address, record[4], record[7]);
            if (!broken && !state.Pending) EnsureImportedSpawn(block);
            block.Origin = slot.ApplyFractions(block.ProximitySpawnOrigin);
            if (broken) continue;
            if (state.Pending) block.Spawn();
            else block.Health = state.Health;
        }
        if (records.Count != 0) EntityOutputs.Drain();
    }
}
