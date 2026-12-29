using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum GansekiCarrierDeployment
{
    MinePatrol, RockPatrol, Stationary, EmptyPatrol, Dive, Unreviewed
}

/// <summary>X3 event $35, $3C:AB43. The patrol and the diving pass carry different mines.</summary>
public sealed class GansekiCarrier : ContentEnemy, IX3WeaponTarget
{
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;

    // $3C:AB6D and $3C:ABD2
    public override bool IgnoresTriadThunderField => Deployment != GansekiCarrierDeployment.Stationary;

    public static EnemyDefinition Data { get; } = new(typeof(GansekiCarrier),
        new(EnemyMotion.Fly, EnemyAttack.Spawn, Health: 12, Damage: 4,
            Speed: 0.5, Range: 128, ShotSpeed: 3, ChildType: typeof(GansekiMine)), nativeAnimation: true)
    {
        PlacementParameters = (variant, origin) => new
        {
            Origin = origin,
            Deployment = variant switch
            {
                0 => GansekiCarrierDeployment.MinePatrol,
                1 => GansekiCarrierDeployment.RockPatrol,
                2 => GansekiCarrierDeployment.Stationary,
                3 => GansekiCarrierDeployment.EmptyPatrol,
                4 => GansekiCarrierDeployment.Dive,
                _ => GansekiCarrierDeployment.Unreviewed
            }
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    public GansekiCarrierDeployment Deployment { get; set; }

    private enum Phase
    {
        Idle, Patrol, Shoot, Unload, Hover, Fall, Reload,
        LoadDive, Descend, Throw, Retract, Ascend, Replace
    }

    private Phase phase;
    private EntityReference<Enemy> cargo;
    private EntityReference<GansekiCarrierAttachment> attachment;
    private Vector anchor;
    internal bool ExhaustDetached { get; private set; }
    private int age, timer, animationTick;
    private bool longReload, firstPatrolShot, stationaryShot;
    private byte dropRow;
    internal bool Defeated { get; private set; }

    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => Engine.DispatchPlayerBeforeActors;
    bool IX3WeaponTarget.Submitted => Visible;
    bool IX3WeaponTarget.ActiveForTargeting => Visible && !Defeated && !MarkedToRemove;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<GansekiCarrierAttachment>();
        Engine.CallPrecacheAction<GansekiCarrierExhaust>();
        Engine.CallPrecacheAction<GansekiCarrierFragment>();
        Engine.CallPrecacheAction<GansekiCarrierShot>();
        Engine.CallPrecacheAction<GansekiCarrierRock>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Original");
        SpawnFacedToPlayer = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        anchor = Origin;
        Defeated = ExhaustDetached = false;
        dropRow = 4;
        attachment = null;
        cargo = null;
        age = timer = animationTick = 0;
        longReload = firstPatrolShot = true;
        Velocity = Vector.NULL_VECTOR;
        // $02:E13F treats equal integer coordinates as facing right.
        Direction = Engine.Player is { } player && player.Origin.X.Floor() >= Origin.X.Floor()
            ? Direction.RIGHT : Direction.LEFT;
        switch (Deployment)
        {
            case GansekiCarrierDeployment.Stationary:
                Attach(15);
                BeginReload(1);
                break;
            case GansekiCarrierDeployment.Dive:
                // $3C:ABF9 originally writes a unit speed, then $B097 replaces it.
                KillOnOffscreen = false;
                Origin += (-50 * Direction.GetHorizontalSignal(), -144);
                Velocity = (HalfSpeed(), 3);
                phase = Phase.LoadDive;
                Pose(0);
                break;
            case GansekiCarrierDeployment.MinePatrol:
                LoadMine(GansekiMineDeployment.CarriedDrop);
                BeginPatrol();
                break;
            case GansekiCarrierDeployment.RockPatrol:
                // $3C:ABB9 branches to the empty patrol if the rock slot is unavailable.
                if (Engine.GetSpriteSheetByName(nameof(GansekiCarrierRock)) != null &&
                    CameraEventSpawner.TryCreateX3Enemy(PayloadOrigin, out GansekiCarrierRock rock))
                {
                    rock.Spawn();
                    cargo = Engine.Entities.GetReferenceTo<Enemy>(rock);
                }
                BeginPatrol();
                break;
            case GansekiCarrierDeployment.EmptyPatrol:
                BeginPatrol();
                break;
            default:
                phase = Phase.Idle;
                CurrentAnimationName = "Idle";
                break;
        }
    }

    protected override void OnPostSpawn()
    {
        // Placement reapplies the map origin after OnSpawn, including for the dive.
        Vector origin = Origin;
        base.OnPostSpawn();
        Origin = origin;
    }

    protected override void DoPhysics()
    {
        // Each moving state integrates explicitly. A gun cycle retains stored velocity.
    }

    protected override Box GetHitbox() => new(-17, -23, 34, 22);

    private FixedSingle HalfSpeed() => FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 128);

