using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 stationary wall dust, small effect $10 on sheet $17.</summary>
internal sealed class X3WallSlideDust : SpriteEffect
{
    private int age;
    private long initialized;

    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;

    internal static bool Supports(Player player) =>
        player.Physics is MegaManX3PhysicsProfile && Engine.CurrentGame == OriginalGame.X3 &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X3;

    internal static void Emit(Player player, int slideAge, Direction side)
    {
        // $04:8A19 decrements +$77 before $B3D6 checks it. The eighth
        // visit can emit even with zero VY, including a held drill.
        if (slideAge < 8 || (player.X3LogicCounter & 3) != 0 || player.Static || player.NoClip)
            return;
        var point = (player.Origin + player.Velocity).RoundToFloor();
        if (Engine.CurrentX3WaterReference is int line ? line != 0 && line < point.Y : player.Underwater)
            return;

        // $04:B3E8 reserves a record before $B40E draws. Only the integer
        // words are set, before the player's X is corrected against the wall.
        var dust = Engine.CreateX3SmallEffect<X3WallSlideDust>(point + (side == Direction.RIGHT ? 12 : -12, 12));
        if (dust == null) return;
        dust.Origin += (Engine.RNG.NextValue() & 3, 0);
        dust.Spawn();
        dust.Direction = side.Oposite();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        if (Engine.GetSpriteSheetByName("X Effects")?.GetFrameSequence("WallSlideEffect")?.Count == 23)
        {
            SpriteSheetName = "X Effects";
            SetAnimationNames("WallSlideEffect");
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        age = 0;
        Visible = Animating = KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceDust();
    }

    internal void AdvanceDust()
    {
        // The $A98E script starts at six without submitting the first tick.
        // The terminal $A9A0 row holds image $1F until the following visit.
        if (++age >= 25 || Engine.Camera is { } camera &&
            !X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32))
        {
            Kill();
            return;
        }
        if (CurrentAnimation == null) return;
        Visible = true;
        // The existing sheet repeats cells 4,5,5,3,3,3 times. Select the
        // first frame of each cell using the native lifetime above.
        CurrentAnimation.CurrentFrame = FrameAt(age);
    }

    internal static int FrameAt(int age) => age switch
    {
        < 6 => 0, < 11 => 4, < 16 => 9, < 19 => 14, < 22 => 17, _ => 20
    };
}
