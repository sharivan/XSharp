using System.Text.Json;
using XSharp.CommandConsole;
using Xunit;

namespace XSharp.ConsoleTests;

public sealed class ConVarPolicyTests
{
    private static void Run(DeveloperConsole c, string text) { c.Enqueue(text); c.Flush(); }

    [Fact]
    public void DisablingCheatsProtectsInventoryWritesWithoutResettingProgress()
    {
        var console = new DeveloperConsole(true);
        var normal = console.Register(new ConVar("boost", "0", flags: ConFlags.Cheat));
        var inventory = console.Register(new ConVar("inventory", "none", flags: ConFlags.Cheat)
            { ResetOnCheatsDisabled = false });
        Run(console, "boost 1; inventory test; sv_cheats 0; inventory other");
        Assert.Equal("0", normal.String);
        Assert.Equal("test", inventory.String);
        Run(console, "sv_cheats 1; cvar_reset inventory");
        Assert.Equal("none", inventory.String);
    }

    [Theory]
    [InlineData("secret")]
    [InlineData("help secret")]
    [InlineData("find secret")]
    [InlineData("cvarlist secret")]
    [InlineData("findflags archive")]
    [InlineData("differences")]
    [InlineData("toggle secret")]
    [InlineData("incrementvar secret 0 10 1")]
    public void RestrictedReadsCannotLeakThroughQueryDiscoveryOrReadModifyWrite(string command)
    {
        var c = new DeveloperConsole { Administrator = false };
        int reads = 0;
        c.Register(new ConVar("secret", "default", flags: ConFlags.Archive)
        {
            ReadAccess = ConVarAccess.Administrator,
            Getter = () => { reads++; return "private-value"; }
        });
        Run(c, command);
        Assert.Equal(0, reads);
        Assert.DoesNotContain(c.Lines, l => l.Text.Contains("private-value"));
        Assert.DoesNotContain("secret", c.Complete("sec"));
        Assert.DoesNotContain("help secret", c.Complete("help sec"));
        Assert.DoesNotContain("toggle secret", c.Complete("toggle sec"));
        Assert.DoesNotContain("secret", c.ExportConfig());
        Assert.Equal(0, reads);
    }

    [Theory]
    [InlineData("protected 5")]
    [InlineData("set protected 5")]
    [InlineData("toggle protected")]
    [InlineData("incrementvar protected 0 10 1")]
    [InlineData("cvar_reset protected")]
    public void AllConsoleWriteRoutesRequireTheDeclaredAuthority(string command)
    {
        var c = new DeveloperConsole { Administrator = false };
        var v = c.Register(new ConVar("protected", "1", type: ConVarType.Integer)
        { WriteAccess = ConVarAccess.Administrator });
        v.Set("3");
        Run(c, command);
        Assert.Equal(3, v.Int);
        Assert.Contains(c.Lines, l => l.Kind == ConsoleLineKind.Error && l.Text.Contains("Administrator write"));
        Assert.Throws<ConsoleCommandException>(() => v.Set("4", administrator: false));
        c.Administrator = true;
        Run(c, command);
        Assert.NotEqual(3, v.Int);
    }

    [Fact]
    public void AdminDoesNotBypassReadOnlyOrCheatFlagsButTrustedHostRestoreCan()
    {
        var c = new DeveloperConsole();
        var locked = c.Register(new ConVar("locked", "1", flags: ConFlags.ReadOnly) { WriteAccess = ConVarAccess.Administrator });
        var cheat = c.Register(new ConVar("cheat", "1", flags: ConFlags.Cheat) { WriteAccess = ConVarAccess.Administrator });
        Run(c, "locked 2;cheat 2");
        Assert.Equal("1", locked.String); Assert.Equal("1", cheat.String);
        Assert.Equal(2, c.Lines.Count(l => l.Kind == ConsoleLineKind.Error));
        locked.Set("2", force: true); cheat.Set("2", force: true);
        Assert.Equal("2", locked.String); Assert.Equal("2", cheat.String);
    }

