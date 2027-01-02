using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

namespace XSharp.Enemies.X2;

/// <summary>X2 USA event 47, $02:A873..AA72. The rider attacks by contact.
/// The rear-entry placement changes position and initial speed before the first terrain sample.</summary>
public sealed class RoadRider : ContentEnemy, INativeRecoilContact
{
    public static EnemyDefinition Data { get; } = new(typeof(RoadRider),
        new(EnemyMotion.Charge, EnemyAttack.None, Health: 8, Damage: 2, Speed: 4), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, EnterFromBehind = (source & 128) != 0 }
    };

    public bool EnterFromBehind { get; set; }
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    OriginalGame INativeRecoilContact.RecoilGame => OriginalGame.X2;
    bool INativeRecoilContact.DefersPlayerRecoil => true;
    public override bool OwnsPlayerCollisionPass => Engine.CurrentGame == OriginalGame.X2 && Engine.Player?.MountedVehicle == null;
    public override bool ReflectCrystalHunter => true;
    public override byte? OriginalObjectPalette => 7;
    public override int ControllerAge => motion.Age;
    private readonly RoadRiderMotion motion = new();

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<RoadRiderPilot>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        RideChaserTrail.PrecacheVisuals(Engine);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // $08:DE15 counts other occupied slots of the same event type.
        if (Engine.Entities.OfType<RoadRider>().Any(r => r != this && r.Alive && !r.MarkedToRemove))
        {
            Kill();
            return;
        }
        motion.Reset(Origin, PlayerX, EnterFromBehind, Terrain);
        Sync();
        if (!RoadRiderPilot.Attach(this)) RetireForProximity();
    }

    private int PlayerX => Engine.Player?.PixelOrigin.X.Floor() ?? Origin.X.Floor() - 1;
    private CollisionData Terrain(Vector point) =>
        Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE;

    protected override void UpdateController()
    {
        if (X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        // $02:A991 copies the live speed column only while X is mounted.
        var chaser = Engine.Player?.MountedVehicle as RideChaser;
        if (motion.Phase == RoadRiderPhase.Driving)
        {
            RideChaserTrail.Request(this, false);
            if (motion.GroundContact && chaser != null) RideChaserTrail.Request(this, true);
        }
        motion.Advance(PlayerX, Terrain, chaser?.Boosted == true);
        Sync();
        if (OwnsPlayerCollisionPass)
            CheckStagePlayerContact(Hitbox);
        if (motion.Crashed)
            Break();
    }

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        // Selectors 0 and 2 each loop a single assembly ($2F:B46F and B474).
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    protected override void OnBroke()
    {
        X2ActorDispatcher.BreakChaser(PixelOrigin, Direction);
        base.OnBroke();
    }

    protected override void DropItems()
    {
        // $02:A93A selects row 3 of $08:DFF5 after both debris batches.
        byte roll = (byte)Engine.RNG.NextValue();
        if (roll >= 220)
            Item.DropX2Ammo(Engine, PixelOrigin, large: roll >= 244);
    }

    protected override Box GetHitbox() => new(-13, -11, 26, 22);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
        // The native controller moves and resolves terrain in the same update.
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0 && attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X2 } weapon &&
            WeaponDamage(weapon.NativeWeaponIndex) is int amount)
            return amount;
        return base.GetWeaponDamage(attacker, damage);
    }

    // $06:F4A2, resistance row 2. Crystal Hunter (column 7) is handled by reflection.
    internal static int? WeaponDamage(int column) => column switch
    {
        0 or 9 or 16 or 24 or 27 or 30 => 3,
        1 or 6 or 10 or 12 or 20 or 35 => 5,
        2 or 8 or 19 or 29 => 10,
        3 => 8,
        4 or 15 => 48,
        5 => 4,
        11 or 14 or 17 => 25,
        13 or 22 or 23 or 28 => 1,
        18 or 31 or 32 or 34 => 6,
        21 or 33 => 2,
        25 => 16,
        26 => 32,
        36 => 7,
        37 => 127,
        _ => null
    };
}
