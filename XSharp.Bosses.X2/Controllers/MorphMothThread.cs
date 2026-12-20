using XSharp.Engine.Collision;
using XSharp.Engine.Parity;
using Body = XSharp.Bosses.X2.MorphMothControl;

namespace XSharp.Bosses.X2;

/// <summary>X2 $3B cocoon. The body reads last update's links, then actor
/// $13 extends the thread and small effects $2D/$2E update their poses.</summary>
[XSharp.Serialization.Serializable]
public sealed class MorphMothThread
{
    public const int HeadIndex = 30; // $7F:BE00..BE3B holds thirty link pointers.
    public const int Capacity = HeadIndex + 1;
    private const int Mask = 0xFFFFFF;
    private const byte Empty = 0, SwingLink = 1, NewStrand = 2, Strand = 3, Taut = 4;

    public readonly record struct Part(int XRaw, int YRaw, int Group, int Script, int AnimationAge,
        bool FacingRight, bool Flipped);

    private readonly int[] x = new int[Capacity], y = new int[Capacity];
    private readonly byte[] kind = new byte[HeadIndex];
    private byte orientation;
    private bool head, starting, held;
    private int holdTicks, advanceTicks, frame;
    private byte length;

    public byte? ThreadLength => held ? length : null;
    public bool HeadActive => head;

    /// <summary>CX4 command $13 returns signed components. The body treats the second
    /// component as increasing world Y for links and as upward velocity for release.</summary>
    public static (short X, short Y) Project(int angle, int length)
    {
        var velocity = X2Cx4Geometry.Velocity(angle, length);
        return ((short)(velocity.X.RawValue >> 8), (short)(-velocity.Y.RawValue >> 8));
    }

    // $03:B309/B497 selects the last live link among the first twelve, before
    // $03:B3FF refreshes the displacement for the small-effect pass.
    public Body.Inputs Apply(Body body, Body.Inputs input)
    {
        var release = Project(body.Angle >> 8, 0x400);
        input = input with
        {
            ThreadLength = ThreadLength,
            ReleaseHorizontal = release.X,
            ReleaseUpward = release.Y
        };
        for (int link = 11; link >= 0; link--)
            if (kind[link] == SwingLink)
                return input with { AnchorX = x[link], AnchorY = y[link] };
        return input;
    }

    public void Handle(Body body, Body.Signal signal)
    {
        switch (signal.Kind)
        {
            case Body.Event.AddLink:
                kind[signal.Value] = SwingLink;
                x[signal.Value] = body.X & 0xFFFF00;
                y[signal.Value] = (signal.Detail << 8) & Mask;
                break;
            case Body.Event.RemoveLink:
                // The transformation keeps issuing removals until the unsigned count wraps.
                if ((uint)signal.Value < HeadIndex) kind[signal.Value] = Empty;
                if (held) length = unchecked((byte)(length - 1));
                break;
            case Body.Event.ClearLinks:
                Array.Clear(kind);
                break;
            case Body.Event.ReleaseThread:
                head = held = false;
                break;
            case Body.Event.RequestThread:
                head = starting = true;
                held = false;
                length = 0;
                advanceTicks = holdTicks = 0;
                x[HeadIndex] = body.X & 0xFFFF00;
                y[HeadIndex] = body.Y & 0xFFFF00;
                break;
        }
    }

    public void Advance(Body body, int frame, Func<int, int, CollisionData> materialAt)
    {
        this.frame = frame;
        int previousLength = length;
        if (head) AdvanceHead(materialAt);
        orientation = (byte)(body.Angle >> 12);
        var step = Project(body.Angle >> 8, 0x800);
        for (int i = 0; i < HeadIndex; i++)
        {
            switch (kind[i])
            {
                case SwingLink when i > 0 && kind[i - 1] == SwingLink:
                    x[i] = (x[i - 1] + step.X) & Mask;
                    y[i] = (y[i - 1] + step.Y) & Mask;
                    break;
                case NewStrand when i < previousLength:
                    kind[i] = held ? Taut : Strand;
                    break;
                case Strand when held:
                    kind[i] = Taut;
                    break;
            }
        }
    }

    // $03:E771 initializes without motion. $03:E7BD moves Y only, probes the
    // ceiling and allocates one effect every other pass, starting at Y - 4.
    private void AdvanceHead(Func<int, int, CollisionData> materialAt)
    {
        if (starting)
        {
            starting = false;
            return;
        }
        if (held)
        {
            if (--holdTicks == 0) head = false;
            return;
        }
        if (length == HeadIndex) return;
        int oldY = y[HeadIndex];
        int nextY = oldY - 0x400;
        int worldX = x[HeadIndex];
        var contact = X2FlatTerrain.Resolve(worldX, nextY, worldX, oldY, 0x400, 0, 0, 5, 5, 0, materialAt);
        y[HeadIndex] = contact.Y256 & Mask;
        if (contact.Ceiling)
        {
            held = true;
            holdTicks = 10;
        }
        else if ((advanceTicks++ & 1) == 0)
        {
            x[length] = worldX;
            y[length] = y[HeadIndex];
            kind[length++] = NewStrand;
        }
    }

    public bool TryGetPart(int index, out Part part)
    {
        part = default;
        if ((uint)index >= Capacity) return false;
        int script;
        bool right;
        if (index == HeadIndex)
        {
            if (!head || starting || !held && advanceTicks == 0) return false;
            script = 0;
            right = true;
        }
        else if (kind[index] == SwingLink)
        {
            // $06:E6CE, eight descending selectors then the mirrored half.
            right = orientation >= 8;
            script = right ? orientation - 7 : 8 - orientation;
        }
        else
        {
            if (kind[index] == Empty) return false;
            script = kind[index] == Taut ? 10 : 9;
            right = kind[index] == Strand && (frame & 2) != 0;
        }
        part = new Part(x[index], y[index], 0x4F, script, 0, right, false);
        return true;
    }
}
