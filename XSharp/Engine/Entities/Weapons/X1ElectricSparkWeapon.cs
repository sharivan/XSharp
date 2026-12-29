using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1ElectricSparkWeapon : X1SpecialWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheElectricSpark();
    private X1ElectricSparkControl control;
    public override byte NativeWeaponIndex => Charged ? (byte)21 : (byte)12;
    protected override string Sheet => BaseEngine.ElectricSparkSheet;
    protected override string Family => BaseEngine.ElectricSparkWeaponId;

    protected override void Begin() =>
        control.Begin(Origin, Direction == Direction.RIGHT, Charged, Subtype != 0, InitialVelocity);

    protected override void Advance()
    {
        control.Step(Engine.ElectricSparkProgram, Engine.X1WeaponView, Material);
        if (control.Routine == 0)
        {
            Kill();
            return;
        }
        for (int child = 0; child < control.Children; child++)
        {
            var direction = Charged ? Direction.Oposite() : Direction;
            var speed = child == 0 ? control.FragmentVelocity : -control.FragmentVelocity;
            if (!Engine.SpawnX1Projectile<X1ElectricSparkWeapon>(PlayerOwner, Family, control.Origin,
                direction, Charged, 1, speed)) break;
        }
    }

    protected override void Present() =>
        Present(control.Origin, control.Velocity, control.Visible, control.CanDamage, control.Image);

    protected override Box GetHitbox() => control.Hitbox;

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        control.Contact(false, IsLethalResponse(enemy, damage));
        if (!control.CanDamage) Damage = 0;
    }

    public override void Reflect()
    {
        control.Contact(true);
        Damage = 0;
        PlayReflectionSound();
    }
}
