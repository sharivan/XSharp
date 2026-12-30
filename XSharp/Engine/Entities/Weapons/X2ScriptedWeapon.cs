using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Weapons whose native program controls presentation, movement
/// and the time at which the weapon pool can reclaim the slot.</summary>
public abstract class X2ScriptedWeapon : X2SpecialWeapon, INativeWeaponAttack
{
    private long initializedFrame;
    public Direction InitialDirection { get; set; }
    public bool Charged { get; set; }
    public byte Member { get; set; }
    internal virtual bool OwnsFireRequest => true;
    public OriginalGame WeaponGame => OriginalGame.X2;
    public abstract byte NativeWeaponIndex { get; }
    protected abstract string Sheet { get; }
    protected abstract string Family { get; }
    public override WeaponAttackIdentity AttackIdentity => new(Family, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected int CameraX => Engine.Camera.Left.Floor();
    protected int CameraY => Engine.Camera.Top.Floor();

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
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        ReflectionSoundGame = OriginalGame.X2;
        Begin();
        if (!MarkedToRemove) Present();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!MarkedToRemove) Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false })
        {
            Kill();
            return;
        }
        if (Engine.FrameCounter == initializedFrame) return;
        Step();
        if (!MarkedToRemove) Present();
    }

    protected abstract void Begin();
    protected abstract void Step();
    protected abstract void Present();
    protected void Cue(byte cue) => Engine.PlayNativeSound(OriginalGame.X2, cue, Family, GetType().FullName);

    protected void Present(Vector origin, Vector velocity, bool visible, bool canDamage, int image)
    {
        Origin = origin;
        Velocity = velocity;
        Visible = visible;
        Damage = canDamage ? BaseDamage : 0;
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    protected static CollisionData Material(int x, int y)
    {
        var layout = Engine.World.ForegroundLayout;
        var point = new Vector(x, y) + Consts.WORLD_OFFSET;
        if (point.X < 0 || point.Y < 0 || point.X >= layout.Width || point.Y >= layout.Height) return 0;
        return layout.GetMapFrom(point)?.CollisionData ?? CollisionData.NONE;
    }

    // $08:DB13..DB31 runs before the HP debit. Only the lethal path
    // leaves the shot available to the next body in this receiver pass.
    private protected X2WeaponResponse RegisterHit(Enemy enemy, FixedSingle damage)
    {
        if (!enemy.Invincible && damage > 0 && damage >= enemy.Health)
            return X2WeaponResponse.Lethal;

        Damage = 0;
        return X2WeaponResponse.Nonlethal;
    }

    public override void Reflect()
    {
        Damage = 0;
        PlayReflectionSound();
    }

    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override bool CheckTouching(Entity entity) => entity is Enemy enemy
        ? !enemy.OwnsWeaponCollisionPass && CanHit(enemy) : base.CheckTouching(entity);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy e && CanHit(e)) Hit(e); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy e && CanHit(e)) Hit(e); }
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
}
