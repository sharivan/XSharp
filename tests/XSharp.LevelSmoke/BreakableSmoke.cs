using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class BreakableSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Tick() { input(Keys.NONE); BaseEngine.RunSingleFrame(); }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!).Count;
        var blocks = engine.Entities.OfType<Breakable>().Where(b => b.Origin.Y == 376 && b.Origin.X >= 696 && b.Origin.X <= 728).OrderBy(b => b.Origin.X.RawValue).ToArray();
        Require(engine.CurrentStage == 3 && blocks.Length == 3, "Expected the three imported Crab life-pickup blocks.");
        Require(blocks.All(b => b.AcceptedWeapons == "spin_wheel,shoryuken,giga_crush"), "Runtime block weapon policy differs from the reviewed source.");
        engine.PlayerGodMode = true;
        engine.Player.Origin = (660, 340);
        engine.Camera.SetOrigin(engine.Player.Origin);
        for (int i = 0; i < 12; i++) Tick();
        Require(blocks.All(b => b.Alive), "Crab block proximity did not activate the prepared receivers.");
        // Isolate the actual terrain/weapon test from incidental enemy attacks.
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e is not Breakable && e.Alive).ToArray()) enemy.Kill();
        int sounds = Cached("precachedSounds"), sheets = Cached("spriteSheets");
        var layout = engine.World.ForegroundLayout;
        Require(blocks.All(b => layout.GetMapFrom(b.Origin + Consts.WORLD_OFFSET).CollisionData.IsSolidBlock()), "Crab seal was not solid before drilling.");
        BusterLemon wave = engine.Entities.Create<BusterLemon>(new { Shooter = engine.Player, Origin = blocks[0].Origin, Direction = Direction.RIGHT });
        wave.Spawn(); Tick();
        Require(blocks[0].Health == 2, "Buster damaged the Spin Wheel-only receiver.");
        wave.Kill(); Tick();
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true)) engine.Serialize(writer);
        var expected = Drill();
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(expected.SequenceEqual(Drill()), "Breakable HP/map/full-state continuation diverged.");
        foreach (var shot in engine.Entities.OfType<X2SpinWheelWeapon>().Where(w => w.Alive).ToArray()) shot.Kill();
        var last = engine.Entities.OfType<Breakable>().Single(b => b.Alive && b.Origin.X == 728 && b.Origin.Y == 376);
        Require(last.Health == 2, "Drilling replaced an unrelated neighboring receiver.");
        var fragment = new XSharp.Gameplay.X2.X2ChargedSpinWheelControl();
        fragment.BeginFragment(1, Vector.NULL_VECTOR);
        X2SpinWheelWeapon charged = engine.Entities.Create<X2SpinWheelWeapon>(new
        {
            PlayerOwner = engine.Player,
            Charged = true,
            FragmentNumber = 1,
            Origin = new Vector(728 - fragment.Origin.X, 376 - fragment.Origin.Y)
        });
        charged.Spawn(); for (int i = 0; i < 4; i++) Tick();
        Require(last.Health == 0 && layout.GetMapFrom(new Vector(728, 376) + Consts.WORLD_OFFSET).CollisionData == CollisionData.NONE,
            "Charged Spin Wheel did not destroy the final block in one accepted contact.");
        Require(sounds == Cached("precachedSounds") && sheets == Cached("spriteSheets"), "Breakables loaded an asset during gameplay.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            breakables = true,
            stage = "X2/03",
            importedReceivers = 3,
            proximity = true,
            busterRejected = true,
            spinWheelCollision = true,
            mapLocal = true,
            chargedOneContact = true,
            saveContinuation = true,
            noLateAssets = true,
            muted = true
        }));
        return 0;

        string[] Drill()
        {
            layout = engine.World.ForegroundLayout;
            // Emit the real native weapon over the first block and let its own
            // terrain controller and the engine contact pass perform the drilling.
            X2SpinWheelWeapon wheel = engine.Entities.Create<X2SpinWheelWeapon>(new { PlayerOwner = engine.Player, Origin = new Vector(696, 356), InitialDirection = (Direction?)Direction.RIGHT });
            wheel.Spawn();
            var trace = new List<string>(); bool onePointHit = false;
            for (int i = 0; i < 80; i++)
            {
                Tick();
                var current = engine.Entities.OfType<Breakable>().Where(b => b.Origin.Y == 376 && b.Origin.X >= 696 && b.Origin.X <= 728).OrderBy(b => b.Origin.X.RawValue).ToArray();
                onePointHit |= current.Any(b => b.Alive && b.Health == 1);
                trace.Add(JsonSerializer.Serialize(new
                {
                    frame = engine.FrameCounter,
                    cells = new[] { 696, 712, 728 }.Select(x => layout.GetMapFrom(new Vector(x, 376) + Consts.WORLD_OFFSET)?.ID),
                    health = current.Select(b => b.Health.RawValue),
                    wheel = wheel.OrdinaryState
                }));
            }
            Require(onePointHit, "Ordinary wheel did not apply the native one-point block damage.");
            Require(layout.GetMapFrom(new Vector(696, 376) + Consts.WORLD_OFFSET).CollisionData == XSharp.Engine.Collision.CollisionData.NONE, "Spin Wheel did not open the real Crab seal.");
            return trace.ToArray();
        }
    }
}
