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
public sealed class X1ChameleonStingWeapon : Weapon, INativeWeaponAttack
{
    [Precache] internal new static void Precache() => Engine.PrecacheChameleonStingArt();

    private X1ChameleonStingControl control = new();
    private long initializedFrame;
    public SnesObjectSlot NativeSlot { get; set; }
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public int FragmentNumber { get; set; }
    public bool Charged { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => Charged ? (byte)17 : (byte)8;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.ChameleonStingWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;
    protected override FixedSingle GetBaseDamage() => X1EnemyDamageData.Common[NativeWeaponIndex];

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.ChameleonStingSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
        ReflectionSoundGame = OriginalGame.X1;
        control.Begin(Charged, FragmentNumber);
        if (Charged) PlayerOwner.StingCloak = this;
        else Origin = NativeSlot.ApplyFractions(Origin.RoundToFloor());
        Velocity = X1ChameleonStingControl.Travel(FragmentNumber, Direction == Direction.RIGHT);
        Sync();
    }

    internal bool Hidden => control.Hidden;
    internal string CloakPalette => BaseEngine.ChameleonStingSheet + control.Palette;
    public int ProtectionRemaining => control.Remaining;
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    protected override void OnThink()
    {
        base.OnThink();
        if (PlayerOwner is not { Alive: true, Dying: false } owner) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        if (control.Step())
        {
            Engine.PlayNativeSound(OriginalGame.X1, X1ChameleonStingData.SplitSound, "Chameleon Sting split", "Player");
            for (int ray = 3; ray > 0; ray--)
            {
                var origin = Origin.RoundToFloor() + X1ChameleonStingControl.Offset(ray, Direction == Direction.RIGHT);
                if (!Engine.SpawnSting(owner, origin, Direction, false, ray)) break;
            }
        }
        if (Charged) Origin = owner.Origin;
        else Origin += Velocity;
        if (control.Finished || !Charged && !Engine.X1WeaponView.Contains(Origin)) { Kill(); return; }
        Sync();
    }

    private void Sync()
    {
        Visible = !Charged;
        Damage = control.CanHit ? BaseDamage : 0;
        if (Charged) return;
        SetCurrentAnimationByName("Original", control.Image);
        PaletteName = BaseEngine.ChameleonStingSheet;
        Animating = false;
    }

    protected override Box GetHitbox() => Charged ? Box.EMPTY_BOX : control.ContactBox;
    protected override void DoPhysics() { }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        Damage = 0;
        Kill();
    }

    public override void Reflect()
    {
        if (Charged) return;
        PlayReflectionSound();
        Damage = 0;
        Kill();
    }

    protected override void OnDeath()
    {
        if (Charged && PlayerOwner is { } player && ReferenceEquals(player.StingCloak, this))
            player.StingCloak = null;
        base.OnDeath();
    }
}
