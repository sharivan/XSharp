using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Weapons;

public sealed class X3SaberWeapon : X3SpecialWeapon, INativeWeaponAttack
{
    [Graphics.Precache] internal new static void Precache() { }
    private X3SaberMeleeControl melee;
    private X3SaberBeamControl beam;
    private EntityReference<Enemy> attachedTarget;
    private FixedSingle attachedDamage;
    private long initializedFrame;
    private bool retiring;
    private bool? beamInArea;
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

    // $01:8CC2 queues group $50 ahead of the player at the same pivot.
    // Keep a released Zero blade on that list even during a pilot change.
    private bool ZeroBlade => !Wave && SpriteSheetName == Player.X3ZeroBladeSheet;
    public override byte? OriginalObjectPalette => ZeroBlade ? (byte)3 : base.OriginalObjectPalette;
    public override byte? OriginalObjectPriority => ZeroBlade ? (byte)2 : base.OriginalObjectPriority;
    protected override byte? OriginalObjectQueue => ZeroBlade ? (byte)0 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => ZeroBlade && HasWeaponSlot
        ? X3SubmissionOrder(NativeSlot.Address) : base.ObjectSubmissionIndex;

    protected override FixedSingle GetBaseDamage() => Wave ? beam?.Attached == true ? X3SaberData.AttachedDamage : X3SaberData.BeamDamage : X3SaberData.MeleeDamage;
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Engine.Player?.PlayingX3Zero == true ? Player.X3ZeroBladeSheet : BaseEngine.SaberWeaponSheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        var origin = Origin; base.OnSpawn();
        Direction = InitialDirection ?? PlayerOwner.Direction; DefaultDirection = Direction.RIGHT; PaletteName = SpriteSheetName;
        ReflectionSoundGame = OriginalGame.X3;
        initializedFrame = Engine.FrameCounter; CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false; KillOnOffscreen = false;
        retiring = false;
        attachedTarget = null;
        attachedDamage = 0;
        if (Wave) { beam = new(); beam.Initialize(origin, Direction == Direction.RIGHT, NativeSlot); }
        else
        {
            melee = new(); melee.Initialize(PlayerOwner.Origin, Direction == Direction.RIGHT, PlayerOwner.SaberPresentationAir, NativeSlot, PlayerOwner.PlayingX3Zero);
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
        if (retiring) { Visible = false; Kill(); return; }
        if (Wave)
        {
            Enemy target = attachedTarget;
            // $01:8EC3 checks +00, +27 and +0E, independently of acquisition
            // eligibility, the render blink and the wave's own previous position.
            beam.Step(beamInArea ?? X3WeaponArea.Contains(Origin, Engine.Camera),
                target?.Origin ?? default, target?.Alive == true && !target.MarkedToRemove &&
                target.Health > 0 && target.SaberSubmitted);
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
        Sync();
        if (Wave ? !beam.Alive : !melee.Alive) Retire(Wave && beam.Visible);
    }
    private void Retire(bool finalSubmission = false)
    {
        // $01:8DB4 / $01:8F98 release the record on the next dispatch.
        if (!HasWeaponSlot && !finalSubmission) { Kill(); return; }
        retiring = true;
        Visible = finalSubmission;
        Damage = 0;
    }
    private void Sync()
    {
        Origin = Wave ? beam.Origin : melee.Origin; Animating = false;
        Damage = (Wave ? beam.CanDamage : melee.CanDamage) ? BaseDamage : 0;
        Visible = Wave ? beam.Visible : melee.Alive;
        if (Wave)
        {
            // $02:D636 produces +0E for the next update of $01:8E9B.
            if (!beam.Attached) beamInArea = X3WeaponArea.Contains(Origin, Engine.Camera);
            PublishWeaponRecord(X3SaberBeamControl.HitboxAddress, 0);
        }
        else PublishWeaponRecord(melee.HitboxAddress, melee.BeamAttempts);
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
        attachedTarget = Engine.Entities.GetReferenceTo(enemy);
        enemy.TrackSaberSubmission();
        beam.Hit(false);
        attachedDamage = enemy.ResolvePersistentWeaponDamage(this, X3SaberData.AttachedDamage);
        Engine.SpawnSaberImpact(Origin, Direction); Sync();
    }
    public override void Reflect()
    {
        PlayReflectionSound(); if (Wave) { Engine.SpawnSaberImpact(Origin, Direction); Retire(); }
    }
    protected override void DoPhysics() { }
    protected override void OnDeath() { PlayerOwner?.NotifyShotEnded(false); base.OnDeath(); }
}
