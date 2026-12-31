namespace XSharp.Gameplay.X2;

[XSharp.Serialization.Serializable]
public readonly record struct X2StagePoint(ushort X, ushort Y);

/// <summary>X2 USA $2A:AD62..AEF9. The map visits the old cursor before the pad reader.</summary>
[XSharp.Serialization.Serializable]
public sealed class X2StageSelectMap
{
    private bool gridReady, markerReady;
    public X2StagePoint Grid { get; private set; }
    public X2StagePoint Marker { get; private set; }
    public byte Phase { get; private set; }
    public ushort Position { get; private set; }
    public ushort Shadow => (ushort) (Position & 0x1FF);
    public byte Latch { get; private set; }
    public bool Moving { get; private set; }
    public byte Band { get; private set; }
    public byte PreviousBand { get; private set; }

    internal void Stop(bool center)
    {
        Latch = (byte) (center ? 0xFF : 1);
        Moving = false;
    }

    internal void Travel(bool center)
    {
        Phase = (byte) (center ? 2 : 4);
        Latch = 0;
    }

    internal void Advance(byte cursor, bool complete)
    {
        // $AD74 / $ADBC spend the first enabled visit initializing. The two
        // negative records keep the map marker at its last written position.
        int index = cursor / 9;
        if (gridReady)
            Grid = new((ushort) (32 + 48 * (index % 5)), (ushort) (index < 5 ? 40 : 184));
        gridReady = true;
        if (Latch != 0)
        {
            if (markerReady)
                Marker = index switch
                {
                    0 => new(152, 112),
                    1 => new(176, 118),
                    3 => new(198, 86),
                    4 => new(131, 96),
                    5 => new(36, 100),
                    6 => new(224, 128),
                    8 => new(104, 128),
                    9 => new(72, 128),
                    _ => Marker
                };
            markerReady = true;
            Phase = 8;
        }

        bool center = cursor == 0x3F;
        switch (Phase)
        {
            case 0:
                Position = 0x200;
                Stop(complete);
                Phase = 2;
                return;
            case 2:
                if (center)
                    Phase = 4;
                return;
            case 4:
            case 6:
                Moving = true;
                PreviousBand = Band;
                if ((Phase == 4) != center)
                {
                    Phase = (byte) (center ? 4 : 6);
                    return;
                }
                // Test before moving. Reaching the endpoint does not latch
                // it until another visit, and a reversal consumes a visit.
                if (Position == (center ? 0x100 : 0x200))
                {
                    Stop(center);
                    if (!center)
                        Phase = 2;
                    return;
                }
                Position = (ushort) (Position + (center ? -2 : 2));
                break;
            case 8:
                PreviousBand = 0xFF;
                Position = (ushort) (Latch == 0xFF ? 0x100 : 0x200);
                break;
        }
        Band = ((Position - 0x100) >> 1) switch
        {
            >= 0x50 => 0,
            >= 0x40 => 1,
            >= 0x30 => 2,
            >= 0x20 => 3,
            _ => 4
        };
    }
}
