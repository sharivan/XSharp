using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Sound;

internal static class EntityOutputSmoke
{
    internal static int Run(BaseEngine engine)
    {
        LogicalTimer source = engine.Entities.Create<LogicalTimer>();
        source.TargetName = "native_io_source";
        source.Interval = int.MaxValue;
        source.Spawn();
        LogicalTimer target = engine.Entities.Create<LogicalTimer>();
        target.TargetName = "native_io_target";
        target.Interval = int.MaxValue;
        target.Spawn();
        MathCounter query = engine.Entities.Create<MathCounter>(new { MaxValue = 6f });
        query.TargetName = "io_query";
        query.Spawn();
        MathCounter requester = engine.Entities.Create<MathCounter>();
        requester.TargetName = "io_requester";
        requester.Spawn();
        BaseEngine.RunSingleFrame();
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), source.TargetName, "OnTimer", target.TargetName, "Increment", "7", 0.5, true)]);
        engine.EntityOutputs.Bind();
        source.FireTimer();
        source.AddOutput("OnUser1 native_io_target:Increment:5:0.25:1");
        source.FireUser1();
        ScheduleQuery();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        string[] expected = Trace(12);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        if (!expected.SequenceEqual(Trace(12)))
            throw new InvalidOperationException("Full-engine delayed entity I/O restore diverged.");
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-entity-io-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            source = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_source");
            engine.EntityOutputs.Configure([new(Guid.NewGuid(), source.TargetName, "OnTimer", "native_io_target", "Increment", "3", 0.25, true)]);
            engine.EntityOutputs.Bind();
            source.FireTimer();
            source.AddOutput("OnUser1 native_io_target:Increment:4:0.125:1");
            source.FireUser1();
            ScheduleQuery();
            engine.Demo.StartRecording(movie);
            expected = Trace(7);
            engine.Demo.StopRecording();
            engine.Demo.StartPlayback(movie);
            if (!expected.SequenceEqual(Trace(7)))
                throw new InvalidOperationException("Entity output queue diverged during BK2 playback.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Console.WriteLine("Entity I/O: full-engine delayed/once/runtime-owner queue restoration and 40-frame BK2 replay matched frame/RNG/target/queue on every observed frame; all eight audio channels remained output-muted.");
        return 0;

        MathCounter Counter(string name) => engine.Entities.OfType<MathCounter>().Single(c => c.TargetName == name);

        void ScheduleQuery()
        {
            var sender = Counter("io_requester");
            var score = Counter("io_query");
            sender.SetValueNoFire(0);
            score.SetValue(0);
            score.SetValue(6);
            score.AddOutput("OnGetValue !caller:SetValue::0.25:1");
            score.AddOutput("OnHitMax io_requester:Increment::0:-1");
            engine.EntityOutputs.FireTextInput(new XSharp.Engine.IO.EntityIOContext(sender, sender, sender), "io_query", "GetValue");
            score.SetValueNoFire(2);
        }

        string[] Trace(long expectedOutputContribution)
        {
            long initialCounter = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_target").TickCounter;
            var rows = new List<string>();
            for (int i = 0; i < 40; i++)
            {
                // The maximum is still latched despite the intervening silent write.
                if (i == 20) Counter("io_query").SetValue(6);
                BaseEngine.RunSingleFrame();
                var counter = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_target");
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{counter.TickCounter}:{Counter("io_requester").Value}:{Counter("io_query").Value}:{engine.EntityOutputs.PendingCount}");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("A smoke channel became audible.");
            }
            var source = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_source");
            source.FireUser1();
            long actualCounter = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_target").TickCounter;
            if (Counter("io_requester").Value != 6)
                throw new InvalidOperationException("Lost query reply or repeated maximum after restore.");
            if (engine.EntityOutputs.PendingCount != 0 || actualCounter != initialCounter + 40 + expectedOutputContribution)
                throw new InvalidOperationException($"Runtime once output contribution mismatch: before={initialCounter}, after={actualCounter}, expectedOutput={expectedOutputContribution}, pending={engine.EntityOutputs.PendingCount}.");
            return rows.ToArray();
        }
    }
}
