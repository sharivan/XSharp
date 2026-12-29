using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class SpeedBurnerWaterSmoke
{
    internal static void Run(BaseEngine engine, Action<Keys> tick, Action<string> capture)
    {
        static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        bool Live(Entity e) => !e.MarkedToRemove && (e.Alive || e.Spawning);
        X2SpeedBurnerWeapon[] Shots() => engine.Entities.OfType<X2SpeedBurnerWeapon>().Where(Live).ToArray();
        X2SpeedBurnerPlumeEffect[] Plumes() => engine.Entities.OfType<X2SpeedBurnerPlumeEffect>().Where(Live).ToArray();
        X2WaterVaporEffect[] Vapor() => engine.Entities.OfType<X2WaterVaporEffect>().Where(Live).ToArray();
        var changed = new Dictionary<Map, CollisionData>();
        // Conditional water fixture in the private loaded level. Only originally
        // empty collision maps are changed; original level files stay untouched.
        // Reapply after snapshot/movie reloads before every admitted test tick.
        void WetTick(Keys keys = Keys.NONE)
        {
            var gun = (Vector)typeof(Player).GetProperty("SpecialWeaponGunOrigin", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(engine.Player)!;
            foreach (var p in new[] { engine.Player.Origin, gun })
            foreach (int dx in new[] { -32, -16, 0, 16, 32 })
            foreach (int dy in new[] { -16, 0, 16 })
            {
                // Cover the next movement/probe region too: installing water
                // only at pre-motion XY leaves dry cells at a tile boundary.
                var map = engine.World.ForegroundLayout.GetMapFrom(p + (dx,dy) + Consts.WORLD_OFFSET);
                if (map is { CollisionData: CollisionData.NONE })
                {
                    changed.TryAdd(map, map.CollisionData); map.CollisionData = CollisionData.WATER;
                }
            }
            tick(keys);
        }
        void ClearRoots() { foreach (var w in Shots()) w.Kill(); }
        try
        {
            ClearRoots(); WetTick();
            engine.TrySetWeaponEnergy("speed_burner", 7168);
            WetTick(Keys.SHOT); WetTick(); WetTick();
            Require(Shots() is [{ Charged: false, NativeWeaponIndex: 0x23, Damage: var damage }] && damage == 1,
                "The submerged root must retain the vapor shot contact column.");
            Require(Plumes().Length == 2 && Plumes().Any(p => p.LowerOrbit) && Plumes().Any(p => !p.LowerOrbit),
                "Underwater conversion did not create both opposite plume orbits.");
            Require(Plumes().All(p => p.CurrentAnimation?.CurrentFrame == 6), "Plume did not retain launch image6.");
            for (int i = 0; i < 8; i++) WetTick();
            Require(Vapor().Length > 0, "Submerged plumes did not emit independent large31 vapor.");
            Require(Vapor().All(v => v.CurrentAnimation.SpriteSheet.Name == "X2 Water Vapor"), "Vapor used the fireball atlas.");
            capture("water");
            using var state = new MemoryStream();
            using (var writer = new BinaryWriter(state, Encoding.UTF8, true)) engine.Serialize(writer);
            var expected = Trace(); Restore(); Require(expected.SequenceEqual(Trace()), "Submerged actor snapshot continuation diverged."); Restore();
            string movie = Path.Combine(Path.GetTempPath(), "xsharp-burner-water-" + Guid.NewGuid().ToString("N") + ".bk2");
            try
            {
                engine.Demo.StartRecording(movie); expected = Trace(); engine.Demo.StopRecording(); engine.Demo.StartPlayback(movie);
                Require(expected.SequenceEqual(Trace()), "Submerged actor BK2 continuation diverged."); engine.Demo.StopPlayback();
            }
            finally { if (File.Exists(movie)) File.Delete(movie); }
            ClearRoots(); WetTick();
            Require(Plumes().Length == 0 && Vapor().Length > 0, "Vapor incorrectly depended on emitter lifetime.");
            for (int i = 0; i < 30; i++) WetTick();
            Require(Vapor().Length == 0, "Vapor did not retire through its native script.");
            engine.TrySetWeaponEnergy("speed_burner", 7168);
            for (int i = 0; i < 141; i++) WetTick(Keys.SHOT);
            ClearRoots(); WetTick();
            Require(Shots() is [{ Charged: true }], "Charged underwater release did not create its controller.");
            var wetChargeTrace = new List<object>();
            for (int i = 0; i < 6; i++)
            {
                WetTick();
                wetChargeTrace.Add(new { step=i,pose=engine.Player.State.ToString(),engine.Player.Landed,
                    x=engine.Player.Origin.X.RawValue,y=engine.Player.Origin.Y.RawValue,
                    material=engine.World.ForegroundLayout.GetMapFrom(engine.Player.Origin+Consts.WORLD_OFFSET)?.CollisionData,
                    vapor=Vapor().Length,shots=Shots().Select(w=>new{w.Charged,w.Burning,exit=w.BurningExit.ToString(),w.Visible,damage=w.Damage.RawValue}).ToArray() });
            }
            Require(Shots().Any(w => w.Charged) && Shots().Where(w => w.Charged).All(w => !w.Visible && w.Damage == 0) && Vapor().Length > 0,
                "Underwater charged aura must hide fire damage and emit scattered large31 vapor: "+JsonSerializer.Serialize(wetChargeTrace));
            ClearRoots();
            for (int i = 0; i < 30; i++) WetTick();
            if (engine.UseOriginalObjectSlots)
            {
                var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
                var blockers = new List<SpinWheelSmoke.Target>();
                try
                {
                    while (pool.HasFree)
                    {
                        SpinWheelSmoke.Target target = engine.Entities.Create<SpinWheelSmoke.Target>(new { Origin = Vector.NULL_VECTOR });
                        Require(pool.TryAllocate(target.Index, out _), "Large pool admission changed unexpectedly.");
                        blockers.Add(target); target.Spawn();
                    }
                    var seed = engine.RNG.Value; int count = Vapor().Length;
                    typeof(BaseEngine).GetMethod("EmitX2WaterVapor", BindingFlags.NonPublic | BindingFlags.Instance)!
                        .Invoke(engine, [engine.Player.Origin, engine.Player.Direction, engine.Player.Layer, true]);
                    Require(seed == engine.RNG.Value && Vapor().Length == count, "Failed large allocation consumed scatter RNG.");
                }
                finally { foreach (var b in blockers) { pool.Release(b.Index, b.Origin); b.Kill(); } }
            }

            string[] Trace()
            {
                var rows = new List<string>();
                for (int i = 0; i < 20; i++)
                {
                    WetTick();
                    rows.Add(JsonSerializer.Serialize(new { engine.FrameCounter, seed = engine.RNG.Value,
                        roots = Shots().Select(w => new { w.Index, w.OrdinaryState }),
                        plumes = Plumes().Select(p => new { p.Index, p.LowerOrbit, slot = p.NativeSlot.Address,
                            x = p.Origin.X.RawValue, y = p.Origin.Y.RawValue, vx = p.Velocity.X.RawValue, vy = p.Velocity.Y.RawValue, p.Visible, p.Priority }),
                        vapor = Vapor().Select(v => new { v.Index, slot = v.NativeSlot.Address,
                            x = v.Origin.X.RawValue, y = v.Origin.Y.RawValue, vy = v.Velocity.Y.RawValue, v.Visible, image = v.CurrentAnimation.CurrentFrame }) }));
                }
                return rows.ToArray();
            }
            void Restore() { state.Position = 0; using var reader = new BinaryReader(state, Encoding.UTF8, true); engine.Deserialize(reader); }
        }
        finally { foreach (var (map, data) in changed) map.CollisionData = data; }
    }
}
