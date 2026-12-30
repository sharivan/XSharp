using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>$2E/00,02,04 advance through $2A:E77F. Paired debris
/// $2E/06 uses its own gravity and never scans the weapon pool.</summary>
public sealed class X2FinalShot : Sprite, INativeProjectileContact, IMovieActorState
{
    private EntityReference<X2FinalZero>? owner;
    private X2HunterAnimation.Cursor cursor;
    private int variant;
    private int speed;
    private int upward;
    private bool right;
    public int Mode => variant;
    public ushort NativeSlot { get; private set; }
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x2E;
    public byte? ShieldResponse => 0;
    public override int ControllerPriority => -100 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1318) / 64);

    [Precache]
    internal static void Precache() { }

    internal static void Erupt(X2FinalZero body, int distance)
    {
        // The requests are independent. One remaining slot admits only the right rock.
        Launch(body, 6, false, distance);
        Launch(body, 6, false, -distance);
    }

    internal static void Launch(X2FinalZero body, int mode, bool low, int offset = 0)
    {
        if (!X2FortressSlots.HasProjectileSlot(Engine) || !Engine.Entities.TryCreate<X2FinalShot>(out var shot)) return;
        var bolt = shot.Target;
        if (!X2FortressSlots.ReserveProjectile(Engine, bolt, out var slot))
            throw new InvalidOperationException("The checked X2 projectile slot became unavailable.");
        bolt.NativeSlot = slot.Address;
        bolt.variant = mode;
        bolt.owner = Engine.Entities.GetReferenceTo(body);
        var state = body.Control;
        int sign = state.Right ? 1 : -1;
        bolt.right = mode == 6 ? offset > 0 : state.Right;
        if (mode == 6)
        {
            bolt.Origin = slot.ApplyFractions(new Vector(state.X + offset, state.Y + 22));
            bolt.speed = 0;
            bolt.upward = 0x8E0;
            bolt.SpriteSheetName = bolt.PaletteName = X2HunterArt.Debris;
        }
        else
        {
            bolt.Origin = slot.ApplyFractions(new Vector(state.X + sign * (mode == 0 || low ? 27 : 41),
                state.Y - (mode == 0 || low ? 2 : 0)));
            bolt.speed = sign * (0x580 + mode * 64);
            bolt.upward = 0;
            bolt.SpriteSheetName = X2HunterArt.Zero;
            // $2A:E744, E7C3 and E819 all add four to the base
            // attribute, selecting the same third palette for the arc.
            bolt.PaletteName = X2HunterArt.Zero + ".Shadow";
        }
        bolt.SetAnimationNames(X2HunterArt.Original);
        bolt.InitialAnimationName = X2HunterArt.Original;
        bolt.Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        cursor = X2HunterArt.Get(Engine, SpriteSheetName).Select(variant == 6 ? 0 : 15 + variant / 2);
        if (variant == 6) return;
        X2FinalAudio.Play(Engine, variant switch { 0 => (byte)4, 2 => (byte)0x75, _ => (byte)0x76 },
            "Zero", GetType().FullName);
    }

    protected override Box GetHitbox() => variant switch
    {
        0 => new(-6, -4, 12, 8),
        2 => new(-12, -8, 16, 16),
        4 => new(-2, -20, 10, 40),
        _ => new(-2, -2, 4, 4)
    };

    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } body ||
            body.Control.State is not (X2FinalZeroControl.Phase.Fight or X2FinalZeroControl.Phase.Draw or
                X2FinalZeroControl.Phase.Turn))
        {
            Kill();
            return;
        }

        if (variant == 6) upward -= 0x40;
        Velocity = new Vector(FixedSingle.FromSubpixels(speed), FixedSingle.FromSubpixels(-upward));
        PlaceWithoutCollision(Origin + Velocity);
        if (body.Control.State == X2FinalZeroControl.Phase.Fight && Engine.Player is { Alive: true, Dying: false } player)
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox))
                Hurt(victim, variant switch { 2 => 4, 4 => 3, _ => 2 });
        }
        var offset = PixelOrigin - Engine.Camera.LeftTop.RoundToFloor();
        if (offset.X < -64 || offset.X >= 320 || offset.Y < -64 || offset.Y >= 288)
        {
            Kill();
            return;
        }
        cursor = X2HunterArt.Get(Engine, SpriteSheetName).Advance(cursor);
        SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
        Visible = X2HunterBody.WithinCamera(offset);
        Animating = false;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "projectile", dispatch = NativeProjectileId, NativeSlot, variant, speed, upward, cursor
    };
}
