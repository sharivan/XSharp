using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Gameplay.X2;

/// <summary>Owns the X2 player weapon pool and firing pose clock; independent of enemy assemblies.</summary>
public sealed class PlayerWeaponController : Entity, IPlayerUpdateObserver
{
    private ContentObjectSlotPool pool = null!;
    private X2GunPoseClock poseClock = new();
    private Vector beforePlayerOrigin;
    private X2WallSlideDustControl dust = new();
    private X2WallKickDustControl wallKickDust = new();
    private byte initialCounter;
    private long initialFrame;
    public bool EnableNativeDust { get; set; }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnSpawn()
    {
        base.OnSpawn(); KillOnOffscreen = false; CheckTouchingEntities = false;
        pool = new(0x10D8, 64, 8, Engine.UseOriginalObjectSlots);
        initialFrame = Engine.FrameCounter;
        if (EnableNativeDust) SnesObjectPoolController.GetOrCreate(Engine,0x1818,32,40);
    }
    public void BeforePlayerUpdate(Player player)
    {
        beforePlayerOrigin = player.Origin;
        poseClock.BeforeUpdate(player.State, player.Velocity.Y);
    }
    public void AfterPlayerMotion(Player player)
    {
        poseClock.AfterMotion(player.State, player.Velocity.Y, player.RequestedPhysicsOrigin != beforePlayerOrigin);
        if (!EnableNativeDust) return;
        var small = SnesObjectPoolController.GetOrCreate(Engine,0x1818,32,40).Pool;
        var kick = wallKickDust.Step(player.WallJumpAge, player.Origin, small.HasFree,
            (x,y) => (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(x,y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0));
        if (kick is { } request)
        {
            NativeWallKickDust flash = Engine.Entities.Create<NativeWallKickDust>(new { request.Origin, request.FacingRight });
            if (!small.TryAllocate(flash.Index, out var flashSlot)) throw new InvalidOperationException("Small object allocation changed during wall kick emission.");
            flash.AssignSlot(flashSlot); flash.Spawn();
        }
        byte counter = unchecked((byte)(initialCounter + Engine.FrameCounter - initialFrame));
        var origin = dust.Step(player.State == PlayerState.WALL_SLIDE, player.Underwater, counter, player.RequestedPhysicsOrigin,
            player.WallSlideDirection == XSharp.Engine.Direction.RIGHT, small.HasFree, Engine.RNG.NextValue);
        if (origin == null) return;
        NativeWallSlideDust effect = Engine.Entities.Create<NativeWallSlideDust>(new { Origin = origin.Value, FacingRight = player.Direction == XSharp.Engine.Direction.RIGHT });
        if (!small.TryAllocate(effect.Index,out var slot)) throw new InvalidOperationException("Small object allocation changed during dust emission.");
        effect.AssignSlot(slot); effect.Spawn();
    }
    public void ImportInitialState(ReadOnlySpan<byte> lowWram)
    {
        pool.ImportInitialState(lowWram);
        initialCounter = lowWram[0x9CC]; initialFrame = Engine.FrameCounter;
    }
    internal Weapon Create(Player player, PlayerWeaponKind kind, bool dash)
    {
        if (!pool.HasFree) return null!;
        NativeBuster weapon = Engine.Entities.Create<NativeBuster>(new
        {
            PlayerOwner = player, WeaponId = kind == PlayerWeaponKind.Charged ? (byte)3 : kind == PlayerWeaponKind.SemiCharged ? (byte)1 : dash ? (byte)6 : (byte)0,
            PoseIndex = poseClock.Capture(player.State), FacingRight = (player.WallSliding ? player.Direction.Oposite() : player.Direction) == XSharp.Engine.Direction.RIGHT
        });
        if (!pool.TryAllocate(weapon.Index, out var slot)) throw new InvalidOperationException("Player weapon allocation changed during creation.");
        weapon.AssignSlot(slot); return weapon;
    }
    internal void Release(NativeBuster weapon) => pool.Release(weapon.Index, weapon.Origin);
}
