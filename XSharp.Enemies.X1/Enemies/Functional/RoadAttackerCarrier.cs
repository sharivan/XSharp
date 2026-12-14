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
    internal Vector Position => new(x8 / 8.0, y2 / 2.0);

    internal RoadCarrierMotion(int x, int y)
    {
        x8 = x * 8;
        y2 = y * 2;
    }

    internal void Advance(int playerX, bool even, Func<int> random, Action<Vector> emit, int retired)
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
            default:
                return;
        }
        if (retired >= 2)
            Phase = 10;
        if (x8 < 7040 * 8 || x8 >= 7488 * 8)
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
}

[Entity("logic_road_attacker_carrier")]
public sealed class RoadAttackerCarrier : Entity
{
    private RoadCarrierMotion motion;
    private int startup, retired;
    private bool activated;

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
        motion.Advance(x, (Engine.FrameCounter & 1) == 0, () => Engine.RNG.NextValue(), Emit, retired);
        Origin = motion.Position;
        if (motion.Phase == 10)
            Kill();
    }

    private void Emit(Vector position)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 1 ||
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
