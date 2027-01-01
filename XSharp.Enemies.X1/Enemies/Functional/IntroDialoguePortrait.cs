using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal enum IntroSpeaker : byte
{
    Player, Captor, Ally, FortressAlly, ArmorAlly, LeapingAlly, WoundedAlly, ArmorCaptor, PursuitAlly
}

// $87:ABF9. The enemy dispatcher samples the preceding text update.
// The text task can stop on a page indefinitely or print a whole batch.
[XSharp.Serialization.Serializable]
internal sealed partial class IntroPortraitControl
{
    public IntroSpeaker Speaker { get; private set; }
    public byte Phase { get; private set; }
    public bool Visible => Phase != 0 && !betweenSpeeches;

    // $AF:D808, selectors 0, 1, 3 and 5. Each entry takes three bytes.
    private sealed record Script(ushort Start, int Loop, params (byte Duration, byte Image)[] Frames);
    private static readonly Script Reaction = new(0xD81A, 2, (8, 0), (4, 2), (8, 3));
    private static readonly Script Talking = new(0xD825, 0,
        (8, 0), (8, 1), (8, 0), (8, 1), (8, 0), (8, 1), (8, 0), (8, 1), (4, 2), (8, 3), (4, 2));
    private static readonly Script Warning = new(0xD84D, 0, (8, 4));
    private static readonly Script Reply = new(0xD857, 0,
        (6, 5), (6, 8), (6, 5), (6, 8), (6, 5), (6, 8), (6, 5), (3, 6), (5, 7), (6, 8), (6, 5), (6, 8));

    private Script Current => Speaker switch
    {
        IntroSpeaker.Captor => Warning,
        IntroSpeaker.Ally or IntroSpeaker.FortressAlly or IntroSpeaker.ArmorAlly or IntroSpeaker.LeapingAlly or IntroSpeaker.PursuitAlly => Reply,
        IntroSpeaker.WoundedAlly => quiet ? WoundedQuiet : WoundedTalking,
        IntroSpeaker.ArmorCaptor => Threat,
        _ => Phase == 4 ? Reaction : Talking
    };

    private int index;
    public byte Remaining { get; private set; }
    public int Cursor => Current.Start + 3 * index;
    public byte Image => Current.Frames[index].Image;
    public int Flags => index == Current.Frames.Length - 1 ? 0x80 : 0;

    public IntroPortraitControl() { }
    public IntroPortraitControl(IntroSpeaker speaker) => Speaker = speaker;

    private void Select(byte phase)
    {
        Phase = phase;
        index = 0;
        Remaining = Current.Frames[index].Duration;
    }

    public bool Advance(byte cue, bool hold, bool printing) =>
        Advance(cue, hold ? (byte)1 : (byte)0, printing);

    public bool Advance(byte cue, byte mouth, bool printing)
    {
        if (Speaker >= IntroSpeaker.ArmorAlly)
            return AdvanceFortress(cue, mouth);
        bool hold = mouth != 0;
        if (!Visible)
        {
            if (Speaker == IntroSpeaker.Ally ? cue == 4 : cue != 0)
                Select(Speaker == IntroSpeaker.Player ? (byte)2 : (byte)1);
            return true;
        }

        if (Speaker == IntroSpeaker.Player)
        {
            if (Phase == 2 && cue == 3)
            {
                Select(4);
                return true;
            }
            if (Phase == 4 && cue == 4)
                return false;
        }
        else if (Speaker == IntroSpeaker.FortressAlly)
        {
            // $87:ACC0 reads the cue, unlike variant two which tests
            // the task handle. Cue two is still a live portrait.
            if (cue == 0) return false;
        }
        else if (!printing || Speaker == IntroSpeaker.Captor)
            return printing;

        if (hold && Phase != 4)
            Select(Phase);
        else
            Tick();
        return true;
    }

    private void Tick()
    {
        if (--Remaining == 0)
        {
            if (++index == Current.Frames.Length)
                index = Current.Loop;
            Remaining = Current.Frames[index].Duration;
        }
    }
}

internal sealed class IntroDialoguePortrait : HUD, IMovieActorState
{
    [Precache]
    internal static void Precache() => IntroPortraitArt.Precache(Engine);

    internal IntroPortraitControl Control { get; private set; }
    internal ushort Slot { get; private set; }
    public override bool InitializeInCurrentUpdate => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        DefaultDirection = Direction.RIGHT;
        SpriteSheetName = IntroPortraitArt.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    // $87:ABAE admits the speaker before the first cue. During that
    // wait the record's pose bytes still belong to the previous owner.
    object IMovieActorState.DescribeMovieActor() => Control == null ? null : new
    {
        speaker = (byte)Control.Speaker,
        Control.Phase,
        script = Control.Phase != 0 ? new { Control.Image, Control.Remaining, Control.Cursor, Control.Flags } : null
    };

    internal void Begin(IntroSpeaker speaker, SnesObjectSlot slot)
    {
        Control = new(speaker);
        Slot = slot.Address;
        PaletteName = IntroPortraitArt.PaletteFor(Control.Image);
        // $86:D176. The native slot keeps both fractions, even while hidden.
        bool left = speaker is IntroSpeaker.Player or IntroSpeaker.ArmorAlly
            or IntroSpeaker.LeapingAlly or IntroSpeaker.ArmorCaptor or IntroSpeaker.PursuitAlly;
        Offset = slot.ApplyFractions(new Vector(Engine.Camera.Width / 2 + (left ? -64 : 64),
            (Engine.Camera.Height - 224) / 2 + (speaker == IntroSpeaker.Captor ? 88 : 104)));
        Origin = ScreenOrigin + Offset;
        Spawn();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = DefaultDirection;
        Invincible = true;
        Visible = Animating = false;
    }

    internal void Advance(byte cue, bool hold, bool printing) =>
        Advance(cue, hold ? (byte)1 : (byte)0, printing);

    internal void Advance(byte cue, byte mouth, bool printing)
    {
        if (!Control.Advance(cue, mouth, printing))
        {
            Kill();
            return;
        }
        Visible = Control.Visible;
        if (!Visible)
            return;
        SetCurrentAnimationByName("Original", Control.Image);
        Animating = false;
    }
}
