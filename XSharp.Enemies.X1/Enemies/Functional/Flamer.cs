using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

/// <summary>X1 $83:DF7F: player-facing body and four linked flame segments.
/// No direct firing cue exists in this controller; shared hit/destruction audio applies.</summary>
public sealed class Flamer : OriginalAnimatedEnemy, IX1LegacyPlacement
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Flamer),
        new(EnemyMotion.Stationary, Health: 6, Damage: 3, Speed: 0), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            FollowsCarrier = IsMounted(source),
            IsFlameSegment = (source & 0x7F) != 0
        }
    };

    internal static bool IsMounted(ushort source) => (source & 0x80) != 0;

    public bool FollowsCarrier
    {
        get => GetConfigurationValue(nameof(FollowsCarrier), false);
        set => SetConfigurationValue(nameof(FollowsCarrier), value);
    }

    public bool IsFlameSegment
    {
        get => GetConfigurationValue(nameof(IsFlameSegment), false);
        set => SetConfigurationValue(nameof(IsFlameSegment), value);
    }

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    internal FlamerMotion Motion { get; private set; } = null!;

    /// <summary>Optional source $0C binding for subtype80: follows this carrier at Y-19.
    /// Standalone stage placements use subtype0 and need no carrier.</summary>
    public EntityReference<Sprite> Carrier
    {
        get; set;
    }

    internal static void TryMount(Sprite lift)
    {
        // $84:A1D0 scans ID $38, including chain links after their
        // owner dies. A second returning lift also sees a pending body.
        foreach (var actor in Engine.Entities)
            if (actor is Flamer or FlamerFlame && (actor.Alive || actor.Spawning) && !actor.MarkedToRemove)
                return;
        if (!SnesObjectPoolController.TryCreateX1Enemy<Flamer>(Engine, Vector.NULL_VECTOR, out var body, out var pool))
            return;
        // $83:F169 writes the link only. The first follow is on the
        // next pass, after the attack check against the retained origin.
        if (pool != null)
            body.Origin += new Vector(pool.ReadRetainedWord(body.Index, 5), pool.ReadRetainedWord(body.Index, 8));
        body.Carrier = Engine.Entities.GetReferenceTo(lift);
        body.FollowsCarrier = true;
        body.Spawn();
    }

    private bool Mounted => FollowsCarrier && Carrier is not null;
    public override int ControllerPriority => Mounted ? 1 : base.ControllerPriority;
    public override bool InitializeInCurrentUpdate => Mounted;
    protected override bool AutomaticallyRetireOffscreen => !Mounted && base.AutomaticallyRetireOffscreen;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<FlamerFlame>();
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }
    protected override void InitializeOriginalControl()
    {
        RestorePlacement();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Motion = new(Origin, Direction, FollowsCarrier);
        OriginalAnimation = Motion.Animation;
        if (Mounted)
            Visible = KillOnOffscreen = false;
        // Source subtypes1..4 require a linked body; unbound level records cannot act as bodies.
        if (IsFlameSegment)
            KillOnNextFrame();
    }
    protected override void ThinkOriginalControl()
    {
        Vector? anchor = null;
        if (Mounted)
        {
            if (Carrier.Target is not { Alive: true, MarkedToRemove: false } deck)
            {
                Kill();
                return;
            }
            // The lift selected this frame's motion before the enemy pass.
            // Its position is integrated in PostThink, after the follow.
            anchor = deck is PathPlatform ? deck.Origin + deck.Velocity : deck.Origin;
        }
        Motion.Advance(Origin, Engine.Player?.Origin ?? Origin, Emit, anchor);
        Origin = Motion.Origin;
        Direction = Motion.Facing;
        Velocity = Vector.NULL_VECTOR;
        if (Mounted)
        {
            Visible = InX1Viewport();
            if (FortressEmitter.OutsideRetention(Origin)) Kill();
        }
    }
    internal bool Emit(byte part, byte distance, Direction facing)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return false;
        if (!SnesObjectPoolController.TryCreateX1Enemy<FlamerFlame>(Engine, Motion.Origin, out var flame, out _))
            return false;
        flame.Owner = Engine.Entities.GetReferenceTo(this);
        flame.Motion = new(part, distance, facing);
        flame.Origin = Motion.Origin;
        flame.Direction = facing;
        flame.Spawn();
        return true;
    }
    protected override Box GetHitbox()
    {
        return new(-9, -11, 24, 22); // $86:D14E: center(3,0), half(12,11).
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return AmenhopperRuntime.WeaponDamage(attacker, base.GetWeaponDamage(attacker, damage));
    }

    protected override void OnExplode()
    {
        // $83:E0C2 calls drop0 before explosion23; attached subtype80 omits the drop.
        if (!FollowsCarrier)
            AmenhopperRuntime.Drop(Origin, 0);
        base.OnExplode();
    }
    protected override void DropItems()
    {
    }
}
