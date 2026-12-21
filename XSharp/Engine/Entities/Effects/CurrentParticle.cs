using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Water at $39:BBF2 uses small effect $10, motion $08, script 2.</summary>
public sealed class CurrentParticle : SpriteEffect
{
    private const string Sheet = "Current spray";
    public FixedSingle Drift { get; set; }
    public override bool UpdateAfterCamera => true;

    [Precache]
    internal new static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 6, 8, BubblePixel);
    }

    // Procedural water highlights. The six poses correspond to images 7..12.
    private static int BubblePixel(int pose, int x, int y)
    {
        int radius = pose switch { 0 => 3, 2 or 5 => 2, 3 => 1, _ => 2 };
        int dx = 2 * x + 1, dy = 2 * y + 1;
        if (pose == 2 || pose == 5) dx = dx * 2 / 3;
        int distance = dx * dx + dy * dy;
        if (distance > 4 * radius * radius || distance < 4 * (radius - 1) * (radius - 1)) return 0;
        return unchecked((int)(dx + dy < 0 ? 0xFFEAFFFF : 0xFF56C9EC));
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Velocity = (Drift, 0);
        Visible = Animating = false;
    }

    internal static int Image(int age)
    {
        // $3F:AB50 plays four five-tick poses, then cycles the last four.
        int index = age / 5;
        return index < 4 ? 10 + (index == 3 ? 1 : index) :
            7 + (index % 4 == 3 ? 1 : index % 4);
    }

    internal static bool InView(Vector origin, Camera camera, int margin)
    {
        int x = origin.X.Floor() - camera.Left.Floor(), y = origin.Y.Floor() - camera.Top.Floor();
        return x >= -margin && x < camera.Width.Floor() + margin &&
            y >= -margin && y < camera.Height.Floor() + margin;
    }

    protected override void OnThink()
    {
        base.OnThink();
        // The effect pool already ran at allocation. Its first dispatch only initializes.
        if (FrameCounter == 0) return;
        if (FrameCounter > 255 || !InView(Origin, Engine.Camera, 64))
        {
            Kill();
            return;
        }
        Origin += (Drift, 0);
        Present((int)FrameCounter, InView(Origin, Engine.Camera, 32));
    }

    internal void RestoreMotion(int completedMoves, bool visible)
    {
        RestoreImportedAge(completedMoves + 1);
        if (completedMoves > 0) Present(completedMoves, visible);
    }

    private void Present(int moves, bool visible)
    {
        SetCurrentAnimationByName("Original", Image(moves) - 7);
        Animating = false;
        Visible = visible;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
