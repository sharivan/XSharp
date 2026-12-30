using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2SonicSlicerWeapon : X2ScriptedWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheSonicSlicer();
    private X2SonicSlicerControl control;
    public override byte NativeWeaponIndex => Charged ? (byte)20 : (byte)11;
    protected override string Sheet => BaseEngine.SonicSlicerSheet;
    protected override string Family => BaseEngine.SonicSlicerWeaponId;
    protected override FixedSingle GetBaseDamage() => Charged ? 1 : 4;
    protected override Box GetHitbox() => control.Hitbox;
    internal bool Sample(bool far, out Vector point) => control.Follow(far, out point);
    internal override void OnMineChain() => control.Contact(X2WeaponResponse.MineChain);

    protected override void Begin()
    {
        var start = Member == 0 ? LaunchOrigin(Direction) : Origin;
        control.Begin(Engine.SonicSlicerArt, start, Direction == Direction.RIGHT, Charged, Member, CameraX, CameraY);
        if (!Charged && X2SlicerEffect.Emit(this, 3, start))
            X2SlicerEffect.Emit(this, 2, start);
    }

    protected override void Step()
    {
        control.Step(Engine.SonicSlicerArt, CameraX, CameraY, Material);
        if (!control.Alive)
        {
            Kill();
            return;
        }
        for (byte member = control.Split; member > 0; member--)
            if (!Engine.SpawnX2Projectile<X2SonicSlicerWeapon>(PlayerOwner, Family, control.Origin,
                Direction, Charged, member)) break;
        if (control.WallSpark)
        {
            Cue(0x2A);
            X2SlicerEffect.Emit(this, 4, Origin);
        }
        if (control.VerticalBounce) Cue(0x2A);
        if (control.Cue != 0) Cue(control.Cue);
    }

    protected override void Present()
    {
        Direction = control.Right ? Direction.RIGHT : Direction.LEFT;
        Present(control.Origin, control.Velocity, control.Visible, control.CanDamage, control.Image);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        control.Contact(RegisterHit(enemy, damage));
    }

    public override void Reflect()
    {
        control.Contact(X2WeaponResponse.Reflected);
        base.Reflect();
    }
}
