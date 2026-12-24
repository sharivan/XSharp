using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class RaySplasherSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const string id = BaseEngine.RaySplasherWeaponId;
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X3RaySplasherWeapon[] Shots() => engine.Entities.OfType<X3RaySplasherWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        void Check(bool ok, string step)
        {
            if (!ok) throw new InvalidOperationException($"{step}, X={engine.Player.State}, shooting={engine.Player.Shooting}, energy={engine.GetWeaponEnergy(id)} " +
                string.Join(", ", Shots().Select(w => $"{w.PatternIndex} {w.Origin} {w.Velocity} pose={w.CastImage} frame={w.CurrentAnimation?.CurrentFrame}")));
        }
        engine.PlayerGodMode = true;
        Check(engine.Player.Landed && engine.TryUnlockWeapon(id) && engine.TrySelectWeapon(id), "selection");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        Tick(Keys.RIGHT);
        Tick();

        int initial = engine.GetWeaponEnergy(id);
        var seen = new HashSet<int>();
        Vector start = default;
        for (int i = 1; i <= 60; i++)
        {
            Tick(i == 1 ? Keys.SHOT : Keys.NONE);
            var shots = Shots();
            Check(shots.Any(w => !w.IsRay) == (i < 60) && engine.Player.Shooting == (i < 60), $"arm {i}");
            foreach (var ray in shots.Where(w => w.IsRay))
                if (seen.Add(ray.PatternIndex))
                {
                    Check(i == (ray.PatternIndex + 1) * 8 && ray.NativeWeaponIndex == 28 && ray.Damage == 1, $"ray {i}");
                    if (i == 8)
                    {
                        start = ray.Origin;
                        Check(ray.Velocity == new Vector(FixedSingle.FromSubpixels(3968), FixedSingle.FromSubpixels(-992)), "first angle");
                    }
                }
            if (i == 11)
            {
                var trails = engine.Entities.OfType<X3RayTrail>().Where(t => t.Alive && t.Visible).ToArray();
                Check(trails.Length == 2 && trails.Single(t => !t.Far).Origin == (start + shots.Single(w => w.IsRay).Velocity * 2).RoundToFloor() &&
                    trails.Single(t => t.Far).Origin == (start + shots.Single(w => w.IsRay).Velocity).RoundToFloor(), "two delayed samples");
            }
        }
        Check(seen.Count == 7 && engine.GetWeaponEnergy(id) == initial - 256, "single debit");
        for (int i = 0; i < 60; i++) Tick();

        foreach (bool airborne in new[] { false, true })
        {
            for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
            if (airborne)
            {
                for (int i = 0; i < 6; i++) Tick(Keys.SHOT | Keys.JUMP);
                Check(!engine.Player.Landed, "air setup");
            }
            int before = engine.GetWeaponEnergy(id);
            Tick();
            var orb = Shots().Single();
            Check(orb.Charged && !orb.Visible && orb.Casting && orb.CastImage == (airborne ? 40 : 39) &&
                engine.GetWeaponEnergy(id) == before - 640, "start throw");
            int release = airborne ? 25 : 36;
            for (int i = 1; i < release; i++) Tick();
            Vector? replayOrigin = null;
            if (!airborne)
            {
                // The throw is held by a player reference. Restoring the
                // weapon in isolation would lose the release marker.
                using var state = new MemoryStream();
                using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
                Tick();
                replayOrigin = orb.Origin;
                state.Position = 0;
                using var reader = new BinaryReader(state, System.Text.Encoding.UTF8, true);
                engine.Deserialize(reader);
                orb = Shots().Single();
                Check(orb.Casting && orb.CastImage == 37, "restore throw");
            }
            Check(!orb.Visible && orb.Damage == 0, "premature release");
            Tick();
            Check(orb.Visible && orb.CastImage == (airborne ? 47 : 38) && orb.Velocity.Y == -3 && orb.NativeWeaponIndex == 20, "release");
            if (replayOrigin.HasValue) Check(orb.Origin == replayOrigin.Value, "restored release origin");
            var position = orb.Origin;
            for (int i = 0; i < 24; i++) Tick();
            Check(orb.Origin == position - new Vector(0, FixedSingle.FromSubpixels(8832)) &&
                orb.Velocity.Y == 0 && orb.CurrentAnimation.CurrentFrame == 8, "hover");
            if (airborne)
            {
                orb.Reflect();
                Tick();
                Check(!Shots().Any() && engine.Entities.OfType<X3RayFragment>().Count(e => e.Alive) == 6, "early burst");
                break;
            }

            int count = 0;
            for (int i = 1; i <= 180; i++)
            {
                Tick();
                if (i % 8 != 0) continue;
                var newest = Shots().Single(w => w.IsRay && w.Origin.RoundToFloor() == orb.Origin.RoundToFloor());
                Check(newest.PatternIndex == (++count & 15) && newest.Charged, $"radial {i}");
            }
            Check(count == 22 && !Shots().Any(w => !w.IsRay) && engine.GetWeaponEnergy(id) == before - 640,
                "orb expiry");
            for (int i = 0; i < 80; i++) Tick();
        }

        if (engine.UseOriginalObjectSlots)
        {
            for (int i = 0; i < 100; i++) Tick();
            Tick(Keys.SHOT);
            var pool = engine.Entities.OfType<SnesObjectPoolController>().Single(e => e.StartAddress == 0x10D8 && e.Pool.UsesNativeSlots).Pool;
            var reserved = new List<int>();
            for (int owner = 1_000_000; pool.TryAllocate(owner, out _); owner++) reserved.Add(owner);
            for (int i = 1; i < 8; i++) Tick();
            Check(reserved.Count == 8 && Shots().Length == 1, "occupied records");
            foreach (var owner in reserved) pool.Release(owner, Vector.NULL_VECTOR);
            for (int i = 0; i < 8; i++) Tick();
            Check(Shots().Single(w => w.IsRay).PatternIndex == 0, "skipped interval preserved angle");
        }
        Console.WriteLine("Ray Splasher passed: arm, trails, ground/air release, 22 radial shots and burst.");
        return 0;
    }
}
