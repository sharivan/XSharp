using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Projectile 1C, $03:E216. The launch samples position and facing only once.</summary>
internal sealed class TiranosProjectile : Enemy, INativeProjectileContact
{
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x1C;
    public override OriginalGame SoundGame => OriginalGame.X2;
    internal EntityReference<Tiranos> Source { get; private set; } = null!;
    private Direction facing;
    private int age;

    [Precache]
    internal static void Precache()
    {
    }

    internal void Initialize(Tiranos source)
    {
        Source = Engine.Entities.GetReferenceTo(source);
        Origin = source.Origin.RoundToFloor() + (0, 2);
        facing = source.Direction;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Tiranos.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Health = ContactDamage = 2;
        Direction = facing;
        Velocity = (3 * facing.GetHorizontalSignal(), 0);
        age = 0;
        SetCurrentAnimationByName("Original", 14);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        Origin += Velocity;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        int left = Engine.Camera.Left.Floor(), top = Engine.Camera.Top.Floor();
        // $39 counts 42 down through zero. On each subsequent negative
        // value $3A decrements from 16, with immediate removal at zero.
        if (++age >= 59 || X2ActorCulling.IsOutsideCamera(x, y, left, top))
        {
            Kill();
            return;
        }
        Visible = (age <= 42 || (Engine.FrameCounter & 1) != 0) &&
            X2ActorCulling.IsInsideDrawWindow(x, y, left, top);
    }

    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }

    protected override Box GetHitbox() => new(-4, -4, 8, 8);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
    }
}
