using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class JellySeekerAudioSmoke
{
    private sealed record Frame(Vector Origin, Vector Velocity, int AnimationFrame, ushort Seed, int Cues);
    internal static int Run(BaseEngine engine)
    {
        if (!engine.LevelAssetsPrecached || !engine.HasNativeSoundAssets(OriginalGame.X2, "Song-15"))
            throw new InvalidOperationException("Jelly Seeker's stage bank was not prepared during loading.");
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        engine.Player.MakeInvincible();
        engine.Camera.FocusOn = null!;
        var origin = engine.Player.Origin + (64, -60);
        JellySeeker actor = engine.Entities.Create<JellySeeker>(new
        {
            Origin = origin
        });
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += request => { if (request.Action == "Jelly Seeker electric discharge") requests.Add(request); };
        engine.RNG.UpdateSeed(15);
        actor.Spawn();
        for (int tick = 0; tick < 100 && requests.Count == 0; tick++)
            BaseEngine.RunSingleFrame();
        if (requests.Count != 1 || actor.Phase != JellySeekerPhase.Discharging || actor.Origin != origin)
            throw new InvalidOperationException("The native discharge did not start from the preparation animation.");
        var channel = new[] { 4, 6, 7 }.Select(engine.GetSoundChannelByIndex)
            .FirstOrDefault(c => c?.Stream.Source?.Names.Contains("Native/X2/Song-15/74") == true);
        // A short decoded source can be fully submitted to the output queue before
        // the frame ends. Pending device output, rather than provider Playing, owns its tail.
        if (channel == null || !channel.OutputPending || channel.Stream.LoopPoint >= 0)
            throw new InvalidOperationException($"The discharge did not use a finite prepared native clip: channel={channel?.Index}, pending={channel?.OutputPending}, provider={channel?.Playing}, loop={channel?.Stream.LoopPoint}.");
        int index = actor.Index;
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        Frame[] expected = Follow(30);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        actor = engine.Entities.OfType<JellySeeker>().Single(e => e.Index == index);
        Frame[] restored = Follow(30);
        if (!expected.SequenceEqual(restored) || expected.Sum(f => f.Cues) != 10)
            throw new InvalidOperationException("Restoring the active discharge changed its animation/cue or engine RNG schedule.");
        if (sounds.Count != soundCount || !engine.LevelAssetsPrecached || !engine.HasNativeSoundAssets(OriginalGame.X2, "Song-15"))
            throw new InvalidOperationException("Gameplay/restore lost the declared bank or grew the asset cache.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            jellySeekerNativeAudio = true,
            finiteClip = true,
            context = "Song-15",
            restoredFrames = 30,
            restoredPulses = 10,
            soundCount,
            runtimeCacheGrowth = false
        }));
        return 0;

        Frame[] Follow(int count)
        {
            var result = new Frame[count];
            for (int tick = 0; tick < count; tick++)
            {
                int before = requests.Count;
                BaseEngine.RunSingleFrame();
                result[tick] = new(actor.Origin, actor.Velocity, actor.CurrentAnimation.CurrentFrame, engine.RNG.Value, requests.Count - before);
            }
            return result;
        }
    }
}
