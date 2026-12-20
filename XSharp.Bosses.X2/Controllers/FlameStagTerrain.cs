using XSharp.Engine.Collision;
using Body = XSharp.Bosses.X2.FlameStagControl;
using Shot = XSharp.Bosses.X2.FlameStagProjectile;

namespace XSharp.Bosses.X2;

/// <summary>X2 flat foreground probes for the Volcano and rematch rooms. Coordinates
/// in control records are Q8, while material lookup uses integer world pixels.</summary>
public static class FlameStagTerrain
{
    public static Body.Contact Resolve(Body.Probe probe, Func<int, int, CollisionData> materialAt)
    {
        // $06:D044/D04E/D058/D062. All four hurtboxes share the same terrain half.
        var hit = X2FlatTerrain.Resolve(probe.X256, probe.Y256, probe.PreviousX256, probe.PreviousY256,
            probe.Upward, 0, 5, 10, 19, 6, materialAt);
        return new(hit.X256, hit.Y256, hit.Wall, hit.Floor);
    }

    // $04:C848..C85E samples the raw material after integration, before fall
    // limiting and body correction. This is separate from the player attachment.
    public static bool SolidBelowGrab(int x, int y, Func<int, int, CollisionData> materialAt) =>
        materialAt(x, y + 40) != CollisionData.NONE;

    public static Shot.Collision ResolveProjectile(Shot.Probe probe, Func<int, int, CollisionData> materialAt)
    {
        // $06:E10E/E118 use identical combat and terrain bounds with a three-pixel inset.
        var box = probe.Box;
        var hit = X2FlatTerrain.Resolve(probe.X256, probe.Y256, probe.X256 - probe.Horizontal, probe.Y256 + probe.Upward,
            probe.Upward, box.Center.X.Floor(), box.Center.Y.Floor(), box.Width.Floor() / 2, box.Height.Floor() / 2,
            3, materialAt);
        return new(hit.X256, hit.Y256, hit.Wall, hit.Floor, hit.Ceiling);
    }
}
