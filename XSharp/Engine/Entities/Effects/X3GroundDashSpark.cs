using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 ground dash spark, small effect $0B/01 on sheet $60.</summary>
internal class X3GroundDashSpark : SpriteEffect, IMovieActorState
{
    private EntityReference<Player> owner;
    private int age;
    private long initialized;

    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPalette => 1;
    protected int Age => age;
    protected virtual int Lifetime => 14;
    internal virtual byte Sheet => 0x60;
    internal virtual bool SubmitOnSpawn => false;
    internal virtual int Image => age < 4 ? 5 : 4 + age / 2;
    internal virtual int Cursor => 0xDA26 + 3 * (Image - 5);
    internal virtual int Remaining => age < 4 ? 4 - age : 2 - age % 2;

    internal virtual byte Subtype => 1;
    protected virtual bool MatchesAction(Player player) => player.Dashing;

    internal static X3GroundDashSpark Emit(Player player) => Emit<X3GroundDashSpark>(player);

    internal static T Emit<T>(Player player) where T : X3GroundDashSpark, new()
    {
        // $04:B497 reserves the slot and latches facing. The effect dispatcher
        // receives the final integer position after player motion.
        T spark = Engine.CreateX3SmallEffect<T>(player.PixelOrigin);
        if (spark == null) return null;
        spark.owner = Engine.Entities.GetReferenceTo<Player>(player);
        spark.Spawn();
        spark.Direction = player.Direction;
        return spark;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        if (Sheet == 0x60 && Engine.GetSpriteSheetByName("X Effects")?.GetFrameSequence("DashSparkEffect")?.Count == 14)
        {
            SpriteSheetName = "X Effects";
            SetAnimationNames("DashSparkEffect");
        }
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        initialized = Engine.FrameCounter;
        Visible = Animating = KillOnOffscreen = false;
        if (owner?.Target is not { Alive: true } player)
        {
            Kill();
            return;
        }

        // $01:F5D6..F5DE writes only +5 and +8. The stationary
        // sparks retain this point and the pool's original fractions.
        Origin += player.PixelOrigin - PixelOrigin;
        if (CurrentAnimation != null)
            CurrentAnimation.Offset = (Direction == Direction.LEFT ? 2 : -2, 17);
        // $01:F5EE returns to the action check for sheet $39.
        // The horizontal branch tail-jumps into script setup instead.
        if (SubmitOnSpawn) AdvanceSpark();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initialized) AdvanceSpark();
    }

    internal void AdvanceSpark()
    {
        // $01:F613 matches $14, $54 or $68 through $06:D8CB. A jump or stop
        // removes the spark before drawing, as does the previous end flag.
        // Action $18 masks the saved dash on held updates, including
        // release. On the contact pass the old action is still live.
        if (age == Lifetime || Engine.UseOriginalObjectSlots && Engine.DispatchingX3HealthRecovery ||
            owner?.Target is not { Alive: true } player || !MatchesAction(player))
        {
            Kill();
            return;
        }
        age++;
        if (CurrentAnimation != null) CurrentAnimation.CurrentFrame = age - 1;
        Visible = Engine.Camera is { } camera &&
            X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        animationFrame = Image, animationScript = Cursor, animationRemaining = Remaining
    };

    protected override void DoPhysics() { }
}

/// <summary>Air dash subtype $02 shares the horizontal spark script at $3F:DA26.</summary>
internal sealed class X3AirDashSpark : X3GroundDashSpark
{
    internal override byte Subtype => 2;
    protected override bool MatchesAction(Player player) => player.ArmorAirDashAction == 0x54;
}

/// <summary>X3 upward dash, sheet $39 selector zero. The marker image
/// at $3F:DDB3 is submitted once, then removed on the next visit.</summary>
internal sealed class X3UpwardDashSpark : X3GroundDashSpark
{
    internal override byte Subtype => 3;
    internal override byte Sheet => 0x39;
    internal override bool SubmitOnSpawn => true;
    internal override int Image => Age / 2;
    internal override int Remaining => 2 - Age % 2;
    internal override int Cursor => 0xDDA4 + 3 * Image;
    protected override int Lifetime => 10;
    protected override bool MatchesAction(Player player) => player.ArmorAirDashAction == 0x68;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
