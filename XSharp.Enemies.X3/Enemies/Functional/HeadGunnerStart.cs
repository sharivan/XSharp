using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 USA $07:C4FA, ordinary reinforced placement in its idle horizontal cycle.</summary>
internal sealed record HeadGunnerStart(HeadGunner Actor, Vector Origin, Direction Facing, byte AttackTicks,
    bool LowerMuzzle, byte Rounds, bool Released, bool Submitted) : IX3CameraEnemyState
{
    internal static HeadGunnerStart? Read(HeadGunner actor, ReadOnlySpan<byte> row, Vector placement)
    {
        // Exclude initialization, retirement, drill, hurt, fixed-facing and Customer placements.
        // The first windup uses the idle image too. Check the actual script and its clock.
        if (row.Length != 64 || row[0] != 1 || row[1] != 2 || row[2] != 0 || row[3] != 0 ||
            row[0x0A] != 0x18 || row[0x0B] != 0 || row[0x0E] is not (0 or 0x81) ||
            row[0x0F] != 0x80 || row[0x13] != 0xFE || BinaryPrimitives.ReadUInt16LittleEndian(row[0x14..]) != 0x95D5 ||
            row[0x17] != 0x81 || BinaryPrimitives.ReadUInt32LittleEndian(row[0x1A..]) != 0 ||
            row[0x26] != 6 || row[0x27] != 18 || row[0x28] != 4 || row[0x2F] != 0 || row[0x38] != 1)
            return null;

        // $07:C4CB initializes +36 to one. $07:C59E alternates muzzle height
        // and reloads +35; the longer second reload enters a separate action.
        if (row[0x36] > 1 || row[0x37] != 3 || row[0x35] == 0 || row[0x35] > (row[0x36] == 1 ? 48 : 64))
            return null;

        int x = BinaryPrimitives.ReadUInt16LittleEndian(row[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(row[8..]);
        if (placement.X.Floor() != x || placement.Y.Floor() != y + 8)
            return null;

        var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(x, row[4]),
            FixedSingle.FromPixelsAndSubPixels(y, row[7]));
        return new(actor, origin, (row[0x11] & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT,
            row[0x35], row[0x36] != 0, row[0x37], row[0x39] != 0, row[0x0E] != 0);
    }

    public void Resume() => Actor.RestoreIdle(this);
}
