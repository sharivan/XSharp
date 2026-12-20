using XSharp.Engine.Collision;
using Body = XSharp.Bosses.X2.CrystalSnailControl;
using Motion = XSharp.Bosses.X2.CrystalSnailControl.Motion;
using Phase = XSharp.Bosses.X2.CrystalSnailControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>X2 $08:CD5E for the stage 06 and rematch arenas. The host calls
/// this after SweepTerrain and feeds corrected coordinates to the next turn.</summary>
public static class CrystalSnailTerrain
{
    public readonly record struct Result(Motion Corrected, bool Grounded, bool Wall, bool Ceiling, bool Flight);

    public static Result Resolve(Body body, Motion previous, Func<int, int, CollisionData> materialAt,
        bool previousFlight = false, Phase? previousState = null)
    {
        // +$2F is set at $07:B443 and on each $07:B87E dispatch. The
        // final bounce clears it at $07:B5C2. A floor correction also clears it.
        bool flight = body.State != Phase.Pause &&
            (previousFlight || body.State == Phase.Drop || (previousState ?? body.State) == Phase.Dive);
        var box = CrystalSnailContact.CollisionBox(body);
        var motion = body.Position;
        var hit = X2FlatTerrain.Resolve(motion.X, motion.Y, previous.X, previous.Y, motion.Upward,
            0, 0, box.Width.Floor() / 2, box.Height.Floor() / 2, 5, materialAt, flight);
        // The floor helper at $08:D242 writes the integer position but leaves
        // the incoming speed available for $07:B5AE on the next update.
        return new(motion with { X = hit.X256 & 0xFFFFFF, Y = hit.Y256 & 0xFFFFFF },
            hit.Floor, hit.Wall, hit.Ceiling, flight && !hit.Floor);
    }
}
