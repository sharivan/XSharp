using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.TunnelRhinoControl;

namespace XSharp.Bosses.X3;

/// <summary>Flat foreground probes for event $55 and projectile $26 in stage pixels.</summary>
public static class TunnelRhinoTerrain
{
    // $3F:E6D3 selects $86:EC87. Both combat and terrain are centered three pixels above the origin.
    public static Terrain ResolveBody(Vector proposed, Vector velocity, Func<int, int, CollisionData> materialAt) =>
        Probe(proposed + (0, -3), velocity, 30, 26, 4, materialAt);

    // $08:AC10, $08:ACF6 and $08:AD70 select the descriptor before the first moving probe.
    public static Terrain ResolveDrill(Drill drill, Func<int, int, CollisionData> materialAt) => drill.Kind switch
    {
        DrillKind.Carry => Probe(drill.Origin, drill.Velocity, 8, 16, 8, materialAt), // $86:EFCC
        DrillKind.Spread when drill.Number != 1 =>
            Probe(drill.Origin, drill.Velocity, 8, 8, 4, materialAt), // $86:EFB8
        _ => Probe(drill.Origin, drill.Velocity, 12, 8, 4, materialAt) // $86:EFC2
    };

    private static Terrain Probe(Vector center, Vector velocity, int radiusX, int radiusY, int inset,
        Func<int, int, CollisionData> materialAt)
    {
        var hit = X3FlatTerrain.Probe(center, velocity, radiusX, radiusY, inset, false, materialAt);
        return new((hit.Flags & 4) != 0, (hit.Flags & 3) != 0, hit.Position - center, (hit.Flags & 8) != 0);
    }
}
