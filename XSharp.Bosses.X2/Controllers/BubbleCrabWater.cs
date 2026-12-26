namespace XSharp.Bosses.X2;

/// <summary>X2 small actor $1C/$04 at $04:D971. Run once per small-actor update.</summary>
[XSharp.Serialization.Serializable]
public sealed class BubbleCrabWater
{
    // $06:EA09. The delay follows the movement to this record's target.
    private readonly record struct Step(byte Target, byte SpeedOffset, ushort Hold);
    private static readonly Step[] Sequence =
    [
        new(3, 2, 180), new(1, 4, 150), new(9, 0, 130), new(6, 2, 80),
        new(8, 4, 90), new(4, 0, 120), new(6, 4, 180), new(2, 2, 120),
        new(9, 4, 220), new(7, 0, 50), new(3, 4, 300), new(5, 2, 100),
        new(2, 4, 480), new(8, 0, 120), new(9, 4, 200), new(0, 2, 240)
    ];

    private static ReadOnlySpan<byte> Heights => [160, 144, 128, 112, 96, 88, 80, 72, 64, 48];
    private static ReadOnlySpan<short> Speeds => [512, 256, 64];

    // The small slot owns a 16.8 coordinate. $1F40 keeps its previous
    // value until $04:DA2D actually publishes the slot's integer part.
    public int YRaw { get; private set; }
    public ushort Waterline => (ushort)(YRaw >> 8);
    public ushort SharedWaterline => entryWaterline ?? Waterline;
    [XSharp.Serialization.NamedSnapshotOnly] private ushort? entryWaterline;

    // The rematch reader at $1818 visits $1F40 before the writer at $1838.
    [XSharp.Serialization.NamedSnapshotOnly] private ushort? previousShared;
    internal ushort ScrollReference => previousShared ?? SharedWaterline;
    public int Index { get; private set; }
    public int Wait { get; private set; }
    public short Upward { get; private set; }
    public bool Retired { get; private set; }
    private byte previousTarget;
    private bool stopRequested;

    // $04:D97C falls through to the first countdown and arms record zero.
    public static BubbleCrabWater Start(ushort cameraY) => Start(cameraY, 0);

    public static BubbleCrabWater Start(ushort cameraY, ushort sharedWaterline)
    {
        var water = new BubbleCrabWater
        {
            YRaw = ((cameraY + 240) << 8) & 0xFFFFFF,
            entryWaterline = sharedWaterline
        };
        water.Arm();
        return water;
    }

    private void Arm()
    {
        var step = Sequence[Index];
        short speed = Speeds[step.SpeedOffset >> 1];
        Upward = step.Target < previousTarget ? (short)-speed : speed;
    }

    public void Advance(ushort cameraY, bool defeated = false)
    {
        previousShared = SharedWaterline;
        if (Retired)
            return;
        stopRequested |= defeated;
        if (Wait != 0)
        {
            if (--Wait == 0)
                Arm();
            return;
        }

        // $04:D9DA checks the sign of $7F:CD91 only during motion. The
        // summon clear signal ($01) does not retire this actor.
        if (stopRequested)
        {
            Retired = true;
            return;
        }

        var step = Sequence[Index];
        // $04:D9E6 samples the shared word, even on the first visit.
        if (unchecked((byte)(SharedWaterline - cameraY)) == Heights[step.Target])
        {
            previousTarget = step.Target;
            Wait = step.Hold;
            Index = (Index + 1) & 15;
            return;
        }

        // Test the integer line before integration. A quarter-pixel rise
        // may stop with a retained $C0 fraction for the next movement.
        YRaw = (YRaw - Upward) & 0xFFFFFF;
        entryWaterline = null; // $04:DA2D, including fractional movement.
    }
}
