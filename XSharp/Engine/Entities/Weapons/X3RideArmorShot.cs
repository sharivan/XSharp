using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

public sealed class X3RideArmorShot : Weapon, INativeWeaponAttack
{
    private const string Sheet = nameof(X3RideArmorShot);
    private X3RideArmorShotControl flight = new();
    private long launched;
    private int launchIndex, facing;
    private bool outside;

    public RideArmorModels Model { get; private set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => (byte)(Model == RideArmorModels.Hawk ? 0x23 : 0x24);
    public override WeaponAttackIdentity AttackIdentity => new("ride_armor", Model == RideArmorModels.Hawk ? "hawk" : "frog");
    public override bool BlocksWeaponSwitch => false;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal new static void Precache()
    {
        if (Engine.GetSpriteSheetByName(Sheet) == null)
            Engine.CreateGeneratedSpriteSheet(Sheet, 17, 32, Pixel);
    }

    // Temporary poses until the native projectile assemblies are available.
    private static int Pixel(int pose, int x, int y)
    {
        const int white = unchecked((int)0xFFFFFFFF), cyan = unchecked((int)0xFF38CBEA),
            orange = unchecked((int)0xFFFF8734), steel = unchecked((int)0xFF516489);
        if (pose == 16)
        {
            int radius = x * x + 6 * y * y;
            return radius < 25 ? white : radius < 81 ? cyan : 0;
        }
        var (vx, vy) = X3RideArmorShotControl.Components(pose);
        int along = x * vx + y * vy;
        int across = System.Math.Abs(y * vx - x * vy);
        if (along < -3072) return along >= -5120 && across <= 640 ? orange : 0;
        if (along > 4096 || across > 1536 || along + across > 4096) return 0;
        return along > 2048 ? orange : across < 768 ? white : steel;
    }

    internal void Launch(ChimeraRideArmor armor, int index)
    {
        Shooter = armor;
        Model = armor.Model;
        facing = armor.Direction.GetHorizontalSignal();
        launchIndex = index;
        Origin = armor.Origin.RoundToFloor();
        Layer = armor.Layer;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
    }

    protected override FixedSingle GetBaseDamage() => X3BusterDamageData.Common(NativeWeaponIndex);
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-9, -5), (9, 5));
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        ReflectionSoundGame = OriginalGame.X3;
        launched = Engine.FrameCounter;
        Origin += flight.Launch(Model, launchIndex, facing);
        Velocity = flight.Velocity;
        Engine.PlayNativeSound(OriginalGame.X3, flight.Hawk ? (byte)0x51 : (byte)0x50, Model.ToString(), Sheet);
        Publish();
    }

    private void Publish()
    {
        SetCurrentAnimationByName("Original", flight.Hawk ? 16 : flight.Sector);
        Animating = false;
        var camera = Engine.Camera;
        outside = camera != null && (Origin.X < camera.Left - 32 || Origin.X >= camera.Right + 32 ||
            Origin.Y < camera.Top - 32 || Origin.Y >= camera.Bottom + 32);
    }

    private Vector? FindTarget()
    {
        int best = int.MaxValue;
        Vector? target = null;
        foreach (var entity in Engine.Entities)
        {
            if (entity is not Enemy { Alive: true, MarkedToRemove: false, AcceptShots: true } enemy ||
                enemy.Health <= 0 || enemy is IEnemyProjectile || enemy.Hitbox.Width <= 0 || enemy.Hitbox.Height <= 0)
                continue;
            int order = X3RideArmorShotControl.SlotOrder(enemy.CameraEventSlotAddress, enemy.Index);
            if (order >= best || enemy.ResolvePersistentWeaponDamage(this, Damage) == 0) continue;
            best = order;
            target = enemy.Origin;
        }
        return target;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == launched || MarkedToRemove) return;
        if (outside)
        {
            Kill();
            return;
        }
        if (!flight.Hawk)
        {
            int? surface = X3Water.Surface(Engine.CurrentStage, Engine.Camera?.Left.Floor() ?? 0,
                Engine.CurrentGame == OriginalGame.X3);
            bool wet = InDynamicWater(Origin) || surface.HasValue && Origin.Y >= surface.Value;
            flight.Step(wet, Origin, wet && flight.NeedsTarget ? FindTarget() : null);
            Velocity = flight.Velocity;
        }
        Origin += Velocity;
        Publish();
    }

    public override bool CanHit(Enemy enemy) => !outside && !MarkedToRemove && base.CanHit(enemy);

    protected override void OnStartTouch(Entity entity)
    {
        if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        Damage = 0;
        Kill();
    }

    public override void Reflect()
    {
        PlayReflectionSound();
        Damage = 0;
        Kill();
    }
}
