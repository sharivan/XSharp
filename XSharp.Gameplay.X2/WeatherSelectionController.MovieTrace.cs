using XSharp.Engine.Demos;

namespace XSharp.Gameplay.X2;

public sealed partial class WeatherSelectionController : IMovieActorState
{
    object IMovieActorState.DescribeMovieActor()
    {
        bool known = transition.AppliedWeather.HasValue;
        return new
        {
            region = Region == byte.MaxValue ? (byte?)null : Region,
            action = known ? transition.Action : (byte?)null,
            phase = known ? transition.Phase : (byte?)null,
            transition = known ? this.transition.Transition : (byte?)null,
            hold = known ? transition.Hold : (byte?)null
        };
    }
}
