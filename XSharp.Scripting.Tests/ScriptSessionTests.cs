using System.Text.Json.Nodes;
using XSharp.Scripting.Lua;
using Xunit;

namespace XSharp.Scripting.Tests;

public sealed class ScriptSessionTests
{
    [Fact]
    public void DirectSnakeCaseAndPascalCaseMethodsUseTheSameJournalAndRestoreWithoutRepeatingWrites()
    {
        int writes = 0;
        var api = new ScriptApi().Register("set_foreground_map", a => { Assert.Equal(3, a.Count); writes++; return ScriptValue.From(a[2].AsInt()); })
            .Register("scene_columns", _ => ScriptValue.From(32));
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        session.Execute("function Paint() engine.set_foreground_map(16,32,7); return engine.SetForegroundMap(32,32,engine.scene_columns()) end");
        Assert.Equal(32, session.Call("Paint").AsInt());
        Assert.Equal(2, writes);
        string state = session.CaptureSnapshot();
        using var restored = ScriptSession.Restore(state, Languages(), api);
        Assert.Equal(2, writes);
        Assert.Equal(32, restored.Call("Paint").AsInt());
        Assert.Equal(4, writes);
    }
    [Fact]
    public void DirectMethodsExposeOnlyTheFrozenRegisteredApiAndRetainLegacyDispatcher()
    {
        var api = new ScriptApi().Register("allowed", a => ScriptValue.From(a[0].AsInt() + 1));
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        api.Register("late", _ => ScriptValue.Nil);
        session.Execute("function Check() return engine.allowed(4) == engine.call('allowed',4) and engine.late == nil and engine.System == nil end");
        Assert.True(session.Call("Check").AsBoolean());
    }
    private static ScriptLanguages Languages()
    {
        var languages = new ScriptLanguages();
        languages.Register(new LuaScriptLanguage());
        return languages;
    }

    [Fact]
    public void SnapshotRestoresGlobalsClosuresCyclicTablesAliasesAndHostResponsesWithoutRepeatingEffects()
    {
        int frame = 10, seed = 4, writes = 0;
        var api = new ScriptApi().Register("frame", _ => ScriptValue.From(frame))
            .Register("rng", _ => ScriptValue.From(++seed))
            .Register("write", a => { writes++; return a[0]; });
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        session.Execute("""
            local counter = 0
            local cycle = {}; cycle.self = cycle
            shared = cycle
            function Step()
                counter = counter + engine.call('rng')
                shared.value = counter + engine.call('frame')
                return engine.call('write', shared.self.value)
            end
            function Identity() return shared == cycle and cycle.self == shared end
            """);
        session.Call("Step");
        frame++;
        session.Call("Step");
        string state = session.CaptureSnapshot();
        int savedSeed = seed, savedWrites = writes;
        using var restored = ScriptSession.Restore(state, Languages(), api);
        Assert.Equal(savedWrites, writes);
        Assert.Equal(savedSeed, seed);
        Assert.True(restored.Call("Identity").AsBoolean());
        var expected = session.Call("Step");
        seed = savedSeed;
        Assert.Equal(expected, restored.Call("Step"));
    }

    [Fact]
    public void AdditionalChunksAndClosureMutationSurviveRepeatedSnapshots()
    {
        var api = new ScriptApi();
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        session.Execute("local n = 5; function Step() n=n+1; return n end");
        session.Call("Step");
        session.Execute("local original = Step; function Step() return original()*2 end", "extra.lua");
        Assert.Equal(14, session.Call("Step").AsNumber());
        string state = session.CaptureSnapshot();
        for (int i = 0; i < 4; i++)
        {
            using var restored = ScriptSession.Restore(state, Languages(), api);
            Assert.Equal(16 + i * 2, restored.Call("Step").AsNumber());
            state = restored.CaptureSnapshot();
        }
    }

    [Theory]
    [InlineData("io")]
    [InlineData("os")]
    [InlineData("debug")]
    [InlineData("package")]
    [InlineData("require")]
    [InlineData("loadfile")]
    [InlineData("dofile")]
    [InlineData("load")]
    [InlineData("luanet")]
    [InlineData("clr")]
    [InlineData("import")]
    [InlineData("coroutine")]
    [InlineData("math.random")]
    [InlineData("math.randomseed")]
    [InlineData("collectgarbage")]
    public void SandboxDoesNotExposeAmbientHostFacilities(string expression)
    {
        using var session = new ScriptSession(new LuaScriptLanguage(), new ScriptApi());
        session.Execute($"function Check() return {expression} == nil end");
        Assert.True(session.Call("Check").AsBoolean());
    }

