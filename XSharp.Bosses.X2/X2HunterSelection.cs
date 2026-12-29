using XSharp.Engine.Games;

namespace XSharp.Bosses.X2;

/// <summary>Type 3 $36. The graphics lookup and the later body lookup
/// are different visits. Agile keeps the original slot. The other two
/// Hunters leave this owner waiting for a second slot to become idle.</summary>
[XSharp.Serialization.Serializable]
public sealed class X2HunterSelection
{
    public enum Phase
    {
        Initial, Loading, Agile, Delegated, Departure, Award, Restoring, Released, Inactive
    }

    public readonly record struct Output(byte? Graphics = null, byte? Message = null,
        bool TakeControl = false, bool StartAgile = false, bool Release = false, bool Retire = false);

    public Phase State { get; private set; }
    public X2Hunter? Body { get; private set; }
    public ushort ChildAddress { get; private set; }
    public byte PreviousGraphics { get; private set; }
    public int Remaining { get; private set; }

    public Output Begin(int stage, X2HunterRooms rooms, byte previous, byte graphicsBase)
    {
        if (State != Phase.Initial) throw new InvalidOperationException("The Hunter room is already active.");
        PreviousGraphics = previous;
        if (rooms.At(stage) is not X2Hunter first) return Retire();
        State = Phase.Loading;
        return new(Graphics: checked((byte)(graphicsBase + (int)first)), TakeControl: true);
    }

    private Output Retire()
    {
        State = Phase.Inactive;
        return new(Retire: true);
    }

    // $04:BB43 publishes the empty history sentinel first. A linked
    // child instead takes $04:BC20 and supplies a one-visit delay.
    public void FinishAgile()
    {
        if (State != Phase.Agile) throw new InvalidOperationException("Agile is not active.");
        Depart(32);
    }

    private void Depart(int visits)
    {
        Remaining = visits;
        State = Phase.Departure;
    }

    public Output Advance(int stage, X2HunterRooms rooms, bool graphicsBusy, bool printing,
        Func<X2Hunter, ushort?> allocate, Func<ushort, bool> occupied)
    {
        switch (State)
        {
            case Phase.Loading:
                if (graphicsBusy) break;
                // $04:B7F0 repeats the low-nibble lookup on every
                // allocation attempt. It does not reissue $00:AD18.
                if (rooms.At(stage) is not X2Hunter next)
                {
                    // A changed campaign can remove the assignment while
                    // a load is pending. There is no body to award.
                    State = Phase.Restoring;
                    return new(Graphics: PreviousGraphics);
                }
                if (next == X2Hunter.Agile)
                {
                    State = Phase.Agile;
                    Body = next;
                    return new(StartAgile: true);
                }
                if (allocate(next) is not ushort address) break;
                ChildAddress = address;
                Body = next;
                State = Phase.Delegated;
                break;
            case Phase.Delegated:
                // The parent polls the low activity byte at the saved
                // address, even if another actor has reused it.
                if (!occupied(ChildAddress)) Depart(1);
                break;
            case Phase.Departure:
                if (--Remaining != 0) break;
                State = Phase.Award;
                // $04:BB70 re-reads the recipient before $06:D01F.
                return new(Message: rooms.At(stage) switch
                {
                    X2Hunter.Agile => 0x2F,
                    X2Hunter.Serges => 0x2D,
                    X2Hunter.Violen => 0x2E,
                    _ => null
                });
            case Phase.Award:
                if (printing) break;
                State = Phase.Restoring;
                return new(Graphics: PreviousGraphics);
            case Phase.Restoring:
                if (graphicsBusy) break;
                State = Phase.Released;
                return new(Release: true);
            case Phase.Released:
                return Retire();
        }
        return default;
    }

    public static bool MarkSeen(CampaignContext campaign, int stage, X2Hunter hunter)
    {
        var rooms = campaign.X2HunterRooms;
        if (rooms.At(stage) != hunter || (rooms[hunter] & 0x20) != 0) return false;
        campaign.X2HunterRooms = Replace(rooms, hunter, (byte)(rooms[hunter] | 0x20));
        return true;
    }

    public static void Recover(CampaignContext campaign, int stage, X2Hunter hunter)
    {
        var rooms = campaign.X2HunterRooms;
        if (rooms.At(stage) != hunter) return;
        campaign.X2HunterRooms = Replace(rooms, hunter, (byte)(stage | 0x40));
        campaign.ZeroParts |= X2HunterRooms.Part(hunter);
    }

    private static X2HunterRooms Replace(X2HunterRooms rooms, X2Hunter hunter, byte value) => hunter switch
    {
        X2Hunter.Agile => rooms with { Agile = value },
        X2Hunter.Serges => rooms with { Serges = value },
        X2Hunter.Violen => rooms with { Violen = value },
        _ => throw new ArgumentOutOfRangeException(nameof(hunter))
    };
}
