using XSharp.Engine.Demos;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X2 $01:EB0D, small object $0B/00. The first visit
/// reserves the slot and loads the image without submitting it.</summary>
internal sealed class X2RecoilSpark : SpriteEffect, IMovieActorState
{
    // Native OBJ group $60. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces00 =
    [
        new(3, 12, 8), new(-5, 13, 8), new(-13, 10, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces01 =
    [
        new(1, 3, 8), new(-7, 2, 8), new(-15, 5, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces02 =
    [
        new(3, -5, 8), new(-13, -6, 8), new(-5, -5, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces03 =
    [
        new(11, -6, 8), new(3, -9, 8), new(-5, -11, 8), new(-13, -8, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces04 =
    [
        new(6, -17, 8), new(-8, -18, 8)
    ];

    internal System.ReadOnlySpan<X2ObjectPiece> SubmittedPieces =>
        owner?.Target is not { SeparateX2Recoil: true } ? default : Frame.Image switch
    {
        0 => Pieces00,
        1 => Pieces01,
        2 => Pieces02,
        3 => Pieces03,
        4 => Pieces04,
        _ => default
    };

    internal const string SparkPalette = "X2 recoil spark";
    internal const string CorePalette = "X2 recoil core";
    private EntityReference<Player> owner;
    private int age;
    private X1HurtPulseFrame Frame => new(age);

    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress == 0 ? null : CameraEventSlotAddress;
    public override byte? OriginalObjectPalette => 1;
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1818) / 32);

    internal static void Emit(Player player)
    {
        var spark = Engine.CreateSmallPoolEffect<X2RecoilSpark>(player.PixelOrigin);
        if (spark == null) return;
        spark.owner = Engine.Entities.GetReferenceTo<Player>(player);
        spark.Spawn();
        spark.Layer = player.Layer;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Animating = Visible = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        if (owner?.Target is { Alive: true } player)
            Origin += player.PixelOrigin - PixelOrigin;
        else
            Kill();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true } player)
        {
            Kill();
            return;
        }
        // $01:EB40 refreshes the integer position before testing the old marker.
        Origin += player.PixelOrigin - PixelOrigin;
        if (!Frame.CanAdvance(player.TakingDamage && !player.IsCaptured))
        {
            Kill();
            return;
        }
        age++;
        Visible = Engine.Camera is { } camera &&
            unchecked((ushort)(PixelOrigin.X.Floor() - camera.Left.Floor() + 32)) < 320 &&
            unchecked((ushort)(PixelOrigin.Y.Floor() - camera.EventScroll.Y.Floor() + 16)) < 256;
    }

    public override void Render(IRenderTarget target)
    {
        if (Alive && !MarkedToRemove && Visible && owner?.Target is { SeparateX2Recoil: true } player)
            X1HurtPulse.DrawPulse(player, target, PixelOrigin, Frame.Image, SparkPalette, CorePalette);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    object IMovieActorState.DescribeMovieActor() => new
    {
        animationFrame = Frame.Image, animationScript = 0xD16E + 3 * Frame.Image, animationRemaining = Frame.Remaining
    };
}
