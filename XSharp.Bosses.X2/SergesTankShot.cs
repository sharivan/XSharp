using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>$FA37 projectile $2B. Calls are in the projectile pass before
/// the pilot. The eight-slot policy applies to parents and fragments alike.</summary>
public sealed class SergesTankShot : Sprite, INativeProjectileContact
{
    private EntityReference<SergesTank>? owner;
    private int heading, travel, age, script, animationAge;
    public SergesTank? Owner => owner?.Target;
    public int Variant { get; private set; }
    public int Heading => heading;
    public int Age => age;
    public ushort NativeSlot { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x2B;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() { }

    public static bool Launch(SergesTank tank, int variant, Vector origin, int direction = 0)
    {
        if ((uint)variant > 10 || (variant & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(variant));
        if (!X2FortressSlots.HasProjectileSlot(Engine) ||
            !Engine.Entities.TryCreate<SergesTankShot>(out var created)) return false;
        var shot = created.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, shot, out var slot))
            throw new InvalidOperationException("The checked Serges Tank projectile slot became unavailable.");
        shot.NativeSlot = slot.Address;
        shot.owner = Engine.Entities.GetReferenceTo(tank);
        shot.Origin = slot.ApplyFractions(origin.RoundToFloor());
        shot.Variant = variant;
        shot.heading = variant == 4 ? 256 : direction * 64;
        shot.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = SergesTankArt.Shots;
        SetAnimationNames(SergesTankArt.Sequence);
        InitialAnimationName = SergesTankArt.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        age = animationAge = 0;
        script = Variant switch { 0 => 11, 2 => 12, 4 => 13, 6 => 18, 8 => 14, _ => 16 };
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Variant switch
    {
        2 => new(-2, -4, 4, 8),
        6 => new(-8, -2, 16, 4),
        _ => new(-3, -3, 6, 6)
    };

    private void Begin()
    {
        if (Variant is 6 or 8) PlaceWithoutCollision(Origin - (16, 0));
        if (Variant == 8) travel = 16 + (Engine.RNG.NextValue() & 31);
        Velocity = Variant switch
        {
            0 => (-1, 0),
            2 => (-8, FixedSingle.FromSubpixels(-656)),
            6 => (-6, 0),
            8 => (-2, 0),
            10 => X2Cx4Geometry.Velocity(heading, 768),
            _ => Vector.NULL_VECTOR
        };
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } tank ||
            tank.Control.Phase >= SergesTankPhase.Defeat || Engine.Player is not { } player)
        {
            Kill();
            return;
        }

        if (age++ == 0) Begin();
        if (script == 15)
        {
            // $07:F001 sees the previous update's script bit. Keep the
            // parent's reservation until all four independent attempts finish.
            if (animationAge >= 8)
            {
                for (int i = tank.NextSplitSet(); i < 8; i += 2) Launch(tank, 10, PixelOrigin, i);
                tank.PlayCue(0x75);
                Kill();
                return;
            }
            Present();
            return;
        }

        Vector before = Origin;
        switch (Variant)
        {
            case 0: Velocity += (0, FixedSingle.FromSubpixels(64)); break;
            case 2: Velocity += (FixedSingle.FromSubpixels(64), FixedSingle.FromSubpixels(Velocity.X < 0 ? 40 : -40)); break;
            case 4:
                int target = X2Cx4Geometry.Heading(player.Origin.X.Floor() - Origin.X.Floor(),
                    Origin.Y.Floor() - player.Origin.Y.Floor());
                heading = (heading + (((target - heading) & 511) < 256 ? 2 : -2)) & 65535;
                Velocity = X2Cx4Geometry.Velocity(heading, 512);
                break;
        }
        if (Variant != 8 || age <= travel) PlaceWithoutCollision(Origin + Velocity);
        if (Variant == 0 && Origin.Y.Floor() >= 444) Velocity = (-1, -8);

        var victim = player.MountedVehicle ?? player;
        if (age > 1 && player.Alive && !player.Dying && X2BusterControl.Intersects(Hitbox, victim.Hitbox))
        {
            Hurt(victim, 3);
            if (Variant == 8)
            {
                Kill();
                return;
            }
        }
        if (Variant == 4)
        {
            var hit = X2FlatTerrain.Resolve(Origin.X.RawValue >> 8, Origin.Y.RawValue >> 8,
                before.X.RawValue >> 8, before.Y.RawValue >> 8, -(Velocity.Y.RawValue >> 8),
                0, 0, 3, 3, 0, MagnaCentipede.MaterialAt);
            if (hit.Wall || hit.Floor || hit.Ceiling)
            {
                Kill();
                return;
            }
        }
        if (Variant == 8 && age == travel + 20)
        {
            script = 15;
            animationAge = 0;
        }
        Vector offset = PixelOrigin - Engine.Camera.LeftTop.RoundToFloor();
        if (Variant == 2 ? age >= 63 : offset.X < -64 || offset.X >= 320 || offset.Y < -64 || offset.Y >= 288)
        {
            Kill();
            return;
        }
        Present();
    }

    private void Present()
    {
        Visible = true;
        SetCurrentAnimationByName(SergesTankArt.Sequence, SergesTankArt.Pose(script, ++animationAge));
        Animating = false;
    }
}
