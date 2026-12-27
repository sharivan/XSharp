using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Family zero $0C. $82:EBCC makes one attempt to allocate a type 3
/// $28. The region transitions run independently of that actor's lifetime.</summary>
public sealed class X1SinkingShipController : Entity, IX1StageObject, IBackgroundScrollSource, IMovieActorState
{
    private EntityReference<X1SinkingShip> ship;
    private byte region, action, step, delay;
    private bool publish, hidden;

    public ushort Subtype { get; set; }
    public X1SinkingShip Ship => ship?.Target;
    public override int ControllerPriority => -1;
    public bool ControlsBackground => hidden || publish && Ship is { Alive: true, MarkedToRemove: false };
    public bool BackgroundVisible => !hidden;
    public bool RepeatHorizontally => false;
    // $82:D550..D558, $80:D55D. The anchor is relative to the integer
    // coordinates of the hull, including the descent and the settled wreck.
    public Vector BackgroundCameraPosition =>
        new Vector(0xB6D, 0x20) + Engine.Camera.LeftTop.RoundToFloor() - (Ship?.PixelOrigin ?? Origin);

    object IMovieActorState.DescribeMovieActor() => new { region, action, step, delay, publish, hidden };

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1SinkingShip>();

    public static X1SinkingShipController Create(BaseEngine engine, Vector origin, ushort subtype)
    {
        if (subtype != 0 || engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null;
        X1SinkingShipController controller = engine.Entities.Create<X1SinkingShipController>(
            new { Origin = origin, Subtype = subtype });
        controller.Spawn();
        return controller;
    }

    protected override Box GetHitbox() => new(-1, -1, 2, 2);

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = KillOnOffscreen = false;
        ship = null;
        region = action = step = delay = 0;
        publish = hidden = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused)
            return;
        if (region == 0)
        {
            region = 2;
            // $86:CDAE. The marker admits the controller. The parameter
            // selects the independent starting position of the hull.
            ship = X1OceanActors.Create<X1SinkingShip>(Engine, (0x1560, 0x188));
            return;
        }
        if (Engine.Player is not { } player)
            return;

        // $82:ED1F preempts an unfinished transition before dispatch.
        int x = unchecked((ushort) player.Origin.X.Floor());
        byte next = x < 0x1400 ? (byte) 2 : x < 0x1710 ? (byte) 4 : (byte) 6;
        if (next != region)
        {
            region = action = next;
            step = delay = 0;
        }
        if (action is 2 or 6)
        {
            if (step == 0)
            {
                publish = false;
                hidden = true;
                step = 1;
                delay = 18;
            }
            else if (--delay == 0)
            {
                action = 0;
                hidden = false;
            }
        }
        else if (action == 4)
        {
            // The two page requests ($80:E02E) each set $1F27 to six.
            // The package already owns both pages, so only the visibility
            // gate and publication latch need to survive between visits.
            switch (step)
            {
                case 0:
                    hidden = publish = true;
                    step = 2;
                    break;
                case 2:
                    publish = false;
                    delay = 6;
                    step = 4;
                    break;
                case 4 when --delay == 0:
                    delay = 6;
                    step = 6;
                    break;
                case 6 when --delay == 0:
                    step = 8;
                    break;
                case 8:
                    publish = true;
                    step = 10;
                    break;
                case 10:
                    action = 0;
                    hidden = false;
                    break;
            }
        }
    }
}
