using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Request = XSharp.Bosses.X2.CrystalSnailControl.Request;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Actor $0B (trap), $0C (BG1 scroll) and the two small $10 effects.</summary>
public sealed class CrystalSnailShot : Sprite, INativeProjectileContact, ICameraShakeSource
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
    public override int ControllerPriority => 2;
    public OriginalGame ProjectileGame => OriginalGame.X2;
    public byte NativeProjectileId => role == Role.Crystal ? (byte)11 : (byte)12;
    public bool ExcludeFromShieldScan => Projectile?.State != Phase.Flight;
    public Vector CameraShakeOffset => new(shake.Offset, 0);

    [Precache]
    internal static void Precache() { }

    private static CrystalSnailShot? Allocate(CrystalSnail boss, Role kind)
    {
        var pool = kind is Role.Eject or Role.Trail or Role.Shard
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40)
            : SnesObjectPoolController.GetOrCreate(Engine, 0x1318, 64, 8);
        if (!pool.Pool.HasFree || !Engine.Entities.TryCreate<CrystalSnailShot>(out var reference)) return null;
        var actor = reference.Target;
        if (!pool.TryReserveUntilDeath(actor, out var slot))
            throw new InvalidOperationException("Crystal Snail slot disappeared during allocation.");
        actor.role = kind;
        actor.alternateSlot = ((slot.Address - 0x1818) & 32) != 0;
        actor.owner = Engine.Entities.GetReferenceTo(boss);
        var motion = boss.Control.Position;
        actor.Origin = CrystalSnail.FromQ8(motion.X, motion.Y).RoundToFloor();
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
                actor.Projectile = CrystalSnailProjectile.Create(burst.X, burst.Y, burst.Right, direction);
                actor.Origin = new Vector(burst.X, burst.Y);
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
        if ((flags & Request.ShellTrail) != 0 && Allocate(boss, Role.Trail) is { } trail)
        {
            var body = boss.Control;
            int index = ((body.Angle + body.SpinRate) & 511) >> 4;
            if (!body.Right) index = -index;
            index += 16;
            trail.Velocity = CrystalSnail.FromQ8(CrystalSnailControl.Component(index), -CrystalSnailControl.Component(index + 8));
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
        Direction = (Projectile?.Right ?? Owner!.Control.Right) ? Direction.RIGHT : Direction.LEFT;
    }

    protected override Box GetHitbox() => Projectile is { State: Phase.Flight }
        ? new Box(Vector.NULL_VECTOR, new Vector(-8, -8), new Vector(8, 8)) : Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } boss)
        {
            Release();
            Kill();
            return;
        }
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
                StepCrystal(boss);
                return;
            default:
                int script = role == Role.Eject ? 10 : 19;
                if (turn > (role == Role.Eject ? 91 : 9))
                {
                    Kill();
                    return;
                }
                if (role == Role.Trail && turn > 1) PlaceWithoutCollision(Origin + Velocity);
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
        var keys = player.PhysicalKeys;
        shot.Advance(CrystalSnail.MaterialAt, player.Origin.X.Floor(), player.Origin.Y.Floor(),
            player.Direction == Direction.RIGHT, player.CaptureOwner != this || player.TakingDamage || player.Dying,
            (keys & ~previous) != 0);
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
        Visible = shot.State != Phase.Retire;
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
                shard.Origin = Origin.RoundToFloor();
                shard.Spawn();
            }
        }
        if (shot.Holding)
        {
            var anchor = new Vector(player.Origin.X, Origin.Y);
            player.SetCapturedPose(this, anchor, hidden: shot.Age >= 5, allowWeapons: false);
        }
        else if (old == Phase.Flight && shot.State == Phase.Flight && !player.IsDamageImmune &&
            !player.TakingDamage && X2BusterControl.Intersects(Hitbox, player.Hitbox) && player.TryCapture(this))
            shot.Capture();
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
