using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;

internal static class SeaCanthllerSmoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 3 &&
            engine.HasNativeSoundAssets(OriginalGame.X2, "Song-15"), "Use the imported X2 stage 03 and installed Song-15 assets.");
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Source == typeof(SeaCanthller).FullName) requests.Add(request);
        };
        SeaCanthller? body = null;
        for (int i = 0; i < 600 && Parts(engine).Length < 8; i++)
        {
            BaseEngine.RunSingleFrame();
            body = engine.Entities.OfType<SeaCanthller>().SingleOrDefault(e => e.Alive);
        }
        Require(body is { ControllerAge: 2 } && (body.Origin.X.RawValue >> 8) == 33279 &&
            body.Origin.Y == 1200 && body.Health == 6,
            $"The imported startup did not establish the encounter's origin and part count. Age {body?.ControllerAge}, " +
            $"X {body?.Origin.X.Floor()}, Y {body?.Origin.Y.Floor()}, parts {Parts(engine).Length}.");
        var parts = Parts(engine);
        Require(parts.Length == 8 && parts.All(part => part.Visible && part.Origin == body!.PixelOrigin) &&
            parts.Select(part => part.CurrentAnimation.CurrentFrame).Distinct().Count() == 8,
            "The assembly did not spawn eight independent native poses.");

        // Body speed depends on X's horizontal distance. Stop on the final
        // gate request so a later voice cannot replace it before inspection.
        int gates = 0;
        for (int i = 0; i < 900 && gates < 8; i++)
        {
            BaseEngine.RunSingleFrame();
            gates = requests.Count(request => request.Command == 0x5D);
        }
        Require(requests.Any(request => request.Command == 0x70) && gates == 8 &&
            requests.All(request => request.Game == OriginalGame.X2 && request.Context == "Song-15"),
            $"The runtime did not route the waypoint and gate cues to the stage bank. " +
            $"Age {body!.ControllerAge}, position {body.Origin}, player {engine.Player.Origin}, " +
            $"requests {string.Join(", ", requests.GroupBy(request => (request.Command, request.Context)).Select(group => $"{group.Key}: {group.Count()}"))}.");
        Require(engine.World.ForegroundLayout.GetMapFrom((296, 1272)).ID ==
            engine.ResolveLevelMap("ForegroundTilemap", 4).ID, "The original entrance strip was not written to the level.");
        Require(new[] { 4, 6, 7 }.Any(index => engine.GetSoundChannelByIndex(index).Stream.Source?.Names
            .Contains("Native/X2/Song-15/5D") == true), "The gate cue did not start a cached voice.");

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true)) engine.Serialize(writer);
        for (int i = 0; i < 24; i++) BaseEngine.RunSingleFrame();
        var expected = Snapshot(engine);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true)) engine.Deserialize(reader);
        for (int i = 0; i < 24; i++) BaseEngine.RunSingleFrame();
        Require(Snapshot(engine).SequenceEqual(expected), "The body or linked parts diverged after restoring the moving encounter.");
        Console.WriteLine(JsonSerializer.Serialize(new { seaCanthller = true, parts = parts.Length,
            nativeGate = true, cachedAudio = true, saveRoundTrip = true }));
        return 0;
    }

    private static Sprite[] Parts(BaseEngine engine) => engine.Entities.OfType<Sprite>()
        .Where(sprite => sprite.Alive && sprite.GetType().Name == "SeaCanthllerPart").OrderBy(sprite => sprite.Index).ToArray();

    private static (Vector Origin, Vector Velocity, int Frame)[] Snapshot(BaseEngine engine)
    {
        var body = engine.Entities.OfType<SeaCanthller>().Single();
        return Parts(engine).Select(part => (part.Origin, part.Velocity, (int)part.CurrentAnimation.CurrentFrame))
            .Prepend((body.Origin, body.Velocity, body.ControllerAge)).ToArray();
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
