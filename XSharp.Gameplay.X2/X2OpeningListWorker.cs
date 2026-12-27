using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Single resource, single transfer form of $00:AFB6. The caller supplies
/// the compressed stream and metadata. Only scheduling work is exposed.
/// </summary>
public readonly record struct X2OpeningListRequest(byte Resource, X2CompressedGraphicsResource Source,
    ReadOnlyMemory<byte> Compressed, ushort UploadBytes);

/// <summary>
/// X2 USA slot-zero requester and slot-six graphics worker with empty
/// intervening slots. The requester retries after $AFD7 only when the
/// decoder actually yields. A post after the last poll can be discarded.
/// </summary>
public sealed class X2OpeningListWorker
{
    // $AFDA..B03A from a cleared busy flag through the single-marked-pair
    // publication and RTS. The indirect reads must remain on one page.
    public const int Publish = 48 + 290 + 364 + 272 + 280 + 132 + 88;

    internal const int AdmitFresh = 110 + 278;   // $8100..8145
    internal const int AdmitResume = 110 + 430;  // $8100..8156, delay one
    private const int Register = 468 + 702;       // LDY / JSR $AFB6 through $B23F
    private const int Wait = 46 + 314;            // $AFD7 / $815F..817E
    private const int EmptyTail = 5 * 228 + 96;  // $8118..812B, slots 1..5 empty
    internal const int Start = Register + Wait + EmptyTail;
    internal const int Retry = 82 + AdmitResume + 54 + Wait + EmptyTail;

    private readonly X2GraphicsDecodeDispatcher slot = new();

    public byte Resource { get; }
    public ushort UploadBytes { get; }
    public int ConsumedBytes => slot.ConsumedBytes;
    public int RemainingBytes => slot.RemainingBytes;
    public int Admissions { get; private set; }
    public bool Retired { get; private set; }

    public X2OpeningListWorker(X2OpeningListRequest request, ushort validationWord)
        : this(request.Resource, request.Source, request.Compressed.Span, request.UploadBytes, validationWord)
    {
    }

    internal X2OpeningListWorker(byte resource, X2CompressedGraphicsResource source,
        ReadOnlySpan<byte> compressed, ushort uploadBytes, ushort validationWord)
    {
        if (resource == 255)
            throw new ArgumentOutOfRangeException(nameof(resource));
        if (uploadBytes == 0 || uploadBytes > source.OutputSize)
            throw new ArgumentOutOfRangeException(nameof(uploadBytes));
        Resource = resource;
        UploadBytes = uploadBytes;
        slot.Register(source, compressed, validationWord: validationWord);
    }

    /// <summary>
    /// Start with the clock at LDY before $AFB6, or immediately after a normal
    /// NMI for a suspended worker. A false result requires another NMI. True
    /// leaves the requesting task asleep until the following admitted pass.
    /// A crossing is charged through the next decoder boundary.
    /// </summary>
    public bool Advance(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (Retired)
            throw new InvalidOperationException("The list worker has already retired.");

        bool fresh = Admissions == 0;
        slot.PostDisplaySignal();
        if (!fresh)
        {
            while (slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
                ChargeDispatch(clock, slot.Advance().IntrinsicMasterCycles);
            if (slot.State == X2GraphicsSlotState.Inactive)
            {
                Retired = true;
                return true;
            }
        }

        Admissions++;
        ChargeDispatch(clock, (fresh ? Start : Retry) + slot.Dispatch().IntrinsicMasterCycles);
        while (slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
        {
            if (clock.AdvanceCpuWork(slot.Advance().IntrinsicMasterCycles).VBlankEdges != 0)
                return false;
        }
        Retired = true;
        return true;
    }

    internal static void ChargeDispatch(SnesNtscCpuClock clock, int cycles)
    {
        if (clock.AdvanceCpuWork(cycles).VBlankEdges != 0)
            throw new InvalidOperationException("The graphics dispatcher crossed VBlank before slot six.");
    }
}
