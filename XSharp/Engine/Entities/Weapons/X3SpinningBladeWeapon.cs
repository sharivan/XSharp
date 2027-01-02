using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed partial class X3SpinningBladeWeapon : X3SpecialWeapon, INativeWeaponAttack, IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache() => Engine.PrecacheSpinningBladeArt();

    private long initializedFrame;
    private Vector launch;
    private int age;
    // The routine byte and the contact gate are independent. A lethal
    // response ($06) leaves the gate open, including in cleanup ($0A).
    private enum Response : byte { None, Reflected = 4, Lethal = 6, Survived = 8, Cleanup = 10 }
    [XSharp.Serialization.NamedSnapshotOnly] private Response response;
    internal override bool DelaysWeaponPassUntilAfterItems => Charged;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public bool Upper { get; set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => Charged ? (byte)0x13 : (byte)0x0A;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.SpinningBladeWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.SpinningBladeSheet;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initializedFrame = Engine.FrameCounter;
        age = 0;
        response = Response.None;
        DefaultDirection = Direction.LEFT;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        if (Charged)
        {
            BeginCharge();
            return;
        }
        (launch, Direction) = PlayerOwner.X3WeaponLaunch(Origin, InitialDirection);
        PublishWeaponRecord(0xB9BC, null);
        UpdateBlade();
        Engine.PlayNativeSound(OriginalGame.X3, 0x3F, "Spinning Blade", GetType().FullName);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Charged) SyncCharge();
        else UpdateBlade();
    }

    // $01:A109 integrates acceleration before clamping the stored vertical speed.
    // At update 13 and later the distance per frame is $D0, but speed reads $C0.
    internal static (Vector Offset, Vector Speed, int Image) Sample(int tick, bool right, bool upper)
    {
        int xSign = right ? 1 : -1, ySign = upper ? -1 : 1;
        int ramp = System.Math.Min(12, tick);
        int dx = tick * (1024 - 16 * (tick + 1));
        int dy = 8 * ramp * (ramp + 1) + (tick - ramp) * 208;
        Vector V(int x, int y) => new(FixedSingle.FromSubpixels(xSign * x), FixedSingle.FromSubpixels(ySign * y));
        return (V(dx, dy), V(1024 - 32 * tick, 16 * ramp), tick % 12 / 3 * 2 + (tick % 3 == 2 ? 1 : 0));
    }

    private void UpdateBlade()
    {
        var sample = Sample(age, Direction == Direction.RIGHT, Upper);
        Origin = launch + sample.Offset;
        Velocity = sample.Speed;
        // $01:A13F consumes the previous submission flag after integration.
        // The first missed draw still leaves one movement before cleanup.
        if (age != 0 && !Visible)
        {
            response = Response.Cleanup;
            return;
        }
        var camera = Engine.Camera;
        var relative = Origin.RoundToFloor() - camera.LeftTop.RoundToFloor();
        Visible = relative.X >= -32 && relative.Y >= -32 &&
            relative.X < camera.Width + 32 && relative.Y < camera.Height + 32;
        SetCurrentAnimationByName("Original", sample.Image);
        CurrentAnimation.Flipped = Upper;
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (initializedFrame == Engine.FrameCounter) return;
        if (response == Response.Cleanup)
        {
            // Only ordinary blades dispatch $01:A17C, once per slot.
            if (!Charged)
                Engine.PlayNativeSound(OriginalGame.X3, 0x39, "Spinning Blade return", GetType().FullName);
            Kill();
            return;
        }
        if (!Charged && response != Response.None)
        {
            // $01:A150 does not release the slot. A later actor can
            // replace the pending cleanup after a kill, without a draw.
            Visible = false;
            response = Response.Cleanup;
            return;
        }
        if (Charged)
        {
            StepCharge();
            return;
        }
        if (PlayerOwner is not { Alive: true, Dying: false })
        {
            Kill();
            return;
        }
        age++;
        UpdateBlade();
    }

    protected override FixedSingle GetBaseDamage() => IsLink ? 0 : X3BusterDamageData.Common(NativeWeaponIndex);
    protected override Box GetHitbox() => new((0, 0), (-13, -10), (13, 10));
    protected override Box GetCollisionBox() => GetHitbox();
    public override bool CanHit(Enemy enemy) => Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        // $04:CF3D runs before the actor commits its new HP here.
        if (!enemy.Invincible && damage >= enemy.Health)
            response = Response.Lethal;
        else
        {
            response = Response.Survived;
            Damage = 0;
        }
    }
    protected override void DoPhysics() { }
}
