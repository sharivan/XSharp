using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X3 small effect $0B/00. The TakingDamage atlas already includes
/// its image. The small slot retains its own position and animation clock.</summary>
internal sealed class X3RecoilSpark : SpriteEffect, IMovieActorState
{
    private EntityReference<Player> owner;
    private int age;

    protected override byte? OriginalObjectQueue => 2;
    protected override int? ObjectSubmissionIndex => X3SubmissionOrder(CameraEventSlotAddress);
    public override bool InitializeInCurrentUpdate => true;
    public override bool UpdateAfterCamera => true;
    public override byte? OriginalObjectPalette => 1;
    internal int Image => age / 4;
    internal int Remaining => 4 - age % 4;
    internal int Cursor => 0xDA15 + 3 * Image;
    internal int Flags => Image == 4 ? 0x80 : 0;

    internal static void Emit(Player player)
    {
        // $04:86E6 reads the new marker at $3F:CFB6. The first image lasts
        // four visits. Only index 4 of X's ordinary recoil has bit zero set.
        var spark = Engine.CreateX3SmallEffect<X3RecoilSpark>(player.PixelOrigin);
        if (spark == null) return;
        spark.owner = Engine.Entities.GetReferenceTo<Player>(player);
        spark.Spawn();
        spark.Direction = player.Direction;
        spark.Layer = player.Layer;
    }

    private void Follow(Player player) => Origin += player.PixelOrigin - PixelOrigin;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Visible = Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        if (owner?.Target is { Alive: true } player)
            Follow(player);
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
        // $01:F607 refreshes both integer words even on the release visit.
        // $01:F613 tests the old effect marker before advancing its clock.
        Follow(player);
        if (!player.TakingDamage || player.IsCaptured || Engine.DispatchingX3HealthRecovery || Flags != 0)
        {
            Kill();
            return;
        }
        Visible = Engine.Camera is { } camera &&
            X3WeaponArea.Contains(Origin, Engine.EffectCameraLeftTop, camera.Width.Floor(), camera.Height.Floor(), 32);
        age++;
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new
    {
        animationFrame = Image, animationScript = Cursor, animationRemaining = Remaining
    };

    protected override void DoPhysics() { }
}
