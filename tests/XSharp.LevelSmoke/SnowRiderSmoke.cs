using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class SnowRiderSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string file)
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
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine);
        int iceIndex = pellet.Index;
        pool?.ReserveX3Projectile(pellet);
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
        if (player.InputLocked || pellet.Alive != engine.UseOriginalObjectSlots || pieces.Length != 3 ||
            pieces.Any(p => !p.Alive || p.Visible || p.CurrentAnimation.CurrentFrame != 7))
            throw new InvalidOperationException("The release did not initialize three ice fragments.");
        if (pool != null && (pellet.Visible || !pool.Pool.TryGetOwnedSlot(pellet.Index, out _)))
            throw new InvalidOperationException("The hidden pellet must still occupy its slot during shattering.");
        for (int tick = 1; tick <= 2; tick++)
        {
            BaseEngine.RunSingleFrame();
            if (tick == 1 && (pellet.Alive && !pellet.MarkedToRemove || pool?.Pool.TryGetOwnedSlot(iceIndex, out _) == true))
                throw new InvalidOperationException("The next dispatch did not release the ice slot.");
            if (pieces.Count(p => p.Visible) != (tick == 1 ? 2 : 1) ||
                pieces.Any(p => p.CurrentAnimation.CurrentFrame != 7))
                throw new InvalidOperationException($"Unexpected shatter display on tick {tick}.");
        }
        for (int tick = 0; tick < 120 && pieces.Any(p => p.Alive); tick++)
            BaseEngine.RunSingleFrame();
        if (pieces.Any(p => p.Alive))
            throw new InvalidOperationException("Snow Rider fragments outlived their camera range.");
        CheckPilotHit(engine);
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
        input(Keys.NONE);
        CheckMountedRoute(engine, file, StageVariant.Original);
        CheckMountedRoute(engine, file, StageVariant.CatfishDefeated);
        Console.WriteLine($"Snow Rider freeze, release, fragments, pilot hit, continuing flight and trail passed (native slots {engine.UseOriginalObjectSlots}).");
        return 0;
    }

    private static void CheckMountedRoute(BaseEngine engine, string file, StageVariant variant)
    {
        engine.LoadLevel(LevelDefinition.FromFile(file, variant), 0);
        for (int i = 0; i < 600 && engine.Player is not { Alive: true, Landed: true, InputLocked: false }; i++)
            BaseEngine.RunSingleFrame();
        var player = engine.Player;
        player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        // Enter the column containing event $3C:D7BC via the real spawner.
        var rider = engine.Entities.OfType<SnowRider>().Single(r => r.Origin == new Vector(5168, 910));
        player.Origin = (4992, 910);
        engine.Camera.LeftTop = (4864, 800);
        BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (4896, 800); // Right edge enters the $1420 event column.
        BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (4992, 800);
        for (int tick = 0; tick < 200; tick++)
        {
            BaseEngine.RunSingleFrame();
            if (!rider.Alive || rider.ControllerAge == 0)
                continue;
            // $07:DFE0 probes (5023,920) at movement 45. Both layouts
            // have the same obstruction. The firing clock keeps running.
            int age = rider.ControllerAge;
            var expected = new Vector(5168 - 2.5 * System.Math.Min(45, age), 910);
            if (rider.Origin != expected)
                throw new InvalidOperationException($"Buffalo {variant} rider age {age}: {rider.Origin} vs {expected}.");
            if (age == 174)
            {
                Console.WriteLine($"Buffalo {variant}: 45 moves, 129 waits at {rider.Origin}.");
                return;
            }
        }
        throw new InvalidOperationException($"Buffalo {variant} rider did not complete the route. Age {rider.ControllerAge}, position {rider.Origin}, camera {engine.Camera.LeftTop}.");
    }

    private static void CheckPilotHit(BaseEngine engine)
    {
        var player = engine.Player;
        var health = player.Health;
        SnowRiderPilot pilot = engine.Entities.Create<SnowRiderPilot>();
        pilot.Origin = player.Origin + (52, 4);
        pilot.Spawn();
        for (int tick = 0; tick < 100 && player.Health == health; tick++)
            BaseEngine.RunSingleFrame();
        var bullet = engine.Entities.OfType<SnowRiderPilotBullet>().SingleOrDefault();
        if (player.Health != health - 2 || bullet is not { Alive: true, MarkedToRemove: false })
            throw new InvalidOperationException($"Expected a 2 HP pilot hit with a surviving bullet. HP {health} -> {player.Health}, pilot age {pilot.ControllerAge}, bullet {bullet?.Origin}.");
        var impact = bullet.Origin;
        BaseEngine.RunSingleFrame();
        if (player.Health != health - 2 || !bullet.Alive || bullet.MarkedToRemove || bullet.Origin != impact + (-3, 0))
            throw new InvalidOperationException("The pilot bullet did not continue through player immunity.");
        pilot.Kill();

        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine);
        if (pool == null) return;
        int bulletIndex = bullet.Index;
        for (int tick = 0; tick < 66 && bullet.Alive && bullet.FrameCounter < 65; tick++)
            BaseEngine.RunSingleFrame();
        if (!bullet.Alive || bullet.MarkedToRemove || bullet.FrameCounter != 65)
            throw new InvalidOperationException("The pilot bullet disappeared before its last movement.");
        var last = bullet.Origin;
        BaseEngine.RunSingleFrame();
        if (bullet.Visible || bullet.Origin != last || !pool.Pool.TryGetOwnedSlot(bulletIndex, out _))
            throw new InvalidOperationException("Expected an invisible stationary bullet in the terminal slot.");
        BaseEngine.RunSingleFrame();
        if (pool.Pool.TryGetOwnedSlot(bulletIndex, out _))
            throw new InvalidOperationException("The bullet slot was not freed after the terminal update.");
    }
}
