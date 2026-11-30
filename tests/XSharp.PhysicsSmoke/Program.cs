using System.Dynamic;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

public sealed class ScriptedPhysicsEngine : DX9Engine
{
    public Keys Input
    {
        get; set;
    }
    protected override Keys ReadFrameInput(out bool nextFrame)
    {
        nextFrame = true;
        return Input;
    }
    protected override void LoadInitialLevel()
    {
        LoadLevel(@"Assets\ROMs\ShittyDash.mmx", 8, 0);
    }
}

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        string? previousProfile = Environment.GetEnvironmentVariable("XSHARP_PHYSICS");
        Environment.SetEnvironmentVariable("XSHARP_PHYSICS", "x2");
        using var form = new Form { ClientSize = new System.Drawing.Size(768, 672), ShowInTaskbar = false };
        dynamic initializers = new ExpandoObject();
        initializers.control = form;
        try
        {
            BaseEngine.Initialize<ScriptedPhysicsEngine>(initializers, new IGameContentModule[] { new XSharp.Enemies.X1.X1EnemiesModule() });
            var engine = (ScriptedPhysicsEngine) BaseEngine.Engine;
            for (int frame = 0; frame < 420; frame++)
                BaseEngine.RunSingleFrame();
            Require(engine.Player?.Alive == true && engine.Player.Landed, "Player did not reach its standing start.");
            Require(engine.Player.Physics.PrepareGroundJumpImpulse, "Player did not capture the X2 profile.");
            byte[] baseline = Snapshot(engine);
            string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
            using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(fixtures, "capture.json")));
            int compared = 0;
            foreach (int held in new[] { 1, 2, 3, 8, 22, 60 })
            {
                Restore(engine, baseline);
                engine.Input = Keys.NONE;
                var origin = engine.Player.Origin;
                string file = $"jump-{held:00}.csv";
                var rows = File.ReadLines(Path.Combine(fixtures, file)).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
                int last = metadata.RootElement.GetProperty("cases").GetProperty(file).GetProperty("last_free_frame").GetInt32();
                for (int frame = 0; frame <= last; frame++)
                {
                    engine.Input = frame < held ? Keys.JUMP : Keys.NONE;
                    BaseEngine.RunSingleFrame();
                    var expected = rows[frame + 1];
                    // Ground resolution is intentionally separate; a one-tick tap must remain on the floor.
                    if (held == 1 && frame == 1)
                        Require(engine.Player.Origin.Y >= origin.Y && engine.Player.Velocity.Y >= 0, "Released preparation launched X upward.");
                    else
                    {
                        int actualY = (engine.Player.Origin.Y - origin.Y).RawValue >> 8;
                        int originalY = expected[3] - rows[0][3];
                        Require(actualY == originalY, $"{file} frame {frame}: Y delta {actualY} != {originalY}.");
                        Require((engine.Player.Velocity.Y.RawValue >> 8) == -expected[5], $"{file} frame {frame}: vertical speed differs.");
                    }
                    compared++;
                }
            }
            // Preserve the pending impulse through a real full-engine snapshot between preparation and launch.
            Restore(engine, baseline);
            engine.Input = Keys.JUMP;
            BaseEngine.RunSingleFrame();
            byte[] prepared = Snapshot(engine);
            var expectedFrames = new List<(Vector Origin, Vector Velocity)>();
            for (int frame = 0; frame < 30; frame++)
            {
                engine.Input = frame < 7 ? Keys.JUMP : Keys.NONE;
                BaseEngine.RunSingleFrame();
                expectedFrames.Add((engine.Player.Origin, engine.Player.Velocity));
            }
            Restore(engine, prepared);
            for (int frame = 0; frame < expectedFrames.Count; frame++)
            {
                engine.Input = frame < 7 ? Keys.JUMP : Keys.NONE;
                BaseEngine.RunSingleFrame();
                Require(expectedFrames[frame] == (engine.Player.Origin, engine.Player.Velocity), $"Prepared-jump restore differs at frame {frame}.");
            }

            // The transition pauses displacement but retains slow-walk speed; its frame-local flag must be consumed.
            Restore(engine, baseline);
            engine.Input = Keys.RIGHT;
            bool reachedTransition = false;
            for (int frame = 0; frame < 12; frame++)
            {
                BaseEngine.RunSingleFrame();
                if (engine.Player.WalkingOnly && engine.Player.Velocity.X == engine.Player.Physics.PreWalkingSpeed)
                {
                    reachedTransition = true;
                    break;
                }
            }
            Require(reachedTransition, "X2 walking transition did not retain its stored slow-walk speed.");
            byte[] walkingTransition = Snapshot(engine);
            expectedFrames.Clear();
            for (int frame = 0; frame < 20; frame++)
            {
                engine.Input = frame < 3 ? Keys.RIGHT : frame < 10 ? Keys.RIGHT | Keys.DASH | Keys.JUMP : Keys.RIGHT;
                BaseEngine.RunSingleFrame();
                expectedFrames.Add((engine.Player.Origin, engine.Player.Velocity));
            }
            Restore(engine, walkingTransition);
            for (int frame = 0; frame < expectedFrames.Count; frame++)
            {
                engine.Input = frame < 3 ? Keys.RIGHT : frame < 10 ? Keys.RIGHT | Keys.DASH | Keys.JUMP : Keys.RIGHT;
                BaseEngine.RunSingleFrame();
                Require(expectedFrames[frame] == (engine.Player.Origin, engine.Player.Velocity), $"Walking-transition restore differs at frame {frame}.");
            }
            engine.PlayerPhysics = PlayerPhysicsProfile.Legacy;
            Restore(engine, baseline);
            Require(engine.Player.Physics == PlayerPhysicsProfile.Legacy, "Restored player did not use the selected legacy configuration.");
            var legacyOrigin = engine.Player.Origin;
            engine.Input = Keys.JUMP;
            BaseEngine.RunSingleFrame();
            Require(engine.Player.Velocity.Y == 0, "Legacy preparation speed changed.");
            engine.Input = Keys.NONE;
            BaseEngine.RunSingleFrame();
            Require(engine.Player.Origin.Y < legacyOrigin.Y && engine.Player.Velocity.Y < 0, "Legacy release-on-launch behavior changed.");
            Console.WriteLine($"PASS real player loop, {compared} original X2 jump observations, tap cancellation, legacy behavior, 30-frame prepared-state replay and 20-frame walking-transition replay.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
        finally { BaseEngine.DisposeEngine(); Environment.SetEnvironmentVariable("XSHARP_PHYSICS", previousProfile); }
    }

    private static byte[] Snapshot(BaseEngine engine)
    {
        using var memory = new MemoryStream();
        engine.Serialize(new BinaryWriter(memory));
        return memory.ToArray();
    }
    private static void Restore(BaseEngine engine, byte[] state)
    {
        using var memory = new MemoryStream(state);
        using var reader = new BinaryReader(memory);
        engine.Deserialize(reader);
    }
    private static void Require(bool value, string message)
    {
        if (!value)
            throw new InvalidOperationException(message);
    }
}
