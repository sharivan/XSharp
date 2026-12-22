using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X3Water
{
    // $01:F696 integrates first. When the high byte reaches two the
    // acceleration stops, but the fraction survives until byte three.
    public static Vector StepBubble(ref int vx, ref int vy, ref int drag, ref int lift)
    {
        vx -= drag;
        vy += lift;
        var delta = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        if (vy >= 512)
        {
            lift = 0;
            if (vy >= 768) vy = 512;
        }
        if ((vx & 0xFFF0) == 0) vx = drag = 0;
        return delta;
    }

    // $01:F6DD probes the post-integration position three pixels above
    // the center. $02:D636 tests integer origins against the effect view.
    public static bool CanSubmitBubble(BaseEngine engine, Vector origin)
    {
        var material = engine.World.ForegroundLayout.GetMapAtCell((origin.Y.Floor() - 3) >> 4, origin.X.Floor() >> 4)?.CollisionData;
        return material is CollisionData.WATER or CollisionData.WATER_SURFACE &&
            (engine.Camera is not { } camera || X3WeaponArea.Contains(origin, engine.EffectCameraLeftTop,
                camera.Width.Floor(), camera.Height.Floor(), 32));
    }

    // $02:DF16 uses the scroll position, not the actor's X.
    public static int? Surface(int stage, int cameraX, bool enabled) => !enabled ? null : stage switch
    {
        4 => 0x3C0,
        11 => cameraX < 0x1000 ? 0x830 : 0x200,
        _ => null
    };
}
