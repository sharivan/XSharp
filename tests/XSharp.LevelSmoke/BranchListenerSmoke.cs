using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;

internal static class BranchListenerSmoke
{
    internal static int Run(BaseEngine engine, bool group)
    {
        var a = Add<LogicalBranch>("branch_a"); var b = Add<LogicalBranch>("branch_b");
        var c = Add<LogicalBranch>("branch_c"); var sink = Add<MathCounter>("branch_result");
        var listener = Add<LogicalBranchListener>("branch_listener");
        sink.MaxValue = 1000;
        if (!group)
        {
            listener.Branch01 = a;
            listener.Branch02 = b;
            listener.Branch03 = c;
        }
        BaseEngine.RunSingleFrame();
        engine.EntityOutputs.Configure([
            new(Guid.NewGuid(), "branch_listener", "OnMixed", "branch_result", "Add", "1"),
            new(Guid.NewGuid(), "branch_listener", "OnAllTrue", "branch_result", "Add", "10"),
            new(Guid.NewGuid(), "branch_listener", "OnAllFalse", "branch_result", "Add", "100")]);
        if (group)
            engine.EntityOutputs.LinkProperty(listener, nameof(listener.Branch16), "branch_?");
        engine.EntityOutputs.Bind();
        a.SetValue(true);
        if (engine.EntityOutputs.PendingCount != 1) throw new InvalidOperationException("Missing branch change notification.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        var expected = Trace();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
        if (!expected.SequenceEqual(Trace())) throw new InvalidOperationException("Branch full-engine continuation diverged.");

        string movie = Path.Combine(Path.GetTempPath(), "xsharp-branches-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            Find<MathCounter>("branch_result").SetValue(0);
            Find<LogicalBranch>("branch_a").SetValue(true);
            engine.Demo.StartRecording(movie);
            expected = Trace();
            engine.Demo.StopRecording(); engine.Demo.StartPlayback(movie);
            if (!expected.SequenceEqual(Trace())) throw new InvalidOperationException("Branch BK2 continuation diverged.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Console.WriteLine($"Branch listener (group={group}): 40-frame full-engine and 40-frame BK2 continuation matched frame/RNG/branches/counter/queue; final aggregate contribution 112; all eight audio channels stayed output-muted.");
        return 0;

        T Add<T>(string name) where T : Entity, new()
        {
            T entity = engine.Entities.Create<T>(); entity.TargetName = name; entity.Spawn(); return entity;
        }
        T Find<T>(string name) where T : Entity => engine.Entities.OfType<T>().Single(e => e.TargetName == name);
        string[] Trace()
        {
            var rows = new List<string>();
            for (int i = 0; i < 40; i++)
            {
                if (i == 4) Find<LogicalBranch>("branch_b").SetValue(true);
                if (i == 10) Find<LogicalBranch>("branch_c").SetValue(true);
                if (i == 20) Find<LogicalBranch>("branch_a").SetValue(false);
                if (i == 30) Find<LogicalBranch>("branch_b").SetValue(false);
                if (i == 35) Find<LogicalBranch>("branch_c").SetValue(false);
                BaseEngine.RunSingleFrame();
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{Find<MathCounter>("branch_result").Value}:{engine.EntityOutputs.PendingCount}:" +
                    $"{Find<LogicalBranch>("branch_a").Value}:{Find<LogicalBranch>("branch_b").Value}:{Find<LogicalBranch>("branch_c").Value}");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("A branch smoke channel became audible.");
            }
            if (Find<MathCounter>("branch_result").Value != 112 || engine.EntityOutputs.PendingCount != 0)
                throw new InvalidOperationException("Branch aggregate contribution or final queue mismatch.");
            return rows.ToArray();
        }
    }
}
