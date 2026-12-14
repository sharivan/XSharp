using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Players.X1ChameleonStingData;

namespace XSharp.Engine.Players;

[XSharp.Serialization.Serializable]
internal sealed class X1ChameleonStingControl
{
    private int selector, entry, timer, blinkIndex;
    public int Remaining { get; private set; }
    public bool Hidden { get; private set; }
    public int Palette => ((Duration - Remaining) / 6) & 7;
    public bool Finished { get; private set; }
    private X3BusterAnimationScript Script => Shots[selector];
    public byte Image => Script.Entries[entry].Frame;
    private byte Flags => Script.Entries[entry].Flags;
    public bool CanHit => Remaining == 0 && !Finished && (Flags & 0x40) == 0;
    public Box ContactBox
    {
        get
        {
            int i = selector == 0 ? 4 * (Flags & 15) : 16;
            int x = Contact[i + 2], y = Contact[i + 3];
            return new(((sbyte)Contact[i], (sbyte)Contact[i + 1]), (-x, -y), (x, y));
        }
    }

    public static Vector Offset(int ray, bool right) =>
        new(Origins[2 * (ray - 1)] * (right ? -1 : 1), Origins[2 * ray - 1]);

    public static Vector Travel(int ray, bool right) => ray == 0 ? Vector.NULL_VECTOR :
        new(FixedSingle.FromSubpixels(right ? Speed : -Speed), FixedSingle.FromSubpixels(-Vertical[ray - 1]));

    public void Begin(bool charged, int ray)
    {
        selector = ray;
        entry = blinkIndex = 0;
        Hidden = Finished = false;
        Remaining = charged ? Duration : 0;
        timer = charged ? Blink[0] : Script.Entries[0].Duration;
    }

    // Returns true only on entry to the split marker at $83:923C.
    public bool Step()
    {
        if (Finished) return false;
        if (Remaining > 0)
        {
            if (--Remaining == 0) { Finished = true; Hidden = false; return false; }
            if (Remaining is Middle or Final) blinkIndex += 2;
            if (--timer == 0)
            {
                blinkIndex ^= 1;
                timer = Blink[blinkIndex];
                Hidden = !Hidden;
            }
            return false;
        }
        if (selector != 0 || --timer > 0) return false;
        entry++;
        timer = Script.Entries[entry].Duration;
        Finished = (Flags & 128) != 0;
        return (Flags & 32) != 0;
    }
}