    private void Pose(int frame)
    {
        SetCurrentAnimationByName("Original", frame);
        Animating = false;
    }

    private void BeginPatrol()
    {
        // $07:CA07 requires the owner's +3E link even before release.
        // The rock checks the owner mode instead ($02:E549).
        if (!GansekiCarrierExhaust.Start(this) && cargo?.Target is GansekiMine mine) mine.Kill();
        if (cargo is not null) Attach(Deployment == GansekiCarrierDeployment.RockPatrol ? 12 : 11);
        phase = Phase.Patrol;
        Velocity = (HalfSpeed(), 0);
        timer = 256; // Empty patrol decrements an initially zero byte.
        Pose(cargo is null ? 4 : Deployment == GansekiCarrierDeployment.RockPatrol ? 1 : 0);
    }

    private void BeginReload(int ticks)
    {
        phase = Phase.Reload;
        timer = ticks;
        Pose(4);
    }

    private Vector PayloadOrigin => new(Origin.X.Floor(), Origin.Y.Floor() + 16);

    // $3C:AFE6 allocates projectile 18 variant 1 even for a stationary gun.
    private bool Attach(int frame)
    {
        if (!X3ProjectileSlots.TryCreate(Origin, out GansekiCarrierAttachment mount)) return false;
        mount.Owner = Engine.Entities.GetReferenceTo(this);
        mount.FirstFrame = frame;
        mount.Spawn();
        attachment = Engine.Entities.GetReferenceTo(mount);
        return true;
    }

    private bool LoadMine(GansekiMineDeployment mode)
    {
        if (!CameraEventSpawner.TryCreateX3Enemy(PayloadOrigin, out GansekiMine mine))
            return false;
        mine.Deployment = mode;
        mine.Spawn();
        cargo = Engine.Entities.GetReferenceTo<Enemy>(mine);
        return true;
    }

    private bool MoveWithPayload()
    {
        Origin += Velocity;
        if (cargo?.Target is not { MarkedToRemove: false } child || !(child.Alive || child.Spawning))
            return false;
        // $3C:B178 copies only +05 and +08. Fractions belong to the cargo slot.
        child.Origin = PayloadOrigin + (child.Origin - child.Origin.RoundToFloor());
        return true;
    }

