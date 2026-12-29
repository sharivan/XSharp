using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X1 projectile slots at $1228. The actor owns its movement and
/// presentation visits, including its own initialization path.</summary>
public abstract class X1SpecialWeapon : Weapon, INativeWeaponAttack
{
    private long initializedFrame;

    // $84:9E7F resolves the response before the receiver can restore HP.
    // Response 6 leaves +$30 clear for later receivers in this sweep.
    // Response 8 and reflection both close the slot.
    protected static bool IsLethalResponse(Enemy enemy, FixedSingle damage) =>
        !enemy.Invincible && damage > 0 && enemy.Health <= damage;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public SnesObjectSlot NativeSlot { get; set; }
    public Direction InitialDirection { get; set; }
    public bool Charged { get; set; }
    public byte Subtype { get; set; }
    public Vector InitialVelocity { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public abstract byte NativeWeaponIndex { get; }
    protected abstract string Sheet { get; }
    protected abstract string Family { get; }
    public override WeaponAttackIdentity AttackIdentity => new(Family, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => X1EnemyDamageData.Common[NativeWeaponIndex];

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X1;
        Origin = NativeSlot.ApplyFractions(Origin);
        Begin();
        Present();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false })
        {
            Kill();
            return;
        }
        if (initializedFrame == Engine.FrameCounter) return;
        Advance();
        if (!MarkedToRemove) Present();
    }

    protected abstract void Begin();
    protected abstract void Advance();
    protected abstract void Present();

    protected void Present(Vector origin, Vector velocity, bool visible, bool canDamage, int image)
    {
        Origin = origin;
        Velocity = velocity;
        Visible = visible;
        Damage = canDamage ? BaseDamage : 0;
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    protected static byte Material(Vector position)
    {
        var layout = Engine.World.ForegroundLayout;
        var p = position + Consts.WORLD_OFFSET;
        return p.X < 0 || p.Y < 0 || p.X >= layout.Width || p.Y >= layout.Height ? (byte)0 :
            (byte)(layout.GetMapFrom(p)?.CollisionData ?? CollisionData.NONE);
    }

    protected override Box GetCollisionBox() => GetHitbox();
    protected override bool CheckTouching(Entity entity) => entity is Enemy enemy
        ? !enemy.OwnsWeaponCollisionPass && CanHit(enemy)
        : base.CheckTouching(entity);

    protected override void OnTouching(Entity entity)
    {
        if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy);
        else base.OnTouching(entity);
    }

    protected override void DoPhysics() { }
}
