using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class PlayerTerrainSmoke
{
    public static int Run(BaseEngine engine, Action<XSharp.Engine.Keys> input)
    {
        // Fixed locations also catch missing or misclassified cells on re-export.
        var (x, y, expected, dx, dy) = (engine.CurrentGame, engine.CurrentStage) switch
        {
            (OriginalGame.X1, 2) => (5384, 432, CollisionData.MUD, 0, 32),
            (OriginalGame.X1, 4) => (4680, 400, CollisionData.RIGHT_CONVEYOR, 128, 0),
            (OriginalGame.X2, 6) => (648, 640, CollisionData.SLIPPERY_SLOPE_0_8, 1016, 512),
            (OriginalGame.X3, 1) => (1976, 944, CollisionData.LEFT_CONVEYOR, -128, 0),
            (OriginalGame.X3, 2) => (3848, 432, CollisionData.SLIPPERY_BORDER_FLOOR, 0, 0),
            _ => throw new ArgumentException("Use X1/02, X1/04, X2/06, X3/01 or X3/02.")
        };
        void Drive(XSharp.Engine.Keys keys, int ticks)
        {
            input(keys);
            for (int i = 0; i < ticks; i++) BaseEngine.RunSingleFrame();
        }

        Drive(XSharp.Engine.Keys.NONE, 300);
        var cell = new Vector(x, y) + Consts.WORLD_OFFSET;
        var actual = engine.World.ForegroundLayout.GetMapFrom(cell)?.CollisionData;
        if (actual != expected)
            throw new InvalidOperationException($"Expected {expected} at {cell}, got {actual}.");

        var player = engine.Player;
        player.GodMode = true;
        engine.NoCameraConstraints = true;
        engine.Camera.FocusOn = null!;
        engine.Camera.SetOrigin((x, y), false);
        player.Velocity = Vector.NULL_VECTOR;
        int height = expected == CollisionData.SLIPPERY_SLOPE_0_8 ? 4 : 0;
        player.Origin = cell + (0, height - (player.CollisionBox.Bottom - player.Origin.Y));
        var start = player.Origin;
        BaseEngine.RunSingleFrame();
        var delta = player.Origin - start;
        if (delta != new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(dy)))
            throw new InvalidOperationException($"{expected} at {start} moved {delta}, expected ({dx},{dy}) subpixels.");

        if (expected == CollisionData.SLIPPERY_BORDER_FLOOR)
        {
            Drive(XSharp.Engine.Keys.RIGHT, 8);
            Drive(XSharp.Engine.Keys.NONE, 4);
            start = player.Origin;
            BaseEngine.RunSingleFrame();
            delta = player.Origin - start;
            BaseEngine.RunSingleFrame();
            if (delta.X <= 0 || player.Origin.X - start.X != delta.X * 2 - FixedSingle.FromSubpixels(15))
                throw new InvalidOperationException($"Ice release at {start} moved {delta}, then reached {player.Origin}.");
        }
        Console.WriteLine($"PASS {engine.CurrentGame}/{engine.CurrentStage} {expected} at {cell}, delta={delta}");
        return 0;
    }
}
