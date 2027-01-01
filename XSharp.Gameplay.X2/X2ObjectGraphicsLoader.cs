using System.Buffers.Binary;
using XSharp.Engine.Parity;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public enum X2ObjectGraphicsPhase : byte
{
    Inactive, Requested, WaitingForDecoder, UploadBudget, ScriptMarker, NextResource
}

/// <summary>CPU work from the slot-one test at $810A through arrival at $8118.</summary>
public readonly record struct X2ObjectGraphicsVisit(int IntrinsicMasterCycles, bool RegisteredDecoder = false,
    bool UploadCompleted = false);

/// <summary>One caller-supplied object job, without an image or palette contents.</summary>
public readonly record struct X2ObjectGraphicsJob(X2ObjectGraphicsLoad Load, X2CompressedGraphicsResource Source,
    ReadOnlyMemory<byte> Compressed, ReadOnlyMemory<byte> TransferScript, ReadOnlyMemory<byte> PaletteRowLengths)
{
    internal ReadOnlyMemory<byte> TokenLengths { get; init; }
}

/// <summary>
/// Device-free X2 USA object load task ($00:AD38), its slot-six decoder and
/// shared general upload queue. One visit per admitted scheduler pass. A timing
/// host owns other tasks, interrupt entry, RTI, refresh and all elapsed time.
/// No work is run by the default gameplay loop.
/// </summary>
[Serializable]
public sealed class X2ObjectGraphicsLoader : XSharp.Engine.IX2ObjectGraphicsTask
{
    // $0040 remains set between resources and after the last upload until
    // $00:ADBC releases slot one. $F5 is only the slot-six decoder latch.
    bool XSharp.Engine.IX2ObjectGraphicsTask.IsActive(int stage) =>
        Stage == stage && Phase != X2ObjectGraphicsPhase.Inactive;

    bool XSharp.Engine.IX2ObjectGraphicsTask.HasPendingTransfers(int stage) =>
        Stage == stage && Queue.UsedUnits != 0;

    (byte Resource, int Offset)? XSharp.Engine.IX2ObjectGraphicsTask.ResidentTile(int stage, int tile) =>
        Stage == stage ? Queue.ResidentTile(tile) : null;

    void XSharp.Engine.IX2ObjectGraphicsTask.RequestMagneticPage(int stage, int page)
    {
        if ((uint)page > 1) throw new ArgumentOutOfRangeException(nameof(page));
        if ((uint)stage > byte.MaxValue) throw new ArgumentOutOfRangeException(nameof(stage));
        if (Phase != X2ObjectGraphicsPhase.Inactive && Stage != stage) return;
        if (Stage != stage) Queue.ForgetObjectSources();
        Stage = stage;
        Queue.Append([MagneticPage(page)]);
    }

    // $06:BB43 selects the two $05:85E9 descriptors. Both replace
    // 16 tiles at the same VRAM word address.
    internal static X2SpriteTileTransfer MagneticPage(int page) => (uint)page <= 1
        ? new(0x80, 0x2800, 0x2BF300 + 512 * page, 512)
        : throw new NotSupportedException("Expected one of the two X2 magnetic pages.");

    void XSharp.Engine.IX2ObjectGraphicsTask.RequestStagePalette(int stage, int selector)
    {
        // The streaming trigger and the timing pass can share this loader.
        // The NMI reads only the nonzero flag. The palette can precede the
        // first object load and does not acquire or replace slot one.
        if ((Phase == X2ObjectGraphicsPhase.Inactive || Stage == stage) && !Queue.PalettePending)
            Queue.RequestPalette();
    }

    // $810A through the $8145 indirect jump, or through the $8156 RTS with
    // 16-bit saved indices. $ADC9..$817E saves the same widths on suspension.
    private const int StartTask = 278;
    private const int ResumeTask = 446;
    private const int YieldTask = 464;
    private const int ReleaseTask = 238; // $ADBC..$815D.

