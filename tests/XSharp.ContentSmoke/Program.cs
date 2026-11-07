using System.Dynamic;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

public sealed class AclandaSmokeEngine : DX9Engine
{
    public static string SourceRom { get; set; } = "";
    protected override void LoadInitialLevel() => LoadLevel(SourceRom, 2, 0);
    protected override XSharp.Engine.Keys ReadFrameInput(out bool nextFrame)
    {
        nextFrame = true;
        return XSharp.Engine.Keys.NONE;
    }
}

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 0) return CheckAclanda(args);
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject();
        initializers.control = form;
        try
        {
            BaseEngine.Initialize<DX9Engine>(initializers, new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule() });
            var engine = BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            SineFaller enemy = engine.AddSineFaller((engine.Camera.Left + 80, engine.Camera.Top + 24));
            enemy.Name = "module-sine";
            enemy.Spawn();
            for (int frame = 0; frame < 3; frame++) BaseEngine.RunSingleFrame();
            Require(enemy.Alive && enemy.CurrentAnimation != null, "The external content did not spawn with its embedded asset.");
            using var state = new MemoryStream();
            engine.Serialize(new BinaryWriter(state));
            var expected = new List<(Vector Position, Vector Velocity, SineFallerState State)>();
            for (int frame = 0; frame < 60; frame++)
            {
                BaseEngine.RunSingleFrame();
                expected.Add((enemy.Origin, enemy.Velocity, enemy.State));
            }
            state.Position = 0;
            engine.Deserialize(new BinaryReader(state));
            enemy = engine.Entities.OfType<SineFaller>().Single(entity => entity.Name == "module-sine");
            for (int frame = 0; frame < expected.Count; frame++)
            {
                BaseEngine.RunSingleFrame();
                Require(expected[frame] == (enemy.Origin, enemy.Velocity, enemy.State), $"Content restoration differs at frame {frame}.");
            }
            Console.WriteLine("PASS external X1 module initialization, embedded asset precaching, real factory spawn and 60-frame save-state replay.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }

    private static int CheckAclanda(string[] args)
    {
        if (args[0] != "--x2" || args.Length > 2)
        {
            Console.Error.WriteLine("Usage: XSharp.ContentSmoke [--x2 [X2-USA-ROM]]");
            return 2;
        }
        AclandaSmokeEngine.SourceRom = args.Length == 2 ? Path.GetFullPath(args[1]) :
            Path.Combine(AppContext.BaseDirectory, "Assets", "ROMs", "BestGame.mmx");
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject(); initializers.control = form;
        try
        {
            Require(Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(File.ReadAllBytes(AclandaSmokeEngine.SourceRom))) ==
                "637079014421563283CDED6AEAA0604597B2E33C", "This probe requires the headerless X2 USA ROM.");
            // Same X2 switches as the normal demo; native buster/dust/animation remain at their defaults.
            BaseEngine.Initialize<AclandaSmokeEngine>(initializers, new IGameContentModule[]
            {
                new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true },
                new XSharp.Gameplay.X2.X2GameplayModule()
            });
            var engine = BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++) BaseEngine.RunSingleFrame();
            Require(engine.Player?.Alive == true, "Player did not finish spawning.");
            Require(!engine.Entities.OfType<XSharp.Gameplay.X2.PlayerWeaponController>().Any(), "Native weapons were unexpectedly enabled.");
            var body = engine.Entities.OfType<Aclanda>().Where(actor => !actor.IsHead).OrderBy(actor => actor.Origin.X).First();
            Console.WriteLine($"ROM event 5B placed Aclanda at {body.Origin}.");
            engine.NoCameraConstraints = true; engine.Camera.NoConstraints = true; engine.Camera.FocusOn = null!;
            engine.Player.NoClip = true; engine.Player.Invincible = true;
            var camera = engine.Camera;
            // Traverse camera columns rather than spawning the actor directly: the production event scanner must activate it.
            int targetLeft = body.Origin.X.Floor() - 128, targetTop = body.Origin.Y.Floor() - 112;
            int left = camera.Left.Floor();
            while (left != targetLeft)
            {
                left += System.Math.Clamp(targetLeft - left, -16, 16);
                camera.SetOrigin(new Vector(left, targetTop) + new Vector(camera.Width, camera.Width) / 2, false);
                engine.Player.Origin = (left + 96, body.Origin.Y - 12);
                BaseEngine.RunSingleFrame();
            }
            for (int frame = 0; frame < 3; frame++) BaseEngine.RunSingleFrame();
            var head = engine.Entities.OfType<Aclanda>().Single(actor => actor.IsHead && actor.BodyOwner == body);
            Require(body.Alive && head.Alive && body.Visible && head.Visible && body.CurrentAnimation != null && head.CurrentAnimation != null,
                "Camera streaming did not initialize the body/head with embedded animation assets.");
            engine.Player.Origin = body.Origin + (body.Direction == Direction.LEFT ? -100 : 100, -12);
            bool shot = false;
            for (int frame = 0; frame < 600 && !shot; frame++)
            {
                BaseEngine.RunSingleFrame();
                shot = engine.Entities.OfType<AclandaProjectile>().Any(actor => actor.Alive && actor.CurrentAnimation != null);
            }
            Require(shot, "Aclanda did not create an animated projectile with normal demo gameplay settings.");
            using var state = new MemoryStream(); engine.Serialize(new BinaryWriter(state));
            var expected = new List<string>();
            for (int frame = 0; frame < 90; frame++) { BaseEngine.RunSingleFrame(); expected.Add(ObserveAclanda(engine)); }
            state.Position = 0; engine.Deserialize(new BinaryReader(state));
            for (int frame = 0; frame < expected.Count; frame++)
            {
                BaseEngine.RunSingleFrame();
                Require(expected[frame] == ObserveAclanda(engine), $"Aclanda snapshot replay differs at frame {frame}.");
            }
            Console.WriteLine("PASS X2 event loading, camera-driven Aclanda body/head spawn, embedded animations, projectile attack and 90-frame state/RNG replay with default gameplay switches.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); }
    }

    private static string ObserveAclanda(BaseEngine engine) => engine.RNG.Value + "|" + string.Join("|",
        engine.Entities.OfType<Aclanda>().Where(actor => actor.Alive).OrderBy(actor => actor.Index)
            .Select(actor => $"A:{actor.Index}:{actor.Origin}:{actor.Velocity}:{actor.Health.RawValue}:{actor.OriginalState}")) + "|" + string.Join("|",
        engine.Entities.OfType<AclandaProjectile>().Where(actor => actor.Alive).OrderBy(actor => actor.Index)
            .Select(actor => $"P:{actor.Index}:{actor.Origin}:{actor.Velocity}:{actor.OriginalState}"));

    private static void Require(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }
}
