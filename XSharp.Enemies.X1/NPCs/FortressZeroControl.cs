using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// $88:A39C, $88:A51C and $88:A40B. The room mode is sampled separately
// at admission, message selection and departure. It is not the checkpoint.
[XSharp.Serialization.Serializable]
internal sealed class FortressZeroControl
{
    internal readonly record struct Input(bool Victory, bool PlayerIdle, byte Cue, byte Mouth, bool Printing,
        int CameraX, int CameraY, int Width = 256, int Height = 224);
    internal readonly record struct Request(bool PlacePlayer = false, bool Hold = false, bool Portrait = false,
        byte? Message = null, bool Release = false, bool Victory = false, byte? Sound = null);

    private static readonly X1TerrainCollider Shape = new(2, 4, 6, 20, 8);
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public bool Right { get; private set; } = true;
    public bool Visible { get; private set; }
    public byte Contact { get; private set; }
    public byte Phase { get; private set; }
    public byte Action { get; private set; }
    public byte Step { get; private set; }
    public byte Timer { get; private set; }
    public byte LastMouth { get; private set; }
    public byte Image { get; private set; }
    public byte Remaining { get; private set; }
    public ushort Cursor { get; private set; }
    public byte Flags { get; private set; }
    private byte airborne;
    private byte below;
    private byte side;

    // $AF:C810..C920. Only the six programs used by the arrival,
    // conversation and exit are selected by this actor.
    private enum Pose : byte { Run, Stand, Talk, Jump, Land, Fall }
    private sealed record Script(ushort Start, byte Duration, params byte[] Images);
    private static readonly Script[] Programs =
    [
        new(0xC810, 3, 0, 1, 2, 3),
        new(0xC81E, 96, 4, 5),
        new(0xC826, 6, 4, 6, 4, 6, 4, 6, 4, 5, 6, 4, 6),
        new(0xC8AF, 1, 4, 12, 13, 14, 15, 16, 17),
        new(0xC909, 1, 16, 15, 14, 13, 12, 4, 4),
        new(0xC920, 20, 17)
    ];
    private Pose pose;
    private int index;

    private void Select(Pose next, int frame = 0)
    {
        pose = next;
        index = frame;
        var script = Programs[(int)pose];
        Cursor = (ushort)(script.Start + index * 3);
        Image = script.Images[index];
        bool last = index == script.Images.Length - 1;
        Flags = last ? (byte)128 : (byte)0;
        Remaining = !last ? script.Duration : pose switch { Pose.Jump => (byte)20, Pose.Stand => (byte)4, _ => script.Duration };
    }

    private void Tick()
    {
        if (--Remaining != 0) return;
        int next = index + 1;
        if (next == Programs[(int)pose].Images.Length)
            next = pose is Pose.Land or Pose.Jump ? index : 0;
        Select(pose, next);
    }

    public void Initialize(Vector origin, bool victory, ref byte progress)
    {
        Origin = origin;
        if (!victory)
        {
            if ((progress & 128) != 0)
            {
                Phase = 4;
                return;
            }
            progress |= 128;
        }
        Phase = 2;
        Action = 12;
    }

    public Request Advance(Input input, Func<X1TerrainSample, byte> material)
    {
        if (Phase != 2)
        {
            Phase = Action = Step = Flags = 0;
            Visible = false;
            return default;
        }
        var previous = Origin;
        var request = Action == 12 ? Arrive() : Speak(input) with { Hold = input.PlayerIdle };
        Visible = unchecked((ushort)(Origin.X.Floor() - input.CameraX + 32)) < input.Width + 64 &&
                  unchecked((ushort)(Origin.Y.Floor() - input.CameraY + 16)) < input.Height + 32;
        var result = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            (short)(-Velocity.Y.RawValue >> 8), 64, airborne, Right, Shape, material, below, side);
        Origin = result.Origin;
        Contact = result.Contact;
        airborne = result.Airborne;
        below = result.Below;
        side = result.Side;
        return request;
    }

    private Request Arrive()
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Velocity = (0, 8);
                Right = false;
                Select(Pose.Fall);
                return new(PlacePlayer: true);
            case 2:
                // The landing reads the previous floor result and still
                // integrates this last step before terrain resolution.
                if ((Contact & 4) != 0)
                {
                    Step = 4;
                    Select(Pose.Land);
                }
                Origin += (0, Velocity.Y);
                break;
            case 4:
                if ((Flags & 128) != 0)
                {
                    Step = 0;
                    Action = 14;
                }
                Tick();
                break;
        }
        return default;
    }

    private Request Speak(Input input)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Timer = 60;
                Select(Pose.Talk);
                return new(Portrait: true);
            case 2:
                if (--Timer != 0) break;
                Step = 4;
                LastMouth = input.Mouth;
                return new(Message: input.Victory ? (byte)0x18 : (byte)0x17);
            case 4:
                if (input.Cue == 2)
                {
                    Step = 6;
                    Select(Pose.Stand);
                    break;
                }
                if (input.Cue != 0)
                {
                    if (LastMouth != input.Mouth)
                        Select(LastMouth == 0 ? Pose.Stand : Pose.Talk);
                    Tick();
                }
                LastMouth = input.Mouth;
                break;
            case 6:
                if (input.Printing) break;
                if (input.Victory)
                {
                    Step = 10;
                    Velocity = (Velocity.X, -8);
                    Select(Pose.Jump);
                    return new(Victory: true);
                }
                Step = 8;
                Right = true;
                Velocity = (4, Velocity.Y);
                Select(Pose.Run);
                return new(Sound: 8);
            case 8:
                if (!Visible)
                {
                    Phase = 6;
                    return new(Release: true);
                }
                Origin += (Velocity.X, 0);
                Tick();
                break;
            case 10:
                bool jump = (Flags & 128) != 0;
                if (jump) Step = 12;
                Tick();
                if (jump) return new(Sound: 15);
                break;
            case 12:
                if (!Visible) Phase = 4;
                Origin += (0, Velocity.Y);
                break;
        }
        return default;
    }
}
