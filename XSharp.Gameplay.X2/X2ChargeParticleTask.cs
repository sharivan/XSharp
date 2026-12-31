using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

/// <summary>The $0B48 effect pass owns the charge animation and the release
/// of +$A5 bit zero. The projectile pass owns the other bits.</summary>
[Serializable]
public sealed class X2ChargeParticleTask
{
    private readonly SnesObjectSlotPool slots = new(0x0B48, 32, 12);
    private SnesObjectSlot slot;
    private byte palette;
    private bool initialized;

    public bool Active => slot.Address != 0;
    public ushort Address => slot.Address;
    public byte Group { get; private set; }
    public byte Image { get; private set; }
    public byte Flags11 { get; private set; }
    public bool Submitted { get; private set; }
    public Vector Origin { get; private set; }
    public int HandlerMasterCycles { get; private set; }
    public X2Cx4SpriteRecord Sprite =>
        new(Group, Image, Flags11, (ushort)Origin.Y.Floor()) { OwnerAddress = Address, X = (ushort)Origin.X.Floor() };

    public X2ChargeParticleTask(ReadOnlySpan<byte> memory) => slots.ImportInitialState(memory);

    internal X2ChargeParticleTask(SnesObjectSlotPool shared) => slots = shared;

    private X2ChargeParticleTask() { }

    /// <summary>Restore an already initialized effect. An empty pool with
    /// the request bit still set is valid after a failed allocation.</summary>
    public static X2ChargeParticleTask FromInitialState(ReadOnlySpan<byte> memory)
    {
        var task = new X2ChargeParticleTask();
        task.slots.RestoreVacantRecords(memory);
        for (int address = 0x0B48; address < 0x0CC8; address += 32)
        {
            var record = memory.Slice(address, 32);
            int header = BinaryPrimitives.ReadUInt16LittleEndian(record);
            if (header == 0) continue;
            int image = record[23] & 127;
            if (task.Active || (memory[X2SceneMemory.PlayerAddress + 0xA5] & 1) == 0 ||
                header != 0x01FF || record[10] != 1 || record[16] is not (0 or 4 or 6) ||
                record[18] != 2 || record[19] != 1 || record[22] is < 0x6F or > 0x71 ||
                record[23] < 128 || image >= 22 ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[20..]) != 0xD3A5 + 3 * image)
                throw new NotSupportedException("Expected a single live X2 charge particle.");
            if (!task.slots.TryRestoreOwner(0, address, record) || !task.slots.TryGetOwnedSlot(0, out task.slot))
                throw new InvalidOperationException("Cannot restore the X2 charge particle slot.");

            task.initialized = true;
            task.Image = (byte)image;
            task.Group = record[22];
            task.palette = record[16];
            task.Flags11 = record[17];
            task.Submitted = (record[14] & 0x80) != 0;
            task.Origin = task.slot.ApplyFractions(new(BinaryPrimitives.ReadUInt16LittleEndian(record[5..]),
                BinaryPrimitives.ReadUInt16LittleEndian(record[8..])));
        }
        return task;
    }

    /// <summary>$08:BC54 requests once on the change to phase four.
    /// A failed claim still sets the low bit. Only an actual owner can clear it.</summary>
    public byte Request(byte trigger)
    {
        if (Active) throw new InvalidOperationException("A charge particle is already active.");
        if (slots.TryAllocate(0, out slot))
        {
            initialized = false;
            Origin = slot.ApplyFractions(default);
        }
        return (byte)(trigger | 1);
    }

    /// <summary>Visit after the player and weapon passes, before late terrain.
    /// Returns the surviving player trigger byte. Clocks include $00:FA05..FA09.</summary>
    public byte Visit(byte trigger, SnesBusterChargeControl.State charge, byte health, bool arms,
        ushort x, ushort y, byte attributes, ushort cameraX, ushort cameraY)
    {
        Submitted = false;
        HandlerMasterCycles = 0;
        if (!Active) return trigger;
        if (!initialized)
        {
            // $2A:C16B selects sequence 0 even if the owner has just died.
            initialized = true;
            Group = 0x6F;
            Image = palette = 0;
            HandlerMasterCycles = 1476;
        }

        if ((health & 127) == 0 || charge.Phase < 4)
        {
            HandlerMasterCycles += (health & 127) == 0 ? 522 : 580;
            slots.Release(0, Origin);
            slot = default;
            return (byte)(trigger & ~1);
        }

        // $2A:C19C tests exact counters. Sheet changes preserve the
        // sequence and may be skipped if the visit was missed.
        if (charge.Counter == 0x50)
        {
            Group = 0x70;
            palette |= 4;
            HandlerMasterCycles += 2516;
        }
        else if (arms && charge.Counter == 0x8C)
        {
            Group = 0x71;
            palette |= 6;
            HandlerMasterCycles += 2676;
        }
        else HandlerMasterCycles += arms ? 2570 : 2490;
        Origin = slot.ApplyFractions(new(x, y));
        Flags11 = (byte)((attributes & 0x70) | palette);
        // $08:C673 advances before $00:D859, including on initial setup.
        if (++Image == 22)
        {
            Image = 0;
            HandlerMasterCycles += 108;
        }

        if (unchecked((ushort)(x - cameraX + 32)) >= 320)
            HandlerMasterCycles -= 548;
        else if (unchecked((ushort)(y - cameraY + 16)) >= 256)
            HandlerMasterCycles -= 384;
        else Submitted = true;
        return trigger;
    }
}