    protected override void UpdateController()
    {
        age++;
        if (Defeated)
        {
            Defeated = false;
            Break();
            return;
        }
        // $3C:AC70 submits before movement. The dive can start and end
        // beyond the draw window, whereas patrols and guns retire there.
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (!Visible && KillOnOffscreen && Deployment != GansekiCarrierDeployment.Dive)
        {
            RetireForProximity();
            return;
        }
        switch (phase)
        {
            case Phase.Patrol:
                Patrol();
                break;
            case Phase.Shoot:
                AdvanceShot();
                break;
            case Phase.Unload:
            case Phase.Retract:
                if (animationTick < 24)
                    Pose(++animationTick / 6);
                else if (phase == Phase.Retract)
                    phase = Phase.Ascend;
                else
                {
                    Velocity = Vector.NULL_VECTOR;
                    // Owner +3E changes from the exhaust record address to 1.
                    ExhaustDetached = true;
                    phase = Phase.Hover;
                    timer = 48;
                }
                break;
            case Phase.Hover:
                if (--timer == 0)
                    phase = Phase.Fall;
                break;
            case Phase.Fall:
                Fall();
                break;
            case Phase.Reload:
                if (--timer == 0)
                    Shoot();
                break;
            case Phase.LoadDive:
                if (LoadMine(Direction == Direction.RIGHT
                    ? GansekiMineDeployment.CarriedRight : GansekiMineDeployment.CarriedLeft) && Attach(11)
                    && GansekiCarrierExhaust.Start(this))
                    phase = Phase.Descend;
                else
                    Kill();
                break;
            case Phase.Descend:
                MoveWithPayload();
                if (Origin.Y.Floor() >= anchor.Y.Floor())
                    phase = Phase.Throw;
                break;
            case Phase.Throw:
                // $3C:AEC0 uses one's complement for native Y, not arithmetic negation.
                ReleasePayload();
                Velocity = (Velocity.X, FixedSingle.FromSubpixels(-767));
                phase = Phase.Retract;
                animationTick = 0;
                Pose(0);
                break;
            case Phase.Ascend:
                Origin += Velocity;
                if (anchor.Y.Floor() - Origin.Y.Floor() >= 256)
                    phase = Phase.Replace;
                break;
            case Phase.Replace:
                // $3C:AF4D requests a fresh record before freeing this one.
                if (CameraEventSpawner.TryCreateX3Enemy(anchor, out GansekiCarrier successor))
                {
                    successor.Deployment = GansekiCarrierDeployment.Dive;
                    successor.Spawn();
                }
                Kill();
                break;
        }

        if (MarkedToRemove) return;
        if (Visible && OwnsWeaponCollisionPass) CheckFirstX3Weapon();
        if (Defeated || MarkedToRemove) return;
        // $3C:B160 runs after body movement, including the turning update.
        if (attachment?.Target is { MarkedToRemove: false } mount)
        {
            mount.Origin = Origin.RoundToFloor() + (mount.Origin - mount.Origin.RoundToFloor());
            mount.Direction = Direction;
        }
        if (Visible) X3EnemyContact.CheckPlayer(this, Hitbox);
    }

    private void Patrol()
    {
        bool loaded = MoveWithPayload();
        if (cargo is not null && !loaded)
        {
            BeginUnload();
            return;
        }

        int sign = Direction.GetHorizontalSignal();
        var ahead = Engine.World.ForegroundLayout.GetMapFrom(Origin + (19 * sign, 0) + Consts.WORLD_OFFSET);
        if (((int) (ahead?.CollisionData ?? 0) & 0x7F) != 0 ||
            System.Math.Abs(Origin.X.Floor() - anchor.X.Floor()) >= 128)
        {
            Direction = Direction.Oposite();
            Velocity = (HalfSpeed(), 0);
            return;
        }
        // $3C:AD30 skips the range test for the mine. The rock drops before the gun check.
        if (loaded && Deployment == GansekiCarrierDeployment.RockPatrol && Engine.Player is { } player &&
            System.Math.Abs(Origin.X.Floor() - player.Origin.X.Floor()) < 72)
        {
            BeginUnload();
            return;
        }
        if (Engine.Player is { Alive: true, Dying: false } target && CanFireAt(target.Origin))
            Shoot();
        else if (!loaded && --timer == 0)
        {
            phase = Phase.Unload;
            animationTick = 24; // the empty pose already carries the animation end flag
        }
    }

    private void ReleasePayload()
    {
        attachment?.Target?.Retract();
        switch (cargo?.Target)
        {
            case GansekiMine { MarkedToRemove: false } mine:
                mine.Release();
                break;
            case GansekiCarrierRock { MarkedToRemove: false } rock:
                rock.Release();
                break;
        }
        cargo = null;
    }

    private void BeginUnload()
    {
        ReleasePayload();
        phase = Phase.Unload;
        // $3C:B136 selects script 3 for the rock, skipping script 2's first six ticks.
        animationTick = Deployment == GansekiCarrierDeployment.RockPatrol ? 6 : 0;
        Pose(animationTick / 6);
    }

