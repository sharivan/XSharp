using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Enemies.X2;

internal static class SlidameEncounterSmoke
{
    internal static int Run(BaseEngine engine)
    {
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 0 && engine.LevelAssetsPrecached,
            "The Slidame check requires the imported X2 Intro package.");
        Require(engine.HasNativeSoundAssets(OriginalGame.X2, "Song-19"), "The Intro sound context was not precached.");
        var sounds = (System.Collections.ICollection)typeof(BaseEngine).GetField("precachedSounds",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (6327, 512);
        engine.Player.NoClip = true;

        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action.StartsWith("Slidame ", StringComparison.Ordinal)) requests.Add(request);
        };
        for (int tick = 0; tick < 240 && requests.Count == 0; tick++) RunFrame();
        Require(requests.Count == 2 && requests.All(request => request.Command == 0x71 && request.Context == "Song-19"),
            "The first pulse must come from both side devices.");
        Require(new[] { 4, 6, 7 }.Select(engine.GetSoundChannelByIndex)
            .Any(channel => channel?.Stream.Source?.Names.Contains("Native/X2/Song-19/71") == true),
            "The prepared field movement clip did not reach a device channel.");
        CheckTerrain(6440, 359, 1);
        CheckTerrain(6456, 487, 5);
        CheckTerrain(6616, 359, 1);

        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, leaveOpen: true)) engine.Serialize(writer);
        var expected = Capture(48);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, leaveOpen: true)) engine.Deserialize(reader);
        CheckTerrain(6440, 359, 1);
        Require(expected.SequenceEqual(Capture(48)), "The moving field diverged after restoring the save state.");
        for (int tick = 0; tick < 160 && !requests.Any(request => request.Command == 0x5D); tick++) RunFrame();
        Require(requests.Any(request => request.Command == 0x5D && request.Context == "Common"),
            "The fields never reached their closure signal.");
        Require(sounds.Count == soundCount, "The encounter loaded sounds during gameplay.");

        Console.WriteLine(JsonSerializer.Serialize(new { slidameEncounter = true, introFieldCue = true, closureCue = true,
            placedMapWrites = true, restoredFrames = 48, runtimeSoundCacheGrowth = false }));
        return 0;

        void RunFrame()
        {
            engine.Player.Origin = (6455, 688);
            engine.Player.Velocity = default;
            BaseEngine.RunSingleFrame();
        }

        string[] Capture(int count)
        {
            var result = new string[count];
            requests.Clear();
            for (int i = 0; i < count; i++)
            {
                int firstRequest = requests.Count;
                RunFrame();
                result[i] = string.Join("|", engine.Entities
                    .Where(entity => entity.Alive && entity.GetType().Name.StartsWith(nameof(Slidame), StringComparison.Ordinal))
                    .OrderBy(entity => entity.Index).Select(entity => $"{entity.Index}/{entity.Origin}/{(entity as Sprite)?.Velocity}"))
                    + ":" + string.Join(",", requests.Skip(firstRequest).Select(request => request.Command));
            }
            return result;
        }

        void CheckTerrain(int x, int y, int id) => Require(ReferenceEquals(engine.World.ForegroundLayout.GetMapFrom((x, y)),
            engine.ResolveLevelMap("ForegroundTilemap", id)), $"Wrong Slidame map at {x},{y}.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
