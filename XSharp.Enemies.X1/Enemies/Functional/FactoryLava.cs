using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// $87:C994. Script zero keeps running during the delay, except on
// the dispatch that expires it. Only the waiting phase tests bit 7.
public sealed class FactoryLava : Enemy
{
    internal const string Sheet = "X1 factory lava";
    private int age, cooldown, preparation;

    public override OriginalGame SoundGame => OriginalGame.X1;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;

    internal static Sprite Create(BaseEngine engine, ushort parameter, Vector origin)
    {
        var emitter = engine.Entities.Create<FactoryLava>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        emitter.Place();
        return emitter;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectGroup(typeof(FactoryLava).Assembly, Sheet, "X1FactoryLava.0D.bin");
        Engine.PrecacheEntityAssets<FactoryLavaDrop>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(1);
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        age = -1;
        cooldown = preparation = 0;
        Pose(2);
    }

    private void Pose(int image)
    {
        SetCurrentAnimationByName("Original", image);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (preparation > 0)
        {
            if (--preparation > 0)
                Pose(preparation > 12 ? 5 : preparation > 2 ? 6 : 7);
            else
            {
                FactoryLavaDrop.Emit(Origin);
                cooldown = (Engine.RNG.NextValue() & 3) switch { 1 => 60, 2 => 40, _ => 80 };
                age = 0;
                Pose(2);
            }
        }
        else if (cooldown == 0 && age >= 36)
        {
            preparation = 21;
            Pose(5);
        }
        else if (cooldown == 0 || --cooldown != 0)
        {
            age = (age + 1) % 38;
            Pose(age switch { 24 or 25 or 32 or 33 => 3, 28 or 29 or 36 or 37 => 4, _ => 2 });
        }
    }

    protected override Box GetHitbox() => new(-6, -18, 12, 10);
    protected override void DoPhysics() { }
}

// $87:8591. The hostile bank runs before the parent. A new record
// becomes visible on its first dispatch, one update before motion.
public sealed class FactoryLavaDrop : Enemy, IX1HostileProjectile
{
    private int impact;
    private FixedSingle speed;
    private long birth;
    private bool initialized;

    public bool FinishMotionBeforeEnemies => true;
    public override bool OwnsPlayerCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    protected override byte? OriginalObjectQueue => 6;
    public override byte? OriginalObjectPalette => 5;
    public override byte? OriginalObjectPriority => 2;

    internal static void Emit(Vector center)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<FactoryLavaDrop>(out var reference)) return;
        var drop = reference.Target;
        if (!pool.TryAdmitX1Actor(drop, center))
            throw new InvalidOperationException("Lost factory drop slot.");
        drop.birth = Engine.FrameCounter;
        drop.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = FactoryLava.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(2);
        ContactDamage = 2;
        HitResponse = HitResponse.IGNORE;
        KillOnOffscreen = CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        initialized = Visible = Animating = false;
        speed = 0;
        impact = -1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter == birth) return;
        if (!initialized)
            initialized = Visible = true;
        else if (impact >= 0)
        {
            if (++impact == 35)
            {
                Kill();
                return;
            }
            if (impact == 14)
                Engine.PlayNativeSound(OriginalGame.X1, 0x56, "Lava splash", GetType().FullName);
        }
        else if ((Engine.World.ForegroundLayout.GetMapFrom(Origin.RoundToFloor() + (0, 8) + Consts.WORLD_OFFSET)?.CollisionData ?? 0) != 0)
        {
            impact = 0;
            ContactDamage = 0;
        }
        else
        {
            speed += FixedSingle.FromSubpixels(64);
            Origin += (0, speed);
        }

        SetCurrentAnimationByName("Original", impact switch
        {
            < 0 => 0, < 7 => 9, < 13 => 10, < 18 => 11, < 22 => 12, < 28 => 13, < 34 => 14, _ => 15
        });
        Animating = false;
        if (impact < 0 && Engine.Player is { Alive: true, NoClip: false } player &&
            Hitbox.RoundOriginToFloor().IsOverlaping(player.Hitbox.RoundOriginToFloor()))
        {
            var before = player.Health;
            Hurt(player, ContactDamage);
            if (player.Health != before)
            {
                Kill();
                return;
            }
        }
        if (unchecked((ushort)(Origin.X.Floor() - Engine.Camera.Left.Floor() + 32)) >= 320 ||
            unchecked((ushort)(Origin.Y.Floor() - Engine.Camera.Top.Floor() + 16)) >= 256)
            Kill();
    }

    protected override Box GetHitbox() => new(-5, -5, 10, 10);
    protected override void DoPhysics() { }
}
