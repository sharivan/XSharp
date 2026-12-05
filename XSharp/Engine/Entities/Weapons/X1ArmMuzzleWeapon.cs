using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X1 weapon1D. Its player-following flash has a changing contact box
/// and can damage on consecutive updates; it is independent of the three waves.</summary>
public sealed class X1ArmMuzzleWeapon : Weapon, INativeWeaponAttack
{
    [Precache]
    internal new static void Precache()
    {
        var sheet = Engine.CreateSpriteSheet("X1 Native Arm Muzzle", true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromAsset("Sprites.X.X1ArmMuzzle.png");
        var sequence = sheet.AddFrameSquence("Muzzle");
        for (int image = 0; image < 6; image++)
            sequence.AddFrame(new Box(image * 128 + 63, 63, image * 128, 0, 128, 128), Box.EMPTY_BOX);
        sheet.ReleaseCurrentTexture();
    }
    private X1ArmMuzzleControl control = new();
    private long initializedFrame;
    private long lastContactFrame = long.MinValue;
    public Player PlayerOwner
    {
        get => (Player) Shooter; set => Shooter = value;
    }
    public OriginalGame WeaponGame => OriginalGame.X1;
    public byte NativeWeaponIndex => 29;
    public override bool InitializeInCurrentUpdate => true;
    public X1ArmMuzzleControl.State OriginalState => control.Snapshot;
    public override WeaponAttackIdentity AttackIdentity => new("buster", "super_charged");
    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "X1 Native Arm Muzzle";
        PaletteName = null;
        SetAnimationNames("Muzzle");
    }
    protected override void OnSpawn()
    {
        initializedFrame = Engine.FrameCounter;
        lastContactFrame = long.MinValue;
        base.OnSpawn();
        Direction = PlayerOwner.NativeArmShotDirection;
        DefaultDirection = Direction.RIGHT;
        ReflectionSoundGame = OriginalGame.X1;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        control.Initialize(PlayerOwner.Origin, Direction == Direction.RIGHT);
        control.Step(PlayerOwner.Origin);
        Sync();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter != initializedFrame)
            control.Step(PlayerOwner.Origin);
        Sync();
        if (!control.Alive)
        {
            Kill();
            return;
        }
        // On the allocation update Player motion may still be pending in a
        // general host. Complete that first contact in the post-think pass.
        if (Engine.FrameCounter != initializedFrame)
            ContactEnemies();
    }
    private void ContactEnemies()
    {
        if (!control.Alive || lastContactFrame == Engine.FrameCounter)
            return;
        lastContactFrame = Engine.FrameCounter;
        // Native receivers query weapon1D every update. StartTouch alone would
        // lose its repeated hits while the same enemy stays inside the flash.
        foreach (var enemy in Engine.Entities.OfType<Enemy>().Where(e => e.Alive && !e.MarkedToRemove).ToArray())
            if (CanHit(enemy))
                Hit(enemy);
    }
    private void Sync()
    {
        Origin = control.Origin;
        Velocity = Vector.NULL_VECTOR;
        Damage = control.Alive ? 1 : 0;
        Animating = false;
        Visible = control.Alive;
    }
    protected override void OnPostThink()
    {
        // The general host may complete Player physics in the post-think pass.
        // Follow that resolved position without advancing the animation twice.
        control.Follow(PlayerOwner.Origin);
        Sync();
        if (Engine.FrameCounter == initializedFrame)
            ContactEnemies();
        base.OnPostThink();
    }
    protected override Box GetHitbox()
    {
        return Direction == Direction.LEFT ? control.Hitbox.Mirror(Vector.NULL_VECTOR) : control.Hitbox;
    }

    public override bool CanHit(Enemy enemy)
    {
        return Damage > 0 && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    }

    protected override void OnStartTouch(Entity entity)
    {
    } // The explicit native contact pass owns damage.
    protected override void DoPhysics()
    {
    }
    public override void Reflect()
    {
        PlayReflectionSound();
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (control.Alive && control.Image is >= 1 and <= 6)
            animation.Render(target, Engine.GetSpriteSheetByName("X1 Native Arm Muzzle").GetFrame(control.Image - 1));
    }
}
