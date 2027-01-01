using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Family zero $0C. $82:EBCC makes one attempt to allocate a type 3
/// $28. The region transitions run independently of that actor's lifetime.</summary>
public sealed class X1SinkingShipController : Entity, IX1StageObject, IBackgroundScrollSource, IMovieActorState
{
    private static readonly Vector HullPivot = new(0xB6D, 0x20);
    private const byte PageVisits = 1 + Consts.SCENE_SIZE / Consts.MAP_SIZE;
    private EntityReference<X1SinkingShip> ship;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<BackgroundFollow> tracking;
    private BackgroundFollow Tracking =>
        tracking?.Target is { Alive: true, MarkedToRemove: false, Enabled: true } owner ? owner : null;
    private byte region, action, step, delay;
    private bool publish, hidden;

    public ushort Subtype { get; set; }
    public X1SinkingShip Ship => ship?.Target;
    public override int ControllerPriority => -1;
    public bool ControlsBackground => hidden || publish && Ship is { Alive: true, MarkedToRemove: false };
    public bool BackgroundVisible => !hidden;
    // The hull page is BG2 high. It covers BG1 low (the sea and sky)
    // while leaving the player, bombs and high foreground in front.
    public bool UpperBackgroundOverTerrain => true;
    public bool RepeatHorizontally => false;
    // $82:D550..D558, $80:D55D. The anchor is relative to the integer
    // coordinates of the hull, including the descent and the settled wreck.
    public Vector BackgroundCameraPosition =>
        Tracking?.BackgroundCameraPosition ??
        HullPivot + Engine.Camera.LeftTop.RoundToFloor() - (Ship?.PixelOrigin ?? Origin);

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
        tracking = null;
        region = action = step = delay = 0;
        publish = hidden = false;
    }

    private void ReleaseTracking()
    {
        if (Tracking is { } follow)
            follow.Change(follow.Offset, BackgroundFollowMode.HalfX, clearPendingRise: true);
        tracking = null;
    }

    protected override void OnDeath()
    {
        ReleaseTracking();
        base.OnDeath();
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
            foreach (var entity in Engine.Entities)
                if (entity is BackgroundFollow { Alive: true, Enabled: true, MarkedToRemove: false } owner)
                {
                    tracking = Engine.Entities.GetReferenceTo(owner);
                    break;
                }
        }
        var follow = Tracking;
        if (action is 2 or 6)
        {
            if (step == 0)
            {
                publish = false;
                hidden = true;
                // $82:ECD3/$82:ECFA switch back before the camera pass.
                // An interrupted rise must not resume at the next entry.
                follow?.Change(follow.Offset, BackgroundFollowMode.HalfX, clearPendingRise: true);
                step = 1;
                delay = 18;
            }
            else if (--delay == 0)
            {
                action = 0;
                hidden = false;
                tracking = null;
            }
        }
        else if (action == 4)
        {
            // $80:E047 stores mode $06 in $1F27. Each $80:DFF0 pass
            // jumps down one page then uploads sixteen rows on the way up.
            // The owner polls before BG2, so it observes completion on
            // the next visit. Keep the same clock without a scroll source.
            switch (step)
            {
                case 0:
                    hidden = publish = true;
                    // $82:EC26 seeds the page even when no hull was admitted.
                    follow?.RiseTo((0x0A08, 0x98), 0, Consts.MAP_SIZE);
                    step = 2;
                    break;
                case 2:
                    publish = false;
                    follow?.RiseTo(follow.BackgroundCameraPosition, Consts.SCENE_SIZE, Consts.MAP_SIZE);
                    delay = PageVisits;
                    step = 4;
                    break;
                case 4 when --delay == 0:
                    follow?.RiseTo(follow.BackgroundCameraPosition + (Consts.SCENE_SIZE, 0),
                        Consts.SCENE_SIZE, Consts.MAP_SIZE);
                    delay = PageVisits;
                    step = 6;
                    break;
                case 6 when --delay == 0:
                    follow?.RiseTo(follow.BackgroundCameraPosition - (Consts.SCENE_SIZE, 0), 0, Consts.MAP_SIZE);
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

        // $82:D7CA publishes the hull. $80:D55D uses the position after
        // the hull has moved, even on the visit preceding reappearance.
        if (publish && Ship is { Alive: true, MarkedToRemove: false } hull)
            follow?.PublishHeldAnchor(hull, HullPivot);
    }
}
