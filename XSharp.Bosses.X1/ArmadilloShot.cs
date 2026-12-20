using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class ArmadilloShot : Enemy
{
    private NativeSpriteAnimation animation = new();
    private Vector launch;
    private Direction facing;
    private bool radial;

    public override int ControllerPriority => -1;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;
    private static SnesObjectPoolController Pool => SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
    internal static int Available => Pool.Pool.FreeCount;

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<ArmadilloFragment>();

    internal static void Fire(Armadillo owner, in ArmoredArmadilloResult step)
    {
        var pool = Pool;
        for (int i = 0; i < step.ShotCount; i++)
        {
            if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<ArmadilloShot>(out var reference)) return;
            var shot = reference.Target;
            if (!pool.TryReserveUntilDeath(shot, out var slot))
                throw new InvalidOperationException("Lost Armadillo projectile slot.");
            var data = step.Shot(i);
            shot.Origin = slot.ApplyFractions(Armadillo.Offset(data.X, data.Y));
            shot.radial = data.Radial;
            shot.facing = owner.Direction;
            shot.launch = Armadillo.Offset(data.VelocityX, -data.VelocityY);
            shot.Spawn();
            if (!data.Radial)
                ArmadilloFragment.Emit(owner.Origin, Vector.NULL_VECTOR, 1, owner.Direction);
        }
    }

    internal static void Clear()
    {
        foreach (var shot in Engine.Entities.OfType<ArmadilloShot>().ToArray())
            if (!shot.MarkedToRemove) shot.Kill();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = ArmadilloAtlas.Sheet;
        SetAnimationNames("Ball");
        InitialAnimationName = "Ball";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = facing;
        Velocity = launch;
        PaletteName = Engine.CurrentStage == 11 ? ArmadilloAtlas.Rematch : ArmadilloAtlas.Ball;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = radial ? 6 : 4;
        InitializeHealth(1);
        animation.Set(ArmadilloAtlas.BallScripts, radial ? 3 : 2, ArmadilloAtlas.Read);
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-6, -4), (6, 4));
    protected override Box GetCollisionBox() => GetHitbox();

    protected override void OnThink()
    {
        base.OnThink();
        var data = new ArmoredArmadilloShot(Origin.X.RawValue >> 8, Origin.Y.RawValue >> 8,
            Velocity.X.RawValue >> 8, -(Velocity.Y.RawValue >> 8), radial);
        var camera = Engine.Camera.LeftTop;
        var next = data.Advance(camera.X.Floor(), camera.Y.Floor(), false);
        PlaceWithoutCollision(Origin + Velocity);
        var target = Engine.Player.MountedVehicle ?? Engine.Player;
        if (!Engine.Player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox))
        {
            Hurt(target, ContactDamage);
            Kill();
            return;
        }
        if (next == null)
        {
            Kill();
            return;
        }
        animation.Advance(0xAF0000, ArmadilloAtlas.Read);
        Visible = true;
        SetCurrentAnimationByName("Ball", animation.Frame);
        Animating = false;
    }
}

// $83:BB38 and $83:BACA use effect 2B. The stationary muzzle flash is effect 10/0F.
public sealed class ArmadilloFragment : Sprite, IX1GravityPoolEffect
{
    private NativeSpriteAnimation animation = new();
    private Vector launch;
    private Direction facing;
    private int selector;
    public int NativeSlot { get; private set; }
    public byte StoredGravity => selector == 1 ? Engine.RetainedX1EffectGravity(this) : (byte)0x40;
    public override int ControllerPriority => 1;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void BreakRock(Vector origin)
    {
        ReadOnlySpan<int> dx = [304,590,483,617,543,339,470,602,215,270,396,354,199,308,326,293];
        ReadOnlySpan<int> dy = [710,654,462,580,1142,926,1024,627,886,862,494,532,751,467,609,788];
        int start = Engine.RNG.NextValue() & 15;
        for (int i = 3; i >= 0; i--)
        {
            if (!Emit(origin, Vector.NULL_VECTOR, 4 + (start + i) % 3, Direction.LEFT, out var effect)) return;
            int vx = dx[Engine.RNG.NextValue() & 15];
            int vy = dy[Engine.RNG.NextValue() & 15];
            effect.launch = Armadillo.Offset((i & 1) == 0 ? vx : -vx, -vy);
        }
        Engine.EmitX1SmallEffect(0x22, origin, 0, 0);
    }

    internal static void Shed(Armadillo owner)
    {
        ReadOnlySpan<int> x = [-12, -12, -5, 17, 7];
        ReadOnlySpan<int> y = [5, 5, -6, 8, -6];
        ReadOnlySpan<int> vx = [-848, -488, -252, 840, 291];
        ReadOnlySpan<int> vy = [768, 800, 1074, 599, 1334];
        ReadOnlySpan<int> poses = [18, 20, 19, 17, 16];
        for (int i = 4; i >= 0; i--)
            if (!Emit(owner.Origin + (owner.Direction == Direction.RIGHT ? -x[i] : x[i], y[i]),
                Armadillo.Offset(vx[i], -vy[i]), poses[i], owner.Direction)) break;
    }

    internal static bool Emit(Vector origin, Vector velocity, int pose, Direction dir) =>
        Emit(origin, velocity, pose, dir, out _);

    private static bool Emit(Vector origin, Vector velocity, int pose, Direction dir, out ArmadilloFragment effect)
    {
        effect = null;
        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<ArmadilloFragment>(out var handle)) return false;
        effect = handle.Target;
        effect.NativeSlot = slot;
        effect.selector = pose;
        effect.facing = dir;
        effect.Origin = origin.RoundToFloor();
        Engine.RetainX1SmallEffectPosition(effect, slot);
        effect.launch = velocity;
        effect.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = ArmadilloAtlas.Sheet;
        SetAnimationNames("Body", "Ball");
        InitialAnimationName = "Ball";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = facing;
        Velocity = launch;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        PaletteName = selector >= 16 ? ArmadilloAtlas.Sheet : Engine.CurrentStage == 11 ? ArmadilloAtlas.Rematch : ArmadilloAtlas.Ball;
        animation.Set(selector >= 16 ? ArmadilloAtlas.Scripts : ArmadilloAtlas.BallScripts, selector, ArmadilloAtlas.Read);
        Animating = false;
        Present();
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (selector == 1)
        {
            if ((animation.Flags & 128) != 0) { Kill(); return; }
        }
        else
        {
            if (!new Box(Engine.Camera.LeftTop, (-32, -16), (288, 240)).Contains(Origin)) { Kill(); return; }
            Velocity += Armadillo.Offset(0, 64);
            PlaceWithoutCollision(Origin + Velocity);
            Visible = ((FrameCounter + NativeSlot) & 1) == 0;
        }
        animation.Advance(0xAF0000, ArmadilloAtlas.Read);
        Present();
    }

    private void Present()
    {
        SetCurrentAnimationByName(selector >= 16 ? "Body" : "Ball", animation.Frame);
        Animating = false;
    }
}
