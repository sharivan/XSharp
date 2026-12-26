using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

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
        var sheet = Engine.CreateSpriteSheet(key, true, true);
        // Stage 07, object set 09, palette $1D8. Magenta is the sheet's transparent key.
        sheet.CurrentPalette = Engine.PrecachePalette(key,
        [
            Color.Transparent,
            new Color(232,72,40,255), new Color(168,32,64,255), new Color(120,192,24,255),
            new Color(248,208,104,255), new Color(208,144,64,255), new Color(168,96,40,255),
            new Color(112,56,24,255), new Color(96,176,232,255), new Color(56,120,168,255),
            new Color(16,72,104,255), new Color(216,216,248,255), new Color(160,168,200,255),
            new Color(112,120,152,255), new Color(64,72,104,255), new Color(40,40,40,255)
        ]);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(HellCrusher).Assembly,
            "Sprites.Enemies.X3.hell-crusher.png");
        var body = sheet.AddFrameSquence("Body");
        body.Hitbox = new Box(-29, -28, 54, 48);
        body.AddFrame(27, 39, 19, 51, 55, 59, 1, true);
        body.AddFrame(27, 40, 19, 51, 55, 59);
        var belt = sheet.AddFrameSquence("Tracks");
        for (int i = 0; i < 3; i++) belt.AddFrame(48, 23, 4 + 100 * i, 4, 96, 39);
        var shoulder = sheet.AddFrameSquence("Arm");
        for (int i = 0; i < 3; i++) shoulder.AddFrame(-4, 24, 78 + 32 * i, 99, 28, 28);
        var front = sheet.AddFrameSquence("Front");
        front.AddFrame(48, -6, 78, 53, 35, 34);
        front.AddFrame(78, 12, 117, 58, 43, 23);
        front.AddFrame(45, 67, 164, 47, 23, 44);
        var rear = sheet.AddFrameSquence("Rear");
        rear.AddFrame(12, -12, 191, 53, 35, 34);
        rear.AddFrame(22, -6, 230, 58, 44, 23);
        var joint = sheet.AddFrameSquence("Joint");
        joint.AddFrame(34, 7, 190, 95, 15, 16);
        joint.AddFrame(37, 8, 209, 95, 16, 16);
        joint.AddFrame(39, 13, 229, 95, 16, 16);
        joint.AddFrame(40, 16, 249, 96, 16, 16);
        var drill = sheet.AddFrameSquence("Drill");
        drill.AddFrame(24, 12, 230, 58, 44, 23);
        drill.AddFrame(11, 24, 164, 47, 23, 44);
        var debris = sheet.AddFrameSquence("Debris");
        debris.AddFrame(8, 7, 27, 114, 15, 13);
        debris.AddFrame(3, 4, 46, 116, 6, 8);
        debris.AddFrame(4, 3, 56, 117, 8, 7);
        // $12:DF25/$12:DF2E each place two copies of the same 8x8 tile.
        var link = sheet.AddFrameSquence("Link");
        var end = sheet.AddFrameSquence("LinkEnd");
        end.Add(link.AddFrame(8, 4, 265, 122, 8, 8));
        end.Add(link.AddFrame(4, 8, 242, 122, 8, 8));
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
            Phase.Recover or Phase.BackUp or Phase.Entering => age / 2 % 2,
            _ => 0
        };
        ArmPose = Action is Phase.Charge or Phase.Slide || raised
            ? retractAge > 0 ? retractAge > 18 ? 11 : 15 - (retractAge - 1) / 6
            : armAge > 20 ? 16 : armAge > 18 ? 15 : armAge > 12 ? 14 : armAge > 6 ? 13 : 11
            : BodyPose == 1 ? 12 : 11;
        CurrentAnimation.CurrentFrame = BodyPose == 1 ? 1 : 0;
        Animating = false;
        TreadPose = tracks is Track.Outbound or Track.Return or Track.Align ||
            Action is Phase.Recover or Phase.BackUp or Phase.Entering ? age / 2 % 3 : 0;
        Part("Front", BodyPose switch { 4 => 1, 7 or 8 or 9 => 2, 10 => -1, _ => 0 },
            BodyPose switch
            {
                1 => (0, -2), 2 => (-12, -1), 3 => (-17, -5), 5 => (-22, 1), 6 => (-22, -10),
                8 => (5, -5), 9 => (14, -7), _ => (0, 0)
            }, BodyPose is 5 or 6);
        Part("Joint", BodyPose switch { 2 or 8 => 0, 3 or 7 => 1, 4 or 6 => 2, 5 => 3, _ => -1 },
            BodyPose switch { 6 => (0,-20), 7 => (1,-21), 8 => (2,-22), _ => (0, 0) }, BodyPose is 6 or 7 or 8);
    }

    private void Part(string name, int frame, Vector offset, bool flip = false)
    {
        var part = Animations[name];
        part.Visible = frame >= 0;
        if (frame < 0) return;
        part.CurrentFrame = frame;
        part.Offset = offset;
        part.Flipped = flip;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        base.RenderAnimation(target, animation);
        if (Animations["Joint"].Visible) Animations["Joint"].Render(target);
        if (Animations["Front"].Visible) Animations["Front"].Render(target);
    }
}
