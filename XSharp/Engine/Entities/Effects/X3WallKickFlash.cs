using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 wall-kick flash. The $10/0E request becomes $10/00 on sheet $17.</summary>
internal sealed class X3WallKickFlash : SpriteEffect, IMovieActorState
{
    private int age;
    private long initialized;

    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPalette => 2;
    internal int Cursor => age < 2 ? 0xAA1B : 0xAA1E;
    internal int Remaining => age == 1 ? 1 : 2;

    internal static X3WallKickFlash Emit(Player player)
    {
        // $04:B5FB..B63F reserves first, then writes the integer coordinates
        // using the stored probe (+$81). A full pool cancels only the flash.
        var point = player.PixelOrigin + (player.Direction == Direction.LEFT ? -14 : 14, player.WallKickFlashOffset());
        var flash = Engine.CreateX3SmallEffect<X3WallKickFlash>(point);
        if (flash == null) return null;
        flash.Spawn();
        flash.Direction = player.Direction;
        return flash;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Effects";
        DefaultDirection = Direction.LEFT;
        SetAnimationNames("WallKickEffect");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        age = 0;
        Visible = Animating = KillOnOffscreen = false;
        if (CurrentAnimation != null)
            CurrentAnimation.Offset = (Direction == Direction.LEFT ? -6 : -5, -6);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceFlash();
    }

    internal void AdvanceFlash()
    {
        // $AA1B starts hidden. The terminal row at $AA1E still submits
        // image zero once before the next dispatch releases the record.
        if (++age >= 3)
        {
            Kill();
            return;
        }
        Visible = CurrentAnimation != null && Engine.Camera is { } camera &&
            X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        animationScript = Cursor, animationRemaining = Remaining
    };

    protected override void DoPhysics() { }
}