    [Theory]
    [InlineData("while true do end", false)]
    [InlineData("function Loop() while true do end end", true)]
    [InlineData("function Loop() return Loop() end", true)]
    public void InstructionBudgetTerminatesRunawayBootstrapAndCallbacks(string source, bool callback)
    {
        using var session = new ScriptSession(new LuaScriptLanguage(), new ScriptApi(), new(InstructionsPerCall: 500));
        if (callback)
            session.Execute(source);
        Assert.Throws<ScriptException>(() => { if (callback) session.Call("Loop"); else session.Execute(source); });
        Assert.True(session.Faulted);
        using var restored = ScriptSession.Restore(session.CaptureSnapshot(), Languages(), new ScriptApi());
        Assert.True(restored.Faulted);
        Assert.Throws<ScriptException>(() => restored.Execute("n=1"));
    }

    [Theory]
    [InlineData("engine.call('unexposed')")]
    [InlineData("engine.call('allowed', {})")]
    [InlineData("engine.call('allowed', function() end)")]
    public void UnknownCapabilitiesAndNonPortableArgumentsAreRejected(string source)
    {
        int effects = 0;
        var api = new ScriptApi().Register("allowed", _ => { effects++; return ScriptValue.Nil; });
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        Assert.Throws<ScriptException>(() => session.Execute(source));
        Assert.Equal(0, effects);
    }

    [Fact]
    public void ApiErrorsAreReplayedWithoutCallingTheHostAgain()
    {
        int effects = 0;
        var api = new ScriptApi().Register("fail", _ => { effects++; throw new ScriptException("denied"); });
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        Assert.Throws<ScriptException>(() => session.Execute("engine.call('fail')"));
        using var restored = ScriptSession.Restore(session.CaptureSnapshot(), Languages(), api);
        Assert.Equal(1, effects);
        Assert.True(restored.Faulted);
    }

    [Fact]
    public void TwoScopesAndTwoLanguagesCoexistWithoutSharingState()
    {
        var languages = Languages();
        languages.Register(new CounterLanguage());
        using var lua = new ScriptSession(languages.Get("lua"), new ScriptApi());
        using var other = new ScriptSession(languages.Get("counter"), new ScriptApi());
        lua.Execute("local n=0; function Step() n=n+2; return n end");
        other.Execute("");
        lua.Call("Step");
        other.Call("Step");
        using var restored = ScriptSession.Restore(other.CaptureSnapshot(), languages, new ScriptApi());
        Assert.Equal(2, restored.Call("Step").AsNumber());
        Assert.Equal(4, lua.Call("Step").AsNumber());
    }

    [Fact]
    public void SnapshotsRejectAdapterChangesAndDivergentApiTrace()
    {
        var api = new ScriptApi().Register("one", _ => ScriptValue.From(1));
        using var session = new ScriptSession(new LuaScriptLanguage(), api);
        session.Execute("value = engine.call('one')");
        var data = JsonNode.Parse(session.CaptureSnapshot())!;
        data["Compatibility"] = "different";
        Assert.Throws<ScriptException>(() => ScriptSession.Restore(data.ToJsonString(), Languages(), api));
        data["Compatibility"] = new LuaScriptLanguage().CompatibilityId;
        data["Events"]![0]!["Calls"]![0]!["Name"] = "two";
        Assert.Throws<ScriptException>(() => ScriptSession.Restore(data.ToJsonString(), Languages(), api));
    }

    [Fact]
    public void SessionsFreezeTheirCapabilitySetAndBoundSourceStringsAndApiCalls()
    {
        var api = new ScriptApi();
        using var session = new ScriptSession(new LuaScriptLanguage(), api, new(SourceCharacters: 100, ApiCallsPerEvent: 2, StringCharacters: 5));
        api.Register("late", _ => ScriptValue.Nil);
        Assert.Throws<ScriptException>(() => session.Execute(new string(' ', 101)));
        Assert.Throws<ScriptException>(() => session.Execute("engine.call('late')"));
        int calls = 0;
        using var limited = new ScriptSession(new LuaScriptLanguage(), new ScriptApi().Register("x", _ => { calls++; return ScriptValue.Nil; }), new(ApiCallsPerEvent: 2));
        Assert.Throws<ScriptException>(() => limited.Execute("for n=1,10 do engine.call('x') end"));
        Assert.Equal(2, calls);
        Assert.Throws<ArgumentOutOfRangeException>(() => ScriptValue.From(double.NaN));
    }

    private sealed class CounterLanguage : IScriptLanguage
    {
        public string Id => "counter";
        public string CompatibilityId => "test-1";
        public IScriptRuntime Create(Func<string, IReadOnlyList<ScriptValue>, ScriptValue> api, ScriptLimits limits)
        {
            return new Counter();
        }

        private sealed class Counter : IScriptRuntime
        {
            private int count;
            public void ValidateSource(string source, string name)
            {
            }
            public void Execute(string source, string name)
            {
            }
            public bool HasFunction(string name)
            {
                return name == "Step";
            }

            public ScriptValue Call(string name, IReadOnlyList<ScriptValue> arguments)
            {
                return ScriptValue.From(++count);
            }

            public void Dispose()
            {
            }
        }
    }
}
