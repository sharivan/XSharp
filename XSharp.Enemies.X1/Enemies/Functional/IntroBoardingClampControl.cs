using System;

namespace XSharp.Enemies.X1;

// $83:FA36..FACB. The passenger reads this record in the enemy pass,
// before the effect pass updates the clamp. A held image stops its clock.
[XSharp.Serialization.Serializable]
internal sealed class IntroBoardingClampControl
{
    private int frame;
    internal int Phase { get; private set; }
    internal int Timer { get; private set; } = 84;
    internal int Remaining { get; private set; } = 4;
    internal bool Finished => Phase == 8 && Timer == 0;

    // $AF:B796 and $AF:B7C7 use the existing delivery-clamp images.
    private static ReadOnlySpan<byte> Opening => [0, 1, 2, 3, 4, 5, 4, 5, 5];
    private static ReadOnlySpan<byte> Closing => [3, 2, 1, 0, 0];
    internal int Image => Phase < 6 ? Opening[frame] : Closing[frame];
    internal int Cursor => (Phase < 6 ? 0xB796 : 0xB7C7) + 3 * frame;
    internal int Flags => Phase < 6
        ? (frame == Opening.Length - 1 ? 0x80 : 0)
        : (frame == Closing.Length - 1 ? 0x83 : frame);

    internal bool RequestClosure()
    {
        if (Phase != 4)
            return false;
        Timer = 1;
        return true;
    }

    private void TickImage()
    {
        if (--Remaining == 0)
        {
            frame++;
            Remaining = Phase < 6 && frame >= 5 ? 2 : 4;
        }
    }

    // Return the signed displacement in 1/256 pixels. The stored velocity
    // changes on the last closing image, one tick before retraction.
    internal int Advance()
    {
        switch (Phase)
        {
            case 0:
                if (--Timer == 0)
                    Phase = 2;
                return 128;
            case 2:
                if ((Flags & 0x80) != 0)
                {
                    Timer = 60;
                    Phase = 4;
                }
                TickImage();
                break;
            case 4:
                if (--Timer == 0)
                {
                    Phase = 6;
                    frame = 0;
                    Remaining = 4;
                }
                break;
            case 6:
                if ((Flags & 0x80) != 0)
                {
                    Timer = 42;
                    Phase = 8;
                }
                TickImage();
                break;
            case 8 when Timer > 0:
                Timer--;
                return -256;
        }
        return 0;
    }
}
