using XSharp.Engine.Demos;

namespace XSharp.Objects.X1;

public sealed partial class RideArmor : IMovieActorState
{
    object IMovieActorState.DescribeMovieActor()
    {
        if (Rider is not { } player)
            return null;
        RideArmorRider pilot = riderSprite;
        if (!ReferenceEquals(pilot?.Owner, this))
            pilot = null;
        return new
        {
            mounted = Control.Mounted, rider = player.Index,
            pilot = pilot?.Index, pilotScript = pilot?.MovieScript
        };
    }
}

internal sealed partial class RideArmorRider
{
    // $81:8E75 advances the pilot independently of the vehicle. A pending
    // sprite has not selected its first cell yet. Reading never advances it.
    internal object MovieScript => Alive && !Spawning && !MarkedToRemove
        ? new { image = clock.Frame, remaining = clock.Remaining, cursor = clock.Pointer }
        : null;
}
