using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2GraphicsDecodeCpuStep(X2GraphicsDecodeWork Work, int IntrinsicMasterCycles);

/// <summary>
/// Optional X2 USA $00:B25E decompressor CPU-work accounting for slow LoROM,
/// aligned direct page and 16-bit indices. Uses the existing decoder for data.
/// Counts CPU bus/internal work, excluding refresh, H/DMA, interrupts, other tasks
/// and scheduler suspension. No frame number or display cadence is an input.
/// </summary>
[Serializable]
public sealed class X2GraphicsDecodeCpuTask
{
    // $00:B25E..B290, before entering the first $8184 checkpoint.
    public const int StartupMasterCycles = 768;
    // $8184 SEP / BIT / untaken BMI. RTS is included in Resume below.
    public const int UninterruptedCheckpointPollMasterCycles = 70;

    private X2GraphicsDecodeTask decoder;
    private int tokensRemaining;
    private int sourceAddress;
    private bool matchingValidationWord;
    public long IntrinsicMasterCycles { get; private set; } = StartupMasterCycles;
    internal int SourceAddress => sourceAddress;
    internal bool MatchingValidationWord => matchingValidationWord;
    public X2GraphicsYieldPoint Boundary => decoder.Boundary;
    public bool Completed => decoder.Completed;
    public int ConsumedBytes => decoder.ConsumedBytes;
    public int ProducedBytes => decoder.ProducedBytes;
    public int RemainingBytes => decoder.RemainingBytes;
    public ReadOnlySpan<byte> Output => decoder.Output;

    /// <param name="sourceLoRomAddress">Original compressed source, including its initial 16-bit bank offset.</param>
    /// <param name="destinationBase">Native F9 destination, bounded by the B33B..B33E output guard.</param>
    /// <param name="validationWord">The caller's retained WRAM $7F:D000 value, tested by B2F7 after copies.</param>
    public X2GraphicsDecodeCpuTask(ReadOnlySpan<byte> bytes, int size, int sourceLoRomAddress,
        ushort destinationBase = 0, ushort validationWord = 0)
        : this(bytes, size, sourceLoRomAddress, destinationBase, validationWord, false) { }

    internal X2GraphicsDecodeCpuTask(ReadOnlySpan<byte> bytes, int size, int sourceLoRomAddress,
        ushort destinationBase, ushort validationWord, bool lengthsOnly)
    {
        if (size is <= 0 or > 0x8000)
            throw new ArgumentOutOfRangeException(nameof(size));
        if (destinationBase + size > 0x8000)
            throw new ArgumentOutOfRangeException(nameof(destinationBase));
        // The pinned X2 resources use low slow-ROM banks. Fast-ROM or different
        // bus mappings need their own cost model, rather than a guessed scale.
        if (sourceLoRomAddress < 0 || sourceLoRomAddress > 0x3FFFFF || (sourceLoRomAddress & 0xFFFF) < 0x8000)
            throw new ArgumentOutOfRangeException(nameof(sourceLoRomAddress));
        decoder = new(bytes, size, lengthsOnly);
        sourceAddress = sourceLoRomAddress;
        matchingValidationWord = validationWord == size;
    }

    /// <summary>
    /// Executes one existing decoder checkpoint. After a native scheduler yield,
    /// execution returns at $8156 instead of repeating $8184's normal poll.
    /// The caller accounts for saving/restoring that scheduler context separately.
    /// </summary>
    public X2GraphicsDecodeCpuStep Resume(bool returningFromScheduler = false)
    {
        X2GraphicsYieldPoint before = decoder.Boundary;
        int oldSource = decoder.ConsumedBytes;
        X2GraphicsDecodeWork work = decoder.Resume();
        int cycles;
        if (before == X2GraphicsYieldPoint.AfterBackReference && --tokensRemaining == 0)
        {
            // B30E..B314 then B28B..B290: a separate empty checkpoint.
            cycles = 382;
        }
        else
        {
            // Includes the normal 112-clock checkpoint return. Group setup adds
            // 226 clocks; continuing a partial group after a copy adds 116.
            if (before == X2GraphicsYieldPoint.BeforeGroup)
            {
                tokensRemaining = 8;
                cycles = 338;
            }
            else
                cycles = 228;
            tokensRemaining -= work.LiteralBytes;
            // ASL/BCC, literal read/write, counters and continuation: 410 clocks.
            cycles += work.LiteralBytes * 410;
            if (work.BackReferences != 0)
            {
                // Setup 558; copy loop 164*N-6; normal post-copy tail 638.
                cycles += 1190 + work.CopiedBytes * 164;
                if (matchingValidationWord)
                    cycles -= 8; // Taken B2FB skips NOP.
                if (decoder.Completed)
                    cycles -= 52; // B301 branches to B33A, without another checkpoint.
            }
            else if (decoder.Completed)
            {
                cycles += 6; // Final literal exits at B32B and runs B33A..B340.
            }
            else
            {
                cycles += 142; // Eighth literal enters the next group checkpoint.
            }
        }
        // Every consumed source byte increments Y. Crossing FFFF replaces the
        // ordinary taken BNE with LDY #8000 / INC F8, adding 56 clocks.
        cycles += (SourceBankCrossings(decoder.ConsumedBytes) - SourceBankCrossings(oldSource)) * 56;
        if (returningFromScheduler)
            cycles -= UninterruptedCheckpointPollMasterCycles;
        IntrinsicMasterCycles += cycles;
        return new(work, cycles);
    }

    private int SourceBankCrossings(int consumed)
    {
        int firstBankBytes = 0x10000 - (sourceAddress & 0xFFFF);
        return consumed < firstBankBytes ? 0 : 1 + (consumed - firstBankBytes) / 0x8000;
    }
}
