using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>The preinitialized $10/$10, separate from the shared
/// $09/$80 defeat smoke with a horizontal drift.</summary>
public sealed class DoctorDopplerTrail : Smoke
{
    private int age;
    private long started;
    public override byte? OriginalObjectPalette => 2;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    internal static void Emit(DoctorDoppler doctor)
    {
        // $08:9739 draws both offsets before $02:DF8A asks for a record.
        int x = Offset(), y = Offset();
        if (doctor.Direction == Direction.RIGHT) x = -x;
        var trail = Engine.CreateX3SmallEffect<DoctorDopplerTrail>(doctor.Origin.RoundToFloor() + (x, y));
        trail?.Spawn();

        static int Offset()
        {
            int value = Engine.RNG.NextValue() & 31;
            return (value & 1) == 0 ? value : -value;
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        const string sheet = "X3DefeatEffects";
        if (Engine.GetSpriteSheetByName(sheet) != null) SpriteSheetName = PaletteName = sheet;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Animating = MirrorAnimationFromDirection = false;
        Velocity = (0, FixedSingle.FromSubpixels(-192));
        age = 0;
        started = Engine.FrameCounter;
        AdvanceTrail();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != started) AdvanceTrail();
    }

    private void AdvanceTrail()
    {
        if (age == 24)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(Origin + Velocity);
        CurrentAnimation.CurrentFrame = age++;
        var camera = Engine.WorldCameraLeftTop;
        Visible = unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + 32)) < 288;
    }
}
