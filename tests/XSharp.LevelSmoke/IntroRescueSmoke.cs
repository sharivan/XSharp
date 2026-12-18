using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Enemies.X1;
using XSharp.Graphics.X1;
using XSharp.NPCs.X1;
using Keys = XSharp.Engine.Keys;

internal static class IntroRescueSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        var player = engine.Player;
        var carrier = engine.Entities.OfType<RoadAttackerCarrier>().Single();
        var events = new List<string>();
        var poses = new List<ZeroPose>();
        var deliveries = new Dictionary<RoadAttackerClamp, HashSet<int>>(ReferenceEqualityComparer.Instance);
        var panels = new HashSet<Dialogue>(ReferenceEqualityComparer.Instance);
        int frame = 0;
        void Record(string name)
        {
            events.Add(name);
            Console.WriteLine($"{frame} {name}");
        }
        carrier.BossArrival += _ => Record("arrival");
        carrier.PassengerLanded += _ => Record("landed");
        carrier.EncounterReady += _ => Record("fight");
        carrier.ReadyToBoard += _ => Record("boarding");
        carrier.Departed += _ => Record("departed");
        carrier.EncounterEnded += _ => Record("ended");
        engine.LevelLoading += _ => Record("reload");

        // Start before the carrier trigger. Survive contact with the cars,
        // then present a low-HP target to the actual stun shot.
        engine.PlayerGodMode = true;
        player.Origin = (6624, 430);
        engine.Camera.SetOrigin(player.Origin);
        Zero? support = null;
        bool approaching = true, battle = false, captured = false, teleported = false;
        for (; frame < 6000; frame++)
        {
            if (!battle && events.Contains("arrival"))
            {
                battle = true;
                engine.PlayerGodMode = false;
                player.Health = 2;
            }
            if (engine.Player != player || !player.Alive || player.Dying)
                throw new InvalidOperationException($"Unexpected player loss at {frame}.");
            captured |= player.IsCaptured;
            teleported |= player.Teleporting;
            var panel = engine.Entities.OfType<Dialogue>().SingleOrDefault(d => d.Active);
            if (panel != null && panels.Add(panel))
                Record(player.IsCaptured ? "warning" : "farewell");
            foreach (var clamp in engine.Entities.OfType<RoadAttackerClamp>().Where(c => c.Alive && !c.MarkedToRemove))
            {
                if (!deliveries.TryGetValue(clamp, out var seen))
                    deliveries[clamp] = seen = [];
                if (!clamp.Visible || clamp.CurrentAnimation.CurrentFrame != clamp.Image
                    || engine.GetSprites(clamp.Layer)[clamp.Priority] != clamp)
                    throw new InvalidOperationException($"Incorrect carrier clamp sprite at {frame}.");
                seen.Add(clamp.Image);
            }
            var ally = engine.Entities.OfType<Zero>().SingleOrDefault(n => n.Alive);
            if (ally != null)
            {
                support ??= ally;
                if (!ReferenceEquals(support, ally))
                    throw new InvalidOperationException($"Zero was replaced during the rescue at {frame}.");
                var pose = (ZeroPose)ally.CurrentAnimation.CurrentFrame;
                if (poses.Count == 0 || poses[^1] != pose)
                    poses.Add(pose);
            }

            approaching &= player.Origin.X < 7248;
            Keys keys = Keys.NONE;
            if (panel != null)
                keys = frame % 30 == 0 ? Keys.JUMP : Keys.NONE;
            else if (!battle && approaching)
                keys = Keys.RIGHT;
            else if (!battle && engine.Entities.OfType<RoadAttacker>().FirstOrDefault(c => c.Alive) is { } car)
            {
                bool left = car.Origin.X < player.Origin.X;
                if (player.Direction != (left ? Direction.LEFT : Direction.RIGHT))
                    keys = left ? Keys.LEFT : Keys.RIGHT;
                if (frame % 6 == 0)
                    keys |= Keys.SHOT;
            }
            input(keys);
            BaseEngine.RunSingleFrame();
            if (events.Contains("reload"))
                break;
        }

        Console.WriteLine($"Zero poses: {string.Join(", ", poses)}");
        // Two retirements unlock the encounter. A missed car may prompt another delivery.
        Console.WriteLine($"Carrier clamp poses per delivery: {string.Join(", ", deliveries.Values.Select(s => s.Count))}");
        if (deliveries.Count < 2 || deliveries.Values.Any(images => !images.SetEquals(Enumerable.Range(0, 10))))
            throw new InvalidOperationException($"Incomplete clamp deliveries: {string.Join(", ", deliveries.Values.Select(s => s.Count))} poses.");
        ZeroPose[] expectedPoses =
        [
            ZeroPose.Charge, ZeroPose.Aim, ZeroPose.Idle, ZeroPose.Dash, ZeroPose.Idle,
            ZeroPose.Charge, ZeroPose.Aim, ZeroPose.Idle, ZeroPose.Crouch, ZeroPose.Jump
        ];
        if (!events.SequenceEqual(new[] { "arrival", "landed", "fight", "warning", "boarding", "departed", "farewell", "ended", "reload" })
            || !captured || !teleported || !poses.SequenceEqual(expectedPoses))
            throw new InvalidOperationException($"Encounter diverged at {frame}: {string.Join(", ", events)}, captured={captured}, teleported={teleported}.");

        input(Keys.NONE);
        for (int i = 0; i < 420; i++)
            BaseEngine.RunSingleFrame();
        if (engine.Player is not { Alive: true, InputLocked: false, IsCaptured: false, Teleporting: false } ||
            engine.Entities.OfType<Zero>().Any() || engine.Entities.OfType<Dialogue>().Any(d => d.Active))
            throw new InvalidOperationException("Intro encounter state leaked into the reloaded level.");
        var start = engine.Player.Origin;
        input(Keys.RIGHT);
        for (int i = 0; i < 20; i++)
            BaseEngine.RunSingleFrame();
        input(Keys.NONE);
        if (engine.Player.Origin.X <= start.X)
            throw new InvalidOperationException("X did not respond to movement after the Intro reload.");
        Console.WriteLine("PASS X1 Intro deliveries, capture, Zero rescue, departure, player exit and reload.");
        return 0;
    }
}
