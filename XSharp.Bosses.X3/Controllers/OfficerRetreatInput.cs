namespace XSharp.Bosses.X3;

/// <summary>Live $09CC, room origin and camera top for the shared $05:A9CB retreat.</summary>
public readonly record struct OfficerRetreatInput(byte Clock, int RoomTop, int CameraTop)
{
    internal static (int Y, bool Leaving) Advance(OfficerRetreatInput? input, int age, int anchor,
        ref int step, ref int distance)
    {
        // Standalone controllers without a supplied clock start on phase zero.
        int clock = input?.Clock ?? age;
        if ((clock & 7) == 0) step = (step << 1) & 255;
        if ((clock & 1) != 0)
        {
            distance = (distance + step) & 0xFFFF;
            return (anchor + distance, false);
        }

        int y = anchor - distance;
        // $05:A9F2 adds 48 to the world word before an unsigned comparison.
        bool leaving = input is { } room
            ? unchecked((ushort)(room.RoomTop + y + 48)) < unchecked((ushort)room.CameraTop)
            : y < -48;
        return (y, leaving);
    }
}
