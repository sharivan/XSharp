using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X1)]
public sealed class X1ShotgunIceWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheShotgunIceArt();

    private X1ShotgunIceControl control = new();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public int FragmentNumber { get; set; }
    public bool Charged { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => Charged ? (byte)23 : (byte)14;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.ShotgunIceWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => X1EnemyDamageData.Common[NativeWeaponIndex];

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.ShotgunIceSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        // $83:9821 copies X's facing before the fragment branch. Only the
        // fan velocity reflects off the target ($83:9890 and $83:9924).
        Direction = FragmentNumber == 0 ? InitialDirection : PlayerOwner.NativeArmShotDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        CheckCollisionWithWorld = FragmentNumber == 0;
        ReflectionSoundGame = OriginalGame.X1;
        bool right = InitialDirection == Direction.RIGHT;
        if (FragmentNumber == 0) control.Begin(Origin, right, Charged, Engine.X1WeaponView, NativeSlot);
        else control.BeginFragment(Origin, right, FragmentNumber - 1, Engine.X1WeaponView, NativeSlot);
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    private X1ShotgunIceControl.Terrain Resolve(Vector requested, Box box)
    {
        var collider = WorldCollider;
        var delta = requested - Origin;
        Velocity = delta;
        Origin += Move(collider, delta, true, false);
        return new(Origin, (byte)((delta.X < 0 && collider.BlockedLeft ? 1 : 0) |
            (delta.X > 0 && collider.BlockedRight ? 2 : 0) | (collider.Landed ? 4 : 0) |
            (collider.BlockedUp ? 8 : 0)));
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false }) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        bool carry = control.SupportsRider;
        var old = Origin.RoundToFloor();
        var support = Hitbox.RoundOriginToFloor();
        control.Step(Engine.X1WeaponView, Resolve);
        Sync();
        if (carry && control.SupportsRider)
            CarryRider(PlayerOwner, support, Origin.RoundToFloor() - old);
        if (control.TrailRequested) Engine.SpawnIceParticle(this, -1);
        if (control.Sound is byte cue)
            Engine.PlayNativeSound(OriginalGame.X1, cue, "Shotgun Ice impact", GetType().FullName);
        for (int i = 0; i < control.FragmentsRequested; i++)
        {
            if (Charged) Engine.SpawnIceParticle(this, i);
            else if (!Engine.SpawnIce(PlayerOwner, Origin, InitialDirection, false, i + 1)) break;
        }
        if (control.Routine == 0) Kill();
    }

    private void Sync()
    {
        Origin = control.Origin;
        Velocity = control.Velocity;
        Visible = control.Visible;
        Damage = control.CanDamage ? BaseDamage : 0;
        CollisionData = control.SupportsRider ? CollisionData.SOLID : CollisionData.NONE;
        SetCurrentAnimationByName("Original", (Charged ? 8 : 0) + control.Image);
        PaletteName = BaseEngine.ShotgunIceSheet;
        Animating = false;
    }

    protected override Box GetHitbox() => control.Hitbox;
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        control.ContactTarget();
        Damage = 0;
    }

    public override void Reflect()
    {
        control.ContactTarget();
        Damage = 0;
        PlayReflectionSound();
    }
}
