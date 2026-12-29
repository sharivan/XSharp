using System;
using System.Buffers.Binary;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal void RestoreX3ChargeParticle(ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!UsesX3ChargeSlots || ram.Length < 8192) return;
        var slots = X3ChargeSlots;
        slots.Pool.RestoreVacantRecords(ram);
        if (ChargingEffect != null || NativeBusterChargeState.Phase is < 4 or 12 ||
            Engine.NativeHyperChargeSelected || (ram[0x0A7D] & 1) == 0)
            return;

        int index = -1;
        for (int i = 0; i < slots.Capacity; i++)
        {
            int offset = slots.StartAddress + i * slots.SlotSize;
            if (ram[offset] != 0xFF || ram[offset + 10] != 1) continue;
            if (index >= 0) return;
            index = i;
        }
        if (index < 0 || !slots.Pool.IsVacant(index)) return;
        ushort address = (ushort)(slots.StartAddress + index * slots.SlotSize);
        var row = ram.Slice(address, slots.SlotSize);
        var state = X3ChargeParticleState.Import(row);
        if (!state.Active ||
            !Engine.Entities.TryCreate<ChargingEffect>(out var reference, new { Charger = this }))
            return;
        var effect = reference.Target;
        if (!slots.TryRestoreUntilDeath(effect, address, row))
            throw new InvalidOperationException("Expected a vacant X3 player effect slot.");
        effect.BindX3Particle(slots, new SnesObjectSlot(address, row[4], row[7]), state);
        chargingEffect = reference;
        spawn(effect);
        // The player may already have been pushed away by terrain.
        var position = new Vector(BinaryPrimitives.ReadInt16LittleEndian(row[5..]),
            BinaryPrimitives.ReadInt16LittleEndian(row[8..]));
        effect.ResumeX3Particle(position, (row[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT,
            (row[14] & 128) != 0, row[23] & 127);
    }
}
