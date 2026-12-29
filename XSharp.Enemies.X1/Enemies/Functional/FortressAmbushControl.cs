using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>
/// Stage 9 scripted actor ($66). Dispatch zero selects the entry and replaces
/// the integer coordinates. The level marker, the room partner and the arm
/// handoff remain separate even though they use the same actor family.
/// </summary>
[XSharp.Serialization.Serializable]
internal sealed partial class FortressAmbushControl
{
    internal readonly record struct Request(bool Hold = false, bool Release = false,
        bool Stand = false, bool Animate = false, int? Command = null);

    // $86:D7C7. The independent counter for X's scripted action can expire
    // partway through a gap. The final one-visit gap leads to retirement.
    private static readonly (byte command, byte distance)[] Events =
    [
        (3, 80), (2, 30), (19, 30), (59, 30), (60, 8),
        (9, 30), (57, 20), (58, 20), (57, 40), (42, 1)
    ];

    public Vector Origin { get; private set; }
    public byte Phase { get; private set; }
    public byte Action { get; private set; }
    public byte Step { get; private set; }
    public byte Delay { get; private set; }
    public byte EventIndex { get; private set; }
    public byte HoldTime { get; private set; }

    private static FixedSingle Integer(FixedSingle old, int pixels) =>
        FixedSingle.FromPixelsAndSubPixels(pixels, (byte)(old.RawValue >> 8));

    // $88:D1CA..D212. Progress two takes precedence over all parameters.
    public void Initialize(Vector origin, byte parameter, byte progress)
    {
        Origin = (Integer(origin.X, 2176), Integer(origin.Y, 1280));
        Phase = 2;
        Action = progress == 2 ? (byte)14 : parameter;
        Step = Delay = EventIndex = HoldTime = 0;
        LastMouth = Remaining = Image = Flags = Brightness = Fade = 0;
        Contact = airborne = 0;
        Horizontal = Upward = 0;
        Cursor = 0;
    }

    // $88:D21F runs after the phase, even while a transfer is blocked.
    // The companion uses $86:D7C2 and never clears its speed on contact.
    private void Terrain(Vector previous, bool mirrored, Func<X1TerrainSample, byte> read)
    {
        var ground = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            (short)Upward, 16, airborne, mirrored, new(2, 4, 6, 20, 8), read);
        Origin = ground.Origin;
        Contact = ground.Contact;
        airborne = ground.Airborne;
    }

    internal Request AdvanceAmbush(byte progress, int playerX, Func<X1TerrainSample, byte> read)
    {
        var previous = Origin;
        var request = AdvanceAmbush(progress, playerX);
        if (Phase == 2 && Action == 6) Terrain(previous, true, read);
        return request;
    }

    // $88:D352..D3C6. The crossing selects the next handler but does not
    // advance either countdown. A later retreat does not stop the sequence.
    public Request AdvanceAmbush(byte progress, int playerX)
    {
        if (Phase == 4)
        {
            Phase = 0;
            return default;
        }
        if (Phase != 2 || Action != 6) return default;
        if (Step == 0)
        {
            if (progress != 0)
            {
                Phase = 4;
                return default;
            }
            Step = 2;
            Origin = (Integer(Origin.X, 2688), Origin.Y);
            Delay = 1;
            HoldTime = 180;
            return new(Hold: true);
        }
        if (Step == 2)
        {
            if ((ushort)playerX >= 2304) Step = 4;
            return default;
        }
        bool release = HoldTime != 0 && --HoldTime == 0;
        if (--Delay != 0) return new(Release: release);
        if (EventIndex == Events.Length)
        {
            Phase = 4;
            return new(Release: release);
        }
        var item = Events[EventIndex++];
        Delay = item.distance;
        return new(Release: release, Command: item.command);
    }

    // $88:D3C7..D423. A restored encounter already at progress one starts
    // in the final wait. The two window checks use exact queue states.
    public Request AdvancePartner(byte progress, byte window, bool signalled)
    {
        if (Phase != 2 || Action != 8) return default;
        switch (Step)
        {
            case 0:
                Origin = (Integer(Origin.X, 2912), Integer(Origin.Y, 1422));
                Step = progress == 1 ? (byte)6 : (byte)2;
                Select(17);
                if (progress == 1) Tick();
                return new(Stand: true, Animate: progress == 1);
            case 2:
                if (window == 3) Step = 4;
                break;
            case 4:
                if (window != 4)
                {
                    Tick();
                    break;
                }
                Step = 6;
                Select(17);
                Tick();
                return new(Stand: true, Animate: true);
            case 6:
                if (!signalled) break;
                Action = 10;
                Step = 0;
                break;
        }
        return default;
    }
}
