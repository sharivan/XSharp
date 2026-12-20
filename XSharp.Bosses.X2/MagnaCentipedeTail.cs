using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Linked actor 34/1. The shared return flags live here so restoring a volley
/// never duplicates its handshake across separate projectile save records.</summary>
public sealed class MagnaCentipedeTail : Sprite
{
    private EntityReference<MagnaCentipede> owner;
    public MagnaCentipede? Owner => owner?.Target;
    public MagnaCentipedeTailVolley Volley { get; private set; } = new();
    public bool VolleyComplete => Volley.Complete;
    private int script = 0x1C;
    private int age;
    private bool broken;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<MagnaCentipedeTailShot>();
        Engine.PrecacheEntityAssets<MagnaCentipedeTailDebris>();
    }

    internal static EntityReference<MagnaCentipedeTail>? SpawnFor(MagnaCentipede boss)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x0D18, 64, 15);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MagnaCentipedeTail>(out var reference))
            return null;
        var tail = reference.Target;
        tail.owner = Engine.Entities.GetReferenceTo(boss);
        tail.Origin = boss.Origin.RoundToFloor();
        if (!pool.TryReserveUntilDeath(tail, out _))
            throw new InvalidOperationException("Magna Centipede tail slot disappeared during allocation.");
        tail.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MagnaCentipedeAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Animating = Visible = false;
        if (Owner is { } boss) Pose(boss);
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    private void Pose(MagnaCentipede boss)
    {
        var body = boss.Control;
        Visible = !body.TailHidden && !body.TailBroken && !broken && body.Assembly == 0x3F;
        if (!Visible) return;
        PlaceWithoutCollision(new Vector(body.X, body.Y));
        Direction = body.FacingRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = body.Inverted;
        if (PaletteName != boss.PaletteName) PaletteName = boss.PaletteName;
        SetCurrentAnimationByName("Body", MagnaCentipedeAnimation.Pose(0x3F, script, age));
        Animating = false;
    }

    internal void Handle(MagnaCentipedeStep step)
    {
        if (Owner is not { } boss || broken) return;
        var body = boss.Control;
        if (step.TailPartCount != 0)
        {
            int accepted = 0;
            for (int role = 3; role >= 0; role--)
            {
                if (!MagnaCentipedeTailShot.TrySpawn(this, boss, role)) break;
                accepted |= 1 << role;
            }
            Volley.Begin(accepted, body.Health < 16);
        }
        if (step.BreakTail)
            for (int role = 3; role >= 0; role--)
                if (!MagnaCentipedeTailDebris.TrySpawn(boss, role)) break;
        if (body.TailBroken || step.BreakTail)
        {
            broken = true;
            Visible = false;
            foreach (var shot in Engine.Entities.OfType<MagnaCentipedeTailShot>().ToArray())
                if (shot.Tail == this) shot.BreakPart();
            Kill();
            return;
        }
        if (step.SetAnimation && body.Assembly == 0x3F)
        {
            script = body.Animation + 0x1C;
            age = 0;
        }
        else age++;
        if (Alive) Pose(boss);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false }) Clear();
    }

    internal void Clear()
    {
        foreach (var shot in Engine.Entities.OfType<MagnaCentipedeTailShot>().ToArray())
            if (shot.Tail == this && !shot.MarkedToRemove &&
                shot.Control.State != MagnaCentipedeTailControl.Phase.Broken) shot.Kill();
        if (!MarkedToRemove) Kill();
    }
}

public sealed class MagnaCentipedeTailShot : Enemy, INativeProjectileContact
{
    private EntityReference<MagnaCentipedeTail> tail;
    public MagnaCentipedeTail? Tail => tail?.Target;
    public MagnaCentipedeTailControl Control { get; private set; } = new();
    public override int ControllerPriority => 2;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => 0x16;
    public byte? ShieldResponse => 0; // Native +$28. Interception must not consume a return bit.
    public override bool ReflectCrystalHunter => Control.Collision;
    public bool ExcludeFromShieldScan => !Control.Collision;
    private bool initialized;

    [Precache]
    internal static void Precache() { }

