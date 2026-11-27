using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3CrossShotWeapon : BusterWeapon
{
    private X3CrossShotControl control = new();
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public byte Variant { get; set; }
    public bool FacingRight { get; set; }
    public override BusterProfile Profile => BusterProfile.X3;
    protected override PlayerWeaponKind Kind => PlayerWeaponKind.Charged;
    public override byte NativeWeaponIndex => Variant == 0 ? (byte)31 : (byte)32;
    public X3CrossShotState OriginalState => control.OriginalState;
    protected override FixedSingle GetBaseDamage() => Profile.ChargedDamage;
    protected override void OnCreate() { base.OnCreate(); SpriteSheetName = "X Weapons"; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); Direction = FacingRight ? Direction.RIGHT : Direction.LEFT;
        ReflectionSoundGame = OriginalGame.X3;
        DefaultDirection = Direction.RIGHT; CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false; KillOnOffscreen = false;
        control.Initialize(Variant, FacingRight, Origin); Sync();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }
    protected override void OnThink()
    {
        base.OnThink();
        if (FrameCounter != 0) control.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), unchecked((byte)Engine.FrameCounter));
        Sync(); if (!control.Alive) Kill();
    }
    private void Sync()
    {
        Origin = control.Origin; Velocity = control.Velocity; Damage = control.CanDamage ? BaseDamage : 0;
        string name = Variant == 0 ? "X3/CrossCore" : "X3/CrossRay";
        if (CurrentAnimation?.Name != name) SetCurrentAnimationByName(name, 0); Animating = false;
    }
    protected override Box GetHitbox() => control.Hitbox;
    public override bool CanHit(Enemies.Enemy enemy) => Damage > 0 && X3BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void DoPhysics() { }
    public override void Reflect() { control.Reflect(); Damage = 0; PlayReflectionSound(); }
    protected override void OnHit(Enemies.Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage) return; base.OnHit(enemy, damage);
        control.Hit(enemy.Health <= damage, X3BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin)); Damage = 0;
    }
    protected override void OnDeath() { Engine.RefreshChargedBusterOwnership(PlayerOwner, this); base.OnDeath(); }
}
