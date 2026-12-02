using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Sound;

internal static class PararoidV1Smoke
{
    internal static int Run(BaseEngine engine, string? capturePath)
    {
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        engine.Camera.LeftTop = (4240, 1730);
        engine.Player.NoClip = true;
        engine.Player.Origin = (4400, 1878);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(PararoidV1).FullName)
                requests.Add(request);
        };
        for (int i = 0; i < 30; i++)
            BaseEngine.RunSingleFrame();
        var body = engine.Entities.OfType<PararoidV1>().First(actor => actor.Alive);
        body.KillOnOffscreen = false;
        Require(!engine.Player.InputLocked, "Flying Pararoid incorrectly captured player input.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var expected = Observe();
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(Observe().SequenceEqual(expected), "Flight, charge or animation diverged after restoring state.");
        Require(requests.Count == 0, "Flying/charging Pararoid emitted an unsupported action cue.");
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        Console.WriteLine("Pararoid V-1 imported resources, native animation, flight/charge and 180-frame state replay passed.");
        return 0;

        string[] Observe()
        {
            var frames = new List<string>();
            bool charged = false, glided = false;
            for (int i = 0; i < 180; i++)
            {
                BaseEngine.RunSingleFrame();
                var actor = engine.Entities.OfType<PararoidV1>().First(candidate => candidate.Alive);
                double speed = System.Math.Abs((double) actor.Velocity.X);
                charged |= speed == 5;
                glided |= speed == 0.5;
                frames.Add($"{actor.Origin}:{actor.Velocity}:{actor.Direction}:{actor.CurrentAnimation.CurrentFrame}");
            }
            Require(charged && glided, "Native half-pixel flight and five-pixel charge were not both exercised.");
            return frames.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
