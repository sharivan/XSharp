using System.Dynamic;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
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

    private static void Require(bool valid, string message)
    {
        if (!valid) throw new InvalidOperationException(message);
    }
}
