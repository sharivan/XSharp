using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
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
        X2WaterVaporEffect[] Vapor() => engine.Entities.OfType<X2WaterVaporEffect>()
            .Where(v => !v.MarkedToRemove && (v.Alive || v.Spawning)).ToArray();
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
        using (var clean = Save())
        {
            Tick(Keys.SHOT);
            var shot = Shots().Single();
            var contact = shot.Origin.RoundToFloor();
            var seed = engine.RNG.Value;
            shot.Reflect();
            shot.Reflect();
            Check(Vapor().Length == 1, "early ordinary burst must request exactly one expanding vapor");
            var vapor = Vapor().Single();
            Check(!vapor.Compact && vapor.Origin.RoundToFloor() == contact && vapor.Layer == shot.Layer &&
                (vapor.NativeSlot.Address != 0) == engine.UseOriginalObjectSlots &&
                seed == engine.RNG.Value, "impact vapor origin, pool and RNG");
            Tick();
            Check(!vapor.Visible && vapor.Velocity.Y == 0 && vapor.CurrentAnimation.CurrentFrame == 3,
                "impact vapor initializer");
            var start = vapor.Origin;
            // Same large $31 subtype 0 as docs/parity/x2-speed-burner/native-water.json.
            int[] poses = [3,3,3,3,3, 4,4,4,4,4, 5,5,5,5,5, 6,6,6, 7,7,7, 31,31,31];
            for (int i = 1; i <= poses.Length; i++)
            {
                Tick();
                Check(vapor.Alive && vapor.Visible && vapor.Velocity.Y == FixedSingle.FromSubpixels(-16 * i)
                    && vapor.Origin.X == start.X && vapor.Origin.Y == start.Y - FixedSingle.FromSubpixels(8 * i * (i + 1))
                    && vapor.CurrentAnimation.CurrentFrame == poses[i - 1], $"independent expanding vapor tick {i}");
            }
            Tick();
            Check(Vapor().Length == 0, "impact vapor retirement");

            Load(clean);
            Tick(Keys.SHOT);
            for (int i = 0; i < 128 && Shots().Length != 0; i++)
            {
                Tick();
                Check(Vapor().Length == 0, "timer expiry must not emit impact vapor");
            }
            Check(Shots().Length == 0, "ordinary bubble retirement");
            Load(clean);
            if (engine.UseOriginalObjectSlots)
            {
                Tick(Keys.SHOT);
                shot = Shots().Single();
                // Synthetic owners cannot alias real entities. Restore the clean pool before continuing.
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
                for (int i = 0; i < 40 && pool.HasFree; i++)
                    Check(pool.TryAllocate(Consts.MAX_ENTITIES + i, out _), "large effect slot setup");
                seed = engine.RNG.Value;
                shot.Reflect();
                Check(!pool.HasFree && shot.Damage == 0 && Vapor().Length == 0 && seed == engine.RNG.Value,
                    "a full large effect pool should skip only the vapor");
                Load(clean);
            }
        }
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

        // $01:A095 returns without joining an OAM queue, even on the last wait tick.
        var waiting = Shots().Where(w => !w.Emitter && !w.Orbiting).OrderByDescending(w => w.Delay).First();
        int slot = waiting.Slot;
        // $08:D7AC checks the child record and +$30, not the child's draw flag.
        Check(!waiting.Visible && waiting.Damage > 0, "initial hidden orbit receiver");
        waiting.Delay = 0;
        Tick();
        Check(waiting.Delay == 255 && !waiting.Orbiting && !waiting.Visible && waiting.Damage > 0, "zero delay wraps");
        waiting.Delay = 1;
        var orbitStart = waiting.Origin;
        Tick();
        Check(waiting.Orbiting && waiting.Delay == 0 && waiting.Origin == orbitStart && !waiting.Visible && waiting.Damage > 0,
            "last wait tick must not draw or move");
        using (var ready = Save())
        {
            Tick();
            Check(waiting.Visible && waiting.Damage > 0 && waiting.Origin == orbitStart + (FixedSingle.FromSubpixels(1664), FixedSingle.FromSubpixels(-384)),
                "first orbit movement and draw");
            string first = Snapshot();
            Load(ready);
            waiting = Shots().Single(w => w.Slot == slot);
            Check(waiting.Orbiting && !waiting.Visible && waiting.Damage > 0, "restored last wait tick");
            for (int tick = 1; tick <= 14; tick++)
            {
                Tick();
                if (tick == 1) Check(Snapshot() == first, "restored first orbit movement and draw");
                // $06:B85D uses queue 4 behind X on rows 3 through 6.
                Check(waiting.Visible && waiting.Damage > 0 &&
                    (waiting.Priority < engine.Player.Priority) == (tick is >= 6 and < 14), $"orbit order {tick}");
            }
        }
        Restore();
        waiting = Shots().Single(w => w.Slot == slot);
        foreach (var other in Shots().Where(w => w != waiting)) other.Kill();
        waiting.Delay = 6;
        var receiver = engine.Entities.Create<SpinWheelSmoke.Target>(new { Origin = waiting.Origin }).Target;
        receiver.Spawn();
        Tick();
        Tick();
        Check(receiver.Health < 32 && waiting.Delay > 0 && waiting.Damage == 0,
            "waiting child should hit once before its first orbit movement");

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
        Check(bubble.Damage == 0 && Vapor().Length == 0, "charged orbit burst must not emit impact vapor");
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
        Console.WriteLine("PASS Bubble Splash repeat, both directions, water, hidden contact, orbit entry and order, replacement, replay, departure, early burst vapor, expiry and exhaustion.");
        return 0;
    }
}
