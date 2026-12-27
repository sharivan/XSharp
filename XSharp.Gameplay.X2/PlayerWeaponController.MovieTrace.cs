using XSharp.Engine.Demos;
using XSharp.Engine.Entities;

namespace XSharp.Gameplay.X2;

public sealed partial class PlayerWeaponController : IMovieActorSource
{
    object? IMovieActorSource.DescribeMovieActor(Entity actor)
    {
        if (ReferenceEquals(actor, this) && movieAnimation != null)
            return new { x2PlayerAnimation = movieAnimation.Observe() };
        bool facingRight = actor.Direction == XSharp.Engine.Direction.RIGHT;
        if (actor is NativeBuster weapon)
        {
            var state = weapon.OriginalState;
            return new
            {
                dispatch = state.Id, facingRight,
                controller = new
                {
                    state.Routine, state.State, state.Substate, state.PoseIndex,
                    state.AnimationRemaining, state.AnimationFlags, state.AnimationFrame, state.AnimationScript
                }
            };
        }
        if (actor is NativeWallSlideDust effect)
            return new
            {
                facingRight, controller = effect.OriginalState,
                producer = effect is NativeImpactSpark spark ? spark.WeaponSlotAddress : (ushort?)null
            };
        return null;
    }
}
