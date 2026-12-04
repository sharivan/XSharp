using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Scripting;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private LogicScript ScriptEntity(string source)
    {
        string id = "test/" + Guid.NewGuid().ToString("N");
        engine.PrecacheScript(id, source);
        var script = engine.AddLogicScript(id);
        script.NotifySpawn();
        script.PostSpawn();
        return script;
    }
    private static void TickScript(LogicScript script)
    {
        typeof(LogicScript).GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(script, null);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void ScriptConvarAccessHonorsTheConsoleAuthority(bool write)
    {
        var value = engine.Console.Register(new XSharp.CommandConsole.ConVar("protected_script_value", "1")
        {
            ReadAccess = XSharp.CommandConsole.ConVarAccess.Administrator,
            WriteAccess = XSharp.CommandConsole.ConVarAccess.Administrator
        });
        engine.Console.Administrator = false;
        string operation = write ? "engine.convar_set('protected_script_value','9')" : "engine.convar_get('protected_script_value')";
        var script = ScriptEntity("function Test() " + operation + " end");
        script.CallFunction("Test");
        Assert.NotNull(script.LastError);
        Assert.Contains("Administrator", script.LastError);
        Assert.Equal("1", value.String);
    }

    [Fact]
    public void LogicScriptHasPrivateScopesNormalInputsAndIsNonPhysical()
    {
        const string source = "local n=0; function Think() n=n+1 end; function Value() return n end";
        var first = ScriptEntity(source);
        var second = ScriptEntity(source);
        TickScript(first);
        TickScript(first);
        TickScript(second);
        Assert.Equal(2, first.CallFunction("Value").AsNumber());
        Assert.Equal(1, second.CallFunction("Value").AsNumber());
        Assert.False(first.CheckTouchingEntities);
        Assert.False(first.KillOnOffscreen);
        first.Disable();
        TickScript(first);
        first.Enable();
        Assert.Equal(2, first.CallFunction("Value").AsNumber());
        first.RunScriptCode("function Add() Think(); Think() end");
        first.CallScriptFunction("Add");
        Assert.Equal(4, first.CallFunction("Value").AsNumber());
        Assert.Null(first.LastError);
    }

    [Fact]
    public void LogicScriptScheduledCallsUseFrameOrderAndNeverRunRecursivelyInTheirSchedulingFrame()
    {
        var script = ScriptEntity("""
            local order=0
            function A() order=order*10+1; engine.call('schedule','C',0) end
            function B() order=order*10+2 end
            function C() order=order*10+3 end
            function Value() return order end
            """);
        script.Schedule("A", 1);
        script.Schedule("B", 1);
        TickScript(script);
        Assert.Equal(0, script.CallFunction("Value").AsNumber());
        typeof(BaseEngine).GetProperty("FrameCounter")!.SetValue(engine, 1L);
        TickScript(script);
        Assert.Equal(12, script.CallFunction("Value").AsNumber());
        Assert.Equal(1, script.PendingCallCount);
        typeof(BaseEngine).GetProperty("FrameCounter")!.SetValue(engine, 2L);
        TickScript(script);
        Assert.Equal(123, script.CallFunction("Value").AsNumber());
    }

    [Fact]
    public void LogicScriptFaultDisablesOnlyItsOwnScopeAndReportsOneError()
    {
        var broken = ScriptEntity("function Think() engine.call('System.IO.File.Delete', 'anything') end");
        var working = ScriptEntity("function Value() return 42 end");
        int errors = 0;
        broken.OnScriptError += _ => errors++;
        TickScript(broken);
        TickScript(broken);
        Assert.False(broken.Enabled);
        Assert.NotNull(broken.LastError);
        Assert.Equal(1, errors);
        Assert.Equal(42, working.CallFunction("Value").AsNumber());
    }

    [Fact]
    public void ScriptFilesArePrecachedAssetsAndRemainPinnedInTheirExistingScope()
    {
        engine.PrecacheScript("helper", "function Value() return 7 end");
        var script = ScriptEntity("function Value() return 1 end");
        Assert.Equal(1, script.CallFunction("Value").AsNumber());
        engine.PrecacheScript("helper", "function Value() return 99 end");
        script.RunScriptFile("helper");
        Assert.Equal(7, script.CallFunction("Value").AsNumber());
        script.RunScriptFile("../../outside.lua");
        Assert.NotNull(script.LastError);
        Assert.False(script.Enabled);
    }

    [Fact]
    public void ScriptPrecacheValidatesSyntaxWithoutRunningBootstrapAndIsForbiddenDuringGameplay()
    {
        int effects = 0;
        engine.Scripts.RegisterApi("effect", (_, _) => { effects++; return ScriptValue.Nil; });
        engine.PrecacheScript("valid", "engine.call('effect')");
        Assert.Equal(0, effects);
        Assert.ThrowsAny<Exception>(() => engine.PrecacheScript("invalid", "function broken("));
        typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(engine, true);
        Assert.Throws<InvalidOperationException>(() => engine.PrecacheScript("late", "n=1"));
    }

    [Fact]
    public void LevelEventsReachOnlyOptedInEnabledScopesAndUseTheEngineDoorHooks()
    {
        const string source = """
            local n=0
            function OnBossDoorOpening(second) n=n+(second and 10 or 1) end
            function OnBossDoorClosed(second) n=n+(second and 100 or 2) end
            function Value() return n end
            """;
        var listener = ScriptEntity(source);
        listener.ReceiveLevelEvents = true;
        var unrelated = ScriptEntity(source);
        typeof(BaseEngine).GetMethod("DoorOpening", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, [true]);
        typeof(BaseEngine).GetMethod("DoorClosing", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, [false]);
        Assert.Equal(12, listener.CallFunction("Value").AsNumber());
        Assert.Equal(0, unrelated.CallFunction("Value").AsNumber());
        engine.DispatchLevelScriptEvent("OptionalMissingFunction");
        Assert.Null(listener.LastError);
        listener.Disable();
        engine.DispatchLevelScriptEvent("OnBossDoorOpening", ScriptValue.From(true));
        listener.Enable();
        Assert.Equal(12, listener.CallFunction("Value").AsNumber());
    }

    [Fact]
    public void InitiallyDisabledScriptsDoNotReceiveEventsBeforeTheirDeferredSpawnCompletes()
    {
        engine.PrecacheScript("disabled", "n=0; function OnReady() n=n+1 end; function Value() return n end");
        var script = engine.AddLogicScript("disabled");
        script.StartEnabled = false;
        script.ReceiveLevelEvents = true;
        engine.DispatchLevelScriptEvent("OnReady");
        script.NotifySpawn();
        script.PostSpawn();
        script.Enable();
        Assert.Equal(0, script.CallFunction("Value").AsNumber());
    }

    [Fact]
    public void HostPrecachedFilesRemainExecutableAfterTheFileDisappearsAndCannotBeLoadedDuringGameplay()
    {
        string path = Path.Combine(Path.GetTempPath(), "xsharp-source-" + Guid.NewGuid().ToString("N") + ".lua");
        try
        {
            File.WriteAllText(path, "function Value() return 17 end");
            engine.PrecacheScriptFile("file/helper", path);
            File.Delete(path);
            var script = ScriptEntity("function Value() return 0 end");
            script.RunScriptFile("file/helper");
            Assert.Equal(17, script.CallFunction("Value").AsNumber());
            typeof(BaseEngine).GetProperty("LevelAssetsPrecached")!.SetValue(engine, true);
            Assert.Throws<InvalidOperationException>(() => engine.PrecacheScriptFile("late", path));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void RawPackagedLuaFilesExecuteWithoutAManifestOrCompiledLevelBridge()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"logic_script","Properties":{"script":"scripts/main.lua","levelEvents":true}}"""));
        using var stream = LevelPackageTests.Archive(fixture);
        using (var zip = new System.IO.Compression.ZipArchive(stream, System.IO.Compression.ZipArchiveMode.Update, true))
        {
            using (var writer = new StreamWriter(zip.CreateEntry("scripts/main.lua").Open()))
                writer.Write("local n=0; function OnReady() n=8 end; function Value() return n end");
            using (var writer = new StreamWriter(zip.CreateEntry("scripts/helper.lua").Open()))
                writer.Write("function Value() return 19 end");
        }
        stream.Position = 0;
        var package = LevelPackage.Read(stream);
        foreach (var action in LevelEntityLoader.Prepare(package))
            action(engine);
        engine.DispatchLevelScriptEvent("OnReady");
        var scope = engine.Entities.OfType<LogicScript>().Single();
        Assert.Equal(8, scope.CallFunction("Value").AsNumber());
        scope.RunScriptFile("scripts/helper.lua");
        Assert.Equal(19, scope.CallFunction("Value").AsNumber());
        Assert.Null(scope.LastError);
    }
}

public sealed class ScriptLevelPackageTests
{
    [Fact]
    public void LevelPackagesCanDeclareScriptsAndLogicScriptWithoutACompiledLevelSubclass()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["scripts/scripts.json"] = JsonNode.Parse("""[{"id":"stage","language":"lua","source":"function Think() end"}]""")!;
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse("""{"ClassName":"logic_script","Properties":{"script":"stage","targetname":"controller","enabled":false}}"""));
        using var archive = LevelPackageTests.Archive(fixture);
        LevelPackage.Read(archive).ValidateForRuntime();
    }

    [Theory]
    [InlineData(false, "missing")]
    [InlineData(true, "stage")]
    public void MissingScriptReferencesAndDuplicateAssetsAreRejectedDuringPreflight(bool duplicate, string reference)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["scripts/scripts.json"] = JsonNode.Parse(duplicate
            ? """[{"id":"stage","source":""},{"id":"stage","source":""}]"""
            : """[{"id":"stage","source":""}]""")!;
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "logic_script",
            ["Properties"] = new JsonObject { ["script"] = reference }
        });
        using var archive = LevelPackageTests.Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(archive).ValidateForRuntime());
    }
}
