using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Small pool $3F. These effects run after the bodies, including
/// the visit that created them. Only the rush overlays follow a live actor.</summary>
public sealed class X2FinalEffect : Sprite, IMovieActorState
{
    private enum Kind { Rush, Flash, Incoming, Rubble, Seal, Fragment }
    private Kind kind;
    private EntityReference<X2FinalZero>? owner;
    private X2HunterAnimation.Cursor cursor;
    private int selector, age;
    public ushort NativeSlot { get; private set; }
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;
    public override int ControllerPriority => 200 + (NativeSlot == 0 ? 0 : (NativeSlot - 0x1818) / 32);

    [Precache]
    internal static void Precache() { }

    private static bool Launch(Kind kind, Vector origin, int selector = 0, X2FinalZero? parent = null)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<X2FinalEffect>(out var created)) return false;
        var effect = created.Target;
        if (!pool.TryReserveUntilDeath(effect, out var slot))
            throw new InvalidOperationException("The checked X2 scene slot became unavailable.");
        effect.NativeSlot = slot.Address;
        effect.kind = kind;
        effect.selector = selector;
        effect.owner = parent == null ? null : Engine.Entities.GetReferenceTo(parent);
        effect.Origin = slot.ApplyFractions(origin.RoundToFloor());
        effect.Spawn();
        return true;
    }

    internal static void Gates()
    {
        Launch(Kind.Seal, (3584, 416));
        Launch(Kind.Seal, (3824, 416));
    }

    internal static void Rush(X2FinalZero body)
    {
        Launch(Kind.Rush, body.Origin, 7, body);
        Launch(Kind.Flash, body.Origin, 14, body);
    }

    internal static void Incoming(int script) => Launch(Kind.Incoming, (3520, 442), script);

    internal static void Rubble(int tick)
    {
        // The small pool runs later on the sword strike itself. Late spawn
        // initialization alone would defer the first controller visit to H+1.
        Vector origin = (3688, 437);
        if (Launch(Kind.Rubble, origin))
            RegionBurst(origin, tick, 15, 0x30, 0x10);
    }

    // $29:C37B calls $08:E10B from Zero's body in addition to the
    // stationary $3F emitter. The sound gate consumes its own draw
    // before the independent X and Y draws, even if the pool is full.
    internal static void FloorBurst(Vector origin, int tick) =>
        RegionBurst(origin + (-64, 38), tick, 7, 0x20, 0x14);

    private static void RegionBurst(Vector origin, int tick, int mask, int maskX, int maskY)
    {
        if ((tick & 15) == 0)
            Cue((Engine.RNG.NextValue() & 1) == 0 ? (byte)0x23 : (byte)0x26);
        if ((tick & mask) != 0) return;
        var shift = new Vector(Engine.RNG.NextValue() & maskX, Engine.RNG.NextValue() & maskY);
        Engine.SpawnSilentX2Explosion(origin.RoundToFloor() + shift);
    }

    internal static void Explode(Vector origin)
    {
        Cue(0x23);
        Engine.SpawnSilentX2Explosion(origin.RoundToFloor());
    }

    // $29:C19D asks for the explosion before the eight $37 fragments.
    internal static void Shatter(Vector origin)
    {
        Explode(origin);
        for (int pose = 46; pose <= 53; pose++)
            Launch(Kind.Fragment, origin, pose);
    }

    private static void Cue(byte command) =>
        Engine.PlayNativeSound(OriginalGame.X2, command, "Zero", typeof(X2FinalEffect).FullName, "Common");

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = X2HunterArt.Zero;
        SetAnimationNames(X2HunterArt.Original);
        InitialAnimationName = X2HunterArt.Original;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = kind == Kind.Rubble ? 1 : 0;
        KillOnOffscreen = Animating = Visible = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        CanGoOutOfMapBounds = true;
        if (kind == Kind.Fragment)
        {
            Velocity = X2FortressSlots.FragmentKick(Engine.RNG.NextValue(), Engine.RNG.NextValue());
            PaletteName = X2HunterArt.Zero + ".Alternate";
            SetCurrentAnimationByName(X2HunterArt.Original, selector);
        }
        else if (kind is Kind.Rush or Kind.Flash or Kind.Incoming)
        {
            cursor = X2HunterArt.Get(Engine, X2HunterArt.Zero).Select(selector);
            if (kind is Kind.Incoming)
            {
                Direction = Direction.RIGHT;
                Velocity = (6, 0);
                PaletteName = X2HunterArt.Zero + ".Shadow";
                Cue(selector == 16 ? (byte)5 : (byte)6);
            }
            else if (kind == Kind.Flash) PaletteName = X2HunterArt.Zero + ".Shadow";
        }
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        age++;
        switch (kind)
        {
            case Kind.Seal:
                if ((age - 1) % 3 != 0) return;
                X2FinalTerrain.Apply(12, PixelOrigin);
                Cue(0x0C);
                if (age == 7) Kill();
                else PlaceWithoutCollision(Origin + (0, 16));
                return;
            case Kind.Rubble:
                // $02:EA5E -> $08:E10B. Sound and position use separate draws.
                if (age >= 60) Kill();
                else RegionBurst(PixelOrigin, unchecked((int)ILogicClockSource.GetTick(this)), 15, 0x30, 0x10);
                return;
            case Kind.Fragment:
                // $01:F0DF uses the same gravity and slot phase as the tank debris.
                if (age == 1) return;
                var step = X2FortressSlots.AdvanceFragment(Origin, Velocity, Engine.Camera.LeftTop, age - 1, NativeSlot);
                if (!step.Alive) { Kill(); return; }
                Velocity = step.Velocity;
                PlaceWithoutCollision(step.Origin);
                Visible = step.Visible;
                return;
            case Kind.Incoming:
                PlaceWithoutCollision(Origin + Velocity);
                if (PixelOrigin.X >= 3752)
                {
                    Explode(PixelOrigin);
                    Kill();
                    return;
                }
                break;
            default:
                if (kind == Kind.Rush && age == 1) return;
                if (owner?.Target is not { Alive: true, MarkedToRemove: false } actor || !actor.Control.DashEffects)
                {
                    Kill();
                    return;
                }
                Direction = actor.Direction;
                PlaceWithoutCollision(actor.PixelOrigin + (Origin - PixelOrigin));
                break;
        }
        cursor = X2HunterArt.Get(Engine, X2HunterArt.Zero).Advance(cursor);
        SetCurrentAnimationByName(X2HunterArt.Original, cursor.Pose);
        Animating = false;
        Visible = kind != Kind.Flash || (ILogicClockSource.GetTick(this) & 1) != 0;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = kind == Kind.Fragment ? 0x37 : 0x3F, NativeSlot, kind = kind.ToString(), age, selector, cursor
    };
}
