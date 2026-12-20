using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Event $56 on the flat foreground in the Safari Park and Doppler rooms.</summary>
public static class NeonTigerTerrain
{
    public readonly record struct Contact(Vector Origin, bool Floor, bool Ceiling, bool Wall);

    /// <summary>Probe after movement. Flight is the actor's +$2F latch and suppresses
    /// the normal four-pixel floor tolerance, including on descending legs.</summary>
    public static Contact Resolve(Vector position, Vector velocity, bool flight,
        Func<int, int, CollisionData> materialAt)
    {
        // $13:DD7F selects $06:ECA1. Only the second descriptor (+5) applies here.
        var hit = X3FlatTerrain.Probe(position, velocity, 14, 24, 4, flight, materialAt);
        return new(hit.Position, (hit.Flags & 4) != 0, (hit.Flags & 8) != 0, (hit.Flags & 3) != 0);
    }
}
