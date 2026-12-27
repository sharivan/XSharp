using System;
using System.Buffers.Binary;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>The optional enemy module owns X2's eight projectile records.</summary>
public interface IX2WeatherHelperImporter
{
    void RestoreWeatherHelper(ushort address, ReadOnlySpan<byte> record, Vector retainedOrigin, Action<Entity> spawn);
}

/// <summary>Stage 02's two different selector $19 records, both logical.</summary>
public static class X2WeatherSlots
{
    // $07:F6EE uses the full occupancy word for duplicates, even though
    // $08:FD52 only needs the low byte to validate an existing link.
    public static ushort FindOwner(ReadOnlySpan<byte> ram)
    {
        if (ram.Length != 8192) return 0;
        ushort owner = 0;
        for (ushort address = 0x1818; address < 0x1D18; address += 32)
        {
            var slot = ram.Slice(address, 32);
            if (BinaryPrimitives.ReadUInt16LittleEndian(slot) == 0 || slot[10] != 0x19) continue;
            if (owner != 0 || slot[0] == 0 || slot[1] != 2) return 0;
            owner = address;
        }
        return owner;
    }

    // $07:F745 attempts one allocation. Absence is a valid outcome.
    internal static ushort FindHelper(ReadOnlySpan<byte> ram, ushort owner)
    {
        ushort helper = 0;
        for (ushort address = 0x1318; address < 0x1518; address += 64)
        {
            var slot = ram.Slice(address, 64);
            if (slot[0] == 0 || slot[10] != 0x19 ||
                BinaryPrimitives.ReadUInt16LittleEndian(slot[0x37..]) != owner) continue;
            if (helper != 0 || slot[0] != 1) return 0;
            helper = address;
        }
        return helper;
    }

    public static bool HasOwner(BaseEngine engine, ushort address)
    {
        // The native helper checks the current occupant by address and ID.
        // A slot reused by another type no longer satisfies the link.
        if (address == 0) return false;
        foreach (var actor in engine.Entities)
            if (actor.CameraEventSlotAddress == address && actor is IX2WeatherSource &&
                actor.Alive && !actor.MarkedToRemove && !engine.IsInterfaceEntity(actor))
                return true;
        return false;
    }
}
