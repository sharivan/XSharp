using XSharp.Engine.Collision;

namespace XSharp.Bosses.X2;

public static class WheelGatorTerrain
{
    public readonly record struct Result(int X256, int Y256, bool Ground, bool Wall);

    public const int RadiusY = 22;
    public static int RadiusX(WheelGatorShape shape) => shape == WheelGatorShape.Jump ? 1 : 22;
    public static int Inset(WheelGatorShape shape) => shape == WheelGatorShape.Jump ? 0 : 6;

    // $03:C0B8 runs $08:CD5E only after the gravity step. The controller
    // adds its strict camera-top + 181 fallback to the corrected Y.
    public static Result Resolve(WheelGatorControl body, Func<int, int, CollisionData> materialAt) =>
        Resolve(body.Shape, body.X256, body.Y256, body.Horizontal, body.Upward, materialAt);

    public static Result Resolve(WheelGatorShape shape, int x256, int y256, int horizontal, int upward,
        Func<int, int, CollisionData> materialAt)
    {
        var hit = X2FlatTerrain.Resolve(x256, y256, x256 - horizontal, y256 + upward,
            upward, 0, 0, RadiusX(shape), RadiusY, Inset(shape), materialAt);
        return new(hit.X256, hit.Y256, hit.Floor, hit.Wall);
    }

    // $03:BDC8 sets +$29 to DB/25 and +$2A to zero for $08:CB5C.
    // Every nonzero byte stops the charge. Only $3E skips the grind.
    public static byte DrillTile(WheelGatorControl body, Func<int, int, CollisionData> materialAt) =>
        DrillTile(body.X, body.Y, body.FacingRight, materialAt);

    public static byte DrillTile(int x, int y, bool right, Func<int, int, CollisionData> materialAt) =>
        (byte)materialAt(x + (right ? 37 : -37), y);
}
