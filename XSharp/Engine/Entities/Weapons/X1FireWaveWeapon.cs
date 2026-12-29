using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1FireWaveWeapon : X1SpecialWeapon
{
    [Precache] internal new static void Precache() => Engine.PrecacheFireWave();
    private X1FireWaveControl control;
    public override byte NativeWeaponIndex => Charged ? (byte)19 : (byte)10;
    protected override string Sheet => BaseEngine.FireWaveSheet;
    protected override string Family => BaseEngine.FireWaveWeaponId;

    protected override void Begin()
    {
        control.Begin(Origin, Direction == Direction.RIGHT, Charged, Subtype != 0,
            PlayerOwner.Underwater, PlayerOwner.X1LogicCounter, Material);
        ApplyRequests();
    }

    protected override void Advance()
    {
        control.Step(Engine.FireWaveArt, Engine.X1WeaponView, PlayerOwner.Underwater, Material);
        if (!control.Alive) Kill();
        else ApplyRequests();
    }

    private void ApplyRequests()
    {
        if (control.Cue) Engine.PlayNativeSound(OriginalGame.X1, 0x61, Family, "Fire Wave");
        if (control.Smoke) X1DashDust.Emit(control.RequestOrigin, Direction);
        if (control.Seed)
            Engine.SpawnX1Projectile<X1FireWaveWeapon>(PlayerOwner, Family,
                control.RequestOrigin, Direction, true, 0x80);
    }

    protected override void Present() =>
        Present(control.Origin, control.Velocity, control.Visible, control.CanDamage, control.Image);

    protected override Box GetHitbox() => control.Hitbox;

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        control.Contact();
        if (!IsLethalResponse(enemy, damage))
            Damage = 0;
    }

    public override void Reflect()
    {
        control.Contact();
        Damage = 0;
        PlayReflectionSound();
    }
}
