using System;
using System.Buffers.Binary;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal void RestoreX2ChargeParticle(ReadOnlySpan<byte> ram, Action<Entity> spawn)
    {
        if (!UsesX2ChargeSlots) return;
        var effects = X2ChargeSlots;
        effects.Pool.RestoreVacantRecords(ram);
        if (ChargingEffect != null || NativeBusterChargeState.Phase < 4 ||
            (ram[0x09D8 + 0xA5] & 1) == 0)
            return;

        // $08:C3F5 allocates status FF, ID 1. A live source must uniquely
        // identify a slot and an initialized visit of the fixed sequence.
        int index = -1;
        for (int i = 0; i < effects.Capacity; i++)
        {
            int offset = effects.StartAddress + i * effects.SlotSize;
            if (ram[offset] != 0xFF || ram[offset + 10] != 1) continue;
            if (index >= 0) return;
            index = i;
        }
        if (index < 0 || !effects.Pool.IsVacant(index)) return;
        ushort address = (ushort)(effects.StartAddress + index * effects.SlotSize);
        var record = ram.Slice(address, effects.SlotSize);
        int image = record[0x17] & 127;
        if (record[1] != 1 || record[0x16] is < 0x6F or > 0x71 ||
            image >= NativeChargeParticles.Images || record[0x13] != 1 ||
            BinaryPrimitives.ReadUInt16LittleEndian(record[0x14..]) != 0xD3A5 + 3 * image ||
            !Engine.Entities.TryCreate<ChargingEffect>(out var reference, new { Charger = this }))
            return;

        var effect = reference.Target;
        if (!effects.TryRestoreUntilDeath(effect, address, record))
            throw new InvalidOperationException("Expected a vacant X2 player effect slot.");
        effect.BindX2Particle(new SnesObjectSlot(address, record[4], record[7]));
        chargingEffect = reference;
        spawn(effect);
        var position = new Vector(BinaryPrimitives.ReadUInt16LittleEndian(record[5..]),
            BinaryPrimitives.ReadUInt16LittleEndian(record[8..]));
        effect.ResumeX2Particle(position, (record[17] & 64) != 0 ? Direction.RIGHT : Direction.LEFT,
            record[0x16] - 0x6E, image);
    }
}
