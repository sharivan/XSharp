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
public sealed class X1ChameleonStingWeapon : Weapon, INativeWeaponAttack, IPlayerPaletteEffect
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
    // $80:D3F3 visits slots once in ascending order. A lower free slot has
    // already been skipped when the parent allocates a ray at $83:92A9.
    [field: XSharp.Serialization.NamedSnapshotOnly] internal ushort ParentSlotAddress { get; set; }
    public override bool InitializeInCurrentUpdate => ParentSlotAddress <= NativeSlot.Address;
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
        Velocity = Vector.NULL_VECTOR;
        Sync();
    }

    internal bool Hidden => control.Hidden;
    internal string CloakPalette => control.Palette < 0 ? "X1 Chameleon Sting Player" :
        BaseEngine.ChameleonStingSheet + control.Palette;
    // $83:9C40 issues the last $01A0 color request at zero remaining.
    // Keep its visual for this update without extending damage immunity.
    string IPlayerPaletteEffect.GetPlayerPaletteName(Player player) =>
        Charged && control.Finished && ReferenceEquals(PlayerOwner, player) ? CloakPalette : null;

    public int ProtectionRemaining => control.Remaining;
    protected override void OnPostSpawn() { base.OnPostSpawn(); Sync(); }

    protected override void OnThink()
    {
        base.OnThink();
        if (control.Finished || PlayerOwner is not { Alive: true, Dying: false } owner) { Kill(); return; }
        if (initializedFrame == Engine.FrameCounter) return;
        bool starting = !Charged && !control.DrawRequested;
        if (control.Step())
        {
            Engine.PlayNativeSound(OriginalGame.X1, X1ChameleonStingData.SplitSound, "Chameleon Sting split", "Player");
            for (int ray = 3; ray > 0; ray--)
            {
                var origin = Origin.RoundToFloor() + X1ChameleonStingControl.Offset(ray, Direction == Direction.RIGHT);
                if (!Engine.SpawnSting(owner, origin, Direction, false, ray, NativeSlot.Address)) break;
            }
        }
        if (Charged) Origin = owner.Origin;
        // $83:9261 installs velocity and the image, then returns. $83:9291
        // takes the first movement step one visit later.
        else if (starting) Velocity = X1ChameleonStingControl.Travel(FragmentNumber, Direction == Direction.RIGHT);
        else Origin += Velocity;
        if (!Charged && !Engine.X1WeaponView.Contains(Origin)) { Kill(); return; }
        Sync();
    }

    private void Sync()
    {
        Visible = control.DrawRequested;
        Damage = control.CanHit ? BaseDamage : 0;
        if (Charged) return;
        SetCurrentAnimationByName("Original", control.Image);
        PaletteName = BaseEngine.ChameleonStingSheet;
        Animating = false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Charged) return;
        var origin = animation.DrawOrigin;
        var point = Engine.WorldVectorToScreen(origin, false);
        int width = Engine.Camera.Width.Floor(), height = Engine.Camera.Height.Floor();
        bool previousFlip = animation.Flipped;
        try
        {
            foreach (var part in X1ChameleonStingPresentation.Frame(control.Image, Direction == Direction.RIGHT))
            {
                if (!Engine.Editing && !X1SpritePieces.Submitted((int)point.X + part.X, (int)point.Y + part.Y, width, height))
                    continue;
                var center = origin + (part.X + part.Size / 2, part.Y + part.Size / 2);
                animation.Flipped = part.Flip;
                animation.Render(target, SpriteSheet.GetFrame(part.Crop), center, part.Mirror ? Direction.RIGHT : Direction.LEFT);
            }
        }
        finally { animation.Flipped = previousFlip; }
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