    internal static bool TrySpawn(MagnaCentipedeTail parent, MagnaCentipede boss, int role)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MagnaCentipedeTailShot>(out var reference)) return false;
        var shot = reference.Target;
        var body = boss.Control;
        shot.tail = Engine.Entities.GetReferenceTo(parent);
        shot.Control.Begin(role, body.X, body.Y, body.FacingRight, body.Inverted, body.Health < 16,
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        shot.Origin = new Vector(shot.Control.X, shot.Control.Y);
        if (!pool.TryReserveUntilDeath(shot, out _))
            throw new InvalidOperationException("Magna Centipede projectile slot disappeared during allocation.");
        shot.Spawn();
        return true;
    }

    internal void BreakPart()
    {
        if (MarkedToRemove || Control.State == MagnaCentipedeTailControl.Phase.Broken) return;
        Control.Break(Engine.RNG.NextValue());
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MagnaCentipedeAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        InitializeHealth(6);
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, new Vector(-2, -2), new Vector(2, 2));

    protected override void OnThink()
    {
        base.OnThink();
        var parent = Tail;
        var boss = parent?.Owner;
        bool falling = Control.State == MagnaCentipedeTailControl.Phase.Broken;
        if (!falling && (parent == null || boss is not { Alive: true, MarkedToRemove: false }))
        {
            Kill();
            return;
        }
        var player = Engine.Player;
        if (initialized)
            Control.Advance(parent?.Volley, (int)Engine.FrameCounter, boss?.Control.X ?? 0, boss?.Control.Y ?? 0,
                player?.Origin.X.Floor() ?? 0, player?.Origin.Y.Floor() ?? 0, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        initialized = true;
        if (Control.State == MagnaCentipedeTailControl.Phase.Removed)
        {
            Kill();
            return;
        }
        if (Control.Cue != 0) boss?.PlayCue(Control.Cue);
        PlaceWithoutCollision(MagnaCentipede.FromQ8(Control.X256, Control.Y256));
        Velocity = MagnaCentipede.FromQ8(Control.Horizontal, Control.Downward);
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = Control.Inverted;
        Visible = Control.Visible && (!falling || (Engine.FrameCounter & 1) != 0);
        SetCurrentAnimationByName("Body", MagnaCentipedeAnimation.Pose(0x3F, Control.Script, Control.Age));
        Animating = false;
        if (Control.Health == 1 && Health != 1) InitializeHealth(1);
        HitResponse = Control.Collision ? HitResponse.REFLECT : HitResponse.IGNORE;
        ContactDamage = Control.Collision ? 3 : 0;
        if (!Control.Collision) return;
        CheckOriginalWeapons();
        if (player is { Alive: true, Dying: false })
        {
            var victim = player.MountedVehicle ?? player;
            if (X2BusterControl.Intersects(Hitbox, victim.Hitbox)) Hurt(victim, 3);
        }
    }
}

public sealed class MagnaCentipedeTailDebris : Sprite
{
    private int age, script, x, y, vx, vy;
    private bool alternate;

    [Precache]
    internal static void Precache() { }

    internal static bool TrySpawn(MagnaCentipede boss, int role)
    {
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<MagnaCentipedeTailDebris>(out var reference)) return false;
        var part = reference.Target;
        var body = boss.Control;
        part.Origin = new Vector(body.X, body.Y);
        if (!pool.TryReserveUntilDeath(part, out var slot))
            throw new InvalidOperationException("Magna Centipede fragment slot disappeared during allocation.");
        part.alternate = ((slot.Address - 0x1818) & 32) != 0;
        part.script = role == 3 ? 0x19 : 0x18;
        part.Direction = body.FacingRight ? Direction.RIGHT : Direction.LEFT;
        part.UpsideDown = body.Inverted;
        part.x = body.X << 8;
        part.y = body.Y << 8;
        part.Spawn();
        return true;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = MagnaCentipedeAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
    }

    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (age++ == 0)
        {
            ReadOnlySpan<int> horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
            ReadOnlySpan<int> upward = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
            vx = horizontal[(MagnaCentipede.Draw() & 14) >> 1];
            vy = -upward[(MagnaCentipede.Draw() & 14) >> 1];
            return;
        }
        int left = Engine.Camera.Left.Floor(), top = Engine.Camera.Top.Floor();
        if ((ushort)((x >> 8) - left + 64) >= 384 || (ushort)((y >> 8) - top + 64) >= 352)
        {
            Kill();
            return;
        }
        vy += 48;
        x += vx;
        y += vy;
        PlaceWithoutCollision(MagnaCentipede.FromQ8(x, y));
        Velocity = MagnaCentipede.FromQ8(vx, vy);
        Visible = ((age & 1) != 0) == alternate && (ushort)((x >> 8) - left + 32) < 320 &&
            (ushort)((y >> 8) - top + 16) < 256;
        SetCurrentAnimationByName("Body", MagnaCentipedeAnimation.Pose(0x3F, script, age - 1));
        Animating = false;
    }
}
