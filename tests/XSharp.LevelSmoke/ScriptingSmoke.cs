using System.Text;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Scripting;
using Keys = XSharp.Engine.Keys;

internal static class ScriptingSmoke
{
    private static int effects;
    internal static void Configure(BaseEngine engine)
    {
        engine.Scripts.RegisterApi("smoke.effect", (_, _) =>
    {
        effects++;
        return ScriptValue.Nil;
    });
    }

    internal static void Prepare(BaseEngine engine)
    {
        engine.PrecacheScript("smoke/script", """
            local counter = 0
            local cycle = {}; cycle.self = cycle
            function OnSpawn() engine.call('schedule', 'Delayed', 15) end
            function Delayed() counter = counter + 100 end
            function Think()
                counter = counter + 1
                if counter % 8 == 0 then counter = counter + engine.call('random_int', 7) end
                cycle.self.value = counter + engine.call('frame')
                engine.call('set_position', '!self', counter, 8)
                engine.call('smoke.effect')
            end
            function Observe() return counter * 2 + cycle.value end
            """);
        engine.AddLogicScript("smoke/script", "$script.smoke");
    }

    internal static int Run(BaseEngine engine, Action<Keys> input, Action runSceneFrame)
    {
        input(Keys.NONE);
        var script = Find();
        Require(script.LastError == null && script.Alive, "Script failed during level startup: " + script.LastError);
        foreach (var scope in engine.Entities.OfType<LogicScript>())
            Require(scope.LastError == null, "A level script failed: " + scope.LastError);
        var emitter = engine.Entities.OfType<AmbientGeneric>().SingleOrDefault(e => e.TargetName == "$audio.smoke");
        if (emitter != null)
        {
            Require(!emitter.Active && emitter.StartSilent, "A silent package sound emitter started automatically.");
            script.RunScriptCode("engine.call('sound_input', '$audio.smoke', 'PlaySound')");
            Require(emitter.Active && engine.GetSoundChannelByIndex(emitter.Channel).Playing, "Script could not start the package's ambient_generic.");
            script.RunScriptCode("engine.sound_input('$audio.smoke', 'Volume', 8)");
            script.RunScriptCode("engine.sound_input('$audio.smoke', 'FadeOut', 2)");
            Require(emitter.Playing && engine.GetSoundChannelByIndex(emitter.Channel).CueGain == .8f,
                "Script could not adjust the emitter volume.");
            Require(FindTimer() is { Enabled: false, ScheduledFrames: 0 }, "Expected a disabled package timer.");
            script.RunScriptCode("engine.set_enabled('$timer.smoke', true)");
            Require(FindTimer() is { Enabled: true, ScheduledFrames: 6, TickCounter: 0 }, "Lua did not arm a full timer period.");
            Observe(9); // Save mid-period and between envelope steps.
            Require(FindTimer() is { TickCounter: 3, NextHigh: true }, "First alternating timer pulse was mistimed.");
            Require(engine.GetSoundChannelByIndex(emitter.Channel).CueGain == .7f, "First ambient fade step was mistimed.");
        }
        script.Schedule("Delayed", 10);
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true))
            engine.Serialize(writer);
        int initialEffects = effects;
        string[] expected = Observe(30);
        int expectedEffects = effects - initialEffects;
        emitter?.StopSound();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true))
            engine.Deserialize(reader);
        Require(effects == initialEffects + expectedEffects, "Restoring a state repeated script side effects.");
        if (emitter != null)
        {
            emitter = engine.Entities.OfType<AmbientGeneric>().Single(e => e.TargetName == "$audio.smoke");
            Require(emitter.Active && emitter.Playing && engine.GetSoundChannelByIndex(emitter.Channel).CueGain == .7f,
                "Emitter ownership or volume did not survive the save state.");
        }
        int before = effects;
        Require(expected.SequenceEqual(Observe(30)), "Script closure/pose/scheduler/RNG continuation diverged after a full save state.");
        Require(effects - before == expectedEffects, "Restored script repeated old API effects.");

        // Record a real XSharp BK2 with a script already running, then replay its input stream and embedded engine state.
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-script-smoke-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            engine.Demo.StartRecording(movie);
            string[] recording = Observe(35);
            engine.Demo.StopRecording();
            before = effects;
            engine.Demo.StartPlayback(movie);
            Require(effects == before, "Demo restoration repeated script effects.");
            Require(recording.SequenceEqual(Observe(35)), "Demo script state/RNG continuation diverged.");
            Require(effects - before == 35, "Demo playback repeated old script effects.");
            if (emitter != null)
            {
                var restored = engine.Entities.OfType<AmbientGeneric>().Single(e => e.TargetName == "$audio.smoke");
                Require(restored.Playing && engine.GetSoundChannelByIndex(restored.Channel).CueGain == .2f,
                    "The ambient fade did not continue through BK2 playback.");
                restored.StopSound();
                Require(!engine.GetSoundChannelByIndex(restored.Channel).Playing, "Restored emitter lost its channel.");
            }
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Console.WriteLine("Scripting: Lua level startup, closure/cyclic table state, delayed calls, entity pose, RNG, exactly-once effects, full engine save and XSharp BK2 playback passed.");
        return 0;

        LogicScript Find() => engine.Entities.OfType<LogicScript>().Single(e => e.TargetName == "$script.smoke");
        LogicalTimer? FindTimer() => engine.Entities.OfType<LogicalTimer>().SingleOrDefault(e => e.TargetName == "$timer.smoke");
        string[] Observe(int count)
        {
            var rows = new List<string>();
            for (int i = 0; i < count; i++)
            {
                runSceneFrame();
                if (emitter != null)
                {
                    var timer = FindTimer();
                    Require(timer is { Enabled: true, ScheduledFrames: 6 }, "Package timer lost its deadline.");
                    rows.Add($"timer:{timer!.TickCounter}:{timer.NextHigh}");
                }
                for (int channel = 0; channel < 8; channel++)
                    Require(engine.GetSoundChannelByIndex(channel) is XSharp.Engine.Sound.NAudioSoundChannel { Muted: true, OutputVolume: 0 },
                        "An automated test channel became audible.");
                var current = Find();
                Require(current.LastError == null, "Script callback failed: " + current.LastError);
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{current.Origin}:{current.PendingCallCount}:{current.CallFunction("Observe").AsNumber()}");
                var audio = engine.Entities.OfType<AmbientGeneric>().SingleOrDefault(e => e.TargetName == "$audio.smoke");
                if (audio != null)
                    rows.Add($"ambient:{audio.Active}:{audio.Playing}:{engine.GetSoundChannelByIndex(audio.Channel).CueGain}");
                var packageScript = engine.Entities.OfType<LogicScript>().SingleOrDefault(e => e.TargetName == "$package.smoke");
                if (packageScript != null)
                    rows.Add("package:" + packageScript.CallFunction("Value").AsNumber());
            }
            return rows.ToArray();
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
