using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// $82:A0DE. The clamp stays attached to the carrier after releasing the car.
internal sealed class RoadAttackerClamp : Sprite
{
    public override byte? OriginalObjectPalette => 5;

    internal EntityReference Carrier;
    internal XSharp.Engine.Parity.SnesObjectSlot Slot;
    private int tick;
    internal int Phase => tick < 74 ? 2 : tick < 106 ? 4 : 6;
    internal int Step => tick is >= 48 and < 74 or >= 122 ? 1 : 0;
    internal int Extension => System.Math.Min(48, System.Math.Min(tick, 169 - tick));
    internal int Image => tick switch
    {
        < 48 => 0,
        < 68 => (tick - 48) / 4,
        < 74 => 5 - ((tick - 68) / 2 % 2),
        < 90 => 4,
        < 106 => 6 + (tick - 90) / 4,
        < 122 => 3 - (tick - 106) / 4,
        _ => 0
    };

    public override int ControllerPriority => 200;

    public static EnemyDefinition Data { get; } = new(typeof(RoadAttackerClamp),
        new(EnemyMotion.Stationary, Damage: 0), nativeAnimation: true);

    [Precache]
    internal static void Precache() => EnemyDefinition.Precache(Data);

    protected override void OnCreate()
    {
        base.OnCreate();
        Priority = 0; // The chassis and passenger overlap the support piston.
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override Box GetHitbox() => new(-1, -1, 2, 2);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Direction = Direction.LEFT;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        tick = 0;
        FollowCarrier();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (++tick == 169)
            Kill();
        else
            FollowCarrier();
    }

    private void FollowCarrier()
    {
        if (Carrier?.Target is not { Alive: true, MarkedToRemove: false } anchor)
        {
            Kill();
            return;
        }
        Origin = Slot.ApplyFractions(anchor.Origin) + (0, Extension - 33);
        SetCurrentAnimationByName("Original", Image);
        Animating = false;
    }

    protected override void DoPhysics() { }
}
