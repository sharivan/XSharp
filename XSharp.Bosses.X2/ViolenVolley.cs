using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Family $FA37, local ID $28. Dispatch runs before the body.
/// Each launch is an independent attempt in the eight-entry projectile pool.</summary>
public sealed class ViolenVolley : Sprite, INativeProjectileContact
{
    private EntityReference<Violen>? owner;
    private int age;
    private bool right;
    private bool inRange;
    public Violen? Owner => owner?.Target;
    public ushort NativeSlot { get; private set; }
    public int Variant { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x28;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() { }

    public static bool Launch(Violen boss, int variant)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)variant, 14u);
        if (!X2FortressSlots.HasProjectileSlot(Engine) ||
            !Engine.Entities.TryCreate<ViolenVolley>(out var actor)) return false;
        var shot = actor.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, shot, out var slot))
            throw new InvalidOperationException("The checked Violen projectile slot became unavailable.");
        shot.owner = Engine.Entities.GetReferenceTo(boss);
        shot.Variant = variant;
        shot.NativeSlot = slot.Address;
        shot.right = boss.Control.FacingRight;
        shot.Origin = slot.ApplyFractions(boss.PixelOrigin);
        shot.Spawn();
        return true;
    }

    public static (Vector Offset, Vector Speed) Trajectory(int variant, bool right)
    {
        // $06:DA3D and $06:DA4C. The offsets face left, the vectors
        // face right. Their sign tests are deliberately opposite.
        ReadOnlySpan<int> sectors = [4, 6, 7, 8, 9, 20, 18, 16, 14, 12, 12, 14, 16, 18, 20];
        ReadOnlySpan<sbyte> offsets =
        [
            -27, -17, -34, -16, -38, -11, -36, -5, -33, -1,
            -6, 39, -10, 43, -15, 44, -18, 43, -21, 41,
            2, 40, 8, 44, 12, 43, 15, 43, 18, 41
        ];
        int a = sectors[variant];
        int vx = ViolenFlail.Component(a) / 2, up = ViolenFlail.Component(a + 8) / 2;
        return (new Vector(offsets[variant * 2] * (right ? -1 : 1), offsets[variant * 2 + 1]),
            new Vector(FixedSingle.FromSubpixels(right ? vx : -vx), FixedSingle.FromSubpixels(-up)));
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = ViolenRoom.Shot;
        SetAnimationNames(ViolenRoom.Sequence);
        InitialAnimationName = ViolenRoom.Sequence;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        inRange = true;
        Visible = Animating = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-2, -2, 4, 4);

    protected override void OnThink()
    {
        if (Owner is not { Alive: true, MarkedToRemove: false } boss ||
            boss.Control.State >= ViolenControl.Phase.WaitForFloor)
        {
            Kill();
            return;
        }
        if (age == 0)
        {
            var (offset, speed) = Trajectory(Variant, right);
            PlaceWithoutCollision(Origin + offset);
            Velocity = speed;
        }
        else
        {
            if (!inRange)
            {
                Kill();
                return;
            }
            PlaceWithoutCollision(Origin + Velocity);
            if (Engine.Player is { Alive: true, Dying: false } player)
            {
                var victim = player.MountedVehicle ?? player;
                if (X2BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 2);
            }
        }

        Vector relative = PixelOrigin - Engine.Camera.LeftTop.RoundToFloor();
        inRange = age == 0 || relative.X >= -32 && relative.X < 288 && relative.Y >= -16 && relative.Y < 240;
        Visible = inRange;
        int tick = age < 30 ? age : age - 29;
        int pose = (tick % 6) switch { 0 => 0, < 3 => 2, < 5 => 1, _ => 3 };
        SetCurrentAnimationByName(ViolenRoom.Sequence, pose + (age >= 30 ? 4 : 0));
        Animating = false;
        age++;
    }
}
