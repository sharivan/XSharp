using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Weapons;

public sealed class X3SaberWeapon : Weapon, INativeWeaponAttack
{
    [Graphics.Precache] internal new static void Precache() { }
    private X3SaberMeleeControl melee;
    private X3SaberBeamControl beam;
    private EntityReference<Enemy> attachedTarget;
    private FixedSingle attachedDamage;
    private long initializedFrame;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public bool Wave { get; set; }
    [field: XSharp.Serialization.NotSerializable]
    public Direction? InitialDirection { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Wave ? beam?.Attached == true ? (byte)5 : (byte)4 : (byte)2;
    public override string ImpactPart => Wave && beam?.Attached == true ? "attached" : "";
    public override WeaponAttackIdentity AttackIdentity=>new("z_saber",Wave?"beam":"melee");
    public override bool BlocksWeaponSwitch => Wave;
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => Wave ? beam?.Attached == true ? X3SaberData.AttachedDamage : X3SaberData.BeamDamage : X3SaberData.MeleeDamage;
    protected override void OnCreate()
    {
        base.OnCreate(); SpriteSheetName = BaseEngine.SaberWeaponSheet; SetAnimationNames("Original"); InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        var origin = Origin; base.OnSpawn();
        Direction = InitialDirection ?? PlayerOwner.Direction; DefaultDirection = Direction.RIGHT; PaletteName = BaseEngine.SaberWeaponSheet;
        ReflectionSoundGame = OriginalGame.X3;
        initializedFrame = Engine.FrameCounter; CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false; KillOnOffscreen = false;
        if (Wave) { beam = new(); beam.Initialize(origin, Direction == Direction.RIGHT); }
        else
        {
            melee = new(); melee.Initialize(PlayerOwner.Origin, Direction == Direction.RIGHT, PlayerOwner.SaberPresentationAir);
            Engine.PlayNativeSound(OriginalGame.X3, 0x46, "Z-Saber slash", GetType().FullName, channelIndex: 1);
        }
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Entity reapplies creation parameters here, including the sword's
        // unshifted origin. Restore the controller's first-frame beam offset.
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink(); if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        if (Wave)
        {
            Enemy target = attachedTarget;
            beam.Step(Origin.X >= Engine.Camera.Left - 32 && Origin.X < Engine.Camera.Right + 32 && Origin.Y >= Engine.Camera.Top - 16 && Origin.Y < Engine.Camera.Bottom + 16,
                target?.Origin ?? default, target?.Alive == true && !target.MarkedToRemove && target.Health > 0);
            if (beam.DamagePulse && target != null) HurtAfterAcceptedContact(target, attachedDamage);
            Direction = beam.FacingRight ? Direction.RIGHT : Direction.LEFT;
        }
        else
        {
            melee.Step(PlayerOwner.Origin, PlayerOwner.SaberPresentationAir, PlayerOwner.HasX3ArmUpgrade,
                PlayerOwner.Alive && PlayerOwner.Health > 0 && PlayerOwner.SaberSlashing, PlayerOwner.Direction == Direction.RIGHT);
            Direction = melee.FacingRight ? Direction.RIGHT : Direction.LEFT;
            if (melee.EmitBeam) Engine.SpawnSaberWeapon(PlayerOwner, true, Origin, Direction);
        }
        Sync(); if (Wave ? !beam.Alive : !melee.Alive) Kill();
    }
    private void Sync()
    {
        Origin = Wave ? beam.Origin : melee.Origin; Animating = false;
        Damage = (Wave ? beam.CanDamage : melee.CanDamage) ? BaseDamage : 0;
        Visible = Wave ? beam.Visible : melee.Alive;
        UpsideDown = Wave && beam.UpsideDown;
        SetCurrentAnimationByName("Original", Wave ? beam.Image : melee.Image);
    }
    protected override Box GetHitbox()
    {
        var oriented = Wave ? beam?.Hitbox ?? Box.EMPTY_BOX : melee?.Hitbox ?? Box.EMPTY_BOX;
        // Controllers already resolve native facing. Entity.Hitbox applies its
        // own facing transform, so return the canonical local rectangle here.
        return Direction == DefaultDirection ? oriented : oriented.Mirror(Vector.NULL_VECTOR);
    }
    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (!Wave || beam.Attached || damage <= 0 || victim is not Enemy enemy) return;
        if (enemy.Health <= 0) return; // Lethal receiver06 resumes flight.
        attachedTarget = Engine.Entities.GetReferenceTo(enemy); beam.Hit(false);
        attachedDamage = enemy.ResolvePersistentWeaponDamage(this, X3SaberData.AttachedDamage);
        Engine.SpawnSaberImpact(Origin, Direction); Sync();
    }
    public override void Reflect()
    {
        PlayReflectionSound(); if (Wave) { Engine.SpawnSaberImpact(Origin, Direction); Kill(); }
    }
    protected override void DoPhysics() { }
    protected override void OnDeath() { PlayerOwner?.NotifyShotEnded(false); base.OnDeath(); }
}
