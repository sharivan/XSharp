using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Request = XSharp.Bosses.X2.CrystalSnailControl.Request;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Actor $0B (trap), $0C (BG1 scroll) and the two small $10 effects.</summary>
public sealed class CrystalSnailShot : Sprite, INativeProjectileContact, ICameraShakeSource, ICaptureActionPolicy
{
    private enum Role { Crystal, Warp, Eject, Trail, Shard }
    private Role role;
    private EntityReference<CrystalSnail> owner;
    private int turn;
    private SteppedShakeControl shake = new();
    private X2CrystalHunterFragmentControl? fragment;
    private bool alternateSlot, alternateShard;
    private Keys previous;
    public CrystalSnail? Owner => owner?.Target;
    public CrystalSnailProjectile? Projectile { get; private set; }
    public X2CrystalHunterWarpControl? Distortion { get; private set; }
    [XSharp.Serialization.NamedSnapshotOnly] private SnesObjectSlot slot;
    [XSharp.Serialization.NamedSnapshotOnly] private Vector trailVelocity;
    private bool Small => role is Role.Eject or Role.Trail or Role.Shard;
    public override bool InitializeInCurrentUpdate => Small;
    public override bool UpdateAfterCamera => Small;
    public override int ControllerPriority => Small
        ? 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32)
        : -100 + (slot.Address == 0 ? 0 : (slot.Address - 0x1318) / 64);
    protected override int? ObjectSubmissionIndex => slot.Address != 0 ? slot.Address : null;
    protected override byte? OriginalObjectQueue => role switch
    {
        Role.Crystal => 0,
        Role.Trail => 6,
        _ => base.OriginalObjectQueue
    };
    public void OnWeaponDisplacement(Vector delta)
    {
        Projectile?.Displace(delta.X.Floor(), delta.Y.Floor());
    }

    bool ICaptureActionPolicy.AllowsPlayerActions => false;
    Entity ICaptureActionPolicy.RecoilSource => Owner;

    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => role == Role.Crystal ? (byte)11 : (byte)12;
    public bool ExcludeFromShieldScan => Projectile?.State != Phase.Flight;
    public Vector CameraShakeOffset => new(0, shake.Offset);

    [Precache]
    internal static void Precache() { }

    private static CrystalSnailShot? Allocate(CrystalSnail boss, Role kind,
        CrystalSnailControl.Motion? source = null)
    {
        var pool = kind is Role.Eject or Role.Trail or Role.Shard
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (!(pool?.Pool.HasFree ?? X2FortressSlots.HasProjectileSlot(Engine)) ||
            !Engine.Entities.TryCreate<CrystalSnailShot>(out var reference)) return null;
        var actor = reference.Target;
        if (pool != null ? !pool.TryReserveUntilDeath(actor, out actor.slot)
                         : !X2FortressSlots.ReserveProjectile(Engine, actor, out actor.slot))
            throw new InvalidOperationException("Crystal Snail slot disappeared during allocation.");
        actor.role = kind;
        actor.alternateSlot = ((actor.slot.Address - 0x1818) & 32) != 0;
        actor.owner = Engine.Entities.GetReferenceTo(boss);
        var motion = source ?? boss.Control.Position;
        actor.Origin = actor.slot.ApplyFractions(CrystalSnail.FromQ8(motion.X, motion.Y));
        return actor;
    }

    internal static void Handle(CrystalSnail boss, CrystalSnailControl.Output actions)
    {
        if (actions.Shots is { } burst)
        {
            ReadOnlySpan<int> directions = [burst.First, burst.Second, burst.Third];
            foreach (int direction in directions)
            {
                if (Allocate(boss, Role.Crystal) is not { } actor) break;
                actor.Projectile = CrystalSnailProjectile.Create(burst.X, burst.Y, burst.Right, direction,
                    actor.slot.FractionX, actor.slot.FractionY);
                actor.Origin = actor.slot.ApplyFractions(new Vector(burst.X, burst.Y));
                actor.Spawn();
            }
        }
        var flags = actions.Requests;
        if ((flags & Request.StartSlowTime) != 0 && Allocate(boss, Role.Warp) is { } warp)
        {
            warp.Distortion = new();
            warp.Spawn();
        }
        if ((flags & Request.EjectionEffect) != 0)
            Allocate(boss, Role.Eject)?.Spawn();
        if ((flags & Request.ShellTrail) != 0 && Allocate(boss, Role.Trail, actions.TrailSource) is { } trail)
        {
            var body = boss.Control;
            int index = ((body.Angle + body.SpinRate) & 511) >> 4;
            if (!body.Right) index = -index;
            index += 16;
            trail.trailVelocity = CrystalSnail.FromQ8(CrystalSnailControl.Component(index), -CrystalSnailControl.Component(index + 8));
            trail.Spawn();
        }
    }

    internal static void Clear(CrystalSnail boss)
    {
        foreach (var actor in Engine.Entities.OfType<CrystalSnailShot>().ToArray())
            if (actor.Owner == boss && !actor.MarkedToRemove)
            {
                actor.Release();
                actor.Kill();
            }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = CrystalSnailAtlas.Sheet;
        SetAnimationNames("Body", "Shot");
        InitialAnimationName = "Shot";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        Visible = Animating = false;
        if (role == Role.Trail)
        {
            Velocity = trailVelocity;
            SetCurrentAnimationByName("Body", CrystalSnailAnimation.Pose(false, 19, 0));
            Animating = false;
        }
        Direction = (Projectile?.Right ?? Owner!.Control.Right) ? Direction.RIGHT : Direction.LEFT;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // The small-object pass follows the type-three controller. Its
        // initializer selects the image without submitting the first draw.
        if (Small) AdvanceEffect();
    }

    protected override Box GetHitbox() => Projectile is { State: Phase.Flight }
        ? new Box(Vector.NULL_VECTOR, new Vector(-8, -8), new Vector(8, 8)) : Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false })
        {
            Release();
            Kill();
            return;
        }
        AdvanceEffect();
    }

    private void AdvanceEffect()
    {
        turn++;
        shake.Advance();
        switch (role)
        {
            case Role.Shard:
                if (turn == 1)
                {
                    fragment = new();
                    fragment.Begin(Origin, alternateShard, Engine.RNG.NextValue(), Engine.RNG.NextValue());
                    return;
                }
                fragment!.Step(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor(), alternateSlot);
                if (!fragment.Alive)
                {
                    Kill();
                    return;
                }
                PlaceWithoutCollision(fragment.Origin);
                Velocity = fragment.Velocity;
                Visible = fragment.Visible;
                SetCurrentAnimationByName("Shot", CrystalSnailAnimation.Shot(alternateShard ? 5 : 4, 0));
                Animating = false;
                return;
            case Role.Warp:
                if (turn == 1) return;
                var warp = Distortion!;
                if (turn == 2) warp.Begin((ushort)Engine.Camera.LeftTop.Y.Floor());
                warp.Step(warp.CameraY);
                if (turn >= 183) Kill();
                return;
            case Role.Crystal:
                StepCrystal(Owner!);
                return;
            default:
                int script = role == Role.Eject ? 10 : 19;
                if (turn == 1) return;
                if (turn >= (role == Role.Eject ? 91 : 10))
                {
                    Kill();
                    return;
                }
                if (role == Role.Trail) PlaceWithoutCollision(Origin + Velocity);
                SetCurrentAnimationByName("Body", CrystalSnailAnimation.Pose(false, script, turn - 1));
                Visible = true;
                Animating = false;
                return;
        }
    }

    private void StepCrystal(CrystalSnail boss)
    {
        var shot = Projectile!;
        var player = Engine.Player;
        if (player == null)
        {
            Kill();
            return;
        }
        bool holding = shot.Holding;
        var old = shot.State;
        int previousY = shot.Y >> 8;
        var keys = player.PhysicalKeys;
        shot.Advance(CrystalSnail.MaterialAt, player.Origin.X.Floor(), player.Origin.Y.Floor(),
            player.Direction == Direction.RIGHT, player.CaptureOwner != this || player.TakingDamage || player.Dying,
            (keys & ~previous) != 0, ResolveFlightContact);
        previous = keys;
        if (holding && !shot.Holding) Release();
        if (shot.State == Phase.Removed)
        {
            Kill();
            return;
        }
        PlaceWithoutCollision(CrystalSnail.FromQ8(shot.X, shot.Y));
        Velocity = CrystalSnail.FromQ8(shot.Horizontal, -shot.Upward);
        Direction = shot.Right ? Direction.RIGHT : Direction.LEFT;
        // $0401 still submits the last cell. The next slot visit clears it.
        Visible = true;
        SetCurrentAnimationByName("Shot", CrystalSnailAnimation.Shot(shot.Script, shot.Age));
        Animating = false;
        if (shot.Sound) boss.PlayCue(0x1D);
        if (shot.Shake)
        {
            shake.Begin(30, 3, 1);
            shake.Advance();
        }
        if (old == Phase.Shatter)
        {
            for (int i = 0; i < 9; i++)
            {
                if (Allocate(boss, Role.Shard) is not { } shard) break;
                shard.alternateShard = (Engine.RNG.NextValue() & 1) != 0;
                shard.Origin = shard.slot.ApplyFractions(Origin);
                shard.Spawn();
            }
        }
        if (shot.Holding)
        {
            // $02:DB82 copies only the integer Y word, before moving
            // the bouncing crystal. X remains visible in the held pose.
            var anchor = player.Origin;
            if (old == Phase.Bounce) anchor += (0, previousY - anchor.Y.Floor());
            player.SetCapturedPose(this, anchor, hidden: false, allowWeapons: false);
        }

        void ResolveFlightContact()
        {
            if (player.IsCaptured || player.IsDamageImmune || player.TakingDamage) return;
            PlaceWithoutCollision(CrystalSnail.FromQ8(shot.X, shot.Y));
            if (X2BusterControl.Intersects(Hitbox, player.Hitbox) && player.TryCapture(this))
            {
                shot.Capture();
                player.RequestX2CapturePose(this);
            }
        }
    }

    private void Release()
    {
        Distortion?.Cancel();
        var player = Engine.Player;
        if (player?.CaptureOwner != this) return;
        if (player.TakingDamage) player.ReleaseCaptureOnHurt(this);
        else player.ReleaseCaptureIntoFall(this);
    }

    protected override void OnDeath()
    {
        Release();
        base.OnDeath();
    }
}
