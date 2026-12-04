using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;

internal static class MathRemapSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var remap = Add<MathRemap>("native_remap"); remap.MinInput = 100; remap.MaxInput = 0;
        Add<LogicalBranch>("remap_activator"); Add<RemapReceiver>("remap_receiver");
        BaseEngine.RunSingleFrame();
        if (remap.MinInput != 0 || remap.MaxInput != 100) throw new InvalidOperationException("Authored remap input bounds were not normalized.");
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "native_remap", "OutValue", "remap_receiver", "Receive", Delay: .05)]);
        engine.EntityOutputs.Bind(); Prepare();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        var expected = Trace(); saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
        if (!expected.SequenceEqual(Trace())) throw new InvalidOperationException("Remap full-engine continuation diverged.");
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-remap-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            Find<RemapReceiver>("remap_receiver").Reset(); Prepare();
            engine.Demo.StartRecording(movie); expected = Trace(); engine.Demo.StopRecording();
            engine.Demo.StartPlayback(movie);
            if (!expected.SequenceEqual(Trace())) throw new InvalidOperationException("Remap BK2 continuation diverged.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Console.WriteLine("Math remap: 40-frame full-engine and 40-frame BK2 continuation matched frame/RNG/value/count/context/flags/queue; five delayed outputs totaled 190; all eight channels stayed output-muted.");
        return 0;

        T Add<T>(string name) where T : Entity, new()
        { T entity = engine.Entities.Create<T>(); entity.TargetName = name; entity.Spawn(); return entity; }
        T Find<T>(string name) where T : Entity => engine.Entities.OfType<T>().Single(e => e.TargetName == name);
        void Send(string value)
        {
            var source = Find<MathRemap>("native_remap"); var activator = Find<LogicalBranch>("remap_activator");
            engine.EntityOutputs.FireTextInput(new EntityIOContext(source, activator, activator), "native_remap", "InValue", value);
        }
        void Prepare()
        {
            var source = Find<MathRemap>("native_remap"); source.Enable();
            source.MinOutput = 20; source.MaxOutput = 60; source.IgnoreOutOfRange = true; source.ClampOutputToRange = false;
            Send("25"); if (engine.EntityOutputs.PendingCount != 1) throw new InvalidOperationException("Missing delayed remap output.");
        }
        string[] Trace()
        {
            var rows = new List<string>();
            for (int i = 0; i < 40; i++)
            {
                var source = Find<MathRemap>("native_remap");
                if (i == 0) Send("-100");
                if (i == 2) Send("25");
                if (i == 5) Send("200");
                if (i == 6) { source.Disable(); Send("25"); }
                if (i == 7) source.Enable();
                if (i == 12) { source.IgnoreOutOfRange = false; source.ClampOutputToRange = true; Send("200"); }
                if (i == 22) { source.MinOutput = 60; source.MaxOutput = 20; Send("25"); }
                if (i == 30) { source.ClampOutputToRange = false; Send("25"); }
                BaseEngine.RunSingleFrame(); var sink = Find<RemapReceiver>("remap_receiver");
                if (sink.Count > 0 && (sink.Caller != source.Index || sink.Activator != Find<LogicalBranch>("remap_activator").Index))
                    throw new InvalidOperationException("Remap caller/activator changed.");
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{sink.Count}:{sink.Value}:{sink.Total}:{sink.Caller}:{sink.Activator}:" +
                    $"{source.Enabled}:{source.IgnoreOutOfRange}:{source.ClampOutputToRange}:{engine.EntityOutputs.PendingCount}");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("A remap smoke channel became audible.");
            }
            var final = Find<RemapReceiver>("remap_receiver");
            if (final.Count != 5 || final.Total != 190 || engine.EntityOutputs.PendingCount != 0)
                throw new InvalidOperationException("Remap accepted-output contribution mismatch.");
            return rows.ToArray();
        }
    }

}

public sealed class RemapReceiver : LogicalEntity
{
    public int Count { get; private set; }
    public float Value { get; private set; }
    public float Total { get; private set; }
    public int Caller { get; private set; }
    public int Activator { get; private set; }
    public void Reset() { Count = 0; Value = Total = 0; Caller = Activator = -1; }
    [Input] public void Receive(float value, EntityIOContext context)
    { Count++; Value = value; Total += value; Caller = context.Caller?.Index ?? -1; Activator = context.Activator?.Index ?? -1; }
}
