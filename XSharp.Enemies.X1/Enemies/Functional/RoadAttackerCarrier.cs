using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// X1 $88:9439. The carrier is a stage controller, separate from the
// vehicle and from the scrolling artwork of the ship.
[XSharp.Serialization.Serializable]
internal sealed class RoadCarrierMotion
{
    private static ReadOnlySpan<int> Durations => [200, 30, 100, 60];
    private int x8, y2, bob = -1;
    internal int Phase, Horizontal, TurnTimer, DropTimer;
    internal int Step, CameraLeft = -1;
    internal Vector Arrival;
    private int transferTicks;
    internal Vector Position => new(x8 / 8.0, y2 / 2.0);

    internal RoadCarrierMotion(int x, int y)
    {
        x8 = x * 8;
        y2 = y * 2;
    }

    internal void Advance(int playerX, bool even, Func<int> random, Action<Vector> emit, int retired, bool roadOccupied = false)
    {
        switch (Phase)
        {
            case 0:
                Phase = 2;
                break;
            case 2:
                y2++;
                if (y2 >= 640)
                {
                    Phase = 4;
                    DropTimer = 120;
                }
                break;
            case 4:
                Horizontal = x8 / 8 - 96 < playerX ? 11 : -11;
                TurnTimer = Durations[(random() & 6) >> 1];
                Phase = 6;
                x8 += Horizontal;
                break;
            case 6:
                if (--TurnTimer == 0)
                    Phase = 4;
                else if (--DropTimer == 0)
                    Phase = 8;
                else
                    x8 += Horizontal;
                break;
            case 8:
                emit(Position.RoundToFloor() - new Vector(0, 48));
                DropTimer = 240;
                Phase = 6;
                break;
            case 10:
                AdvanceHandoff(playerX, roadOccupied);
                break;
            default:
                return;
        }
        if (retired >= 2)
            Phase = 10;
        if (Step < 4 && (x8 < 7040 * 8 || x8 >= 7488 * 8))
        {
            x8 = System.Math.Clamp(x8, 7040 * 8, 7487 * 8 + 7);
            Horizontal = 0;
        }
        if (even)
        {
            y2 += bob * 2;
            bob = -bob;
        }
    }

    // $88:9558..9677. The carrier stays alive after both deliveries.
    private void AdvanceHandoff(int playerX, bool roadOccupied)
    {
        switch (Step)
        {
            case 0:
                if (!roadOccupied)
                    Step = 2;
                break;
            case 2:
                TurnTimer = 60;
                Step = 4;
                break;
            case 4:
                // The original stops X. Pin the target without trapping the
                // player while the Intro boss controller is unavailable.
                if (CameraLeft < 0)
                    CameraLeft = playerX - 32;
                Horizontal = x8 / 8 - 180 < CameraLeft + 32 ? 4 : -4;
                if (--TurnTimer == 0)
                    Step = 6;
                break;
            case 6:
                // Test before moving. The final half-pixel step still runs.
                int distance = x8 / 8 - 180 - (CameraLeft + 32);
                if (distance is >= -8 and < 8)
                {
                    Step = 8;
                    // Recorded transfer delay in Vile, excluding repeated clocks.
                    transferTicks = 33;
                }
                x8 += Horizontal;
                break;
            case 8:
                if (--transferTicks == 0)
                {
                    Arrival = Position.RoundToFloor() - new Vector(0, 64);
                    Step = 10;
                    TurnTimer = 232;
                }
                break;
            case 10:
                if (--TurnTimer == 0)
                {
                    Step = 12;
                    TurnTimer = 180;
                }
                break;
            case 12:
                y2--;
                if (--TurnTimer == 0)
                    Step = 14;
                break;
        }
    }
}

[Entity("logic_road_attacker_carrier")]
public sealed class RoadAttackerCarrier : Entity
{
    private RoadCarrierMotion motion;
    private int startup, retired;
    private bool activated;
    private int lockedLeft;

    [Output("OnBossArrival")] public event EntityEvent BossArrival;
    public Vector BossOrigin => motion?.Arrival ?? Vector.NULL_VECTOR;

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<RoadAttacker>();

    protected override Box GetHitbox() => new(-1, -1, 2, 2);
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnOnNear = true;
        Respawnable = KillOnOffscreen = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        motion = null;
        activated = false;
        lockedLeft = -1;
        startup = retired = 0;
    }

    internal void VehicleRetired() => retired++;

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { } player || Engine.Camera is not { } camera)
            return;

        int x = player.Origin.X.Floor();
        if (!activated)
        {
            if (x < 7008)
                return;
            activated = true;
            var bounds = Engine.CameraConstraintsBox;
            Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
                new CameraConstraintRequest(6976, 7424 + 256, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
            return;
        }
        if (motion == null)
        {
            if (camera.Left < 6880 || ++startup <= 35)
                return;
            motion = new RoadCarrierMotion(7040, 256);
        }
        int previous = motion.Step;
        bool occupied = motion.Phase == 10 && previous == 0 &&
            Engine.Entities.OfType<RoadAttacker>().Any(car => !car.MarkedToRemove && (car.Alive || car.Spawning));
        motion.Advance(x, (Engine.FrameCounter & 1) == 0, () => Engine.RNG.NextValue(), Emit, retired, occupied);
        Origin = motion.Position;
        if (motion.CameraLeft != lockedLeft)
        {
            lockedLeft = motion.CameraLeft;
            SetHorizontalBounds(lockedLeft, lockedLeft + camera.Width.Floor());
        }
        if (previous == 8 && motion.Step == 10)
            BossArrival?.Invoke(this);
        if (motion.Step == 14)
        {
            // Until an encounter controller takes over, avoid leaving the sandbox locked.
            var bounds = Engine.CameraConstraintsBox;
            if (bounds.Left == lockedLeft && bounds.Right == lockedLeft + camera.Width.Floor())
                SetHorizontalBounds(6976, 7680);
            Kill();
        }
    }

    private void SetHorizontalBounds(int left, int right)
    {
        var bounds = Engine.CameraConstraintsBox;
        Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
            new CameraConstraintRequest(left, right, bounds.Top, bounds.Bottom, CameraConstraintEdges.All));
    }

    private void Emit(Vector position)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 2 ||
            Engine.Entities.OfType<RoadAttacker>().Count(car => !car.MarkedToRemove && (car.Alive || car.Spawning)) >= 2)
            return;
        RoadAttacker car = Engine.Entities.Create<RoadAttacker>(new
        {
            Origin = position,
            Carrier = Engine.Entities.GetReferenceTo(this)
        });
        car.Respawnable = car.SpawnOnNear = false;
        car.KillOnOffscreen = true;
        car.Spawn();
    }
}
