using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

internal static class WindTurbineSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var turbine = engine.Entities.OfType<WindTurbine>().Single();
        var placements = engine.Entities.OfType<ScrollingOverlay>().ToArray();
        if (placements.Length != 3) throw new InvalidOperationException("Expected three snow placements.");
        var snow = placements.Single(actor => actor.Origin.X == 3968);
        var player = engine.Player;
        var layout = engine.World.ForegroundLayout;
        player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.NoCameraConstraints = true;

        void Move(int x, int frames)
        {
            player.Origin = (x, 864);
            engine.Camera.SetOrigin((x, 864), false);
            for (int i = 0; i < frames; i++) BaseEngine.RunSingleFrame();
        }

        void Check(int x, int y, int expected)
        {
            var point = new Vector(x, y) + Consts.WORLD_OFFSET;
            var actual = layout.GetMapFrom(point);
            if (actual != engine.ResolveLevelMap("ForegroundTilemap", expected))
                throw new InvalidOperationException($"Turbine map at ({x},{y}) expected {expected}, got {actual?.ID}.");
        }

        // Snow has an earlier column and a separate activation rectangle.
        Move(3808, 2);
        Move(3840, 4);
        if (!snow.Alive || snow.Visible || turbine.Alive)
            throw new InvalidOperationException($"Unexpected column activation. Snow={snow.Alive}, turbine={turbine.Alive}.");
        // The scanner admits the event when the camera's right edge crosses 4096.
        Move(3936, 2);
        Move(3968, 4);
        Move(4096, 4);
        if (!turbine.Alive || turbine.WindActive || turbine.Visible)
            throw new InvalidOperationException($"Turbine event should wait at the entrance. Alive={turbine.Alive}, active={turbine.WindActive}.");
        Move(4096, 106);
        if (!snow.Visible) throw new InvalidOperationException("Snow did not reach its active phase.");
        Move(4992, 4); // Both right-hand event placements are in this column.
        Move(5072, 4);
        if (placements.Count(actor => actor.Alive || actor.Spawning) != 1 || !snow.Visible)
            throw new InvalidOperationException("Right-hand placements duplicated or restarted the running overlay.");
        Move(4248, 4);
        if (!turbine.Alive || turbine.WindActive)
            throw new InvalidOperationException("Turbine activated outside its housing range.");
        Move(4249, 1);
        if (!turbine.WindActive || turbine.Origin.RoundToFloor() != new Vector(4408, 912))
            throw new InvalidOperationException($"Turbine did not move to its native housing. Origin={turbine.Origin}.");
        var gust = engine.Entities.OfType<WindTurbineGust>().Single();
        Move(4408, 2);
        if (!gust.Visible || gust.Origin.RoundToFloor() != new Vector(4408, 872) || gust.CurrentAnimation.CurrentFrame != 1)
            throw new InvalidOperationException($"Unexpected turbine gust at {gust.Origin}.");
        if (!player.InUpdraft || player.Origin.Y != 852)
            throw new InvalidOperationException($"Wrong lift at the fan. Player={player.Origin}.");
        for (int i = 0; i < 9; i++)
            Check(4384 + 16 * (i % 3), 880 + 16 * (i / 3), 77 + i);
        player.Hurt(turbine, turbine.Health);
        if (turbine.MarkedToRemove || !player.InUpdraft || turbine.Health != 0)
            throw new InvalidOperationException("A lethal hit should schedule the destruction update.");
        Check(4384, 880, 77);
        BaseEngine.RunSingleFrame();
        if (engine.Entities.OfType<WindTurbineFragment>().Count() != 4)
            throw new InvalidOperationException("Expected four turbine fragments.");
        if (player.InUpdraft || turbine.Alive)
            throw new InvalidOperationException("Turbine remained active after destruction.");
        for (int i = 0; i < 9; i++)
            Check(4384 + 16 * (i % 3), 880 + 16 * (i / 3), i < 6 ? 0 : 89 + i - 6);
        Check(4368, 880, 518);
        Check(4432, 912, 148);
        Check(4400, 928, 87);
        if (!snow.Visible) throw new InvalidOperationException("Killing the turbine skipped the snow fade.");
        Move(4408, 34);
        if (engine.Entities.OfType<WindTurbineGust>().Any(g => g.Alive))
            throw new InvalidOperationException("Gust survived after the turbine was destroyed.");
        if (snow.Visible) throw new InvalidOperationException("Snow never faded after turbine destruction.");
        Move(4408, 70);
        if (snow.Alive || snow.SpawnOnNear) throw new InvalidOperationException("Snow did not retire permanently.");
        Move(3584, 4);
        Move(3840, 4);
        Move(3968, 4);
        Move(4096, 4);
        Move(4408, 110);
        Move(4992, 4);
        Move(5120, 4);
        if (placements.Any(actor => actor.Alive || actor.SpawnOnNear || actor.Visible))
            throw new InvalidOperationException("Re-entry restarted the snow.");
        if (turbine.Alive || turbine.Spawning || player.InUpdraft)
            throw new InvalidOperationException("Re-entering the event recreated the destroyed turbine.");
        Console.WriteLine("Buffalo turbine activation, gust, lift, debris, destruction, snow fade, nine foreground writes and re-entry passed.");
        return 0;
    }
}