    [Theory]
    [InlineData("alias later \"protected 9\";wait 1;later")]
    [InlineData("wait 1;exec queued.cfg")]
    [InlineData("wait 1;protected 9")]
    public void BufferedCommandsKeepTheirOriginalAuthorityAcrossWaitAliasExecAndSave(string command)
    {
        var c = new DeveloperConsole { Administrator = false, ReadConfig = _ => "protected 9" };
        var value = c.Register(new ConVar("protected", "1") { WriteAccess = ConVarAccess.Administrator });
        Run(c, command);
        string saved = c.CaptureState();
        c.Administrator = true;
        c.RestoreState(saved);
        c.AdvanceFrame();
        Assert.Equal("1", value.String);
        Assert.Contains(c.Lines, l => l.Text.Contains("Administrator write"));
    }

    [Fact]
    public void RevokingHostAuthorityAlsoRestrictsAlreadyQueuedAdminCommands()
    {
        var c = new DeveloperConsole();
        var value = c.Register(new ConVar("protected", "1") { WriteAccess = ConVarAccess.Administrator });
        Run(c, "wait 1;protected 9");
        c.Administrator = false; c.AdvanceFrame();
        Assert.Equal("1", value.String);
    }

    [Fact]
    public void MapLifetimePreservesStartupAndCheckpointButResetsBeforeAnotherMap()
    {
        var c = new DeveloperConsole();
        var temporary = c.Register(new ConVar("temporary", "1")
        { Persistence = ConVarPersistence.None, EnvironmentVariable = "TEMPORARY" });
        var maps = c.Register(new ConVar("maps", "2"));
        var sessions = c.Register(new ConVar("sessions", "3") { Persistence = ConVarPersistence.AcrossSessions });
        c.ApplyEnvironment(_ => "8"); c.BeginMap("first");
        maps.Set("9"); sessions.Set("10");
        Assert.Equal("8", temporary.String);
        c.BeginMap("first"); Assert.Equal("8", temporary.String);
        string saved = c.CaptureState();
        c.BeginMap("second"); Assert.Equal("1", temporary.String);
        Assert.Equal("9", maps.String); Assert.Equal("10", sessions.String);
        c.RestoreState(saved); c.BeginMap("first"); Assert.Equal("8", temporary.String);
        c.BeginMap("second"); Assert.Equal("1", temporary.String);
        Assert.Equal("1", temporary.DefaultValue);
        string config = c.ExportConfig();
        Assert.DoesNotContain("temporary", config); Assert.DoesNotContain("maps ", config);
        Assert.Contains("sessions \"10\"", config);
    }

    [Fact]
    public void ArchiveCompatibilityAndExplicitPersistenceRoundTripThroughConfig()
    {
        var c = new DeveloperConsole();
        var old = c.Register(new ConVar("legacy", "1", flags: ConFlags.Archive));
        var explicitValue = c.Register(new ConVar("explicit", "1") { Persistence = ConVarPersistence.AcrossSessions });
        var downgraded = c.Register(new ConVar("downgraded", "1", flags: ConFlags.Archive) { Persistence = ConVarPersistence.None });
        old.Set("4"); explicitValue.Set("5"); downgraded.Set("6");
        string config = c.ExportConfig();
        old.Set("1"); explicitValue.Set("1"); Run(c, config);
        Assert.Equal("4", old.String); Assert.Equal("5", explicitValue.String);
        Assert.DoesNotContain("downgraded", config);
        Assert.Equal(ConVarPersistence.AcrossSessions, old.Persistence);
        Assert.True(explicitValue.Flags.HasFlag(ConFlags.Archive));
        Assert.False(downgraded.Flags.HasFlag(ConFlags.Archive));
        Assert.Equal(ConVarPersistence.AcrossMaps, new ConVar("ordinary", "0").Persistence);
    }