    private bool CanFireAt(Vector position)
    {
        if (System.Math.Abs(Origin.Y.Floor() - position.Y.Floor()) >= 16)
            return false;
        // $3C:B10D uses bit 4 of the 32-way aim code, including near-vertical sectors.
        // X3 $06:B42C has the same octants as the retained X1 table.
        int sector = NativeAim32.SelectX1((ushort) Origin.X.Floor(), (ushort) Origin.Y.Floor(),
            (ushort) position.X.Floor(), (ushort) position.Y.Floor());
        return ((sector & 16) == 0) == (Direction == Direction.RIGHT);
    }

    private void Shoot()
    {
        if (X3ProjectileSlots.TryCreate(Origin.RoundToFloor() - (0, 17), out GansekiCarrierShot shot))
        {
            shot.Facing = Direction;
            shot.Spawn();
            PlayNativeSound(0x13, "Ganseki Carrier cannon");
        }

        // $3C:ADAB advances the stationary firing pose on the launch update.
        stationaryShot = phase == Phase.Reload;
        phase = Phase.Shoot;
        animationTick = stationaryShot ? 1 : 0;
        if (stationaryShot)
            longReload = !longReload;
        Pose(FiringPose(0));
    }

    private int FiringPose(int recoil)
    {
        // $3F:A312 selectors 5, 6, 7, four ticks per frame.
        if (stationaryShot)
            return recoil == 0 ? 4 : 8 + recoil;
        if (cargo is null) return recoil == 0 ? 4 : 8 + recoil;
        return Deployment switch
        {
            GansekiCarrierDeployment.MinePatrol => recoil == 0 ? 0 : 4 + recoil,
            GansekiCarrierDeployment.RockPatrol => recoil == 0 ? 1 : 6 + recoil,
            _ => recoil == 0 ? 4 : 8 + recoil
        };
    }

    private void AdvanceShot()
    {
        animationTick++;
        if (animationTick <= 16)
        {
            int recoil = (animationTick / 4) switch { 1 or 3 => 1, 2 => 2, _ => 0 };
            Pose(FiringPose(recoil));
        }

        // Stationary fire checks the end flag before advancing. Patrol checks it after.
        if (stationaryShot)
        {
            if (animationTick == 17)
                Pose(4);
            else if (animationTick == 18)
                BeginReload(longReload ? 80 : 30);
        }
        else if (animationTick == (firstPatrolShot ? 16 : 17))
        {
            phase = Phase.Patrol;
            firstPatrolShot = false;
        }
    }

    private void Fall()
    {
        // $06:C5B4, bottom probe one pixel above the actor pivot.
        var tile = Engine.World.ForegroundLayout.GetMapFrom(Origin + (0, -1) + Consts.WORLD_OFFSET);
        if (tile?.CollisionData.IsSolid() == true)
        {
            Velocity = Vector.NULL_VECTOR;
            BeginReload(1);
            return;
        }
        Velocity = (0, FixedSingle.Min(4, Velocity.Y + FixedSingle.FromSubpixels(64)));
        Origin += Velocity;
    }

    // $06:E392 selects receiver 02. $3C:ACA9 sets mode 04 now,
    // so a child running later this frame sees the owner's defeat.
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        base.OnTakeDamagePost(attacker, damage);
        if (damage <= 0 || Health > 0) return;
        Defeated = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        dropRow = X3WeaponDrops.SelectRow(attacker, 4);
        ReleasePayload();
    }

    protected override bool OnBreak() => !Defeated && base.OnBreak();

    protected override void OnExplode()
    {
        GansekiCarrierFragment.Emit(this);
        base.OnExplode();
    }

    protected override void DropItems() => X3WeaponDrops.Roll(Engine, Origin, dropRow);

    protected override void OnBroke()
    {
        // Both carried actors see a dying owner before the carrier's slot is cleared.
        ReleasePayload();
        base.OnBroke();
    }

    protected override void OnDeath()
    {
        cargo?.Target?.Kill();
        cargo = null;
        base.OnDeath();
    }
}

public sealed class GansekiCarrierFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    internal static void Emit(GansekiCarrier carrier)
    {
        // $02:D96D consumes the orientation before testing the selector.
        // $06:A773 = FF FF 11 12. The first two requests have no sprite.
        Engine.RNG.NextValue();
        Engine.RNG.NextValue();
        EmitPieces<GansekiCarrierFragment>(carrier, [25, 26], randomOrientation: true);
    }
}
