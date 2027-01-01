using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $87:D3AF: source animation/turn/shot controller; the projectile has
/// its own script and lifecycle. Cosmetic smoke/debris and scene timing need later calibration.</summary>
public sealed class DeathRogumerCannon : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DeathRogumerCannon), new(EnemyMotion.Stationary, Health: 13, Damage: 3, Speed: 0), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    internal DeathRogumerCannonMotion Motion { get; private set; } = null!;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<DeathRogumerCannonShot>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }
    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        // Stage 05 markers 98 and 100 remain claimed even after $87:D3FA
        // or the boarding sweep. The next stage load creates fresh markers.
        if (SpawnOnCameraColumn && SpawnOnNear && Engine.CurrentGame == XSharp.Engine.Content.OriginalGame.X1 &&
            Engine.CurrentStage == 5)
            Respawnable = KillOnOffscreen = false;
        Motion = new(Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor());
        OriginalAnimation = Motion.Animation;
        Direction = Motion.Facing;
    }
    protected override void ThinkOriginalControl()
    {
        var p = Engine.Player;
        var target = p?.Origin ?? Origin;
        byte angle = NativeAim32.Select(unchecked((ushort) Origin.X.Floor()), unchecked((ushort) Origin.Y.Floor()),
            unchecked((ushort) target.X.Floor()), unchecked((ushort) target.Y.Floor()),
            i => (byte) Data.Art.OriginalAnimation.Read(0x86BB5A + i, true));
        Motion.Advance(target.X.Floor() >= Origin.X.Floor(), p is { } && (p.Landed || p.BlockedUp || p.BlockedLeft || p.BlockedRight), angle,
            facing => DeathRogumerCannonShot.Emit(Origin.RoundToFloor() + (facing == Direction.RIGHT ? 32 : -32, -2), facing));
        Direction = Motion.Facing;
        Velocity = Vector.NULL_VECTOR;
    }
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return attacker is INativeWeaponAttack
        { UsesOriginalWeaponDamage: true, WeaponGame: XSharp.Engine.Content.OriginalGame.X1, NativeWeaponIndex: < 30 } native
        ? Data.Art.OriginalAnimation.Read(0x86EF7D + native.NativeWeaponIndex, true) : damage;
    }

    protected override Box GetHitbox()
    {
        return new(-16, -14, 32, 28);
    }

    protected override void DropItems()
    {
    } // Source has no pickup helper.
}
