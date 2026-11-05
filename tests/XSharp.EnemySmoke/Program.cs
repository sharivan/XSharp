using System.Dynamic;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject();
        initializers.control = form;
        try
        {
            BaseEngine.Initialize<DX9Engine>(initializers);
            var engine = BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            byte[] initial = Save(engine);
            foreach (bool diagonal in new[] { false, true })
                foreach (bool upsideDown in new[] { false, true })
                {
                    Restore(engine, initial);
                    TurnCannon cannon = engine.AddTurnCannon((ushort)(upsideDown ? 1 : 0), engine.Player.Origin + (48, -48));
                    cannon.Spawn();
                    BaseEngine.RunSingleFrame();
                    var previousShots = engine.Entities.OfType<TurnCannonShot>().ToHashSet();
                    var previousSmoke = engine.Entities.OfType<Smoke>().ToHashSet();
                    string method = diagonal ? "ShootDiagonally" : "ShootHorizontally";
                    typeof(TurnCannon).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(cannon, null);
                    var shots = engine.Entities.OfType<TurnCannonShot>().Where(shot => !previousShots.Contains(shot)).OrderBy(shot => shot.Index).ToArray();
                    var smoke = engine.Entities.OfType<Smoke>().Where(effect => !previousSmoke.Contains(effect)).OrderBy(effect => effect.Index).ToArray();
                    Require(shots.Length == 2 && smoke.Length == 2, "The production path did not create two projectile/smoke pairs.");
                    for (int barrel = 0; barrel < 2; barrel++)
                    {
                        int xSign = barrel == 0 ? -1 : 1;
                        int ySign = upsideDown ? 1 : -1;
                        FixedSingle speed = diagonal ? (FixedSingle)(0x170 / 256.0) : (FixedSingle)2;
                        Require(shots[barrel].Origin == cannon.Origin + (xSign * (diagonal ? 9 : 16), diagonal ? ySign * 8 : 0), "Wrong projectile origin.");
                        Require(shots[barrel].Velocity == new Vector(xSign * speed, diagonal ? ySign * speed : FixedSingle.ZERO), "Wrong projectile velocity.");
                        Require(smoke[barrel].Origin == cannon.Origin + (xSign * (diagonal ? 12 : 20), diagonal ? ySign * 11 : 0), "Wrong muzzle smoke origin.");
                        Require(shots[barrel].Index < smoke[barrel].Index, "Smoke was allocated before its projectile.");
                    }
                    Require(smoke[0].Index < shots[1].Index, "The right pair was allocated before the left pair finished.");
                    for (int frame = 0; frame < 3; frame++) BaseEngine.RunSingleFrame();
                    byte[] checkpoint = Save(engine);
                    var expected = shots.Select(shot => (shot.Name, shot.Index, shot.Origin, shot.Velocity)).ToArray();
                    Restore(engine, checkpoint);
                    var restored = engine.Entities.OfType<TurnCannonShot>().Where(shot => expected.Any(item => item.Index == shot.Index)).OrderBy(shot => shot.Index).ToArray();
                    Require(restored.Length == 2, "Projectiles were lost during state restoration.");
                    for (int barrel = 0; barrel < 2; barrel++)
                        Require(restored[barrel].Origin == expected[barrel].Origin && restored[barrel].Velocity == expected[barrel].Velocity, "State restoration changed projectile subpixels.");
                    BaseEngine.RunSingleFrame();
                }
            Console.WriteLine("PASS production Turn Cannon spawns, four angle/orientation cases, ordered muzzle effects and save-state restoration.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }

    private static byte[] Save(BaseEngine engine)
    {
        using var stream = new MemoryStream();
        engine.Serialize(new BinaryWriter(stream));
        return stream.ToArray();
    }

    private static void Restore(BaseEngine engine, byte[] state) => engine.Deserialize(new BinaryReader(new MemoryStream(state)));

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
