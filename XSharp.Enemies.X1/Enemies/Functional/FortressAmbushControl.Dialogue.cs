using XSharp.Math.Fixed;

namespace XSharp.Enemies.X1;

internal sealed partial class FortressAmbushControl
{
    internal readonly record struct Window(byte Cue = 0, byte Mouth = 0, bool Printing = false);
    internal readonly record struct StoryRequest(byte? Message = null, byte? Portrait = null,
        bool Hold = false, bool Landed = false, bool Burst = false, bool Release = false, bool AwardArms = false);

    private sealed record Pose(ushort Start, int Loop, params (byte Time, byte Image)[] Keys);

    // $AF:C7EA, only the selectors used by this controller. Durations count
    // animation calls, including calls on entry when the script requests one.
    private static readonly Pose PrepareJump = new(0xC8CB, 0, (32, 19), (16, 20));
    private static readonly Pose Descend = new(0xC8D3, 0, (32, 21));
    private static readonly Pose Speak = new(0xC8D8, 0, (6, 23), (6, 22));
    private static readonly Pose Struggle = new(0xC8E0, 0, (3, 24), (3, 25), (3, 26), (3, 27));
    private static readonly Pose Rest = new(0xC8EE, 0, (6, 28), (6, 30));
    private static readonly Pose AddressPlayer = new(0xC8F6, 0, (6, 28), (6, 29));
    private static readonly Pose Finish = new(0xC8FE, 2, (16, 30), (64, 31), (64, 31));
    private static readonly Pose Listen = new(0xC925, 0, (32, 22));
    private static readonly Pose Wait = new(0xC92F, 0, (6, 32), (6, 33));

    private byte selector;
    private int key;
    private Pose Current => selector switch
    {
        0 => Run,
        1 => Stand,
        2 => Talk,
        6 => PrepareJump,
        7 => Descend,
        8 => Speak,
        9 => Struggle,
        10 => Rest,
        11 => AddressPlayer,
        12 => Finish,
        13 => Land,
        14 => Fall,
        15 => Listen,
        _ => Wait
    };

    public int Horizontal { get; private set; }
    public int Upward { get; private set; }
    public byte LastMouth { get; private set; }
    public byte Image { get; private set; }
    public byte Remaining { get; private set; }
    public byte Flags { get; private set; }
    public ushort Cursor { get; private set; }

    private void Select(byte id, int index = 0)
    {
        selector = id;
        key = index;
        var pose = Current;
        Cursor = (ushort)(pose.Start + 3 * key);
        (Remaining, Image) = pose.Keys[key];
        Flags = (byte)(key + 1 == pose.Keys.Length ? 128 : 0);
    }

    private void Tick()
    {
        if (--Remaining != 0) return;
        Select(selector, key + 1 == Current.Keys.Length ? Current.Loop : key + 1);
    }

    private void Move(int gravity)
    {
        Upward = (short)(Upward - gravity);
        Origin += (FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));
    }

    private void Mouth(Window panel, byte still, byte speaking, byte closing, byte closingStep = 10)
    {
        if (panel.Cue == 2)
        {
            Step = closingStep;
            Select(closing);
            return;
        }
        if (panel.Cue != 0)
        {
            if (LastMouth != panel.Mouth) Select(LastMouth == 0 ? still : speaking);
            Tick();
        }
        LastMouth = panel.Mouth;
    }

    // $88:D424..D530. Crossing uses the previous integer height. The
    // dispatch that opens the window also executes one last velocity step.
    internal StoryRequest Jump(Window panel)
    {
        if (Phase != 2 || Action != 10) return default;
        switch (Step)
        {
            case 0:
                Step = 2;
                Origin = (Origin.X, Integer(Origin.Y, 1416));
                Select(6);
                break;
            case 2:
                if ((Flags & 128) != 0)
                {
                    Step = 4;
                    Horizontal = -128;
                    Upward = 1652;
                }
                Tick();
                break;
            case 4:
                Move(64);
                if (Upward >= 0) break;
                Step = 6;
                Select(7);
                break;
            case 6:
                if (Origin.Y.Floor() > 1392)
                {
                    Origin = (Origin.X, Integer(Origin.Y, 1392));
                    Step = 8;
                    LastMouth = panel.Mouth;
                    Select(8);
                }
                Move(64);
                if (Step == 8) return new(Message: 0x14, Portrait: 5);
                break;
            case 8:
                Mouth(panel, 15, 8, 15);
                break;
            case 10:
                if (panel.Printing) break;
                Step = 12;
                Delay = 120;
                Select(9);
                break;
            case 12:
                if (--Delay == 0)
                {
                    Action = 12;
                    Step = 0;
                }
                Tick();
                break;
        }
        return default;
    }

    // $88:D672..D802. The message and grant are separate equipment reads.
    // A terminal pose outranks the printing flag in the closing handler.
    internal StoryRequest HandOff(int playerX, bool grounded, int scroll, int effectiveLeft, bool hasArms, Window panel)
    {
        if (Phase == 4)
        {
            Phase = Action = Step = 0;
            Flags = 0;
            return default;
        }
        if (Phase != 2 || Action != 14) return default;
        switch (Step)
        {
            case 0:
                Step = 2;
                Origin = (Integer(Origin.X, 3044), Integer(Origin.Y, 1447));
                Select(10);
                break;
            case 2:
                if ((ushort)playerX >= 3000)
                {
                    Step = 4;
                    Select(11);
                }
                Tick();
                return new(Hold: Step == 4);
            case 4:
                if (!grounded) break;
                Step = 6;
                return new(Landed: true);
            case 6:
                if (scroll != effectiveLeft) break;
                Step = 8;
                LastMouth = panel.Mouth;
                return new(Message: hasArms ? (byte)0x1C : (byte)0x1D, Portrait: 6);
            case 8:
                Mouth(panel, 10, 11, 12);
                break;
            case 10:
                if ((Flags & 128) != 0)
                {
                    Step = 12;
                    Delay = 60;
                    return new(Burst: true);
                }
                if (!panel.Printing) Tick();
                break;
            case 12:
                if (--Delay != 0) break;
                Phase = 4;
                return new(Release: hasArms, AwardArms: !hasArms);
        }
        return default;
    }
}
