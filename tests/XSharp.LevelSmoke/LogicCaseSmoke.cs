using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;

internal static class LogicCaseSmoke
{
    internal static int Run(BaseEngine engine)
    {
        Add<LogicalCase>("router");
        Add<LogicalCompare>("left_sample");
        Add<LogicalCompare>("right_sample");
        Add<LogicalMultiCompare>("comparison");
        Add<RemapReceiver>("comparison_receiver");
        Add<LogicalBranch>("case_activator");
        Add<RemapReceiver>("case_receiver");
        BaseEngine.RunSingleFrame();
        engine.EntityOutputs.Configure([
            new(Guid.NewGuid(), "left_sample", "OnGreaterThan", "comparison", "InputValue"),
            new(Guid.NewGuid(), "right_sample", "OnGreaterThan", "comparison", "InputValue"),
            new(Guid.NewGuid(), "comparison", "OnEqual", "comparison_receiver", "Receive", "1"),
            new(Guid.NewGuid(), "comparison", "OnNotEqual", "comparison_receiver", "Receive", "0"),
            new(Guid.NewGuid(), "router", "OnCase01", "case_receiver", "Receive", "1", .05),
            new(Guid.NewGuid(), "router", "OnCase07", "case_receiver", "Receive", "7", .05),
            new(Guid.NewGuid(), "router", "OnCase16", "case_receiver", "Receive", "16", .05)
        ]);
        engine.EntityOutputs.Bind();
        Prepare();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        var expected = Trace();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        if (!expected.SequenceEqual(Trace()))
            throw new InvalidOperationException("logic_case save continuation diverged.");

        string movie = Path.Combine(Path.GetTempPath(), $"xsharp-case-{Guid.NewGuid():N}.bk2");
        try
        {
            Prepare();
            engine.Demo.StartRecording(movie);
            expected = Trace();
            engine.Demo.StopRecording();
            engine.Demo.StartPlayback(movie);
            if (!expected.SequenceEqual(Trace()))
                throw new InvalidOperationException("logic_case BK2 continuation diverged.");
            engine.Demo.StopPlayback();
        }
        finally
        {
            if (File.Exists(movie)) File.Delete(movie);
        }
        Console.WriteLine("Logic case: save and BK2 matched four shuffle rounds, three comparison batches, delayed values, context, RNG and queue.");
        return 0;

        void Add<T>(string name) where T : Entity, new()
        {
            T entity = engine.Entities.Create<T>();
            entity.TargetName = name;
            entity.Spawn();
        }

        T Find<T>(string name) where T : Entity => engine.Entities.OfType<T>().Single(e => e.TargetName == name);

        void Prepare()
        {
            Find<RemapReceiver>("case_receiver").Reset();
            var source = Find<LogicalCase>("router");
            var activator = Find<LogicalBranch>("case_activator");
            var context = new EntityIOContext(source, activator, activator);
            // The left contribution must survive the snapshot. The first right
            // sample alone would give equality if the accumulator were lost.
            var io = engine.EntityOutputs;
            io.FireTextInput(context, "left_sample", "SetValueCompare", "7.25");
            io.Drain();
            Find<RemapReceiver>("comparison_receiver").Reset();
            io.EnqueueInput("right_sample", "SetValueCompare", EntityIOValue.FromText("6"), .1, context);
            io.EnqueueInput("right_sample", "SetValueCompare", EntityIOValue.FromText("7.75"), .2, context);
            io.EnqueueInput("left_sample", "SetValueCompare", EntityIOValue.FromText("8"), .3, context);
            io.EnqueueInput("right_sample", "SetValueCompare", EntityIOValue.FromText("8"), .3, context);
            // Save after the first draw, before its delayed receiver runs.
            engine.EntityOutputs.FireTextInput(context, "router", "PickRandomShuffle");
            for (int i = 1; i < 12; i++)
                engine.EntityOutputs.EnqueueInput("router", "PickRandomShuffle", EntityIOValue.Void, i * .05, context);
            if (engine.EntityOutputs.PendingCount != 16)
                throw new InvalidOperationException("Missing scheduled case actions.");
        }

        string[] Trace()
        {
            var rows = new List<string>();
            var comparisons = new List<int>();
            var multi = Find<LogicalMultiCompare>("comparison");
            var comparison = Find<RemapReceiver>("comparison_receiver");
            var hits = new List<int>();
            var source = Find<LogicalCase>("router");
            var sink = Find<RemapReceiver>("case_receiver");
            var activator = Find<LogicalBranch>("case_activator");
            for (int i = 0; i < 40; i++)
            {
                BaseEngine.RunSingleFrame();
                if (comparison.Count > comparisons.Count)
                {
                    if (comparison.Caller != multi.Index || comparison.Activator != activator.Index)
                        throw new InvalidOperationException("Multi-compare lost caller or activator.");
                    comparisons.Add((int) comparison.Value);
                }
                if (sink.Count > hits.Count)
                {
                    if (sink.Caller != source.Index || sink.Activator != activator.Index || hits.LastOrDefault() == sink.Value)
                        throw new InvalidOperationException("Invalid case output context or repeated choice.");
                    hits.Add((int) sink.Value);
                }
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{sink.Count}:{sink.Value}:{sink.Caller}:{sink.Activator}:{engine.EntityOutputs.PendingCount}:" +
                    $"{comparison.Count}:{comparison.Value}:{comparison.Caller}:{comparison.Activator}");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("A case smoke channel became audible.");
            }
            if (comparison.Count != 3 || !comparisons.SequenceEqual(new[] { 0, 1, 1 }))
                throw new InvalidOperationException("Multi-compare lost a sample or fired more than once for a batch.");
            if (hits.Count != 12 || hits.Chunk(3).Any(round => !round.Order().SequenceEqual(new[] { 1, 7, 16 })) ||
                engine.EntityOutputs.PendingCount != 0)
                throw new InvalidOperationException("Incomplete case rounds.");
            return rows.ToArray();
        }
    }
}
