using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

/// <summary>$03:F5E8. Each marker gets one small-effect visit, even if
/// the singleton is already occupied. It cannot update the body in that pass.</summary>
public sealed class RideChaserRequest : Entity, IX2CameraEffectPlacement, IMovieActorState
{
    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<RideChaser>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    internal static Entity PlaceMarker(BaseEngine engine, Vector origin)
    {
        var marker = engine.Entities.Create<RideChaserRequest>(new { Origin = origin }).Target;
        marker.Place();
        return marker;
    }

    public override bool UpdateAfterCamera => true;
    object IMovieActorState.DescribeMovieActor() => new
    {
        pool = "scene", dispatch = 0x35, subtype = 0x40,
        ownedSlots = CameraEventSlotAddress == 0 ? null : new[] { CameraEventSlotAddress }
    };
    public override int ControllerPriority => 200 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1818) / 32);
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FreezingSprites) return;
        if (Engine.Entities.Count < Consts.MAX_ENTITIES && !RabbitRideArmor.SlotOccupied(Engine))
        {
            var pool = SnesObjectPoolController.X2Vehicle(Engine);
            if (!Engine.UseOriginalObjectSlots || pool?.Pool.HasFree == true)
            {
                var bike = Engine.Entities.Create<RideChaser>().Target;
                bike.Origin = PixelOrigin;
                if (pool != null) bike.ReserveVehicle(pool);
                bike.Spawn();
            }
        }
        RetireForProximity();
    }
}
