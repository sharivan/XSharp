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
    // $81:9E85 restores the selected weapon on release. $83:9C22 does not
    // issue a cloak request until the sixth active update, starting at $01A2.
    public int Palette => Duration - Remaining < 6 ? -1 : ((Duration - Remaining) / 6) & 7;
    public bool Finished { get; private set; }
    private X3BusterAnimationScript Script => Shots[selector];
    public byte Image => Script.Entries[entry].Frame;
    private byte Flags => Script.Entries[entry].Flags;
    [field: XSharp.Serialization.NamedSnapshotOnly] public bool DrawRequested { get; private set; }
    public bool CanHit => DrawRequested && (Flags & 0x40) == 0;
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
        DrawRequested = false;
        timer = charged ? Blink[0] : Script.Entries[0].Duration;
    }

    // Returns true only on entry to the split marker at $83:923D.
    public bool Step()
    {
        // Even the terminal action returns via $83:9211 and enqueues its
        // image. $83:929A releases the slot on the following visit.
        if (Finished) { DrawRequested = false; return false; }
        if (Remaining > 0)
        {
            // $83:9BAF still runs blink and palette logic on the zero update.
            Finished = --Remaining == 0;
            if (Remaining is Middle or Final) blinkIndex += 2;
            if (--timer == 0)
            {
                blinkIndex ^= 1;
                timer = Blink[blinkIndex];
                Hidden = !Hidden;
            }
            return false;
        }
        // $83:91E4 initializes the slot without queuing any OBJ. $83:920C
        // enables contact and submits the first pose on the next visit.
        DrawRequested = true;
        if (selector != 0 || --timer > 0) return false;
        entry++;
        timer = Script.Entries[entry].Duration;
        Finished = (Flags & 128) != 0;
        return (Flags & 32) != 0;
    }
}
