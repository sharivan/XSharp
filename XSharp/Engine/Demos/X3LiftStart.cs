using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Demos;

internal readonly record struct X3LiftStart(ushort Address, bool Pending, bool Moving,
    bool Returning, int Delay, bool SupportingPlayer, bool Retiring = false)
{
    public static X3LiftStart Read(ReadOnlySpan<byte> ram, int x, int home, int travel)
    {
        for (ushort address = 0x0D18; address < 0x10D8; address += 64)
        {
            var row = ram.Slice(address, 64);
            if (row[0] == 0 || row[10] != 0x26 || row[1] is not (0 or 2 or 4) ||
                !X3VerticalLiftControl.IsPlacement(row[11]) ||
                X3VerticalLiftControl.Travel(row[11] & 127) != travel ||
                BinaryPrimitives.ReadUInt16LittleEndian(row[5..]) != x)
                continue;

            // $07:E41B saves the home word on initialization. Before then
            // +37 and the direction, contact and delay can belong to a previous actor.
            bool pending = row[1] == 0;
            if (BinaryPrimitives.ReadUInt16LittleEndian(row[(pending ? 8 : 0x37)..]) != home) continue;
            if (pending) return new(address, true, false, false, 0, false);
            if (row[1] == 4) return new(address, false, false, false, 0, false, true);
            if (row[2] is not (0 or 2 or 4)) continue;

            // $07:E47F checks X first, then the vehicle. In motion the
            // order reverses. +39 retains the first result on departure.
            bool support = (ram[0xA04] & 4) != 0 && ((row[0x2C] | row[0x39]) & 1) != 0;
            return new(address, false, row[2] != 4, (row[0x35] != 0) != (travel > 0), row[0x36], support);
        }
        return default;
    }
}
