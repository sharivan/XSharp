using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Weapons;

public sealed class X2ShoryukenWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() { }
    private X2ShoryukenFlameControl control = new();
    private long initializedFrame;
    // $01:8C96 reads $09CC. The first visit guard still counts engine
    // updates, independently of the eight-bit counter and its wrap.
    private int FlameClock => unchecked((int)(Engine.CurrentGame == OriginalGame.X2
        ? ILogicClockSource.GetTick(this) : Engine.FrameCounter));
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => 4;
    public override WeaponAttackIdentity AttackIdentity=>new("shoryuken");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => X2ShoryukenData.CommonDamage;
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = BaseEngine.ShoryukenFlameSheet; InitialAnimationName = "Original"; SetAnimationNames("Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn(); Direction = PlayerOwner.Direction; DefaultDirection = Direction.RIGHT;
        initializedFrame = Engine.FrameCounter; KillOnOffscreen = false;
        PaletteName = BaseEngine.ShoryukenFlameSheet;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        control.InitializeWeapon(PlayerOwner.Origin, Direction == Direction.RIGHT, FlameClock); Sync();
    }
    protected override void OnThink()
    {
        base.OnThink(); if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        control.Step(PlayerOwner.Origin, FlameClock, PlayerOwner.Alive && PlayerOwner.Health > 0 && PlayerOwner.ShoryukenDamaging);
        Sync(); if (!control.Alive) Kill();
    }
    private void Sync()
    {
        Origin = control.Origin; Visible = control.Draw; Damage = control.CanDamage ? BaseDamage : 0; Animating = false;
        SetCurrentAnimationByName("Original", control.Image);
        if (control.RequestTrail) Engine.EmitShoryukenTrail(PlayerOwner, Origin, Direction);
    }
    protected override Box GetHitbox() => control.Hitbox;
    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void DoPhysics() { }
}
