using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Actor $23. Only changes to integer coordinates enter the
/// five-byte history. Pauses and subpixel-only updates never move a link.</summary>
public sealed partial class X1Utuboros : Enemy, IMovieActorState
{
    public const string Sheet = "X1 Utuboros";
    // $86:CCF0 references the 16th through the 112th latest entries.
    // The terminal collapse can also select the next write cursor.
    // Individual words may straddle the 10-bit cursor wrap. $82:C305
    // also seeds a full record at offset 1024 before descending to four.
    private readonly byte[] trail = new byte[1029];
    private EntityReference<X1UtuborosLink> terminal;
    private int pose, elapsed, timer, count, turn, angle, stride;
    private int rightward, upward;
    private byte airborne, below, side;
    private bool passThrough, forced, right;
    private bool locked;
    private Box savedBounds;
    private Vector savedOrigin;
    private Vector[] extensions;
    public bool Horizontal { get; set; }
    public int Phase { get; private set; }
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Cursor { get; private set; }
    public X1UtuborosLink Tail => terminal?.Target;
    protected override byte? OriginalObjectQueue => 4;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    internal static int Clock => Engine.Player?.X1LogicCounter ?? unchecked((byte)Engine.FrameCounter);
    object IMovieActorState.DescribeMovieActor() => new
    {
        Horizontal, Phase, Action, Step, Cursor, pose, elapsed, timer, count, turn, angle, stride,
        rightward, upward, airborne, below, side, passThrough, forced, right, locked
    };

    [Precache]
    internal static void Precache()
    {
        X1OceanArt.PrepareNative(Engine, Sheet, 0x30);
        Engine.PrecacheEntityAssets<X1UtuborosLink>();
        Engine.PrecacheEntityAssets<X1AnglergeSand>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override Box GetHitbox() => new(-11, -14, 22, 38);
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = Respawnable = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        Health = 72;
        ContactDamage = 4;
        Phase = Action = Step = Cursor = pose = elapsed = timer = count = 0;
        rightward = upward = 0;
        airborne = below = side = 0;
        right = locked = forced = false;
        passThrough = !Horizontal;
        Velocity = Vector.NULL_VECTOR;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (Engine.Player is not { Alive: true, MarkedToRemove: false, Dying: false } player)
        {
            Kill();
            return;
        }
        if (Phase == 0)
        {
            Initialize(player);
            return;
        }
        if (Phase == 4)
        {
            Defeat();
            return;
        }

        var previous = PixelOrigin;
        Advance(player);
        if (!passThrough)
            ProbeFloor(previous);
        Publish(previous);
        if (below == 14) upward = -upward;
        if (Visible)
        {
            HitResponse = HitResponse.ACCEPT;
            CheckOriginalWeapons(true);
            if (Phase == 2 && !player.NoClip && Hitbox.IsOverlaping(player.Hitbox))
                Hurt(player, ContactDamage);
        }
        if (Phase != 2) return;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName("Original", pose is 6 or 7 ? 3 : pose == 8 ? 16 : pose);
        Animating = false;
        Visible = InX1Viewport();
        HitResponse = Visible ? HitResponse.ACCEPT : HitResponse.IGNORE;
    }

    private void Initialize(Player player)
    {
        player.SuspendX1WaterFollower(this);
        // $82:BDAB saves the request before replacing all four edges.
        locked = true;
        savedBounds = Engine.CameraConstraintsBox;
        savedOrigin = Engine.CameraConstraintsOrigin;
        extensions = Engine.CameraConstraints.ToArray();
        int left = Horizontal ? 5600 : 6144, rightEdge = Horizontal ? 5872 : 6400;
        int top = Horizontal ? 800 : 256, bottom = Horizontal ? 1048 : 536;
        Origin += new Vector(Horizontal ? 6176 : player.Origin.X.Floor(), Horizontal ? 1184 : 736) - PixelOrigin;
        Engine.SetCameraConstraints(PixelOrigin, Array.Empty<Vector>(), new CameraConstraintRequest(
            left, rightEdge + Engine.Camera.Width, top, bottom + Engine.Camera.Height, CameraConstraintEdges.All));
        for (int i = 1024; i >= 0; i -= 5)
            Store(i);
        for (int i = 1; i <= 7; i++)
        {
            var child = X1OceanActors.Create<X1UtuborosLink>(Engine, PixelOrigin, new { Head = this, Ordinal = i });
            if (child is null)
            {
                // In a custom full bank avoid orphaning the room or its
                // bounds. Normal admission just cleared the entire bank.
                ReleaseLinks();
                ReleaseCamera();
                Kill();
                return;
            }
            if (i == 7) terminal = child;
        }
        Phase = 2;
        Action = Horizontal ? 0 : 6;
    }

