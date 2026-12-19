using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using MineCart = XSharp.Objects.X1.MineCart;

namespace XSharp.Enemies.X1;

/// <summary>X1 USA $83:DB9B..DD66. Mine cart encounter, flight and falling destruction.</summary>
public sealed class MetalWing : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MetalWing), new(EnemyMotion.Fly, Health: 2, Damage: 3, Speed: 4.5), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, BrakeImmediately = BrakesAtEntry(source) }
    };
    internal static bool BrakesAtEntry(ushort source) => (source & 0x80) != 0;
    public bool BrakeImmediately { get; set; }
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    private MetalWingControl control = new();
    private int age;
    private long initializedFrame;
    private bool finishingDeath;
    public override int ControllerAge => age;
    public MetalWingNativeState NativeState => new(control.Mode, control.Substate, control.Timer,
        control.VelocityX, control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame)
    { Dying = control.Dying, Downward = control.Downward };

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<LiftCannonSmoke>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        finishingDeath = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        initializedFrame = Engine.FrameCounter;
        var player = Engine.Player;
        int others = Engine.Entities.OfType<MetalWing>().Count(e => e != this && e.Alive && !e.MarkedToRemove);
        bool riding = player is { Alive: true, Dying: false } && Engine.Entities.OfType<MineCart>().Any(cart =>
            cart.Alive && !cart.MarkedToRemove && cart.CollisionData == CollisionData.SOLID &&
            MetalWingControl.RidesCart(player.Hitbox, player.Velocity.Y, cart.Origin));
        if (!MetalWingControl.CanEnter(others, riding, player?.Origin.X.Floor() ?? 0, Origin.X.Floor()))
        {
            Kill();
            return;
        }
        control.Reset();
        Sync();
    }

    protected override void UpdateController()
    {
        age++;
        if (Engine.FrameCounter == initializedFrame)
            return;
        int left = Engine.Camera.Left.Floor();
        if (KillOnOffscreen && MetalWingControl.Outside(Origin.X.Floor(), Origin.Y.Floor(), left, Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        if (control.Dying)
        {
            Vector position = Origin;
            int phase = Engine.Player?.X1EightTickPhase ?? (int) Engine.FrameCounter;
            if (!control.StepFall(ref position, phase, ReserveSlot, Engine.RNG.NextValue, EmitSmoke, ReadTerrain))
            {
                finishingDeath = true;
                Break();
                return;
            }
            Origin = position;
        }
        else
        {
            short motion = control.Step(BrakeImmediately, Origin.X, left, Engine.RNG.NextValue);
            Origin += new Vector(FixedSingle.FromSubpixels(motion), 0);
        }
        Sync();
    }

    private void Sync()
    {
        Velocity = (FixedSingle.FromSubpixels(control.VelocityX), FixedSingle.FromSubpixels(control.Downward));
        Direction = Direction.RIGHT;
        SetCurrentAnimationByName("Original", control.Animation.Frame);
        Animating = false;
        UpdatePartition();
    }
    private static byte ReadTerrain(ushort x, ushort y) =>
        (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    private static int? ReserveSlot() =>
        Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES);

    private static void EmitSmoke(int slot, Vector origin)
    {
        LiftCannonSmoke smoke = Engine.Entities.Create<LiftCannonSmoke>();
        smoke.NativeSlot = slot;
        smoke.Origin = origin;
        Engine.RetainX1SmallEffectPosition(smoke, slot);
        smoke.Spawn();
    }

    protected override bool OnBreak()
    {
        if (finishingDeath)
            return base.OnBreak();
        if (control.BeginDestruction())
        {
            InitializeHealth(0);
            ContactDamage = 0;
            HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
            OnExplode(); // $83:DC0D. The second burst runs through Enemy.OnBroke at $83:DD2F.
        }
        return false;
    }
    protected override void DropItems() { } // Neither destruction path requests a pickup.
    protected override void DoPhysics() { }
}

public readonly record struct MetalWingNativeState(byte FlightMode, byte Substate, byte Timer,
    short VelocityX, byte AnimationRemaining, byte AnimationFlags, byte Frame)
{
    public bool Dying { get; init; }
    public short Downward { get; init; }
}
