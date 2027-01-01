using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

// Stage 09, placement 47. $88:EBBA tests player X before the armor
// progress byte, even if the two conditions first become true together.
public sealed class X1FortressCorridor : Entity, IX1CameraEventController, IMovieActorState
{
    private bool requestedGroup;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 300 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1D08) / 16);
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new { requestedGroup };

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = requestedGroup = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.Player is not { Alive: true } player)
            return;

        if (player.PixelOrigin.X >= Origin.X)
        {
            var bounds = Engine.CameraConstraintsBox;
            // $1E60 is the maximum left scroll, not the world-space right edge.
            Engine.SetCameraConstraints(Origin, Array.Empty<Vector>(), new CameraConstraintRequest(
                bounds.Left, 0xF00 + Engine.Camera.Width, bounds.Top, bounds.Bottom, CameraConstraintEdges.Right));
            Kill();
        }
        else if (!requestedGroup && X1FortressEncounter.For(Engine).Progress == 2)
        {
            requestedGroup = true;
            Engine.ObjectTile = 10;
        }
    }
}