    // Only for a host that knows slots two through five are inactive. From
    // $8118 after slot one to $812B, before any slot-six work is charged.
    public const int ScanInactiveSlotsToDecoderMasterCycles = 128 + 3 * 228 + 196;

    private X2GraphicsDecodeDispatcher decoder = new();
    private X2ObjectGraphicsTransferTask? upload;
    private X2ObjectGraphicsLoad[] loads = [];
    private byte[] tilePages = new byte[256];
    private byte[] attributes = new byte[256];
    private int index;
    private bool visited;

    public X2GraphicsTransferQueue Queue { get; private set; } = new();
    public X2ObjectGraphicsPhase Phase { get; private set; }
    public int Stage { get; private set; }
    public int LoadSet { get; private set; }
    public byte Resource { get; private set; }
    public ushort LoadedBase { get; private set; }
    public byte TilePage(byte resource) => tilePages[resource];
    public byte Attributes(byte resource) => attributes[resource];
    internal X2GraphicsDecodeDispatcher Decoder => decoder;
    public X2GraphicsSlotState DecoderState => decoder.State;
    public bool DecoderBusy => DecoderState != X2GraphicsSlotState.Inactive;
    public int RemainingBytes => decoder.RemainingBytes;
    public X2GraphicsDispatchBoundary DecoderBoundary => decoder.Boundary;
    public bool DisplaySignalPending => decoder.DisplaySignalPending;

