using System.Buffers.Binary;
using XSharp.Engine.Entities;

namespace XSharp.Gameplay.X2;

/// <summary>Stage 02's deterministic low-weather bands. External requests
/// or high regions promote the owner to the full command queue.</summary>
[XSharp.Serialization.Serializable]
internal sealed partial class X2WeatherTransition
{
    internal byte Action { get; private set; }
    internal byte Phase { get; private set; }
    internal byte Transition { get; private set; }
    internal byte Hold { get; private set; }
    private byte next;
    private byte published = 1;
    private bool unavailable;
    internal byte? AppliedWeather => unavailable ? null : published;

    // $F73F initializes the refresh word to one on a new owner. Zero here
    // means the low-WRAM import did not include a refresh word. A legacy
    // positional snapshot has none of these fields and cannot attest timing.
    [XSharp.Serialization.NamedSnapshotOnly] private bool timingTracked = true;
    [XSharp.Serialization.NamedSnapshotOnly] private ushort refresh = 1;
    [XSharp.Serialization.NamedSnapshotOnly] private byte previousRegion = byte.MaxValue;
    [XSharp.Serialization.NamedSnapshotOnly] private byte previousLogic;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte Toggle { get; private set; }
    [field: XSharp.Serialization.NamedSnapshotOnly] internal ushort RowTimer { get; private set; }

    internal X2WeatherControls? TimingControls
    {
        get
        {
            if (commands != null || unavailable || !timingTracked || previousRegion == byte.MaxValue || refresh is < 1 or > 600)
                return null;
            // $F887 and $F942 set the gate. $F907 and $F975 release it.
            // The head advances before the outgoing phase. A newer request
            // can replace the tail but cannot change this selected successor.
            byte busy = Phase switch { 2 => 2, 6 => 1, _ => 0 };
            return new X2WeatherControls(new(refresh, busy, next), Action, Phase, Transition,
                Hold, Toggle, RowTimer);
        }
    }

    internal X2WeatherQueueInput QueueForVisit(ReadOnlySpan<byte> ram, ushort owner)
    {
        if (owner == 0 || X2WeatherSlots.FindOwner(ram) != owner || TimingControls is not { } controls ||
            ram[0x1FAD] != 2 || ram[0x9DA] == 0x58 || ram[0x9CC] != unchecked((byte) (previousLogic + 1)) ||
            ram[0x1F53] != published || ram[owner + 2] != Action || ram[owner + 3] != Phase ||
            ram[owner + 11] != Phase || ram[owner + 15] != Toggle || ram[owner + 16] != previousRegion ||
            BinaryPrimitives.ReadUInt16LittleEndian(ram[(owner + 20)..]) != RowTimer ||
            ram[owner + 30] != Transition || ram[owner + 31] != Hold)
            throw new NotSupportedException("Expected matching X2 weather history before the next ordinary visit.");
        return controls.Queue;
    }

    // Restore only steady states with a known head. Low WRAM has the
    // active small slot but not the separate transition queue at $7F:CD90.
    internal static X2WeatherTransition Restore(ReadOnlySpan<byte> ram)
    {
        ushort slot = X2WeatherSlots.FindOwner(ram);
        if (slot != 0)
        {
            byte action = ram[slot + 2], region = ram[slot + 16];
            bool stable = action switch
            {
                0 => (region is 0 or 3 or 24) && ram[0x1F53] == 1,
                2 => region == 6 && ram[0x1F53] == 0,
                _ => false
            };
            if (stable && ram[slot + 3] == 4 && ram[slot + 11] == 4 &&
                ram[slot + 30] <= 12 && ram[slot + 31] <= 20)
            {
                ushort rows = BinaryPrimitives.ReadUInt16LittleEndian(ram[(slot + 20)..]);
                byte toggle = ram[slot + 15];
                return new()
                {
                    lowMemoryImport = true, published = ram[0x1F53], Action = action, next = action, Phase = 4,
                    Transition = ram[slot + 30], Hold = ram[slot + 31],
                    previousRegion = region, previousLogic = ram[0x9CC], refresh = 0,
                    Toggle = toggle, RowTimer = rows,
                    nextWave = (byte)(ram[slot + 12] & 31),
                    RainX = ram[slot + 5], fraction = ram[slot + 4],
                    timingTracked = ram[0x9DA] != 0x58 && toggle <= 1 && rows <= 5 && ram[slot + 31] < 20 &&
                        (action == 0 ? toggle == 0 && ram[slot + 30] is 0 or 12 : rows != 0 && ram[slot + 30] == 0)
                };
            }
        }
        return new() { unavailable = true };
    }

