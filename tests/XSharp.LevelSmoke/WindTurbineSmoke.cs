using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

internal static class WindTurbineSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var turbine = engine.Entities.OfType<WindTurbine>().Single();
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

        // The scanner admits the event when the camera's right edge crosses 4096.
        Move(3936, 2);
        Move(3968, 4);
        Move(4096, 4);
        if (!turbine.Alive || turbine.WindActive || turbine.Visible)
            throw new InvalidOperationException($"Turbine event should wait at the entrance. Alive={turbine.Alive}, active={turbine.WindActive}.");
        Move(4248, 4);
        if (!turbine.Alive || turbine.WindActive)
            throw new InvalidOperationException("Turbine activated outside its housing range.");
        Move(4249, 1);
        if (!turbine.WindActive || turbine.Origin.RoundToFloor() != new Vector(4408, 912))
            throw new InvalidOperationException($"Turbine did not move to its native housing. Origin={turbine.Origin}.");
        Move(4408, 2);
        if (!player.InUpdraft || player.Origin.Y != 852)
            throw new InvalidOperationException($"Wrong lift at the fan. Player={player.Origin}.");
        for (int i = 0; i < 9; i++)
            Check(4384 + 16 * (i % 3), 880 + 16 * (i / 3), 77 + i);
        player.Hurt(turbine, turbine.Health);
        if (turbine.MarkedToRemove || !player.InUpdraft || turbine.Health != 0)
            throw new InvalidOperationException("A lethal hit should schedule the destruction update.");
        Check(4384, 880, 77);
        BaseEngine.RunSingleFrame();
        if (player.InUpdraft || turbine.Alive)
            throw new InvalidOperationException("Turbine remained active after destruction.");
        for (int i = 0; i < 9; i++)
            Check(4384 + 16 * (i % 3), 880 + 16 * (i / 3), i < 6 ? 0 : 89 + i - 6);
        Check(4368, 880, 518);
        Check(4432, 912, 148);
        Check(4400, 928, 87);
        Move(3584, 4);
        Move(3968, 4);
        Move(4096, 4);
        Move(4408, 4);
        if (turbine.Alive || turbine.Spawning || player.InUpdraft)
            throw new InvalidOperationException("Re-entering the event recreated the destroyed turbine.");
        Console.WriteLine("Buffalo turbine activation, lift, destruction, nine foreground writes and re-entry passed.");
        return 0;
    }
}
