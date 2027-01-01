using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Gameplay.X2;

/// <summary>Owns the X2 player weapon pool and firing pose clock; independent of enemy assemblies.</summary>
public sealed partial class PlayerWeaponController : Entity, IPlayerUpdateObserver, IX2LogicClockReceiver, IX2WeaponImpactEmitter
{
    private ContentObjectSlotPool? unrestrictedPool;
    private ContentObjectSlotPool Pool => SnesObjectPoolController.X2PlayerWeapons(Engine)?.Pool ??
        (unrestrictedPool ??= new(0x10D8, 64, 9, false));
    private X2GunPoseClock poseClock = new();
    private Vector beforePlayerOrigin;
    private X2WallSlideDustControl dust = new();
    private X2WallKickDustControl wallKickDust = new();
    private X2DashEffectControl dashEffects = new();
    private bool beforePlayerDashing;
    [XSharp.Serialization.NotSerializable] private bool beforeAirDash;
    private byte initialCounter;
    private long initialFrame;
    public bool EnableNativeDust
    {
        get; set;
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
        initialFrame = Engine.FrameCounter;
        if (EnableNativeDust)
            SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40);
    }
    public void BeforePlayerUpdate(Player player)
    {
        movieAnimation?.BeforeUpdate(player, Engine.Demo);
        beforePlayerOrigin = player.Origin;
        beforePlayerDashing = player.Dashing || player.AirDashing;
        beforeAirDash = AirborneDash(player);
        poseClock.BeforeUpdate(player.State, player.Velocity.Y);
    }
    internal static X2SpeedBurnerWeapon? ActiveBurner(Player player) => player.Dashing
        ? Engine.Entities.OfType<X2SpeedBurnerWeapon>().FirstOrDefault(weapon => weapon.ControlsPlayer(player))
        : null;

    private static bool AirborneDash(Player player) => player.AirDashing || ActiveBurner(player) is { GroundedStart: false };

    public void AfterPlayerMotion(Player player)
    {
        movieAnimation?.AfterMotion(player, Engine.Entities);
        poseClock.AfterMotion(player.State, player.Velocity.Y, player.RequestedPhysicsOrigin != beforePlayerOrigin);
        if (!EnableNativeDust)
            return;
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        byte counter = unchecked((byte) (initialCounter + Engine.FrameCounter - initialFrame));
        byte Tile(int x, int y) => (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
        bool waterSurface = Tile(beforePlayerOrigin.X.Floor(), beforePlayerOrigin.Y.Floor() + 34) == 17 ||
            Tile(beforePlayerOrigin.X.Floor(), beforePlayerOrigin.Y.Floor() + 16) == 17;
        // $08:9CAB attempts ground smoke before the opposite-input exit.
        // The player can enter $14 and leave it for $20 without moving.
        bool enteredAndStopped = !beforePlayerDashing && player.PostDashing && player.PressedDash;
        bool dashing = player.Dashing || player.AirDashing || enteredAndStopped;
        bool airborne = dashing ? AirborneDash(player) : beforeAirDash;
        var dash = dashEffects.Step(beforePlayerDashing && airborne == beforeAirDash, dashing,
            player.Underwater, counter, beforePlayerOrigin, player.Origin, small.HasFree, waterSurface, airborne);
        void SpawnDust(NativeWallSlideDust particle)
        {
            if (!small.TryAllocate(particle.Index, out var nativeSlot))
                throw new InvalidOperationException("Small object allocation changed during player dust emission.");
            particle.AssignSlot(nativeSlot);
            particle.Spawn();
        }
        if (dash.Dust)
            SpawnDust(Engine.Entities.Create<NativeDashDust>(new
            {
                Origin = dash.DustOrigin,
                FacingRight = player.Direction == XSharp.Engine.Direction.RIGHT
            }));
        if (dash.Spark && small.HasFree)
            SpawnDust(Engine.Entities.Create<NativeDashSpark>(new
            {
                Origin = dash.SparkOrigin,
                Airborne = airborne,
                PlayerOwner = player,
                FacingRight = player.Direction == XSharp.Engine.Direction.RIGHT
            }));
        var kick = wallKickDust.Step(player.WallJumpAge, player.Origin, small.HasFree,
            (x, y) => (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0));
        if (kick is { } request)
        {
            NativeWallKickDust flash = Engine.Entities.Create<NativeWallKickDust>(new
            {
                request.Origin,
                request.FacingRight
            });
            if (!small.TryAllocate(flash.Index, out var flashSlot))
                throw new InvalidOperationException("Small object allocation changed during wall kick emission.");
            flash.AssignSlot(flashSlot);
            flash.Spawn();
        }
        var slide = dust.Step(player.State == PlayerState.WALL_SLIDE, player.Underwater, counter, player.RequestedPhysicsOrigin,
            player.WallSlideDirection == XSharp.Engine.Direction.RIGHT, small.HasFree, Engine.RNG.NextValue);
        if (slide is not { } particleRequest)
            return;
        NativeWallSlideDust effect = Engine.Entities.Create<NativeWallSlideDust>(new
        {
            particleRequest.Origin,
            particleRequest.FacingRight
        });
        if (!small.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during dust emission.");
        effect.AssignSlot(slot);
        effect.Spawn();
    }
    public void ImportInitialState(ReadOnlySpan<byte> lowWram)
    {
        Pool.ImportInitialState(lowWram);
        AlignLogicClock(lowWram[0x9CC]);
    }
    public void AlignLogicClock(byte counter)
    {
        initialCounter = counter;
        initialFrame = Engine.FrameCounter;
    }
    internal Weapon Create(Player player, PlayerWeaponKind kind, bool dash)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return null!;
        var pool = Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null!;
        var contact = player.X2ContactShot;
        byte clockPose = poseClock.Capture(player.State);
        NativeBuster weapon = Engine.Entities.Create<NativeBuster>(new
        {
            PlayerOwner = player,
            WeaponId = kind == PlayerWeaponKind.Charged ? (byte) 3 : kind == PlayerWeaponKind.SemiCharged ? (byte) 1 : dash ? (byte) 6 : (byte) 0,
            PoseIndex = contact?.Pose ?? player.X2DashGunPose ?? player.X2GroundGunPose ?? clockPose,
            FacingRight = (contact?.Facing ?? (player.WallSliding ? player.Direction.Oposite() : player.Direction)) == XSharp.Engine.Direction.RIGHT
        });
        if (!pool.TryAllocate(weapon.Index, out var slot))
            throw new InvalidOperationException("Player weapon allocation changed during creation.");
        weapon.AssignSlot(slot);
        Engine.Entities.OfType<PlayerAnimationController>().SingleOrDefault()?.QueueShot(weapon.PoseIndex);
        return weapon;
    }
    internal void Release(NativeBuster weapon)
    {
        if (!SnesObjectPoolController.TryReleaseX2BusterSlot(weapon))
            Pool.Release(weapon.Index, weapon.Origin);
    }

    internal void SpawnImpact(NativeBuster weapon, Vector contact) => SpawnImpact(weapon.NativeSlotAddress, contact);

    public void SpawnImpact(ushort weaponSlotAddress, Vector contact)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var small = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!small.HasFree || !Engine.Entities.TryCreate<NativeImpactSpark>(out var created, new
        {
            Origin = new Vector(contact.X.Floor(), contact.Y.Floor()),
            WeaponSlotAddress = weaponSlotAddress,
            FacingRight = false
        }))
            return;
        var effect = created.Target;
        if (!small.TryAllocate(effect.Index, out var nativeSlot))
            throw new InvalidOperationException("Small object allocation changed during weapon impact.");
        effect.AssignSlot(nativeSlot);
        effect.Spawn();
    }
}