    /// <summary>
    /// $01:FDC2..FDC9 / $00:AD18. Every crossing registers slot one again.
    /// Only its next nonempty job replaces slot six, when $AD6F executes.
    /// </summary>
    public void Request(int stage, int loadSet)
    {
        if ((uint) stage > byte.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(stage));
        if ((uint) loadSet > byte.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(loadSet));
        if (visited || DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            throw new InvalidOperationException("Register an object load before the slot-one visit.");
        if (Stage != stage) Queue.ForgetObjectSources();
        Stage = stage;
        LoadSet = loadSet;
        Phase = X2ObjectGraphicsPhase.Requested;
    }

    /// <summary>
    /// Run $7E:2000 through arrival at $2042 once on the supplied clock.
    /// The returned handler work already includes DMA and its refresh stalls.
    /// </summary>
    public X2NmiWorkResult ServiceNormalNmi(SnesNtscCpuClock clock, ReadOnlySpan<byte> tileSizes = default,
        X2NmiAudioState audio = default)
    {
        if (DisplaySignalPending)
            throw new InvalidOperationException("The normal X2 NMI requires a clear display signal.");
        var result = Queue.ServiceNormalNmi(clock, tileSizes, audio, this);
        decoder.PostDisplaySignal();
        return result;
    }

    /// <summary>Post only the latch when the host has already serviced the NMI externally.</summary>
    public void PostDisplaySignal() => decoder.PostDisplaySignal();

    /// <summary>
    /// Visit ordinary slot one after main work and before slot six. The image
    /// is a headerless LoROM supplied by the caller and is never retained.
    /// </summary>
    public X2ObjectGraphicsVisit Visit(ReadOnlySpan<byte> image, ushort validationWord = 0) =>
        VisitCore(image, default, prepared: false, validationWord);

    // The caller owns one immutable list for the entire slot-one job.
    internal X2ObjectGraphicsVisit VisitPrepared(ReadOnlySpan<X2ObjectGraphicsJob> jobs, ushort validationWord) =>
        VisitCore(default, jobs, prepared: true, validationWord);

    private X2ObjectGraphicsVisit VisitCore(ReadOnlySpan<byte> image, ReadOnlySpan<X2ObjectGraphicsJob> jobs,
        bool prepared, ushort validationWord)
    {
        if (visited || !DisplaySignalPending || DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            throw new InvalidOperationException("Expected one slot-one visit in an admitted scheduler pass.");
        X2ObjectGraphicsVisit result;
        if (Phase == X2ObjectGraphicsPhase.Inactive)
            result = new(100); // $810A..8112.
        else
        {
            if (!prepared && (image.Length < 0x2B * 0x8000 || image.Length % 0x8000 != 0))
                throw new ArgumentException("Expected a headerless image including banks 06 and 2A.", nameof(image));
            result = VisitLoader(image, jobs, validationWord);
        }
        visited = true;
        return result;
    }

    /// <summary>Enter $812B after any other ordinary tasks have run.</summary>
    public X2GraphicsDispatchWork DispatchDecoder()
    {
        if (!visited)
            throw new InvalidOperationException("Visit slot one before dispatching slot six.");
        var work = decoder.Dispatch();
        visited = false;
        return work;
    }

    public X2GraphicsDispatchWork AdvanceDecoder() => decoder.Advance();

    private X2ObjectGraphicsVisit VisitLoader(ReadOnlySpan<byte> image, ReadOnlySpan<X2ObjectGraphicsJob> jobs,
        ushort validationWord)
    {
        bool prepared = image.IsEmpty;
        var bank06 = prepared ? default : image.Slice(6 * 0x8000, 0x8000);
        var bank2A = prepared ? default : image.Slice(0x2A * 0x8000, 0x8000);
        if (Phase is X2ObjectGraphicsPhase.Requested or X2ObjectGraphicsPhase.NextResource)
        {
            // New list from $AD38, or return from $ADB7 via $ADD1. The
            // post-upload yield occurs even for the last entry in a list.
            bool fresh = Phase == X2ObjectGraphicsPhase.Requested;
            var list = loads;
            if (fresh && prepared)
            {
                list = new X2ObjectGraphicsLoad[jobs.Length];
                for (int i = 0; i < jobs.Length; i++)
                    list[i] = jobs[i].Load;
            }
            else if (fresh)
                list = X2ObjectGraphicsMetadata.ReadLoadSet(bank2A, Stage, LoadSet);
            int next = fresh ? 0 : index + 1;
            int cycles = fresh ? StartTask + 614 : ResumeTask + 92;
            if (next == list.Length)
            {
                attributes[10] = 4; // $ADBC..ADBE.
                Phase = X2ObjectGraphicsPhase.Inactive;
                upload = null;
                return new(cycles + 76 + ReleaseTask);
            }

            byte id = list[next].Resource;
            ushort destination = fresh ? (ushort) 0 : checked((ushort) (LoadedBase + decoder.ProducedBytes));
            if (prepared)
            {
                var job = jobs[next];
                if (job.TokenLengths.IsEmpty)
                    decoder.Register(job.Source, job.Compressed.Span, destination, validationWord);
                else
                {
                    if (Queue.Video != null || !job.Compressed.IsEmpty)
                        throw new NotSupportedException("A timing-only X2 job cannot supply video memory.");
                    decoder.Register(job.Source, job.TokenLengths.Span, destination, validationWord, lengthsOnly: true);
                }
            }
            else
            {
                var resource = X2ObjectGraphicsMetadata.ReadResource(bank06, id);
                int offset = (resource.SourceAddress >> 16) * 0x8000 + (resource.SourceAddress & 0x7FFF);
                if ((uint) offset >= image.Length)
                    throw new InvalidDataException("Compressed object resource is outside the image.");
                // Bound the task's private input by two source bytes per token
                // and one control per eight, including the last partial group.
                int limit = 2 * resource.OutputSize + (resource.OutputSize + 7) / 8;
                var bytes = image.Slice(offset, System.Math.Min(limit, image.Length - offset));
                decoder.Register(resource, bytes, destination, validationWord);
            }
            loads = list;
            index = next;
            Resource = id;
            LoadedBase = destination;
            upload = null;
            Phase = X2ObjectGraphicsPhase.WaitingForDecoder;
            return new(cycles + 920 + YieldTask, RegisteredDecoder: true); // $AD66..AD72.
        }

        var load = loads[index];
        int work = ResumeTask;
        if (Phase == X2ObjectGraphicsPhase.WaitingForDecoder)
        {
            if (DecoderBusy)
                return new(work + 162 + YieldTask); // $ADD1..AD77 loops on $F5.
            work += 280; // $ADD1 through arrival at $AE17.
            bool suppressed = load.DestinationWord == 0x8000;
            ReadOnlySpan<byte> script = suppressed ? [0] : prepared
                ? jobs[index].TransferScript.Span
                : X2ObjectGraphicsMetadata.ReadTransferScript(bank2A, Resource);
            upload = new(script, LoadedBase, load.DestinationWord);
            work += suppressed ? 410 : upload.Completed ? 692 : 674;
        }

        var task = upload!;
        if (!task.Completed)
        {
            var batch = task.Resume(Queue.UsedUnits);
            work += TransferClocks(Phase, batch);
            Queue.AppendObject(batch.Transfers, Resource, LoadedBase, decoder.ProducedBytes);
            if (!task.Completed)
            {
                Phase = batch.Boundary == X2ObjectGraphicsYield.UploadBudget
                    ? X2ObjectGraphicsPhase.UploadBudget : X2ObjectGraphicsPhase.ScriptMarker;
                return new(work + YieldTask);
            }
        }

        // $AEE4..AEFE publishes the page. $AD86..ADB7 loads its palette,
        // merges the palette flags and advances six bytes before yielding.
        work += 1954;
        if (prepared)
        {
            foreach (byte words in jobs[index].PaletteRowLengths.Span)
                work += PaletteRowMasterCycles(words);
        }
        else
            work += PaletteRowsMasterCycles(bank06, load.PaletteOffset);
        tilePages[Resource] = task.TilePage;
        attributes[Resource] = (byte) (0x20 | task.PaletteBank | (load.PalettePage >> 3));
        Queue.Video?.StageProgram(load.PaletteOffset, load.PalettePage);
        Queue.RequestPalette();
        Phase = X2ObjectGraphicsPhase.NextResource;
        upload = null;
        return new(work + YieldTask, UploadCompleted: true);
    }

    private static int TransferClocks(X2ObjectGraphicsPhase phase, X2ObjectGraphicsBatch batch)
    {
        bool marker = phase == X2ObjectGraphicsPhase.ScriptMarker;
        if (marker && batch.Transfers.Count == 0)
            return 186; // $ADD1..AE72 branches back to the same marker wait.
        int cycles = marker ? 222 : phase == X2ObjectGraphicsPhase.UploadBudget ? 166 : 0;
        for (int i = 0; i < batch.Transfers.Count; i++)
        {
            if (!marker || i != 0)
                cycles += 146; // $AE51 budget and $AE63 script tests.
            bool last = i + 1 == batch.Transfers.Count && batch.Boundary == X2ObjectGraphicsYield.Completed;
            cycles += last ? 1016 : 1092; // $AE7B to $AEE4 or back to $AE51.
        }
        return cycles + (batch.Boundary switch
        {
            X2ObjectGraphicsYield.UploadBudget => 110,
            X2ObjectGraphicsYield.ScriptMarker => 186,
            _ => 0
        });
    }

    private static int PaletteRowsMasterCycles(ReadOnlySpan<byte> bank06, ushort offset)
    {
        // $01:8021 reads through DB=$06. Count the bounded four-byte
        // descriptors without reading the colour words from bank five.
        int table = 0x17A + offset;
        if (table > bank06.Length - 2)
            throw new InvalidDataException("Palette table offset leaves bank 06.");
        int pointer = BinaryPrimitives.ReadUInt16LittleEndian(bank06[table..]) - 0x8000;
        int clocks = 0;
        while ((uint) pointer < bank06.Length)
        {
            int count = bank06[pointer];
            if (count == 0)
                return clocks;
            clocks += PaletteRowMasterCycles(count);
            pointer += 4;
        }
        throw new InvalidDataException("Unterminated object palette list.");
    }

    private static int PaletteRowMasterCycles(int count)
    {
        if (count == 0)
            throw new InvalidDataException("A palette row must contain at least one word.");
        // $8031..8065. The final BNE is six clocks shorter.
        return 532 + 234 * count - 6 + 22;
    }
}
