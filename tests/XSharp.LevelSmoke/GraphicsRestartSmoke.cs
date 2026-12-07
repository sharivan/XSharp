using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;

internal static class GraphicsRestartSmoke
{
    internal static int Run(Action<string, string, string> initialize)
    {
        var results = new List<object>();
        foreach (string target in new[] { "dx11", "gl", "dx9", "dx11" })
        {
            var engine = BaseEngine.Engine;
            string before = Observe(engine);
            var oldPlayer = engine.Player;
            var oldEngine = engine;
            string from = engine.GraphicsDriver;
            Console.WriteLine(JsonSerializer.Serialize(new { switching = true, from, target, device = engine.ActiveGraphicsDevice?.Name }));
            engine.Console.Variables["r_driver"].Set(target);
            bool hostRestart = (bool) typeof(BaseEngine).GetMethod("ApplyGraphicsRestart", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!;
            if (hostRestart) XSharp.DesktopGraphicsSession.Restart(initialize, message => throw new InvalidOperationException(message));
            engine = BaseEngine.Engine;
            if (engine.GraphicsDriver != target || engine.GraphicsRestartTarget != null)
                throw new InvalidOperationException("Graphics restart did not select the requested backend.");
            if (Observe(engine) != before) throw new InvalidOperationException("Graphics restart changed simulation state.");
            if (!hostRestart && (!ReferenceEquals(oldEngine, engine) || !ReferenceEquals(oldPlayer, engine.Player)))
                throw new InvalidOperationException("Compatible SDL backend switch recreated the engine/player.");
            BaseEngine.RunSingleFrame();
            if (engine.FrameCounter != long.Parse(JsonDocument.Parse(before).RootElement.GetProperty("frame").GetRawText()) + 1)
                throw new InvalidOperationException("Restarted engine did not complete the next simulation update.");
            results.Add(new { from, target, hostRestart, samePlayer = ReferenceEquals(oldPlayer, engine.Player), simulationPreserved = true });
        }
        foreach (var device in BaseEngine.Engine.GraphicsDevices.Where(d => d.Driver == "dx11" && !d.Software))
        {
            var engine = BaseEngine.Engine;
            Console.WriteLine(JsonSerializer.Serialize(new { switchingDevice = device.Id, device.Name }));
            string before = Observe(engine);
            var player = engine.Player;
            engine.Console.Variables["r_device"].Set(device.Id);
            bool hostRestart = (bool)typeof(BaseEngine).GetMethod("ApplyGraphicsRestart", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null)!;
            if (hostRestart || !ReferenceEquals(engine, BaseEngine.Engine) || !ReferenceEquals(player, engine.Player))
                throw new InvalidOperationException("D3D11 device selection recreated the engine/player.");
            if (engine.ActiveGraphicsDevice?.Id != device.Id || Observe(engine) != before)
                throw new InvalidOperationException("D3D11 device selection changed simulation state or selected the wrong adapter.");
            BaseEngine.RunSingleFrame();
            results.Add(new { target = "dx11", device = device.Id, device.Name, hostRestart, samePlayer = true, simulationPreserved = true });
        }
        Console.WriteLine(JsonSerializer.Serialize(new { graphicsRestart = true, results, muted = true }));
        BaseEngine.Engine.Dispose();
        return 0;
    }

    private static string Observe(BaseEngine engine) => JsonSerializer.Serialize(new
    {
        frame = engine.FrameCounter, rng = engine.RNG.Value,
        entities = engine.Entities.Where(e => e.Alive).OrderBy(e => e.Index).Select(e => new
        {
            e.Index, type = e.GetType().FullName, x = e.Origin.X.RawValue, y = e.Origin.Y.RawValue,
            state = e.CurrentStateID, vx = e is Sprite s ? s.Velocity.X.RawValue : 0,
            vy = e is Sprite t ? t.Velocity.Y.RawValue : 0,
            animation = e is Sprite a ? a.CurrentAnimationIndex : -1,
            animationFrame = e is Sprite b ? b.CurrentAnimation?.CurrentFrame : -1
        }),
        session = engine.GameManager.CaptureState()
    });
}
