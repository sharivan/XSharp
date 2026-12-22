using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

internal static class X3WeaponHitboxes
{
    // Addresses are offsets in bank $06. The Kangaroo head can inherit
    // any of these records from the previous occupant of a weapon slot.
    internal static Box At(ushort address, bool right)
    {
        if (address == 0xB7FB)
            return new Box(Vector.NULL_VECTOR, (-4, -4), (4, 4));

        if (address == X3TornadoFangControl.HitboxAddress)
            return new Box((right ? 5 : -5, 0), (-9, -7), (9, 7));

        (byte[] data, int index) = address switch
        {
            >= 0xB7FF and <= 0xB813 when (address - 0xB7FF) % 4 == 0 =>
                (X3BusterAnimationData.SemiHitboxes, address - 0xB7FF),
            0xB867 or 0xB86B => (X3BusterAnimationData.ChargedHitboxes, address - 0xB867),
            0xBB1A or 0xBB1E => (X3BusterAnimationData.ArmOrbHitboxes, address - 0xBB1A),
            0xBB98 or 0xBB9C => (X3BusterAnimationData.ArmCrossHitboxes, address - 0xBB98),
            0xB9EA or 0xB9F4 or 0xB9FE or 0xBA08 or 0xBA12 =>
                (X3FrostShieldData.CollisionAndMotion, address - 0xB9EA),
            0xBACA or 0xBACE or 0xBAD8 => (X3FrostShieldData.Charged, address - 0xBACA),
            >= 0xBAEE and <= 0xBB02 when (address - 0xBAEE) % 4 == 0 =>
                (X3TornadoFangData.Hitboxes, address - 0xBAEE),
            _ => (null, 0)
        };
        if (data == null) return Box.EMPTY_BOX;
        int dx = (sbyte)data[index], dy = (sbyte)data[index + 1];
        int halfX = data[index + 2], halfY = data[index + 3];
        return new Box((right ? -dx : dx, dy), (-halfX, -halfY), (halfX, halfY));
    }
}
