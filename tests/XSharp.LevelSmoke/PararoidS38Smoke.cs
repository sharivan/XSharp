using System.Text;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Enemies.X2;

internal static class PararoidS38Smoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 1 &&
            engine.HasNativeSoundAssets(OriginalGame.X2, "Song-12"),
            "Use the imported X2 stage 01 and installed Song-12 assets.");
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.StopMoving();
        engine.Camera.LeftTop = (2816, 256);
        engine.Player.NoClip = true;
        engine.Player.Origin = (2890, 351);

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(PararoidS38).FullName) requests.Add(request);
        };
        for (int i = 0; i < 50 && requests.Count == 0; i++) BaseEngine.RunSingleFrame();
        Require(requests is [{ Command: 0x75, Context: "Song-12" }] && IsCachedVoicePlaying(0x75),
            "The first pulse did not start a cached Song-12 voice.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true)) engine.Serialize(writer);
        var expected = Finish();
        Require(expected.Select(r => r.Command).SequenceEqual(new byte[] { 0x75, 0x75, 0x2C }) &&
            expected.Select(r => r.Frame - requests[0].Frame).SequenceEqual(new long[] { 72, 145, 218 }) &&
            expected.All(r => r.Context == "Song-12"), "The three remaining cues did not follow the opening timeline.");

        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true)) engine.Deserialize(reader);
        Require(Finish().SequenceEqual(expected), "The opening cues diverged after restoring the assembly.");
        Console.WriteLine("Pararoid S-38 opening, precached voices and save-state replay passed.");
        return 0;

        NativeSoundRequest[] Finish()
        {
            int first = requests.Count;
            for (int i = 0; i < 218; i++) BaseEngine.RunSingleFrame();
            Require(IsCachedVoicePlaying(0x2C), "The transformation burst did not use its cached voice.");
            for (int i = 0; i < 59; i++) BaseEngine.RunSingleFrame();
            var body = engine.Entities.OfType<PararoidS38>().Single(actor => actor.Alive);
            Require(body.Origin == (3017.75, 443.25),
                $"The imported solid map did not stop the body at the recorded position: {body.Origin}.");
            return requests.Skip(first).ToArray();
        }

        bool IsCachedVoicePlaying(int command) => new[] { 4, 6, 7 }.Any(index =>
            engine.GetSoundChannelByIndex(index).Stream.Source?.Names.Contains($"Native/X2/Song-12/{command:X2}") == true);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
