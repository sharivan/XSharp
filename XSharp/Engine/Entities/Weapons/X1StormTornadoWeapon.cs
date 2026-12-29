using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1StormTornadoWeapon : X1SpecialWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheStormTornado();
    private X1StormTornadoControl control;
    public override byte NativeWeaponIndex => Charged ? (byte)20 : (byte)11;
    protected override string Sheet => BaseEngine.StormTornadoSheet;
    protected override string Family => BaseEngine.StormTornadoWeaponId;

    protected override void Begin()
    {
        control.Begin(Origin, Direction == Direction.RIGHT, Charged, Subtype != 0);
        if (Charged && Subtype == 0)
        {
            // One ownership count and one launch cue. $83:A0B5 only
            // attempts the lower half, without rolling back the top.
            Engine.SpawnX1Projectile<X1StormTornadoWeapon>(PlayerOwner, Family, Origin + (0, 192),
                Direction, true, 0x14);
        }
    }

    protected override void Advance()
    {
        control.Step(Engine.StormTornadoArt, Engine.X1WeaponView, PlayerOwner.X1LogicCounter);
        if (!control.Alive) Kill();
    }

    protected override void Present() =>
        Present(control.Origin, control.Velocity, control.Visible, control.CanDamage, control.Image);

    protected override Box GetHitbox() => control.Hitbox;

    // $83:95B2 and $83:A00F restore both saved selectors on the next
    // dispatch. Nothing in the motion or growth sequence restarts.
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (!IsLethalResponse(enemy, damage))
            Damage = 0;
    }

    public override void Reflect()
    {
        Damage = 0;
        PlayReflectionSound();
    }
}
