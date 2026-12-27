using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;

namespace XSharp.Enemies.X1;

public sealed partial class RoadAttackerCarrier : IMovieActorState, IMovieActorSource
{
    // The carrier drives both the ally and the HDMA dialogue task.
    // Read their controls only from the current owning references.
    object IMovieActorSource.DescribeMovieActor(Entity actor)
    {
        if (actor is XSharp.NPCs.X1.Zero support && ally?.Target == actor && rescue != null)
            return new
            {
                image = support.IntroImage, submitted = support.IntroSubmitted,
                action = rescue.AllyPhase, step = rescue.AllyStep, wait = rescue.AllyWait, support.SpeechRemaining
            };
        if (actor is not Dialogue || conversation?.Target != actor || WindowState is not { } state)
            return null;
        return new { window = state.Phase.ToString(), state.IntroFarewell, state.HalfWidth, state.HalfHeight };
    }

    // The carrier is a logical BG2 controller. Its slot's +$0E is a count
    // of retired vehicles. During page loads there is no flight state yet.
    object IMovieActorState.DescribeMovieActor() => new
    {
        retired, EngineTimer,
        // $88:95A2 requests the wait before the next camera pin. The
        // passenger can finish while the music transfer still holds X.
        playerHold = !Rescuing && motion is { Phase: 10, Step: >= 4 and <= 14 } && Engine.Player?.IsEncounterHeldBy(this) == true
            ? motion.CameraLeft < 0 ? "Request" : "Waiting"
            : null,
        phase = motion?.Phase, step = motion?.Step,
        horizontal = motion?.Horizontal, bob = motion?.Bob,
        turn = motion?.TurnTimer, drop = motion?.DropTimer, finished = motion?.Finished
    };
}

public sealed partial class RoadAttacker : IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = motion?.Phase, step = motion?.Step,
        script = motion == null ? null : new
        {
            image = motion.Wheels.Frame, motion.Wheels.Remaining,
            cursor = motion.Wheels.ScriptAddress, motion.Wheels.Flags
        }
    };
}

internal sealed partial class RoadAttackerPassenger : IMovieActorState
{
    // The native pose is split across several host layers. The main
    // animation's frame index does not identify the native image.
    object IMovieActorState.DescribeMovieActor() => new
    {
        image = PoseImage, remaining = PoseTicks, flashCooldown, recoil = Combat?.Recoil,
        action = Combat?.Phase ?? arrivalAction, step = Combat?.Step ?? arrivalStep,
        submitted = Visible && !submissionSuspended
    };
}

internal sealed partial class IntroArmorTrail : IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new { Jump, Image, Remaining, Cursor, Flags };
}

internal sealed partial class IntroArmorFlash : IMovieActorState
{
    object IMovieActorState.DescribeMovieActor() => new
    {
        image = animation.Frame, animation.Remaining, cursor = animation.ScriptAddress, animation.Flags
    };
}
