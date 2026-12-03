using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1HadoukenWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() { }
    private X1HadoukenProjectileControl control = new();
    private long initializedFrame;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    [field: XSharp.Serialization.NotSerializable]
    public Direction? InitialDirection { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => 4;
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => 32;
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = "X Weapons"; InitialAnimationName = "LemonShot";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); initializedFrame = Engine.FrameCounter;
        Direction = InitialDirection ?? Shooter.Direction; DefaultDirection = Direction.RIGHT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false; Animating = false;
        ReflectionSoundGame = OriginalGame.X1;
        PaletteName = BaseEngine.HadoukenProjectileSheet;
        control.Initialize(Origin, Direction == Direction.RIGHT); Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == initializedFrame || Engine.Paused) return;
        bool inArea = control.Origin.X >= Engine.Camera.Left - 32 && control.Origin.X < Engine.Camera.Right + 32 &&
            control.Origin.Y >= Engine.Camera.Top - 32 && control.Origin.Y < Engine.Camera.Bottom + 32;
        control.Step(inArea);
        Sync();
        if (!control.Alive) Kill();
    }
    private void Sync() { Origin = control.Origin; Velocity = control.Velocity; Damage = control.CanDamage ? BaseDamage : 0; Visible = control.Visible; }
    protected override Box GetHitbox() => control.Hitbox;
    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!control.CanDamage) return;
        base.OnHit(enemy, damage);
        control.Hit(enemy.Health <= damage, X2BusterControl.ContactPoint(enemy.Hitbox, Hitbox, Origin)); Sync();
    }
    public override void Reflect() { control.Reflect(Origin); PlayReflectionSound(); Sync(); }
    protected override void DoPhysics() { }
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (control.Visible) animation.Render(target, Engine.GetSpriteSheetByName(BaseEngine.HadoukenProjectileSheet).GetFrame(control.Image));
    }
    protected override void OnDeath() { if (Shooter is Player player) player.NotifyShotEnded(false); base.OnDeath(); }
}
