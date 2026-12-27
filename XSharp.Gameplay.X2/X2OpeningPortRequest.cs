namespace XSharp.Gameplay.X2;

/// <summary>
/// The opening's two nonzero-head requests through $8465. The requester
/// needs selector order and lengths only. No receiving-device acknowledgments
/// or elapsed fields are inferred from the amount of work.
/// </summary>
internal sealed class X2OpeningPortRequest
{
    private readonly bool grid;
    private readonly byte descriptor;
    private X2PortTransferWork transfer;
    private int index;

    public X2OpeningBoundary Command { get; }
    public X2PortTransferPoll Poll => transfer.Boundary;
    internal X2PortTransferWork Transfer => transfer;
    public int EntryMasterCycles { get; }
    public byte Selector => index switch
    {
        0 => 0x4D,
        1 => grid ? (byte) 0x4F : (byte) 0x50,
        2 => 0x53,
        3 => grid ? (byte) 0x55 : (byte) 0x56,
        _ => Head
    };
    private byte Head => grid ? (byte) 0x1E : (byte) 0x25;

    public X2OpeningPortRequest(X2OpeningBoundary command)
    {
        if (command is not (X2OpeningBoundary.PointCommand or X2OpeningBoundary.GridCommand))
            throw new ArgumentOutOfRangeException(nameof(command));

        Command = command;
        grid = command == X2OpeningBoundary.GridCommand;
        descriptor = grid ? (byte) 0x78 : (byte) 0xA2;
        transfer = Create(Selector);
        // $890E LDA immediate and near call, or $EE28 and
        // the far $8457 wrapper. Both enter the dependent walk at $848B.
        EntryMasterCycles = 16 + (grid ? 62 : 46) +
            X2PortSelectorWork.StartNonzeroHead(Head, descriptor, grid) +
            X2PortSelectorWork.Visit(descriptor, terminal: false) + transfer.EntryMasterCycles;
    }

    public int Advance(bool acknowledged)
    {
        int work = transfer.Advance(acknowledged);
        if (Poll != X2PortTransferPoll.Completed)
            return work;
        if (index == 4)
            return work + (grid ? X2PortSelectorWork.AfterLongWrapper : 0);

        index++;
        transfer = Create(Selector);
        return work + X2PortSelectorWork.AfterDependent +
            X2PortSelectorWork.Visit((byte) (descriptor + index), terminal: index == 4) +
            transfer.EntryMasterCycles;
    }

    // Framing only, from native-port-transfers/x2.json. The $FF descriptor
    // terminator selects the primary transfer, without a fifth dependency.
    private static X2PortTransferWork Create(byte id) => id switch
    {
        0x4D => new(id, 0xA63E, [4, 6, 2088]),
        0x50 => new(id, 0xC01F, [4, 6, 2260]),
        0x4F => new(id, 0xB6F2, [4, 6, 2322]),
        0x53 => new(id, 0xF3A2, [4, 6, 5896]),
        0x56 => new(id, 0xAA7D, [4, 6, 820]),
        0x55 => new(id, 0x9EAC, [4, 6, 2998]),
        0x25 => new(id, 0xF758, [2338]),
        0x1E => new(id, 0xDB9C, [742]),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };
}
