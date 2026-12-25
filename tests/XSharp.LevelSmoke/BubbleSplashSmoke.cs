using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using Keys = XSharp.Engine.Keys;

internal static class BubbleSplashSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.BubbleSplashWeaponId;
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X2BubbleSplashWeapon[] Shots() => engine.Entities.OfType<X2BubbleSplashWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).OrderBy(w => w.Slot).ToArray();
        int Energy() => engine.GetWeaponEnergy(id);
        string Snapshot() => Energy() + string.Join("|", Shots().Select(w =>
            $"{w.Slot},{w.Origin},{w.Velocity},{w.CurrentAnimation.CurrentFrame},{w.Visible},{w.Damage},{w.Delay}"));
        MemoryStream Save()
        {
            var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream, System.Text.Encoding.UTF8, true);
            engine.Serialize(writer);
            return stream;
        }
        void Load(MemoryStream stream)
        {
            stream.Position = 0;
            using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
            engine.Deserialize(reader);
        }
        void Check(bool ok, string step)
        {
            if (!ok) throw new InvalidOperationException($"{step}, X={engine.Player.State}, shooting={engine.Player.Shooting}, energy={Energy()} " +
                string.Join(", ", Shots().Select(w => $"slot {w.Slot} {w.Origin} {w.Velocity} delay={w.Delay} frame={w.CurrentAnimation?.CurrentFrame}")));
        }

        engine.PlayerGodMode = true;
        Check(engine.Player.Landed && engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "selection");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();
        int initial = Energy();
        for (int i = 1; i <= 180; i++)
        {
            Tick(Keys.SHOT);
            var shots = Shots();
            Check(shots.Length <= 7 && shots.All(w => w.NativeWeaponIndex == 8) &&
                shots.Select(w => w.Slot).Distinct().Count() == shots.Length, $"ordinary admission {i}");
            if (i <= 15)
                Check(shots.Length == Math.Max(1, i / 2) && Energy() == initial - 32 * shots.Length, $"repeat {i}");
            if (i == 1)
                Check(shots[0].CurrentAnimation.CurrentFrame == 1 && shots[0].Velocity.X > 0 &&
                    shots[0].Velocity.Y == 0 && engine.Player.Shooting, "launch");
            if (i == 3)
            {
                // Save one tick before the first repeat, then consume the timer.
                using var pending = Save();
                Tick(Keys.SHOT);
                string next = Snapshot();
                Check(Shots().Length == 2, "first repeat");
                Load(pending);
                Tick(Keys.SHOT);
                Check(Snapshot() == next, "restored first repeat");
                Load(pending);
            }
            // Reload on tick 2, consume 5+7 ticks and switch scripts on tick 15.
            // That update still calls X-only integration at $01:90C0.
            if (i is >= 15 and <= 17)
                Check(shots[0].Velocity.Y == FixedSingle.FromSubpixels(-12 * (i - 15)), $"rise {i}");
        }
        int before = Energy();
        Tick();
        Check(Shots().Single(w => w.Emitter).Damage == 0 && !engine.Player.Shooting, "charged release");
        // Ordinary shots may still own entries when the shield starts.
        for (int i = 0; i < 90; i++)
        {
            var active = Shots();
            int children = active.Count(w => w.Charged && !w.Emitter);
            Check(active.Select(w => w.Slot).Distinct().Count() == active.Length &&
                Energy() == before - (1 + children) * 32, $"shared slot accounting {i}");
            if (children == 7) break;
            Tick();
        }
        Check(Shots().Length == 8 && Shots().All(w => w.NativeWeaponIndex == 17) && Energy() == before - 256, "seven children");
        using var state = Save();
        void Restore() => Load(state);
        foreach (bool victory in new[] { false, true })
        {
            Restore();
            // Free a slot just before departure. An extra emitter update would
            // replace the child and spend another eighth of a point.
            Shots().First(w => !w.Emitter).Kill();
            int remaining = Energy();
            engine.Player.StartTeleporting(victory);
            Tick();
            Check(Energy() == remaining, $"shield charged again during departure (victory={victory})");
            Check(!Shots().Any(w => w.Charged), $"shield survived departure (victory={victory})");
        }

        FixedSingle WaterJump(bool withShield)
        {
            Restore();
            var emitter = Shots().Single(w => w.Emitter);
            var water = engine.World.ForegroundLayout.GetMapFrom(emitter.Origin + Consts.WORLD_OFFSET);
            Check(water?.CollisionData == CollisionData.NONE, "empty jump fixture");
            try
            {
                water.CollisionData = CollisionData.WATER;
                if (!withShield) emitter.Kill();
                Tick(Keys.JUMP);
                Check(engine.Player.NormalJumping, "jump entry");
                return engine.Player.Origin.Y;
            }
            finally { water.CollisionData = CollisionData.NONE; }
        }
        var normal = WaterJump(false);
        var lifted = WaterJump(true);
        Check(normal - lifted == 3, $"underwater lift {normal} vs {lifted}");
        Restore();
        string[] replay = new string[80];
        for (int i = 0; i < replay.Length; i++)
        {
            Tick(i < 12 ? Keys.RIGHT : Keys.NONE);
            replay[i] = Snapshot();
        }
        Check(Shots().Any(w => w.Orbiting && w.Visible && w.Damage > 0) && Energy() < before - 256, "orbit and replacement");
        Restore();
        for (int i = 0; i < replay.Length; i++)
        {
            Tick(i < 12 ? Keys.RIGHT : Keys.NONE);
            Check(Snapshot() == replay[i], $"restored orbit {i}");
        }
        var bubble = Shots().First(w => w.Orbiting);
        bubble.Reflect();
        Check(bubble.Damage == 0, "burst");
        engine.TrySetWeaponEnergy(id, 32);
        for (int i = 0; i < 200 && Shots().Any(w => w.Emitter); i++) Tick();
        Check(!Shots().Any(w => w.Emitter) && Energy() == 0, "energy exhaustion");
        for (int i = 0; i < 330; i++) Tick();
        Check(Shots().Length == 0, "release all slots");
        engine.TrySetWeaponEnergy(id, 255);
        Tick(Keys.SHOT);
        Check(Shots().Length == 0 && Energy() == 255, "whole energy point gate");
        Tick();
        Tick(Keys.LEFT);
        Tick();
        engine.TrySetWeaponEnergy(id, 256);
        Tick(Keys.SHOT);
        for (int i = 2; i <= 15; i++) Tick();
        var left = Shots().Single();
        Check(left.Velocity.X < 0 && left.Velocity.Y == 0 && Energy() == 224, "left launch");
        var map = engine.World.ForegroundLayout.GetMapFrom(left.Origin + Consts.WORLD_OFFSET);
        Check(map?.CollisionData == CollisionData.NONE, "empty water fixture");
        try
        {
            map.CollisionData = CollisionData.WATER;
            Tick();
            Check(left.Velocity.Y == FixedSingle.FromSubpixels(-64), "water acceleration");
        }
        finally { map.CollisionData = CollisionData.NONE; }
        Tick();
        Check(left.Velocity.Y == FixedSingle.FromSubpixels(-76), "leaving water");
        engine.Player.StartTeleporting(false);
        Tick();
        Check(Shots().Contains(left), "released ordinary shot disappeared on departure");
        Console.WriteLine("PASS Bubble Splash repeat, both directions, water, orbit, replacement, replay, departure, impact and exhaustion.");
        return 0;
    }
}
