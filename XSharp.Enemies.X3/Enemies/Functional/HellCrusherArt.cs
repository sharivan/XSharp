using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

public sealed partial class HellCrusher
{
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<HellCrusherPart>();
        Engine.CallPrecacheAction<HellCrusherDrill>();
        Engine.CallPrecacheAction<HellCrusherLink>();
        Engine.CallPrecacheAction<HellCrusherDebris>();
        const string key = nameof(HellCrusher);
        // Group $B5 keeps OAM order within a pose as well as the separate
        // arm and torso queues. The treads use BG tiles in the original.
        Engine.PrecacheObjectBank("Objects/X3/HellCrusher.bin", [key], 192, 24, 0, 0, 104, 1, 112,
            typeof(HellCrusher).Assembly);
        var sheet = Engine.GetSpriteSheetByName(key)
            ?? throw new InvalidDataException("Missing Hell Crusher object bank.");
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(HellCrusher).Assembly,
            "Sprites.Enemies.X3.hell-crusher.png");
        var belt = sheet.AddFrameSquence("Tracks");
        for (int i = 0; i < 3; i++) belt.AddFrame(48, 23, 4 + 100 * i, 4, 96, 39);
        sheet.ReleaseCurrentTexture();
    }

    // $3F:AEC6. The arm and the body run independent animation scripts.
    public int BodyPose { get; private set; }
    internal int TreadPose { get; private set; }
    public int ArmPose { get; private set; }

    private void Pose()
    {
        ReadOnlySpan<int> raising = [0, 2, 3, 4, 5, 6, 7, 8, 9];
        ReadOnlySpan<int> lowering = [9, 8, 7, 6, 5, 4, 3, 2, 1];
        BodyPose = Action switch
        {
            Phase.Raise => age >= 34 ? 10 : raising[age / 4],
            Phase.Lift or Phase.Slide or Phase.Lower => 10,
            Phase.Fold => lowering[System.Math.Min(age / 4, 8)],
            Phase.Recover or Phase.Entering => age / 2 % 2,
            Phase.Idle => BodyPose,
            _ => 0
        };
        // The return signal consumes the first visit of pose 15.
        // The arm changes pose one visit before the attack state ends.
        ArmPose = Action is Phase.Charge or Phase.Slide || raised
            ? retractAge switch
            {
                0 => armAge switch { <= 6 => 11, <= 12 => 13, <= 18 => 14, <= 20 => 15, _ => 16 },
                <= 5 => 15,
                <= 11 => 14,
                <= 17 => 13,
                _ => 11
            }
            : Action switch
            {
                Phase.Entering => 11 + BodyPose,
                Phase.Recover => 11 + (age + 1) / 2 % 2,
                _ => 11
            };
        CurrentAnimation.CurrentFrame = BodyPose;
        Animating = false;
        TreadPose = tracks is Track.Outbound or Track.Return or Track.Align ||
            Action is Phase.Recover or Phase.BackUp or Phase.Entering ? age / 2 % 3 : 0;
    }
}
