using XSharp.CommandConsole;
using Xunit;

namespace XSharp.Console.Tests;

public sealed class HostPreferenceTests
{
    [Fact]
    public void TemporaryHostChoicePreservesSavedValueUntilAnExplicitSet()
    {
        var variable = new ConVar("r_example", "auto", type: ConVarType.String, flags: ConFlags.Archive);
        var console = new DeveloperConsole(); console.Register(variable);
        variable.Set("gl"); variable.PreserveArchivedValue("dx9");
        Assert.Equal("gl", variable.String); Assert.Contains("r_example \"dx9\"", console.ExportConfig());
        variable.Set("gl"); Assert.Contains("r_example \"gl\"", console.ExportConfig());
    }
}
