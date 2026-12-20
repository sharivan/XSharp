using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class EagleShot : Enemy
{
    public enum Kind { Tornado, Egg, Hatchling }
    internal Kind TypeOfShot { get; private set; }
    internal int Age { get; private set; }
    internal byte Pose => animation.Frame;
    private int sign, timer;
    private byte angle;
    private NativeSpriteAnimation animation;
    public override int ControllerPriority => TypeOfShot == Kind.Tornado ? -1 : 0;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X1;

    [Precache]
    internal static void Precache() { }

    internal static void Emit(StormEagleEmission request, Vector origin, bool right) =>
        SpawnChild(request == StormEagleEmission.Tornado ? Kind.Tornado : Kind.Egg, origin, right, 0);

    private static bool SpawnChild(Kind kind, Vector origin, bool right, int variant)
    {
        var pool = kind == Kind.Tornado
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<EagleShot>(out var reference)) return false;
        var shot = reference.Target;
        if (!pool.TryReserveUntilDeath(shot, out var slot))
            throw new InvalidOperationException("Lost Storm Eagle child slot.");
        shot.TypeOfShot = kind;
        shot.sign = right ? 1 : -1;
        shot.angle = (byte)(variant * 8 + 4);
        shot.Origin = slot.ApplyFractions(origin);
        shot.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = EagleAtlas.Sheet;
        SetAnimationNames("Body", "Dive");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        HitResponse = TypeOfShot == Kind.Hatchling ? HitResponse.ACCEPT : HitResponse.IGNORE;
        ContactDamage = TypeOfShot == Kind.Hatchling ? 1 : 0;
        InitializeHealth(1);
        animation = new();
        Age = timer = 0;
        Direction = sign > 0 ? Direction.RIGHT : Direction.LEFT;
        switch (TypeOfShot)
        {
            case Kind.Tornado:
                animation.Set(EagleAtlas.DiveScripts, 0, EagleAtlas.Read);
                Velocity = (4 * sign, 0);
                Eagle.PlayCue(0x5A);
                break;
            case Kind.Egg:
                animation.Set(EagleAtlas.Scripts, 7, EagleAtlas.Read);
                Velocity = (2 * sign, 0);
                break;
            case Kind.Hatchling:
                animation.Set(EagleAtlas.Scripts, 9, EagleAtlas.Read);
                Aim(angle);
                break;
        }
        ShowFrame();
    }

    private void Aim(byte direction)
    {
        Velocity = (FixedSingle.FromSubpixels(X1JammingerData.Horizontal(direction)),
            FixedSingle.FromSubpixels(-X1JammingerData.Upward(direction)));
        Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => TypeOfShot switch
    {
        Kind.Egg => new(Vector.NULL_VECTOR, (-5, -8), (5, 8)),
        Kind.Hatchling => new(Vector.NULL_VECTOR, (-8, -6), (8, 6)),
        _ => TornadoBox(animation?.Flags ?? 0)
    };
    protected override Box GetCollisionBox() => GetHitbox();

    // $86:C3A7. Direction mirrors this left-facing box through the sprite origin.
    private static Box TornadoBox(int flags)
    {
        var (x, radius) = (flags & 31) switch
        {
            0 => (-7, 20), 4 => (-21, 33), 8 => (-32, 46), 12 => (-48, 63), _ => (-56, 72)
        };
        return new(Vector.NULL_VECTOR, (x - radius, -15), (x + radius, 15));
    }

    private void ShowFrame()
    {
        SetCurrentAnimationByName(TypeOfShot == Kind.Tornado ? "Dive" : "Body", Pose);
        Animating = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        Age++;
        var player = Engine.Player;
        if (player is not { Alive: true } || Engine.Boss is not Eagle { Exploding: false })
        {
            Kill();
            return;
        }
        var target = player.MountedVehicle ?? player;
        if (TypeOfShot == Kind.Egg)
        {
            Velocity += (0, FixedSingle.FromSubpixels(64));
            var terrain = X1EnemyTerrain.Resolve(Origin + Velocity, (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                (short)-(Velocity.Y.RawValue >> 8), 64, 0, sign > 0, new(0, 0, 5, 8, 5), Eagle.Sample);
            PlaceWithoutCollision(terrain.Origin);
            if ((terrain.Contact & 4) != 0)
            {
                for (int i = 3; i >= 0; i--)
                    if (!SpawnChild(Kind.Hatchling, Origin.RoundToFloor(), false, i)) break;
                Kill();
                return;
            }
        }
        else
        {
            animation.Advance(0xAF0000, EagleAtlas.Read);
            ShowFrame();
            if (TypeOfShot == Kind.Tornado)
            {
                if (timer != 0) PlaceWithoutCollision(Origin + Velocity);
                else if (animation.Flags == 0x10) timer = 0x55;
                if (!player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox)) player.Origin += (4 * sign, 0);
                if (timer > 0 && --timer == 0)
                {
                    Kill();
                    return;
                }
            }
            else
            {
                if (Age == 16)
                    Aim(NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                        (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor()));
                PlaceWithoutCollision(Origin + Velocity);
                bool contact = !player.NoClip && X2BusterControl.Intersects(Hitbox, target.Hitbox);
                if (contact) Hurt(target, ContactDamage);
                else CheckOriginalWeapons(stopAfterContact: true);
                if (contact || Health <= 0)
                {
                    Engine.SpawnX1ImpactExplosion(Origin);
                    Kill();
                    return;
                }
            }
        }
        if (!Engine.Camera.BoundingBox.IsOverlaping(Hitbox)) Kill();
    }
}