    private void Publish(Vector previous)
    {
        if (PixelOrigin == previous) return;
        Store(Cursor);
        Cursor = (Cursor + 5) & 1023;
    }

    private void Store(int index)
    {
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        trail[index] = unchecked((byte)x);
        trail[index + 1] = unchecked((byte)(x >> 8));
        trail[index + 2] = unchecked((byte)y);
        trail[index + 3] = unchecked((byte)(y >> 8));
        trail[index + 4] = (byte)(pose | (right ? 64 : 0));
    }

    internal (Vector Origin, int Pose, bool Right) Read(int distance)
    {
        int i = (Cursor - distance) & 1023;
        var origin = new Vector(trail[i] | trail[i + 1] << 8, trail[i + 2] | trail[i + 3] << 8);
        return (origin, trail[i + 4] & 63, (trail[i + 4] & 64) != 0);
    }

    private void ReleaseCamera()
    {
        if (!locked) return;
        Engine.SetCameraConstraints(savedOrigin, extensions, new CameraConstraintRequest(savedBounds.Left, savedBounds.Right,
            savedBounds.Top, savedBounds.Bottom, CameraConstraintEdges.All));
        locked = false;
    }

    private void ReleaseLinks()
    {
        foreach (var segment in Engine.Entities.OfType<X1UtuborosLink>())
            if (segment.Head == this && (segment.Alive || segment.Spawning))
                segment.Kill();
    }

    protected override void OnDeath()
    {
        ReleaseCamera();
        ReleaseLinks();
        base.OnDeath();
    }

    internal static byte Material(X1TerrainSample point) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(point.X, point.Y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? 0);

    private void ProbeFloor(Vector previous)
    {
        var terrain = X1EnemyTerrain.Resolve(Origin, (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(),
            (short)upward, 0, airborne, right, new(-1, 5, 17, 15, 6), Material, below, side);
        Origin = terrain.Origin;
        (below, side, airborne) = (terrain.Below, terrain.Side, terrain.Airborne);
        if ((terrain.Contact & 4) == 0) return;
        if (!Horizontal && Health >= 36)
        {
            passThrough = true;
            Action = 6;
            Step = 0;
        }
        else upward = -upward;
    }

    // $86:F013, response row six. The head and the terminal record
    // share HP. Interior links instead reflect ordinary pellets.
    internal static int Damage(int column) => column switch
    {
        2 or 3 or 5 or 6 or 16 or 18 or 19 or 20 or 21 or 23 => 2,
        4 => 32, 13 => 3, 17 => 0, 22 => 4, 27 => 127, _ => 1
    };

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
        { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } hit
            ? Damage(hit.NativeWeaponIndex) : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0) return;
        if (Tail is { } tail)
            tail.Health = Health;
        Hit();
    }

    internal void Hit()
    {
        if (Action != 2 || Step == 0) return;
        count = 8;
        pose = 8;
        Engine.PlayNativeSound(OriginalGame.X1, 0x36, "Utuboros hit", GetType().FullName);
    }

    protected override bool OnBreak()
    {
        if (Phase == 2)
        {
            InitializeHealth(0);
            Phase = 4;
            Action = Step = 0;
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
        }
        return false;
    }

    private void Defeat()
    {
        if (Step == 0)
        {
            Step = 2;
            timer = 120;
            Engine.SpawnX1ImpactExplosion(PixelOrigin);
            Visible = false;
            return;
        }
        if (Step == 2)
        {
            var previous = PixelOrigin;
            if (Material(new(0, (ushort)previous.X.Floor(), (ushort)(previous.Y.Floor() - 16))) == 14)
                upward = -upward;
            MoveBody();
            Publish(previous);
            if (--timer == 0) Step = 4;
            return;
        }
        if (Engine.Entities.OfType<X1UtuborosLink>().Any(e => e.IsTail && e.Alive && !e.MarkedToRemove))
            return;
        ReleaseCamera();
        Kill();
    }
}
