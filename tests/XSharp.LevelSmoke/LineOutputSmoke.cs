using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Geometry;

internal static class LineOutputSmoke
{
    internal static int Run(BaseEngine engine)
    {
        var start = Add<LogicalBranch>("line_start"); start.Origin = (100, 100);
        var end = Add<LogicalBranch>("line_end"); end.Origin = (103, 104);
        var line = Add<SourceLineTo>("line_sampler"); line.StartEntity = start; line.EndEntity = end;
        Add<LineVectorReceiver>("line_receiver"); BaseEngine.RunSingleFrame();
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), "line_sampler", "Line", "line_receiver", "Receive")]);
        engine.EntityOutputs.Bind();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        var expected = Trace();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
        if (!expected.SequenceEqual(Trace())) throw new InvalidOperationException("Line full-engine continuation diverged.");
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-line-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            engine.Demo.StartRecording(movie); expected = Trace(); engine.Demo.StopRecording();
            engine.Demo.StartPlayback(movie);
            if (!expected.SequenceEqual(Trace())) throw new InvalidOperationException("Line BK2 continuation diverged.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Console.WriteLine("Line output: 40-frame full-engine and 40-frame BK2 continuation matched frame/RNG/vector/recipient count/context/queue; exactly one directed sample per update; all eight audio channels stayed output-muted.");
        return 0;

        T Add<T>(string name) where T : Entity, new()
        { T entity = engine.Entities.Create<T>(); entity.TargetName = name; entity.Spawn(); return entity; }
        T Find<T>(string name) where T : Entity => engine.Entities.OfType<T>().Single(e => e.TargetName == name);
        string[] Trace()
        {
            int initial = Find<LineVectorReceiver>("line_receiver").Count;
            var rows = new List<string>();
            for (int i = 0; i < 40; i++)
            {
                int x = (i % 4) switch { 0 => 3, 1 => -3, 2 => 6, _ => 0 };
                int y = i % 4 == 2 ? 8 : 4;
                Find<LogicalBranch>("line_end").Origin = (100 + x, 100 + y);
                BaseEngine.RunSingleFrame(); var sink = Find<LineVectorReceiver>("line_receiver");
                int owner = Find<SourceLineTo>("line_sampler").Index;
                if (sink.Count != initial + i + 1 || sink.Value.X != x || sink.Value.Y != y ||
                    sink.Caller != owner || sink.Activator != owner || engine.EntityOutputs.PendingCount != 0)
                    throw new InvalidOperationException("Line direction/cadence/context mismatch.");
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{sink.Count}:{sink.Value}:{sink.Caller}:{sink.Activator}:{engine.EntityOutputs.PendingCount}");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("A line smoke channel became audible.");
            }
            return rows.ToArray();
        }
    }
}

public sealed class LineVectorReceiver : LogicalEntity
{
    public int Count { get; private set; }
    public Vector2 Value { get; private set; }
    public int Caller { get; private set; }
    public int Activator { get; private set; }
    [Input]
    public void Receive(Vector2 value, EntityIOContext context)
    { Count++; Value = value; Caller = context.Caller?.Index ?? -1; Activator = context.Activator?.Index ?? -1; }
}
