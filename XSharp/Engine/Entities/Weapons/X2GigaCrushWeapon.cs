using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Native invisible weapon0F. Player owns the presentation; the blast
/// retains its own lifetime after Player input is released.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2GigaCrushWeapon : Weapon, INativeWeaponAttack
{
    [Precache]
    internal new static void Precache()
    {
    }

    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public OriginalGame WeaponGame => OriginalGame.X2;
    public byte NativeWeaponIndex => 15;
    public override WeaponAttackIdentity AttackIdentity=>new("giga_crush");
    public X2GigaCrushBlastControl OriginalControl { get; } = new();
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X Weapons";
        InitialAnimationName = "LemonShot";
    }
    protected override FixedSingle GetBaseDamage()
    {
        return 0;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        OriginalControl.Allocate(Origin);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Visible = false;
        Animating = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || PlayerOwner?.GigaCrushState.WorldFrozen == true)
            return;
        OriginalControl.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), PlayerOwner is { Alive: true } owner && owner.Health > 0);
        if (OriginalControl.Initialized)
            Origin = OriginalControl.Origin;
        Damage = OriginalControl.CanDamage ? X2GigaCrushBlastControl.CommonDamage : 0;
        if (!OriginalControl.Alive)
            Kill();
    }
    public override bool CanHit(Enemy enemy)
    {
        return Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    }

    protected override Box GetHitbox()
    {
        return new(Vector.NULL_VECTOR, (-127, -127), (127, 127));
    }

    protected override void OnStartTouch(Entity entity)
    {
        if (entity is Enemy enemy && CanHit(enemy))
            Hit(enemy);
    }
    protected override void OnTouching(Entity entity)
    {
        if (entity is Enemy enemy && CanHit(enemy))
            Hit(enemy);
    }
    protected override void DoPhysics()
    {
    }
    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
    }
}
