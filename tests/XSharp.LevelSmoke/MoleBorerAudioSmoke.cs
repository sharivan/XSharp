using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class MoleBorerAudioSmoke
{
    private sealed record Frame(Vector Origin, Vector Velocity, int AnimationFrame, ushort Seed, int Cues);
    internal static void Check(BaseEngine engine)
    {
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int soundCount = sounds.Count;
        MoleBorer actor = engine.Entities.Create<MoleBorer>(new
        {
            Origin = engine.Player.Origin + (80, -60)
        });
        var requests = new List<NativeSoundRequest>();
        void Observe(NativeSoundRequest request)
        {
            if (request.Source == typeof(MoleBorer).FullName)
                requests.Add(request);
        }
        engine.NativeSoundRequested += Observe;
        actor.Spawn();
        for (int tick = 0; tick < 120 && requests.Count == 0; tick++)
            BaseEngine.RunSingleFrame();
        if (requests.Count != 1 || requests[0].Command != 0x42 || requests[0].Game != OriginalGame.X1 || !actor.Landed)
            throw new InvalidOperationException("The declared Mole Borer did not request its walking-frame cue on terrain.");
        int index = actor.Index;
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        Frame[] expected = Follow(30);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        actor = engine.Entities.OfType<MoleBorer>().Single(e => e.Index == index);
        Frame[] restored = Follow(30);
        if (!expected.SequenceEqual(restored) || expected.Sum(f => f.Cues) != 1)
            throw new InvalidOperationException("Restoring a walking Mole Borer changed its next footstep or engine frame sequence.");
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.NothingDropOdd = 1;
        int before = requests.Count;
        actor.Break();
        BaseEngine.RunSingleFrame();
        if (requests.Count != before + 1 || requests[^1].Command != 0x21 || requests.Any(r => r.Command == 0x23))
            throw new InvalidOperationException("The mechanical breakup gained a generic explosion cue.");
        if (sounds.Count != soundCount || !engine.LevelAssetsPrecached)
            throw new InvalidOperationException("Mole Borer gameplay grew the prepared asset cache.");
        engine.NativeSoundRequested -= Observe;

        Frame[] Follow(int count)
        {
            var frames = new Frame[count];
            for (int tick = 0; tick < count; tick++)
            {
                int before = requests.Count;
                BaseEngine.RunSingleFrame();
                frames[tick] = new(actor.Origin, actor.Velocity, actor.CurrentAnimation.CurrentFrame, engine.RNG.Value, requests.Count - before);
            }
            return frames;
        }
    }
}
