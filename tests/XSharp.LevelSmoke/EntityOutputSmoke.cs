using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

internal static class EntityOutputSmoke
{
    internal static int Run(BaseEngine engine, Action runFrame)
    {
        LogicalTimer source = engine.Entities.Create<LogicalTimer>();
        source.TargetName = "native_io_source";
        source.Interval = int.MaxValue;
        source.Spawn();
        // A differently typed member shares the source name but cannot fire
        // OnTimer. Both the save and movie must retain the timer's delayed work.
        LogicalRelay other = engine.Entities.Create<LogicalRelay>(new { TargetName = source.TargetName });
        other.Spawn();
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
        LogicalAuto startup = engine.Entities.Create<LogicalAuto>(new { TargetName = "io_auto", GlobalState = "io_power" });
        startup.Spawn();
        EnvironmentGlobal power = engine.Entities.Create<EnvironmentGlobal>(new { TargetName = "io_gate", GlobalState = "io_power" });
        power.Spawn();
        MathCounter result = engine.Entities.Create<MathCounter>(new { TargetName = "io_global_result" });
        result.Spawn();
        TriggerMultiple volume = engine.Entities.Create<TriggerMultiple>(new { TargetName = "io_area", Activators = TriggerActivators.None });
        volume.Spawn();
        MathCounter occupancy = engine.Entities.Create<MathCounter>(new { TargetName = "io_occupancy" });
        occupancy.Spawn();
        LogicalRelay incompatible = engine.Entities.Create<LogicalRelay>(new { TargetName = "io_shared" });
        incompatible.Spawn();
        MathCounter replacement = engine.Entities.Create<MathCounter>(new { TargetName = "io_standby" });
        replacement.Spawn();
        runFrame();
        engine.EntityOutputs.Configure([new(Guid.NewGuid(), source.TargetName, "OnTimer", target.TargetName, "Increment", "7", 0.5, true)]);
        engine.EntityOutputs.Bind();
        source.FireTimer();
        source.AddOutput("OnUser1 native_io_target:Increment:5:0.25:1");
        source.FireUser1();
        ScheduleRecipientChange();
        ScheduleQuery();
        ScheduleMapActivation();
        int savedPending = engine.EntityOutputs.PendingCount;
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        string[] expected = Trace(12);
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        if (!expected.SequenceEqual(Trace(12)))
            throw new InvalidOperationException("Full-engine delayed entity I/O restore diverged.");

        // The menu requesting the load did not exist in the save. Reloading the
        // level discards it, so it must never receive the gameplay queue.
        var menu = engine.Stage.CreateLayout("io.restore");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            menu.Outputs.RunWithContext(default, () => engine.Deserialize(reader));
        if (engine.EntityOutputs.PendingCount != savedPending || menu.Outputs.PendingCount != 0)
            throw new InvalidOperationException($"Menu restore misplaced delayed inputs. Expected {savedPending} in gameplay, got {engine.EntityOutputs.PendingCount} in gameplay and {menu.Outputs.PendingCount} in the discarded menu.");
        var restoredSource = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_source");
        if (engine.EntityOutputs.HasOutputConnections(restoredSource, "OnTimer") ||
            engine.EntityOutputs.HasOutputConnections(restoredSource, "OnUser1"))
            throw new InvalidOperationException("Menu restore replenished a consumed authored or runtime output.");
        if (!expected.SequenceEqual(Trace(12)))
            throw new InvalidOperationException("Full-engine delayed entity I/O restore from a menu diverged.");

        string movie = Path.Combine(Path.GetTempPath(), "xsharp-entity-io-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            source = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_source");
            engine.EntityOutputs.Configure([new(Guid.NewGuid(), source.TargetName, "OnTimer", "native_io_target", "Increment", "3", 0.25, true)]);
            engine.EntityOutputs.Bind();
            source.FireTimer();
            source.AddOutput("OnUser1 native_io_target:Increment:4:0.125:1");
            source.FireUser1();
            replacement = Counter("io_shared");
            replacement.TargetName = "io_standby";
            replacement.SetValueNoFire(0);
            ScheduleRecipientChange();
            ScheduleQuery();
            ScheduleMapActivation();
            engine.Demo.StartRecording(movie);
            expected = Trace(7);
            engine.Demo.StopRecording();
            engine.Demo.StartPlayback(movie);
            if (!expected.SequenceEqual(Trace(7)))
                throw new InvalidOperationException("Entity output queue diverged during BK2 playback.");
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        CheckUserLoad();
        CheckTeleportPlayback();
        CheckLayoutTransferPlayback();
        CheckHierarchyPlayback();
        Console.WriteLine("Entity I/O passed direct and menu-initiated full restores, 40-frame BK2 replay and explicit user load with trigger occupancy, global counters and muted channels. Teleports, activator filters, simulated contact release, delayed layout exits and hierarchy inputs also passed.");
        return 0;

        MathCounter Counter(string name) => engine.Entities.OfType<MathCounter>().Single(c => c.TargetName == name);

        void CheckHierarchyPlayback()
        {
            var io = engine.EntityOutputs;
            LogicalTimer platform = engine.Entities.Create<LogicalTimer>(new { TargetName = "io_platform", Origin = new Vector(100, 200) });
            LogicalTimer lift = engine.Entities.Create<LogicalTimer>(new { TargetName = "io_lift", Origin = new Vector(400, 300) });
            TriggerMultiple area = engine.Entities.Create<TriggerMultiple>(new
            {
                TargetName = "io_sensor", Activators = TriggerActivators.None, Origin = new Vector(110, 220)
            });
            MathCounter count = engine.Entities.Create<MathCounter>(new { TargetName = "io_deaths" });
            platform.Spawn();
            lift.Spawn();
            area.Spawn();
            count.Spawn();
            runFrame();
            io.FireTextInput("io_sensor", "SetParent", "io_platform");
            area.AddOutput("OnKilled io_deaths:Add:1:0:1");
            lift.AddOutput("OnKilled io_deaths:Add:2:0:1");
            platform.AddOutput("OnUser1 io_sensor:ClearParent::0.05:1");
            platform.AddOutput("OnUser1 io_sensor:SetParent:!activator:0.1:1");
            platform.AddOutput("OnUser1 io_lift:KillHierarchy::0.15:1");
            io.FireInput(new(platform, lift, platform), "io_platform", "FireUser1");

            string path = Path.Combine(Path.GetTempPath(), $"xsharp-parent-{Guid.NewGuid():N}.bk2");
            try
            {
                engine.Demo.StartRecording(path);
                ObserveHierarchy();
                engine.Demo.StopRecording();
                engine.Demo.StartPlayback(path);
                ObserveHierarchy();
                engine.Demo.StopPlayback();
            }
            finally { if (File.Exists(path)) File.Delete(path); }

            void ObserveHierarchy()
            {
                var first = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "io_platform");
                var second = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "io_lift");
                var sensor = engine.Entities.OfType<TriggerMultiple>().Single(t => t.TargetName == "io_sensor");
                for (int i = 0; i < 9; i++)
                {
                    if (sensor.Parent != (i < 3 ? first : i < 6 ? null : second) ||
                        first.Contains(sensor) != (i < 3) || second.Contains(sensor) != (i >= 6))
                        throw new InvalidOperationException($"Invalid restored parent at tick {i}.");
                    first.Origin += new Vector(1, 0);
                    second.Origin += new Vector(0, 2);
                    if (sensor.Origin != new Vector(110 + Math.Min(3, i + 1), 220 + 2 * Math.Max(0, i - 5)))
                        throw new InvalidOperationException($"Invalid parent offset at tick {i}.");
                    runFrame();
                }
                runFrame();
                if (!first.Alive || second.Alive || sensor.Alive || Counter("io_deaths").Value != 3)
                    throw new InvalidOperationException("KillHierarchy did not retire both members and emit their outputs.");
            }
        }

        void CheckLayoutTransferPlayback()
        {
            // Keep the destination inactive. The queued exit still belongs to gameplay.
            TriggerMultiple FindRemote() => engine.Entities.OfType<TriggerMultiple>().Single(t => t.TargetName == "io_remote");
            var area = FindRemote();
            var before = Counter("io_occupancy").Value;
            area.AddOutput("OnEndTouchAll io_occupancy:Add:1:0.1:1");
            area.StartTouch(new(area, engine.Player, engine.Player));
            if (!area.IsTouching(engine.Player))
                throw new InvalidOperationException("Expected a simulated contact before transfer.");
            engine.Stage.CreateLayout("io.inactive").Attach(area);
            string path = Path.Combine(Path.GetTempPath(), $"xsharp-layout-exit-{Guid.NewGuid():N}.bk2");
            try
            {
                engine.Demo.StartRecording(path);
                var expected = ObserveExit();
                engine.Demo.StopRecording();
                engine.Demo.StartPlayback(path);
                if (!expected.SequenceEqual(ObserveExit()))
                    throw new InvalidOperationException("Layout exit timing changed after BK2 restoration.");
                engine.Demo.StopPlayback();
            }
            finally { if (File.Exists(path)) File.Delete(path); }

            float[] ObserveExit()
            {
                var remote = FindRemote();
                var counter = Counter("io_occupancy");
                var trace = new float[12];
                for (int i = 0; i < trace.Length; i++)
                {
                    if (remote.IsTouching(engine.Player) || remote.SimulatedContacts.Length != 0)
                        throw new InvalidOperationException("A contact survived across layouts.");
                    runFrame();
                    trace[i] = counter.Value;
                    if (trace[i] != before + (i < 5 ? 0 : 1))
                        throw new InvalidOperationException($"Expected one exit on gameplay tick 6. Tick {i + 1} changed the counter by {trace[i] - before}.");
                }
                return trace;
            }
        }

        void CheckTeleportPlayback()
        {
            // Keep both exits inside the same volumes. Re-entering every frame
            // would hide lost contacts or a second teleport after a restore.
            var player = engine.Player;
            player.Static = true;
            var start = player.Origin;
            var bounds = new Box(start, (-32, -32), (32, 32));
            TeleportLandmark marker = engine.Entities.Create<TeleportLandmark>(new
            {
                TargetName = "io_anchor", Origin = start - (5, 7)
            });
            marker.Spawn();
            TriggerTeleport entry = engine.Entities.Create<TriggerTeleport>(new
            {
                Landmark = "io_anchor", Destination = (Vector?)(start + (4, -1)), StartDisabled = true
            });
            entry.Hitbox = bounds;
            entry.Spawn();
            TriggerTeleportRelative relative = engine.Entities.Create<TriggerTeleportRelative>(new
            {
                TargetName = "io_relative", TeleportOffset = new Vector(-8, 6), StartDisabled = true
            });
            relative.Hitbox = bounds;
            relative.Spawn();
            // A third volume sees the same player throughout both transfers. It
            // must not consume its only activation until the delayed Enable.
            // This fourth volume receives a simulated contact before recording.
            // It must retain the player across spatial checks until the delayed exit.
            TriggerMultiple remote = engine.Entities.Create<TriggerMultiple>(new
            {
                TargetName = "io_remote", FilterName = "io_player"
            });
            remote.Hitbox = new Box(start + (112, 0), (-8, -8), (8, 8));
            remote.Spawn();
            TriggerOnce area = engine.Entities.Create<TriggerOnce>(new { TargetName = "io_filtered", FilterName = "io_both" });
            area.Hitbox = bounds;
            area.Spawn();
            FilterMulti group = engine.Entities.Create<FilterMulti>(new
            {
                TargetName = "io_both", Filter01 = "io_player", Filter05 = "io_gate_filter"
            });
            group.Spawn();
            FilterActivatorName actor = engine.Entities.Create<FilterActivatorName>(new { TargetName = "io_player", FilterName = "!player" });
            actor.Spawn();
            ActivatorFilter gate = engine.Entities.Create<ActivatorFilter>(new { TargetName = "io_gate_filter", Enabled = false });
            gate.Spawn();
            runFrame();
            engine.EntityOutputs.FireTextInput(new XSharp.Engine.IO.EntityIOContext(remote, marker, player), "io_remote", "StartTouch");
            if (!remote.IsTouching(player))
                throw new InvalidOperationException("The remote trigger did not recognize its caller.");
            player.AddOutput("OnUser4 io_remote:EndTouch::0.15:1");
            player.FireUser4();
            entry.AddOutput("OnTrigger io_gate_filter:Enable::0.15:1");
            entry.AddOutput("OnTrigger io_relative:Enable::0.1:1");
            entry.Enable();
            string path = Path.Combine(Path.GetTempPath(), $"xsharp-teleport-{Guid.NewGuid():N}.bk2");
            try
            {
                engine.Demo.StartRecording(path);
                var expected = RunTransfers();
                engine.Demo.StopRecording();
                engine.Demo.StartPlayback(path);
                if (!expected.SequenceEqual(RunTransfers()))
                    throw new InvalidOperationException("Teleport position or contact count diverged on playback.");
                engine.Demo.StopPlayback();
            }
            finally { if (File.Exists(path)) File.Delete(path); }

            (Vector, uint, uint, bool, uint)[] RunTransfers()
            {
                var first = engine.Entities.OfType<TriggerTeleport>().Single(t => t.Landmark == "io_anchor");
                var second = engine.Entities.OfType<TriggerTeleportRelative>().Single(t => t.TargetName == "io_relative");
                var filtered = engine.Entities.OfType<TriggerOnce>().Single(t => t.TargetName == "io_filtered");
                var guard = engine.Entities.OfType<ActivatorFilter>().Single(t => t.TargetName == "io_gate_filter");
                var synthetic = engine.Entities.OfType<TriggerMultiple>().Single(t => t.TargetName == "io_remote");
                int exitFrame = -1;
                var trace = new (Vector, uint, uint, bool, uint)[16];
                for (int i = 0; i < trace.Length; i++)
                {
                    runFrame();
                    if (!synthetic.IsTouching(engine.Player) && exitFrame < 0)
                        exitFrame = i;
                    if (synthetic.Triggers != 0 || (exitFrame >= 0 && synthetic.IsTouching(engine.Player)))
                        throw new InvalidOperationException("A simulated touch caused remote activation or re-entry.");
                    if (!guard.Enabled && filtered.Triggers != 0)
                        throw new InvalidOperationException("A disabled filter consumed trigger_once before the delayed input.");
                    trace[i] = (engine.Player.Origin, first.Triggers, second.Triggers, guard.Enabled, filtered.Triggers);
                }
                if (exitFrame != 8)
                    throw new InvalidOperationException($"The simulated touch ended at index {exitFrame} instead of 8.");
                if (!trace.Contains((start + (9, 6), 1u, 0u, false, 0u)) ||
                    !trace.Contains((start + (-8, 6), 1u, 1u, false, 0u)) || trace[^1] != (start + (-8, 6), 1u, 1u, true, 1u))
                    throw new InvalidOperationException($"Expected one landmark and one relative transfer. Observed {string.Join(", ", trace)}.");
                return trace;
            }
        }

        void CheckUserLoad()
        {
            int slot = Random.Shared.Next(1000000, int.MaxValue);
            string path = Path.Combine("sstates", $"state.{slot}");
            Directory.CreateDirectory("sstates");
            // Never overwrite an existing user slot, even if the random name collides.
            var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            try
            {
                using (file)
                {
                    saved.Position = 0;
                    saved.CopyTo(file);
                }
                engine.Console.Variables["sv_cheats"].Set("1");
                engine.LoadState(slot);
            }
            finally { File.Delete(path); }
            if (engine.CurrentMapLoadReason != MapLoadReason.LoadGame)
                throw new InvalidOperationException("The explicit slot load did not reactivate map logic.");
            for (int frame = 0; frame < 20; frame++)
                runFrame();
            if (Counter("io_global_result").Value != 19)
                throw new InvalidOperationException("Manual loading must replace the pending transition with OnLoadGame.");
        }

        void ScheduleRecipientChange()
        {
            // At the same deadline the first delivery sees only a relay. A
            // KeyValue then places a counter in the group for the second call.
            source.AddOutput("OnUser2 io_shared:Add:9:0.25:2");
            source.FireUser2();
            engine.EntityOutputs.EnqueueInput("io_standby", "AddOutput",
                XSharp.Engine.IO.EntityIOValue.FromText("targetname io_shared"), 0.25);
            source.FireUser2();
        }

        void ScheduleMapActivation()
        {
            var gate = engine.Entities.OfType<EnvironmentGlobal>().Single(g => g.TargetName == "io_gate");
            var auto = engine.Entities.OfType<LogicalAuto>().Single(a => a.TargetName == "io_auto");
            Counter("io_global_result").SetValueNoFire(0);
            gate.TurnOn();
            gate.SetCounter(15);
            auto.AddOutput("OnMapTransition io_gate:AddToCounter:2:0:1");
            auto.AddOutput("OnLoadGame io_gate:AddToCounter:4:0:1");
            auto.AddOutput("OnMapSpawn io_gate:GetCounter::0:1");
            gate.AddOutput("Counter io_global_result:SetValue::0:1");
            auto.Activate(MapLoadReason.Transition);
        }

        void ScheduleQuery()
        {
            // Queue the query before saving. The volume emits its reply only after
            // the restore, exercising both the delayed input and the rebound output.
            Counter("io_occupancy").SetValueNoFire(0);
            var area = engine.Entities.OfType<TriggerMultiple>().Single(t => t.TargetName == "io_area");
            area.AddOutput("OnNotTouching io_occupancy:Increment::0:1");
            source.AddOutput("OnUser2 io_area:TouchTest::0.25:1");
            source.FireUser2();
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
                var previousFrame = engine.FrameCounter;
                runFrame();
                if (engine.FrameCounter != previousFrame + 1)
                    throw new InvalidOperationException($"Expected one update at trace index {i}, got {previousFrame} -> {engine.FrameCounter}.");
                var counter = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_target");
                if (counter.CheckTouchingEntities || Counter("io_requester").CheckTouchingEntities)
                    throw new InvalidOperationException("A passive controller was registered for physical contacts.");
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{counter.TickCounter}:{Counter("io_requester").Value}:{Counter("io_query").Value}:{engine.EntityOutputs.PendingCount}:{Counter("io_global_result").Value}:{Counter("io_occupancy").Value}");
                for (int channel = 0; channel < 8; channel++)
                    if (engine.GetSoundChannelByIndex(channel) is not NAudioSoundChannel { Muted: true, OutputVolume: 0 })
                        throw new InvalidOperationException("A smoke channel became audible.");
            }
            var source = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_source");
            source.FireUser1();
            long actualCounter = engine.Entities.OfType<LogicalTimer>().Single(t => t.TargetName == "native_io_target").TickCounter;
            if (Counter("io_shared").Value != 9)
                throw new InvalidOperationException("A rejected recipient suppressed the next queued delivery.");
            if (Counter("io_occupancy").Value != 1)
                throw new InvalidOperationException("Expected a single reply to the delayed trigger occupancy query.");
            if (Counter("io_global_result").Value != 17)
                throw new InvalidOperationException("Global counter or map activation diverged during restore.");
            if (Counter("io_requester").Value != 6)
                throw new InvalidOperationException("Lost query reply or repeated maximum after restore.");
            if (engine.EntityOutputs.PendingCount != 0 || actualCounter != initialCounter + 40 + expectedOutputContribution)
                throw new InvalidOperationException($"Runtime once output contribution mismatch: before={initialCounter}, after={actualCounter}, expectedOutput={expectedOutputContribution}, pending={engine.EntityOutputs.PendingCount}.");
            return rows.ToArray();
        }
    }
}
