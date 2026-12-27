using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $29:94E0, after the dialogue and before inner contact. The rising Legs
    // body, an active hologram and an acquisition each require additional state.
    internal void RestoreOpenX2Capsule(ReadOnlySpan<byte> ram)
    {
        int stage = ram[0x1FAD];
        if (CurrentGame != OriginalGame.X2 || stage is not (1 or 6 or 8) || ram[0x1F63] != 0)
            return;

        int address = 0;
        for (int slot = 0xD18; slot < 0x10D8; slot += 64)
        {
            if (ram[slot] == 0) continue;
            if (ram[slot + 10] == 0x5C) return;
            if (ram[slot + 10] != 0x4D) continue;
            if (address != 0) return;
            address = slot;
        }
        if (address == 0) return;

        var row = ram.Slice(address, 64);
        var placement = X2CapsuleWorldData.Get(stage);
        if (row[1] != 2 || row[2] != 6 || row[3] != 1 || row[0x16] != 0x88 ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[5..]) != placement.X ||
            BinaryPrimitives.ReadUInt16LittleEndian(row[8..]) != placement.Y)
            return;

        // Image 9 occurs twice in the open loop. $2F:D78A..D795 encodes
        // duration, flags and image, with +14 pointing at the active triple.
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(row[0x14..]) - 0xD78A;
        var animation = X2CapsuleWorldData.Animations[2];
        if (offset < 0 || offset % 3 != 0 || offset / 3 >= animation.Length) return;
        int entry = offset / 3;
        var cell = animation[entry];
        if (row[0x13] == 0 || row[0x13] > cell.Duration || row[15] != cell.Flags || row[0x17] != cell.Image)
            return;

        var matches = Entities.OfType<ArmorCapsule>().Where(c =>
            c.Game == OriginalGame.X2 && c.Part == placement.Part && c.SpawnOnNear &&
            c.ProximitySpawnOrigin.X.Floor() == placement.X && c.ProximitySpawnOrigin.Y.Floor() == placement.Y &&
            !c.MarkedToRemove && !IsInterfaceEntity(c)).Take(2).ToArray();
        if (matches.Length != 1) return;
        var capsule = matches[0];
        if (capsule.PlayerControlled || capsule.Acquiring ||
            capsule.X2ControlState is { Phase: not (X2ArmorCapsuleWorldControl.Phase.Idle or X2ArmorCapsuleWorldControl.Phase.Open) })
            return;
        // $4D shares the enemy bank with $4E and ordinary enemies. A
        // displaced or occupied owner cannot be moved to a different slot.
        if (!capsule.TryRestoreX2CameraSlot((ushort) address, row)) return;
        EnsureImportedSpawn(capsule);
        if (capsule.MarkedToRemove) return;
        capsule.Origin = (Coordinate(row[4..]), Coordinate(row[7..]));
        capsule.LastOrigin = capsule.Origin;
        capsule.RestoreOpenX2(entry, row[0x13]);
        foreach (var solid in capsule.Childs.OfType<CapsuleSolid>().ToArray())
        {
            EnsureImportedSpawn(solid);
            // $08:CC7F tests the integer words, not the retained slot fractions.
            solid.Origin = capsule.PixelOrigin;
            solid.LastOrigin = solid.Origin;
        }
    }
}
