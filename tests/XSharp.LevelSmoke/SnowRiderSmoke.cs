using XSharp.Enemies.X3;
using XSharp.Engine;
using Keys = XSharp.Engine.Keys;

internal static class SnowRiderSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        var player = engine.Player;
        for (int i = 0; i < 180 && player.IsDamageImmune; i++)
            BaseEngine.RunSingleFrame();
        if (!player.Landed || player.InputLocked || player.IsDamageImmune)
            throw new InvalidOperationException("Expected a controllable player at the Buffalo checkpoint.");

        // Inject only the projectile. The normal entity loop resolves contact and processes input.
        var origin = player.Origin;
        var health = player.Health;
        SnowRiderPellet pellet = engine.Entities.Create<SnowRiderPellet>();
        pellet.Origin = origin;
        pellet.Spawn();
        BaseEngine.RunSingleFrame();
        if (!player.IsEncounterHeldBy(pellet) || pellet.CurrentAnimation.CurrentFrame != 3 || pellet.IceTimer != 30)
            throw new InvalidOperationException("The pellet failed to enter the first ice pose.");

        for (int tick = 1; tick <= 60; tick++)
        {
            bool press = tick <= 30 || (tick - 30) % 4 == 2;
            input(press ? Keys.RIGHT | Keys.JUMP | Keys.SHOT : Keys.NONE);
            BaseEngine.RunSingleFrame();
            if (player.Health != health || player.Origin != origin || player.Shooting)
                throw new InvalidOperationException($"X moved, fired or lost health on ice turn {tick}.");
            if (tick < 60 && (!player.IsEncounterHeldBy(pellet) || !player.InputLocked))
                throw new InvalidOperationException($"X escaped early on ice turn {tick}.");
            if (tick == 30 && (pellet.IceTimer != 30 || pellet.IcePresses != 0 || pellet.CurrentAnimation.CurrentFrame != 6))
                throw new InvalidOperationException("A held chord must restart the escape window without restarting the animation.");
        }

        if (player.InputLocked || !pellet.Alive || engine.Entities.OfType<SnowRiderFragment>().Any())
            throw new InvalidOperationException("Release should precede the fragment update.");
        input(Keys.NONE);
        BaseEngine.RunSingleFrame();
        var pieces = engine.Entities.OfType<SnowRiderFragment>().ToArray();
        if (player.InputLocked || pellet.Alive || pieces.Length != 3 ||
            pieces.Any(p => !p.Alive || p.Visible || p.CurrentAnimation.CurrentFrame != 7))
            throw new InvalidOperationException("The release did not initialize three ice fragments.");
        for (int tick = 1; tick <= 2; tick++)
        {
            BaseEngine.RunSingleFrame();
            if (pieces.Count(p => p.Visible) != (tick == 1 ? 2 : 1) ||
                pieces.Any(p => p.CurrentAnimation.CurrentFrame != 7))
                throw new InvalidOperationException($"Unexpected shatter display on tick {tick}.");
        }
        for (int tick = 0; tick < 120 && pieces.Any(p => p.Alive); tick++)
            BaseEngine.RunSingleFrame();
        if (pieces.Any(p => p.Alive))
            throw new InvalidOperationException("Snow Rider fragments outlived their camera range.");
        // Exercise the emitter with the actual common sheet loaded by this level.
        player.NoClip = true;
        SnowRider rider = engine.Entities.Create<SnowRider>();
        rider.Origin = player.Origin + (36, -48);
        rider.Spawn();
        X3MovementTrail? trail = null;
        for (int tick = 0; tick < 155 && trail == null; tick++)
        {
            BaseEngine.RunSingleFrame();
            trail = engine.Entities.OfType<X3MovementTrail>().FirstOrDefault(p => p.Alive);
        }
        if (trail == null || trail.SpriteSheetName != "X Effects" || trail.CurrentAnimationName != "WallSlideEffect")
            throw new InvalidOperationException("The mounted Snow Rider failed to start a movement trail.");
        int terminalTicks = 0;
        for (int tick = 0; tick < 26 && trail.Alive; tick++)
        {
            // Sprite.Render skips pending removals one update before the resources are released.
            if (!trail.MarkedToRemove && trail.Visible && trail.CurrentAnimation is { Mirrored: true, CurrentFrame: 20 })
                terminalTicks++;
            BaseEngine.RunSingleFrame();
        }
        if (trail.Alive || terminalTicks != 3)
            throw new InvalidOperationException("The trail did not finish on the mirrored sparse smoke frame.");
        Console.WriteLine("Snow Rider freeze, escape, three ice fragments and the vehicle trail passed.");
        return 0;
    }
}
