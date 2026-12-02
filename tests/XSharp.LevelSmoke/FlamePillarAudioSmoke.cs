using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class FlamePillarAudioSmoke
{
    private sealed record Frame(Vector Origin, Vector Velocity, int AnimationFrame, ushort Seed);

    internal static int Run(BaseEngine engine)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 4 || !engine.LevelAssetsPrecached)
            throw new InvalidOperationException("This check requires imported X1 stage 04, checkpoint 0.");
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(new Vector(2576, 949), false);
        var actor = engine.Entities.OfType<FlamePillar>().Single(e => e.Origin.X == 2640);
        int index = actor.Index;
        var requests = new List<(NativeSoundRequest Sound, int Age)>();
        engine.NativeSoundRequested += request =>
        {
            if (request.Action == "Flame Pillar emergence")
                requests.Add((request, actor.ControllerAge));
        };
        for (int tick = 0; tick < 12 && !actor.Alive; tick++)
            BaseEngine.RunSingleFrame();
        if (!actor.Alive)
            throw new InvalidOperationException("The first native Flame Pillar did not spawn from its placed event.");
        for (int tick = 0; tick < 60 && actor.ControllerAge < 48; tick++)
            BaseEngine.RunSingleFrame();
        if (requests.Count != 1 || requests[0].Age != 48 || requests[0].Sound.Game != OriginalGame.X1 ||
            requests[0].Sound.Command != 0x3F || requests[0].Sound.Context != "Common" || actor.Origin.Y != 1059)
            throw new InvalidOperationException($"Flame Pillar emergence gate differed: cues={requests.Count}, age={actor.ControllerAge}, y={actor.Origin.Y}.");
        var channel = new[] { 4, 6, 7 }.Select(engine.GetSoundChannelByIndex)
            .FirstOrDefault(c => c?.Stream.Source?.Names.Contains("Native/X1/Common/3F") == true);
        if (channel == null || !channel.Playing || channel.Stream.LoopPoint >= 0)
            throw new InvalidOperationException("The native emergence must play one finite prepared clip.");
        for (int tick = 0; tick < 70 && actor.ControllerAge < 100; tick++)
            BaseEngine.RunSingleFrame();
        CheckFloors(engine);
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        Frame[] expected = Follow(30);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        actor = engine.Entities.OfType<FlamePillar>().Single(e => e.Index == index);
        CheckFloors(engine);
        Frame[] restored = Follow(30);
        for (int tick = 0; tick < expected.Length; tick++)
            if (expected[tick] != restored[tick])
                throw new InvalidOperationException($"Restored Flame Pillar diverged at update {tick}: {expected[tick]} / {restored[tick]}.");
        for (int tick = 0; tick < 160 && requests.Count < 2; tick++)
            BaseEngine.RunSingleFrame();
        if (requests.Count != 2 || requests[1].Age != 269 || sounds.Count != soundCount || !engine.LevelAssetsPrecached)
            throw new InvalidOperationException($"Native repeat/cache gate differed: cues={requests.Count}, age={actor.ControllerAge}, cache={sounds.Count}/{soundCount}.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            flamePillarNativeAudio = true,
            stage = 4,
            placedEvent = true,
            firstCueAge = 48,
            secondCueAge = 269,
            finiteClip = true,
            floorPatches = 2,
            restoredFrames = 30,
            soundCount,
            runtimeCacheGrowth = false
        }));
        return 0;

        Frame[] Follow(int count)
        {
            var result = new Frame[count];
            for (int tick = 0; tick < count; tick++)
            {
                BaseEngine.RunSingleFrame();
                result[tick] = new(actor.Origin, actor.Velocity, actor.CurrentAnimation.CurrentFrame, engine.RNG.Value);
            }
            return result;
        }
    }

    private static void CheckFloors(BaseEngine engine)
    {
        var layout = engine.World.ForegroundLayout;
        if (!ReferenceEquals(layout.GetMapFrom(new Vector(2640, 944)), engine.ResolveLevelMap("ForegroundTilemap", 0x188)) ||
            !ReferenceEquals(layout.GetMapFrom(new Vector(2640, 928)), engine.ResolveLevelMap("ForegroundTilemap", 0x184)))
            throw new InvalidOperationException("The native Flame Pillar did not patch both original floor rows.");
    }
}
