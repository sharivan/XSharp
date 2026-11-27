using XSharp.CommandConsole;
using Xunit;

namespace XSharp.ConsoleTests;

public sealed class EnvironmentBindingTests
{
    [Fact]
    public void StartupOnlyImportsExplicitBindingsAndTreatsValuesAsData()
    {
        var c = new DeveloperConsole();
        var text = c.Register(new ConVar("text", "default") { EnvironmentVariable = "GAME_TEXT" });
        var unmapped = c.Register(new ConVar("unmapped", "default"));
        var read = new List<string>();
        c.ApplyEnvironment(name => { read.Add(name); return "hello;echo not-a-command"; });
        Assert.Equal(new[] {"GAME_TEXT"},read);
        Assert.Equal("hello;echo not-a-command",text.String);
        Assert.Equal("default",unmapped.String); Assert.Empty(c.Lines);
    }

    [Fact]
    public void StartupCanSetCheatsButPreservesReadOnlyAndRollsBackRejectedValues()
    {
        var c = new DeveloperConsole(); int live=3;
        var cheat=c.Register(new ConVar("cheat","0",type:ConVarType.Integer,flags:ConFlags.Cheat)
            {EnvironmentVariable="CHEAT"});
        var locked=c.Register(new ConVar("locked","1",flags:ConFlags.ReadOnly) {EnvironmentVariable="LOCKED"});
        var bound=c.Register(new ConVar("live","3",type:ConVarType.Integer)
        {
            EnvironmentVariable="LIVE", Getter=()=>live.ToString(),
            Setter=text=> {int next=int.Parse(text);if(next==9)throw new ArgumentException("Rejected.");live=next;}
        });
        c.ApplyEnvironment(name=>name=="LIVE"?"9":"7");
        Assert.Equal(7,cheat.Int);Assert.False(c.Cheats);Assert.Equal("1",locked.String);
        Assert.Equal(3,live);Assert.Equal("3",bound.StoredValue);
        Assert.Equal(2,c.Lines.Count);Assert.All(c.Lines,line=>Assert.Equal(ConsoleLineKind.Warning,line.Kind));
        c.ApplyEnvironment(_=>null);Assert.Equal(7,cheat.Int);
    }
}