    [Fact]
    public void MapResetReportsRejectedSetterAndContinuesResettingOtherValues()
    {
        var c = new DeveloperConsole();
        var rejected = c.Register(new ConVar("rejected", "0")
        { Persistence = ConVarPersistence.None, Setter = value => { if (value == "0") throw new InvalidOperationException("Reset refused"); } });
        var good = c.Register(new ConVar("good", "0") { Persistence = ConVarPersistence.None });
        rejected.Set("1"); good.Set("1"); c.BeginMap("first"); c.BeginMap("second");
        Assert.Equal("1", rejected.String); Assert.Equal("0", good.String);
        Assert.Contains(c.Lines, l => l.Kind == ConsoleLineKind.Warning && l.Text.Contains("Reset refused"));
    }

    [Fact]
    public void PermissionAwareAdaptersAndNotifyDoNotExposeRestrictedValues()
    {
        var c = new DeveloperConsole { Administrator = false };
        var value = c.Register(new ConVar("blind_write", "private-value", flags: ConFlags.Notify)
        { ReadAccess = ConVarAccess.Administrator });
        Assert.Throws<ConsoleCommandException>(() => c.ReadVariable(value.Name));
        c.WriteVariable(value.Name, "updated-value");
        Run(c, "blind_write another-value");
        Assert.Equal("another-value", value.String);
        Assert.DoesNotContain(c.Lines, l => l.Text.Contains("value"));
        c.Administrator = true;
        Assert.Equal("another-value", c.ReadVariable(value.Name));
        Assert.Contains("read=Administrator", c.Describe(value));
    }

    [Fact]
    public void InvalidPolicyMetadataIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConVar("read", "0") { ReadAccess = (ConVarAccess)99 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConVar("write", "0") { WriteAccess = (ConVarAccess)99 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConVar("lifetime", "0") { Persistence = (ConVarPersistence)99 });
    }

    [Fact]
    public void LegacyJsonWithoutNewPolicyFieldsStillRestoresItsPendingCommands()
    {
        var c = new DeveloperConsole();
        Run(c, "set counter 7;wait 1;echo restored");
        var json = System.Text.Json.Nodes.JsonNode.Parse(c.CaptureState())!.AsObject();
        json.Remove("PendingAdministrators"); json.Remove("MapIdentity");
        foreach (var item in json["CustomVariables"]!.AsArray())
        {
            var definition = item!.AsObject();
            definition.Remove("ReadAccess"); definition.Remove("WriteAccess"); definition.Remove("Persistence");
        }
        var other = new DeveloperConsole(); other.RestoreState(json.ToJsonString());
        Assert.Equal("7", other.Variables["counter"].String);
        Assert.Equal(ConVarPersistence.AcrossMaps, other.Variables["counter"].Persistence);
        other.AdvanceFrame(); Assert.Contains(other.Lines, l => l.Text == "restored");
    }

    [Fact]
    public void SnapshotKeepsCustomPoliciesAndAcceptsLegacyDefinitions()
    {
        var c = new DeveloperConsole();
        var state = new DeveloperConsole.State(new() { ["custom"] = "7" }, new(), new(), [], 0,
            [new("custom", "1", ConVarType.Integer, ConFlags.None, 0, 9,
                ConVarAccess.Administrator, ConVarAccess.Administrator, ConVarPersistence.None)]);
        c.RestoreState(JsonSerializer.Serialize(state));
        var value = c.Variables["custom"];
        Assert.Equal(ConVarAccess.Administrator, value.ReadAccess);
        Assert.Equal(ConVarAccess.Administrator, value.WriteAccess);
        Assert.Equal(ConVarPersistence.None, value.Persistence);
        string saved = c.CaptureState(); c.RestoreState(saved);
        Assert.Equal(ConVarPersistence.None, c.Variables["custom"].Persistence);
        var old = state with { CustomVariables = [new("custom", "1", ConVarType.Integer, ConFlags.Archive, null, null)] };
        c.RestoreState(JsonSerializer.Serialize(old));
        Assert.Equal(ConVarPersistence.AcrossSessions, c.Variables["custom"].Persistence);
    }
}
