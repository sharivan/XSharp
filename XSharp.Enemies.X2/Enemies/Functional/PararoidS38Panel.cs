using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The two non-contact covers allocated after the seven permanent parts.</summary>
internal sealed class PararoidS38Panel : Sprite
{
    internal const string Sheet = "Pararoid S-38 cover";
    internal EntityReference<PararoidS38Junk> Chassis { get; private set; } = null!;
    internal bool Latch { get; private set; }
    private int age = -1;
    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => Latch ? 1 : 0;

    [Precache]
    internal static void Precache()
    {
        // Group $14 poses $32..34 use one 8x8 tile each. The same tiles
        // and their original colors are already in the debris sheet.
        var sheet = Engine.CreateSpriteSheet(Sheet, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(PararoidS38Panel).Assembly,
            "Sprites.Enemies.X2.pararoid-debris.png");
        var sequence = sheet.AddFrameSquence("Original");
        foreach (int x in new[] { 60, 72, 84 })
            sequence.AddFrame(15, 28, x, 95, 8, 8);
        sheet.ReleaseCurrentTexture();
    }

    internal void Initialize(PararoidS38Junk chassis, bool latch)
    {
        Chassis = Engine.Entities.GetReferenceTo(chassis);
        Latch = latch;
        age = -1;
        Origin = chassis.Motion.Origin;
        Direction = chassis.Motion.Facing;
        SpriteSheetName = latch ? Sheet : PararoidS38CenterVisual.Data.Key;
        PaletteName = latch ? null! : SpriteSheetName;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        KillOnOffscreen = false;
        Sync();
    }

    internal void Advance(bool opening)
    {
        // $04:8AD7 and $04:914E submit even on the visit that clears
        // the native header. Retire before the following draw.
        if (opening && ++age > (Latch ? 25 : 19))
        {
            Kill();
            return;
        }
        Sync();
    }

    private void Sync()
    {
        int frame = Latch ? (age < 7 ? 0 : age < 15 ? 1 : 2) :
            (age < 5 ? 6 : age < 11 ? 7 : 8);
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
        Visible = PararoidS38.RequestsDraw(Origin);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
