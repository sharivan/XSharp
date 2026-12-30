using XSharp.Enemies.Common;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile $07 shares the enemy shot bank with the $08 seekers.</summary>
internal sealed class SoleSolarBeam : EnemyShot, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x07;
    // $04:CE41 clears +$28 independently of the beam's damage to X.
    public byte? ShieldResponse => 0;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    internal ushort SlotAddress;
    public override int ControllerPriority => -100 + (SlotAddress - 0x1318) / 64;
    private const int MoveCount = 96;
    private bool Bright => ContactDamage == 5;

    // $06:DEA2 and $06:DE98 are centered on the moving point.
    protected override Box GetHitbox() => Bright ? new(-20, -5, 40, 10) : new(-11, -4, 22, 8);
    protected override void DoPhysics() { }

    protected override void OnCreateResources()
    {
        // Configure sets up the shared Shot sequence. Add the native frames
        // before Sprite.Spawn builds its animation list.
        if (!ResourcesCreated)
            SetAnimationNames("Shot", "Original");
        base.OnCreateResources();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 255;
        Visible = false;
        Present(0);
    }

    private void Present(int moves)
    {
        // Group $15. The bright sequence takes ten visits per loop.
        int frame = !Bright ? 18 : (moves % 10) switch
        {
            < 4 => 19,
            4 => 21,
            < 9 => 20,
            _ => 22
        };
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (FrameCounter == 0)
            return; // $04:CE1A initializes without moving or submitting.

        // $04:CE4C checks the outer window before movement. An accepted
        // hit does not stop this beam or change its timing.
        var scroll = Engine.Camera.EventScroll;
        int left = scroll.X.Floor(), top = scroll.Y.Floor();
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), left, top))
        {
            Kill();
            return;
        }

        Origin += Velocity;
        if (Engine.Player is { Alive: true, Dying: false, CheckTouchingEntities: true,
                NoClip: false, MountedVehicle: null } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor(), BoxSide.BORDERS, BoxSide.BORDERS))
            Hurt(player, ContactDamage);
        // The entity counter is zero on setup and advances after OnThink.
        // Reuse that serialized counter when restoring an in-flight beam.
        int moves = (int)FrameCounter;
        Present(moves);
        if (moves >= MoveCount)
        {
            Kill();
            return;
        }

        Visible = (MoveCount - moves >= 16 || (ILogicClockSource.GetTick(this) & 1) == 0) &&
            X2ActorCulling.IsInsideDrawWindow(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(), left, top);
    }
}
