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
public sealed class X1RollingShieldWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheRollingShieldArt();

    private X1RollingShieldControl control = new();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public bool Charged { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => Charged ? (byte)18 : (byte)9;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.RollingShieldWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => X1EnemyDamageData.Common[NativeWeaponIndex];

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.RollingShieldSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        CheckCollisionWithWorld = !Charged;
        ReflectionSoundGame = OriginalGame.X1;
        if (!Charged) Origin = NativeSlot.ApplyFractions(Origin);
        control.Begin(Charged, Direction == Direction.RIGHT);
        Sync();
    }

    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false } player) { Kill(); return; }
        if (Engine.FrameCounter == initializedFrame) return;
        if (Charged)
        {
            Origin = player.Origin;
            if (player.IsCaptured || player.MountedVehicle != null || player.NoClip) control.End();
            control.Step(false, false);
            if (control.Active && (Engine.FrameCounter & 15) == 0)
                Engine.PlayNativeSound(OriginalGame.X1, X1RollingShieldData.PulseSound, "Rolling Shield", "Player");
        }
        else
        {
            var collider = WorldCollider;
            bool wall = control.Velocity.X < 0 ? collider.BlockedLeft : collider.BlockedRight;
            bool moving = control.Active;
            control.Step(wall, collider.Landed);
            if (moving && !control.Finished)
            {
                Velocity = control.Velocity;
                Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
                Origin += Move(collider, Velocity, true, true);
            }
            if (!Engine.X1WeaponView.Contains(Origin)) control.End();
        }
        if (control.Finished) { Kill(); return; }
        Sync();
    }

    private void Sync()
    {
        Damage = control.Active ? BaseDamage : 0;
        Visible = !Charged || !control.Active || (Engine.FrameCounter & 1) == 0;
        SetCurrentAnimationByName("Original", control.Image);
        string name = BaseEngine.RollingShieldPalettes[control.PaletteIndex];
        if (PaletteName != name)
            PaletteName = Engine.GetPaletteByName(name) != null ? name : BaseEngine.RollingShieldSheet;
        Animating = false;
    }

    protected override Box GetHitbox()
    {
        int radius = Charged ? 24 : 17;
        return new(Vector.NULL_VECTOR, (-radius, -radius), (radius, radius));
    }

    protected override Box GetCollisionBox() => new(Vector.NULL_VECTOR, (-4, -13), (4, 13));
    protected override void DoPhysics() { }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        if (Charged && !enemy.Invincible && damage >= enemy.Health) return;
        control.End();
        Damage = 0;
    }

    public override void Reflect()
    {
        control.End();
        Damage = 0;
        PlayReflectionSound();
    }
}
