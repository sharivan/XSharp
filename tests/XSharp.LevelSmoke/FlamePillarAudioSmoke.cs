using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class FlamePillarAudioSmoke
{
    private sealed record Frame(Vector Origin, Vector Velocity, int AnimationFrame, ushort Seed, Vector Shake, string Effects);

    internal static int Run(BaseEngine engine)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 4 || !engine.LevelAssetsPrecached)
            throw new InvalidOperationException("This check requires imported X1 stage 04, checkpoint 0.");
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        // The camera scanner admits only the entering column. Move past the
        // event at X=2640 before settling on the opening in the floor.
        engine.Player.NoClip = true;
        engine.Player.Origin = (2500, 900);
        for (int x = 2480; x <= 2576; x += 32)
        {
            engine.Camera.SetOrigin(new Vector(x, 949), false);
            foreach (var scanner in engine.Entities.OfType<XSharp.Engine.Entities.CameraEventSpawner>())
                scanner.OnCameraUpdated();
        }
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
            throw new InvalidOperationException($"The first pillar did not spawn: {engine.Camera.LeftTop}, {actor.Origin}, near={actor.SpawnOnNear}, pending={actor.Spawning}.");
        int warnings = 0;
        for (int tick = 0; tick < 60 && actor.ControllerAge < 48; tick++)
        {
            BaseEngine.RunSingleFrame();
            int age = actor.ControllerAge;
            if (age < 29) continue;
            var surface = engine.Entities.OfType<FlamePillarSurface>().Single(e => e.Alive && e.Origin.X == 2640);
            if (surface.Visible != (age > 29) || surface.CurrentAnimation.CurrentFrame != 10 + (age - 29) / 4 % 3 ||
                surface.Origin.Y.Floor() != 990)
                throw new InvalidOperationException($"Unexpected surface at {age}: {surface.Origin}, {surface.Visible}, {surface.CurrentAnimation.CurrentFrame}.");
            if (age is 30 or 32 or 41)
            {
                var sparks = engine.Entities.OfType<FlamePillarSpark>().Where(e => e.Alive && e.FrameCounter == 0 &&
                    e.Origin.X >= 2640 && e.Origin.X <= 2656).OrderBy(e => e.Origin.X.RawValue).ToArray();
                int dx = age == 30 ? 0 : 1;
                int image = age == 30 ? 8 : age == 32 ? 6 : 9;
                if (sparks.Length != 2 || sparks[0].Origin.X.Floor() != 2640 + dx || sparks[1].Origin.X.Floor() != 2656 - dx ||
                    sparks[0].Origin.Y.Floor() != 983 || sparks[1].Origin.Y.Floor() != 995 ||
                    sparks.Any(e => e.CurrentAnimation.CurrentFrame != image || !e.Visible || e.CheckTouchingEntities) ||
                    sparks[0].Direction == sparks[1].Direction)
                    throw new InvalidOperationException($"Unexpected spark pair at {age}: {DescribeEffects()}.");
                warnings++;
            }
        }
        if (warnings != 3) throw new InvalidOperationException("Missing warning bursts.");
        if (requests.Count != 1 || requests[0].Age != 48 || requests[0].Sound.Game != OriginalGame.X1 ||
            requests[0].Sound.Command != 0x3F || requests[0].Sound.Context != "Common" || actor.Origin.Y != 1059)
            throw new InvalidOperationException($"Flame Pillar emergence gate differed: cues={requests.Count}, age={actor.ControllerAge}, y={actor.Origin.Y}.");
        var channel = new[] { 4, 6, 7 }.Select(engine.GetSoundChannelByIndex)
            .FirstOrDefault(c => c?.Stream.Source?.Names.Contains("Native/X1/Common/3F") == true);
        if (channel == null || !channel.Playing || channel.Stream.LoopPoint >= 0)
            throw new InvalidOperationException("The native emergence must play one finite prepared clip.");
        int floorBursts = 0, shakeTicks = 0;
        for (int tick = 0; tick < 70 && actor.ControllerAge < 100; tick++)
        {
            BaseEngine.RunSingleFrame();
            var pieces = engine.Entities.OfType<FlamePillarFragment>().Where(e => e.Alive && e.Control.Tick == 0 &&
                e.Origin.X.Floor() == 2640).OrderBy(e => e.NativeSlot).ToArray();
            if (pieces.Length != 0)
            {
                if (!pieces.Select(e => e.CurrentAnimation.CurrentFrame).SequenceEqual(new[] { 3, 5, 4, 5, 3 }) ||
                    pieces.Any(e => e.Visible || e.CheckTouchingEntities))
                    throw new InvalidOperationException($"Unexpected floor burst: {DescribeEffects()}.");
                floorBursts++;
            }
            if (floorBursts > 0)
            {
                var offset = engine.WorldCameraLeftTop - engine.Camera.LeftTop;
                if (offset.X != (shakeTicks < 31 && shakeTicks % 2 == 1 ? 6 : 0))
                    throw new InvalidOperationException($"Unexpected shake {offset} on tick {shakeTicks}.");
                shakeTicks++;
            }
        }
        if (floorBursts != 2) throw new InvalidOperationException($"Expected two bursts, got {floorBursts}.");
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
            warnings,
            floorBursts,
            shakeTicks,
            restoredFrames = 30,
            soundCount,
            runtimeCacheGrowth = false
        }));
        return 0;

        string DescribeEffects() => string.Join("|", engine.Entities.OfType<FlamePillarEffect>()
            .Where(e => e.Alive).OrderBy(e => e.NativeSlot)
            .Select(e => $"{e.NativeSlot}:{e.CurrentAnimation.CurrentFrame}:{e.Visible}:{e.Origin}:{e.Velocity}:{e.FrameCounter}"));

        Frame[] Follow(int count)
        {
            var result = new Frame[count];
            for (int tick = 0; tick < count; tick++)
            {
                BaseEngine.RunSingleFrame();
                result[tick] = new(actor.Origin, actor.Velocity, actor.CurrentAnimation.CurrentFrame, engine.RNG.Value,
                    engine.WorldCameraLeftTop - engine.Camera.LeftTop, DescribeEffects());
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
