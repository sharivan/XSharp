using System.Text;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Sound;

internal static class HangedReploidSmoke
{
    internal static int Run(BaseEngine engine, string? capturePath)
    {
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        // Cross the 352 admission column for the hanging actor at X=373.
        engine.Camera.LeftTop = (95, 760);
        engine.Player.NoClip = true;
        engine.Player.Origin = (352, 880);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(HangedReploid).FullName)
                requests.Add(request);
        };
        for (int i = 0; i < 3; i++) BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (96, 760);
        BaseEngine.RunSingleFrame();
        engine.Camera.LeftTop = (256, 760);
        for (int i = 0; i < 30; i++)
            BaseEngine.RunSingleFrame();
        HangedReploid Body() => engine.Entities.OfType<HangedReploid>()
            .Single(actor => actor.Alive && actor.PixelOrigin.X >= 370 && actor.PixelOrigin.X <= 375);
        var body = Body();
        Require(!body.Released && body.Health == 1 && requests.Count == 0, "Hanging/alert state changed HP or played landing audio.");
        engine.Player.Origin = (body.PixelOrigin.X, 880);
        bool takeoffVoice = false, landingVoice = false;
        for (int i = 0; i < 240 && !requests.Any(request => request.Command == 9); i++)
        {
            BaseEngine.RunSingleFrame();
            takeoffVoice |= Cached(8);
            landingVoice |= Cached(9);
        }
        Require(body.Released && body.Health == 8 && takeoffVoice && landingVoice &&
            requests.Select(request => request.Command).Take(2).SequenceEqual(new byte[] { 8, 9 }),
            "Normal release did not use its silent drop and cached 08/09 jump cycle.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true))
            engine.Serialize(writer);
        var expected = Observe();
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true))
            engine.Deserialize(reader);
        Require(Observe().SequenceEqual(expected), "Native hop cycle/audio diverged after restoring state.");
        if (capturePath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capturePath)!);
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capturePath, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        Console.WriteLine("Hanged Reploid activation, cached jump/landing audio, native hop cycle and state replay passed.");
        return 0;

        bool Cached(byte command) => Enumerable.Range(0, 8).Any(index =>
            engine.GetSoundChannelByIndex(index).Stream.Source?.Names.Contains($"Native/X2/Common/{command:X2}") == true);

        string[] Observe()
        {
            var frames = new List<string>();
            for (int i = 0; i < 180; i++)
            {
                int start = requests.Count;
                BaseEngine.RunSingleFrame();
                var actor = engine.Entities.OfType<HangedReploid>().Single(candidate => candidate.Alive);
                Require(!engine.Entities.Any(entity => entity.Alive && entity.GetType().Name == "EnemyShot"),
                    "Normal Hanged Reploid cycle emitted an unsupported projectile.");
                frames.Add($"{actor.Origin}:{actor.Velocity}:{actor.CurrentAnimation.CurrentFrame}:" +
                    string.Join(',', requests.Skip(start).Select(request => request.Command)));
            }
            return frames.ToArray();
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
