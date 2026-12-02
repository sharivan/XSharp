using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Sound;

internal static class AxeMaxAudioSmoke
{
    internal static void Check(BaseEngine engine)
    {
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var sounds = (System.Collections.ICollection) typeof(BaseEngine).GetField("precachedSounds", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        int cached = sounds.Count;
        AxeMax actor = engine.Entities.Create<AxeMax>(new
        {
            Origin = engine.Player.Origin + (-64, -32)
        });
        actor.Spawn();
        for (int tick = 0; tick < 4; tick++)
            BaseEngine.RunSingleFrame();
        var cues = requests.Where(r => r.Action == "Axe Max log formation").ToArray();
        if (cues.Length != 3 || cues.Any(r => r.Game != OriginalGame.X1 || r.Command != 0x7D) ||
            !new[] { 4, 6, 7 }.Any(i => engine.GetSoundChannelByIndex(i).Stream.Source?.Names.Contains("Native/X1/Common/7D") == true))
            throw new InvalidOperationException("Axe Max did not initialize its base and two logs with prepared native X1 formation cues.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        for (int tick = 0; tick < 10; tick++)
            BaseEngine.RunSingleFrame();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true))
            engine.Deserialize(reader);
        for (int tick = 0; tick < 10; tick++)
            BaseEngine.RunSingleFrame();
        if (requests.Count(r => r.Action == "Axe Max log formation") != 3 || sounds.Count != cached)
            throw new InvalidOperationException("Restoring initialized Axe Max logs replayed formation cues or loaded gameplay assets.");
        actor = engine.Entities.OfType<AxeMax>().Single(a => a.Alive);
        actor.Kill();
        BaseEngine.RunSingleFrame();
        engine.NativeSoundRequested -= requests.Add;
    }
}
