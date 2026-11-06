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
    private SnesObjectSlotPool pool = new(0x10D8, 64, 8);
    private X2GunPoseClock poseClock = new();
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnSpawn() { base.OnSpawn(); KillOnOffscreen = false; CheckTouchingEntities = false; }
    public void BeforePlayerUpdate(Player player) => poseClock.BeforeUpdate(player.State, player.Velocity.Y);
    public void AfterPlayerMotion(Player player) => poseClock.AfterMotion(player.State, player.Velocity.Y);
    public void ImportInitialState(ReadOnlySpan<byte> lowWram) => pool.ImportInitialState(lowWram);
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
