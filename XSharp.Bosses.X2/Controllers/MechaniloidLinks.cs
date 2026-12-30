using static XSharp.Bosses.X2.MechaniloidArt;

namespace XSharp.Bosses.X2;

[XSharp.Serialization.Serializable]
public sealed class MechaniloidPiece
{
    public int X256 { get; internal set; }
    public int Y256 { get; internal set; }
    public int Horizontal { get; internal set; }
    public int Upward { get; internal set; }
    public int Pose { get; internal set; }
    public int Attribute { get; internal set; }
    public int Priority { get; internal set; }
    public int Tag { get; internal set; }
    public int Remaining { get; internal set; }
    public bool Foot { get; internal set; }
    public bool Hand { get; internal set; }
    public bool Striking => Hand && (Tag & 0x40) != 0;
    public bool Contact => Foot || Hand && (Tag & 0x80) == 0;
    public int X => X256 >> 8;
    public int Y => Y256 >> 8;
    public int Bounce { get; internal set; }

    internal void Advance()
    {
        if (Remaining > 0)
        {
            Remaining--;
            X256 += Horizontal;
            Y256 -= Upward;
        }
        else if (Foot)
            X256 &= ~255;
    }
}

public sealed partial class MechaniloidControl
{
    // A,B feet, C,D fists, F shoulder pins. The head has its own update
    // between F and D in the original reverse allocation order.
    [XSharp.Serialization.Serializable]
    private sealed class Group
    {
        internal int X, Y, Cursor, Duration, Tag, Command, Offset, Count;
        internal bool Running;
    }

    private readonly Group[] groups =
    [
        new() { Offset = 0, Count = 4 }, new() { Offset = 4, Count = 4 },
        new() { Offset = 8, Count = 5 }, new() { Offset = 13, Count = 5 },
        new() { Offset = 18, Count = 2 }
    ];
    private readonly MechaniloidPiece[] pieces = Enumerable.Range(0, 20).Select(_ => new MechaniloidPiece()).ToArray();
    public IReadOnlyList<MechaniloidPiece> Pieces => pieces;
    public int Completed { get; private set; }
    public int Follow { get; private set; }
    private int footClock;
    private static int Mask(int role) => role switch { 0 => 4, 1 => 8, 2 => 1, 3 => 2, _ => 32 };

    private void Assemble()
    {
        for (int role = 0; role < groups.Length; role++)
        {
            var group = groups[role];
            group.X = X;
            group.Y = Y;
            Refresh(group, role, true);
        }
    }

    // $08:C861 only replaces the integer coordinates and attribute on refresh.
    private void Refresh(Group group, int layout, bool initial)
    {
        int cursor = Layout(layout);
        if (Read(cursor++) != group.Count) throw new InvalidDataException("Unexpected CF-0 layout length.");
        for (int i = 0; i < group.Count; i++, cursor += 9)
        {
            var piece = pieces[group.Offset + i];
            piece.X256 = (group.X + Word(cursor + 5)) * 256 + (piece.X256 & 255);
            piece.Y256 = (group.Y + Word(cursor + 7)) * 256 + (piece.Y256 & 255);
            piece.Attribute = Read(cursor + 3);
            if (!initial) continue;
            int subtype = Read(cursor + 2);
            piece.Priority = Read(cursor + 4);
            piece.Foot = i == 0 && group.Count == 4;
            piece.Hand = i == 0 && group.Count == 5;
            piece.Pose = piece.Foot ? 4 : piece.Hand ? 2 : subtype == 2 ? 3 : subtype;
        }
    }

    private void ReadBlock(Group group, int role)
    {
        int cursor = group.Cursor;
        if (Read(cursor) == 0)
        {
            cursor += 2;
            cursor += Word(cursor);
        }
        group.Duration = Read(cursor++);
        if (Read(cursor++) != group.Count) throw new InvalidDataException("Unexpected CF-0 motion length.");
        group.Tag = Read(cursor++);
        for (int i = 0; i < group.Count; i++, cursor += 8)
        {
            var piece = pieces[group.Offset + i];
            piece.Tag = group.Tag;
            piece.Remaining = Read(cursor);
            if (Read(cursor + 1) != 255) piece.Pose = Read(cursor + 1) & 127;
            piece.Priority = Read(cursor + 2) + (role is 1 or 3 or 4 ? 4 : 0);
            piece.Attribute = Read(cursor + 3);
            piece.Horizontal = Word(cursor + 4);
            piece.Upward = Word(cursor + 6);
        }
        group.Cursor = cursor;
    }

    private void UpdateGroup(int role, int dx, int dy)
    {
        var group = groups[role];
        if (group.Command != 0)
        {
            var (layout, program) = Command(role, group.Command);
            if (layout >= 0) Refresh(group, layout, false);
            group.Command = 0;
            group.Running = true;
            group.Cursor = Program(program);
            ReadBlock(group, role);
        }
        else if (group.Running)
        {
            if (--group.Duration == 0) ReadBlock(group, role);
            // D masks the punch and disable bits. C compares the full tag.
            if (group.Duration == (role == 3 ? group.Tag & 15 : group.Tag))
            {
                group.Running = false;
                Completed |= Mask(role);
            }
        }
        if (role < 2 && (Follow & 128) != 0) dx = dy = 0;
        group.X += dx;
        group.Y += dy;
        for (int i = 0; i < group.Count; i++)
        {
            var piece = pieces[group.Offset + i];
            piece.X256 += dx << 8;
            piece.Y256 += dy << 8;
            piece.Advance();
        }
    }

    private void Request(int command, int mask)
    {
        Completed = 0;
        for (int role = 0; role < groups.Length; role++)
            if ((mask & Mask(role)) != 0) groups[role].Command = command;
        if ((mask & 16) != 0)
        {
            headAction = command;
            headClock = -1;
        }
    }

    private void AdvanceLinks(int dx, int dy, int playerX)
    {
        UpdateGroup(4, dx, dy);
        UpdateHead(playerX);
        for (int role = 3; role >= 0; role--) UpdateGroup(role, dx, dy);
        if ((Follow & 3) == 0) return;
        // The two $0F feet finish sequence 5 together on the first signed cell.
        int pose = ++footClock switch { < 2 => 4, < 13 => 5, < 22 => 6, < 50 => 7, _ => 4 };
        pieces[0].Pose = pieces[4].Pose = pose;
        if (footClock == 59)
        {
            Follow &= ~3;
            footClock = 0;
        }
    }
}