    private void ObserveLogic(byte logicCounter)
    {
        if (refresh != 0 && previousRegion != byte.MaxValue && logicCounter != unchecked((byte) (previousLogic + 1)))
            timingTracked = false;
        previousLogic = logicCounter;
    }

    // $00:D039 skips the positive weather owner before $07:F771.
    // Keep the counter continuous without touching RNG, queue or animation.
    internal void OmitVisit(byte logicCounter) => ObserveLogic(logicCounter);

    internal void Advance(byte region, byte candidate, byte logicCounter,
        Func<bool>? acquireTransfer = null, Action? releaseTransfer = null)
    {
        if (unavailable)
            return;
        if (commands != null || !lowMemoryImport && region is 9 or 12 or 15 or 18 or 21)
        {
            AdvanceCommands(region, candidate, logicCounter, acquireTransfer, releaseTransfer);
            return;
        }
        // $07:FF1C leaves the preceding weight in Y. Region 24 (past
        // $1380) therefore selects zero for all four low RNG outcomes.
        if (region is not (0 or 3 or 6 or 24) || candidate != (region == 6 ? 2 : 0))
        {
            unavailable = true;
            return;
        }

        // $F771..F7BD. A changed band always edits the queue. Even a
        // duplicate request reloads 600 at $FD9B. An unknown import stays
        // unknown until that first definite write.
        ObserveLogic(logicCounter);
        if (region != previousRegion || refresh == 1)
            refresh = 600;
        else if (refresh > 1)
            refresh--;
        previousRegion = region;

        AdvancePhase(candidate, logicCounter);
        // Every low action-two path reaching $F927 visits $FE93 once.
        // $F96D instead disables the requests and preserves both controls.
        if (Action == 2) PublishRows(2);
    }

    private void AdvancePhase(byte candidate, byte logicCounter)
    {
        // $07:F7C3 chooses the outgoing phase before this visit's hold decrement.
        if (Phase == 4 && Hold == 0 && Action != candidate)
        {
            next = candidate;
            Phase = 6;
        }
        if (Phase == 6)
        {
            // $07:F869 and $07:F940. Loading the successor takes a separate visit.
            if (Action == 0 || Transition == 12)
                Action = Phase = 0;
            else if ((logicCounter & 3) == 0)
                Transition++;
            return;
        }

        if (Phase == 0)
        {
            // $07:F82B publishes 1. $07:F87E publishes 0 before entering the fade.
            Action = next;
            Hold = 20;
            published = Action == 0 ? (byte) 1 : (byte) 0;
            Phase = Action == 0 ? (byte) 4 : (byte) 2;
            Toggle = 0;
            if (Phase == 2)
            {
                RainY = nextWave = 0;
                Transition = 12;
                RowTimer = 3; // $F8BA, before this visit's first $FEF7 decrement.
            }
        }

        if (Phase == 2)
        {
            // $07:F8E0 decrements on qualified visits, unlocking one visit later.
            if (Transition != 0)
            {
                if ((logicCounter & 3) == 0)
                    Transition--;
                return;
            }
            Phase = 4;
        }
        if (Hold != 0)
            Hold--;
    }
}
