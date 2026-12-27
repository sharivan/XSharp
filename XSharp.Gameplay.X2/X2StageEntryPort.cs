namespace XSharp.Gameplay.X2;

/// <summary>
/// CPU work at $00:984C for stage five, ordinary variant. The header
/// locations and lengths come from native-port-transfers/x2.json. No
/// payloads, comparison results or receiving-device timing are assumed.
/// </summary>
internal sealed class X2StageEntryPort
{
    private const byte Descriptor = 0x2D; // $06:8077 + $13
    private const int Head = 5;
    private int index;
    private X2PortTransferWork transfer = Create(0);

    public byte Selector => Selectors[index];
    public X2PortTransferPoll Poll => transfer.Boundary;
    internal X2PortTransferWork Transfer => transfer;
    public int EntryMasterCycles { get; }
    private static ReadOnlySpan<byte> Selectors => [0x4E, 0x50, 0x51, 0x55, 0x5B, 0x13];

    public X2StageEntryPort()
    {
        // Tail jump to $8465. The caller has already charged $984C.
        EntryMasterCycles = X2PortSelectorWork.StartNonzeroHead(Selectors[Head], Descriptor) +
            X2PortSelectorWork.Visit(Descriptor, false) + transfer.EntryMasterCycles;
    }

    public int Advance(bool acknowledged)
    {
        int cycles = transfer.Advance(acknowledged);
        if (Poll != X2PortTransferPoll.Completed || index == Head)
            return cycles;

        transfer = Create(++index);
        return cycles + X2PortSelectorWork.AfterDependent +
            X2PortSelectorWork.Visit((byte) (Descriptor + index), index == Head) + transfer.EntryMasterCycles;
    }

    private static X2PortTransferWork Create(int index) => Selectors[index] switch
    {
        0x4E => new(0x4E, 0xAE81, [4, 6, 2134]),
        0x50 => new(0x50, 0xC01F, [4, 6, 2260]),
        0x51 => new(0x51, 0xC90E, [4, 6, 6678]),
        0x55 => new(0x55, 0x9EAC, [4, 6, 2998]),
        0x5B => new(0x5B, 0xB75A, [26, 982]),
        0x13 => new(0x13, 0x8F8A, [2702]),
        _ => throw new InvalidOperationException("Unexpected X2 stage transfer selector.")
    };
}
