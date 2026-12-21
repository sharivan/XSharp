using XSharp.CommandConsole;
using Xunit;

namespace XSharp.ConsoleTests;

public sealed class EnvironmentBindingTests
{
    [Fact]
    public void RestoringSavedPreferencesDoesNotRunTheLiveSetterOrDiscardTheArchiveAcrossSnapshots()
    {
        var console = new DeveloperConsole();
        int calls = 0;
        var option = console.Register(new ConVar("gain", "1", type: ConVarType.Float, flags: ConFlags.Archive)
        {
            EnvironmentVariable = "TEST_GAIN", Setter = _ => calls++
        });
        console.ApplyEnvironment(_ => "0.25");
        console.EnqueueStartupConfig("gain 0.7; set gain 0.6; gain invalid; bind q +attack");
        console.Flush();
        Assert.Equal(1, calls);
        Assert.Equal("0.25", option.String);
        Assert.Equal("+attack", console.Bindings["q"]);
        Assert.Single(console.Lines, line => line.Kind == ConsoleLineKind.Error);
        console.RestoreState(console.CaptureState());
        Assert.Equal("0.25", option.String);
        Assert.Contains("gain \"0.6\"", console.ExportConfig());
        console.Enqueue("gain 0.25");
        console.Flush();
        Assert.Contains("gain \"0.25\"", console.ExportConfig());
    }

    [Fact]
    public void StartupPreferencesRespectWriteAccessAndAnInvalidEnvironmentDoesNotMaskTheArchive()
    {
        var console = new DeveloperConsole();
        var locked = console.Register(new ConVar("locked", "1", type: ConVarType.Integer, flags: ConFlags.Archive)
        {
            WriteAccess = ConVarAccess.Administrator, EnvironmentVariable = "TEST_LOCKED"
        });
        var other = console.Register(new ConVar("other", "1", type: ConVarType.Integer, flags: ConFlags.Archive)
        {
            EnvironmentVariable = "TEST_OTHER"
        });
        console.ApplyEnvironment(name => name == "TEST_LOCKED" ? "3" : "bad");
        console.Administrator = false;
        console.EnqueueStartupConfig("set locked 9; other 7");
        console.Administrator = true;
        console.Flush();
        Assert.Equal(3, locked.Int);
        Assert.Equal(7, other.Int);
        Assert.Contains("locked \"1\"", console.ExportConfig());
        Assert.Contains(console.Lines, line => line.Text.Contains("Administrator write access"));
    }

    [Fact]
    public void TemporaryMuteDoesNotBecomeAnArchivedUserPreference()
    {
        var console = new DeveloperConsole();
        var mute = console.Register(new ConVar("snd_mute", "0", type: ConVarType.Boolean, flags: ConFlags.Archive)
        {
            EnvironmentVariable = "TEST_MUTE"
        });
        console.ApplyEnvironment(_ => "1");
        Assert.True(mute.Bool);
        Assert.Contains("snd_mute \"0\"", console.ExportConfig());
        // The environment can be reapplied without replacing the original preference.
        console.ApplyEnvironment(_ => "1");
        Assert.Contains("snd_mute \"0\"", console.ExportConfig());
        // An explicit console/C# assignment is intentional even when already set.
        mute.Set("1");
        Assert.Contains("snd_mute \"1\"", console.ExportConfig());
        mute.Set("0");
        Assert.False(mute.Bool);
        Assert.Contains("snd_mute \"0\"", console.ExportConfig());
    }

    [Fact]
    public void EnvironmentOverridePreservesAnExistingArchivedValueAndRejectedChanges()
    {
        var console = new DeveloperConsole();
        var volume = console.Register(new ConVar("volume", "1", type: ConVarType.Float, flags: ConFlags.Archive)
        {
            EnvironmentVariable = "TEST_VOLUME"
        });
        volume.Set("0.75");
        console.ApplyEnvironment(_ => "0.1");
        Assert.Equal("0.1", volume.String);
        console.ApplyEnvironment(_ => "invalid");
        Assert.Equal("0.1", volume.String);
        Assert.Contains("volume \"0.75\"", console.ExportConfig());
    }
    [Fact]
    public void StartupOnlyImportsExplicitBindingsAndTreatsValuesAsData()
    {
        var c = new DeveloperConsole();
        var text = c.Register(new ConVar("text", "default") { EnvironmentVariable = "GAME_TEXT" });
        var unmapped = c.Register(new ConVar("unmapped", "default"));
        var read = new List<string>();
        c.ApplyEnvironment(name => { read.Add(name); return "hello;echo not-a-command"; });
        Assert.Equal(new[] { "GAME_TEXT" }, read);
        Assert.Equal("hello;echo not-a-command", text.String);
        Assert.Equal("default", unmapped.String);
        Assert.Empty(c.Lines);
    }

    [Fact]
    public void FallbackReportsItsOwnErrorsAndCannotOverrideAnInvalidPrimary()
    {
        var console = new DeveloperConsole();
        var option = console.Register(new ConVar("limit", "3", type: ConVarType.Integer)
        {
            EnvironmentVariable = "GAME_LIMIT",
            FallbackEnvironmentVariable = "GAME_CVAR_LIMIT"
        });
        var reads = new List<string>();
        console.ApplyEnvironment(name => { reads.Add(name); return name == "GAME_LIMIT" ? "invalid" : "9"; });
        Assert.Equal(new[] { "GAME_LIMIT" }, reads);
        Assert.Equal(3, option.Int);
        console.ApplyEnvironment(name => name == "GAME_CVAR_LIMIT" ? "invalid" : null);
        Assert.Equal(3, option.Int);
        Assert.Equal(2, console.Lines.Count);
        Assert.Contains("GAME_CVAR_LIMIT", console.Lines.Last().Text);
    }

    [Fact]
    public void StartupCanSetCheatsButPreservesReadOnlyAndRollsBackRejectedValues()
    {
        var c = new DeveloperConsole();
        int live = 3;
        var cheat = c.Register(new ConVar("cheat", "0", type: ConVarType.Integer, flags: ConFlags.Cheat)
        {
            EnvironmentVariable = "CHEAT"
        });
        var locked = c.Register(new ConVar("locked", "1", flags: ConFlags.ReadOnly) { EnvironmentVariable = "LOCKED" });
        var bound = c.Register(new ConVar("live", "3", type: ConVarType.Integer)
        {
            EnvironmentVariable = "LIVE",
            Getter = () => live.ToString(),
            Setter = text => { int next = int.Parse(text); if (next == 9) throw new ArgumentException("Rejected."); live = next; }
        });
        c.ApplyEnvironment(name => name == "LIVE" ? "9" : "7");
        Assert.Equal(7, cheat.Int);
        Assert.False(c.Cheats);
        Assert.Equal("1", locked.String);
        Assert.Equal(3, live);
        Assert.Equal("3", bound.StoredValue);
        Assert.Equal(2, c.Lines.Count);
        Assert.All(c.Lines, line => Assert.Equal(ConsoleLineKind.Warning, line.Kind));
        c.ApplyEnvironment(_ => null);
        Assert.Equal(7, cheat.Int);
    }
}
