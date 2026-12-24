using XSharp.Engine.Entities;

namespace XSharp.Enemies.X1;

// Separate from locomotion. The player pass runs before the armor can
// request another grip, and before the text task changes the speaker.
[XSharp.Serialization.Serializable]
public sealed class IntroPlayerControl
{
    public enum Phase { Stun, Grip, Conversation }

    public Phase Mode { get; private set; }
    public int Step { get; private set; }
    public int Assembly { get; private set; }
    public int Image { get; private set; } = -1;
    public int Remaining { get; private set; }
    public int Flags { get; private set; }
    private int cursor;

    private readonly record struct Pose(int Ticks, int Flags, int Image);

    // $AF:A44F, $AF:CFA0..CFDF. The last entry of each sequence
    // either repeats or returns to the first entry via a relative jump.
    private static readonly Pose[] Shock =
    [
        new(4, 0, 51), new(1, 1, 52), new(1, 0, 52), new(2, 64, 53),
        new(2, 0, 52), new(2, 64, 53), new(2, 0, 52), new(2, 64, 53),
        new(13, 0, 52), new(4, 128, 51)
    ];
    private static readonly Pose[] Breathe =
    [
        new(8, 0, 0), new(8, 0, 1), new(8, 0, 0), new(8, 0, 1),
        new(8, 0, 0), new(8, 0, 1), new(8, 0, 0), new(8, 0, 1),
        new(4, 0, 2), new(8, 0, 3), new(4, 128, 2)
    ];
    private static readonly Pose[] LookUp = [new(8, 0, 2), new(8, 128, 3)];
    private static readonly Pose[] LowerHead = [new(8, 0, 3), new(8, 0, 2), new(8, 128, 0)];

    private void Load(Pose entry, int index = 0)
    {
        cursor = index;
        (Remaining, Flags, Image) = entry;
    }

    private void Advance(Pose[] script, int loop)
    {
        if (--Remaining == 0)
        {
            int next = cursor + 1 < script.Length ? cursor + 1 : loop;
            Load(script[next], next);
        }
    }

    // $84:A052/66/75 change the dispatcher immediately. The image is
    // only changed on the following player pass.
    internal void Request(Phase mode)
    {
        Mode = mode;
        Step = 0;
    }

    // $81:8E90, $81:8F4B. $83:D4FC repeatedly requests the grip until
    // the armor's last animation entry hands control to the window.
    internal void AdvanceCapture(bool settled)
    {
        if (Mode == Phase.Grip)
        {
            if (Step == 0)
            {
                Step = 1;
                Load(new(8, 128, 4));
            }
            return;
        }
        if (Step == 0)
        {
            Step = 2;
            Assembly = 0;
            Load(Shock[0]);
        }
        else if (Step == 2 && settled)
        {
            Step = 4;
            Assembly = 0x66;
            Load(new(8, 128, 0));
        }
        else if (Step == 2)
            Advance(Shock, Shock.Length - 1);
    }

    // $81:9186. The first selector returns immediately. The remaining
    // handlers also tick their selected animation on the transition.
    internal void Speak(int speaker)
    {
        switch (Step)
        {
            case 0:
                if (speaker != 0)
                {
                    Step = 2;
                    Load(Breathe[0]);
                }
                return;
            case 2 when speaker == 2:
                Step = 4;
                Load(Breathe[0]);
                break;
            case 4 when speaker == 3:
                Step = 6;
                Load(LookUp[0]);
                break;
            case 6 when speaker == 5:
                Step = 8;
                Load(LowerHead[0]);
                break;
        }
        if (Step == 6)
            Advance(LookUp, 1);
        else if (Step == 8)
            Advance(LowerHead, 2);
        else
            Advance(Breathe, 0);
    }

    // Use the player's prepared art without changing locomotion, hitbox
    // or invulnerability. Custom sheets may omit a sequence.
    internal PlayerPoseOverlay? PoseFor(Player player, bool useIntroRecoil)
    {
        if (Image < 0)
            return null;
        if (Assembly == 0x66 && Image <= 4)
            return new PlayerPoseOverlay(IntroPortraitArt.PlayerSheet, Image);
        if (useIntroRecoil && Image is >= 51 and <= 53)
        {
            int cell = IntroPortraitArt.RecoilStart + Image - 51;
            return new PlayerPoseOverlay(IntroPortraitArt.PlayerSheet, cell, Body: Image == 53 ? cell + 1 : null);
        }
        var (sequence, index) = Image switch
        {
            51 => ("TakingDamage", 0),
            52 => ("TakingDamage", 4),
            53 => ("TakingDamage", 6),
            4 => ("TakingDamage", 4),
            3 => ("Stand", 0),
            2 => ("Tired", 0),
            1 => ("Tired", 10),
            _ => ("Tired", 20)
        };
        var frames = player.SpriteSheet?.GetFrameSequence(sequence);
        if (frames == null || frames.Count <= index)
            return null;
        return new PlayerPoseOverlay(player.SpriteSheetName, frames[index].Index) { UseEquipment = true };
    }
}
