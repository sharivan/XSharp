using XSharp.CommandConsole;
using Xunit;

namespace XSharp.ConsoleTests;

public sealed class HistoryTests
{
    private static void Run(DeveloperConsole c, string command) { c.Enqueue(command); c.AdvanceFrame(); }
    [Fact]
    public void DefaultsPersistOneHundredCommandsAndLimitsCanBeChangedOrDisabled()
    {
        var console = new DeveloperConsole();
        Assert.True(console.Variables["con_history_persist"].Bool);
        Assert.Equal(100, console.Variables["con_history_size"].Int);
        for (int i = 0; i < 110; i++) console.Submit("echo " + i);
        Assert.Equal(100, console.History.Count); Assert.Equal("echo 10", console.History[0]);
        Run(console, "con_history_size 2"); Assert.Equal(new[] { "echo 108", "echo 109" }, console.History);
        console.Submit("echo 109"); Assert.Equal(2, console.History.Count);
        Run(console, "con_history_size 0"); console.Submit("echo unused"); Assert.Empty(console.History);
        Assert.Contains("con_history_persist", console.ExportConfig()); Assert.Contains("con_history_size", console.ExportConfig());
    }
    [Fact]
    public void LoadingHistoryPreservesQuotedMultilineTextAndDoesNotExecuteOrQueueIt()
    {
        var first = new DeveloperConsole();
        const string command = "echo \"C:\\Projects\\test; // literal\"\necho other";
        first.Submit(command);
        var next = new DeveloperConsole(); next.Submit("echo current"); next.ClearCommandBuffer();
        next.RestoreHistory(first.ExportHistory());
        Assert.Equal(new[] { command, "echo current" }, next.History);
        Assert.False(next.HasPendingCommands); next.AdvanceFrame();
        Assert.DoesNotContain(next.Lines, line => line.Text == "other");
    }
    [Fact]
    public void BadHistoryDoesNotDestroyExistingRecallAndMovieRestorationDoesNotRewindPreferences()
    {
        var console = new DeveloperConsole(); console.Submit("echo retained");
        Assert.Throws<InvalidDataException>(() => console.RestoreHistory("{\"Version\":2,\"Commands\":[\"echo bad\"]}"));
        Assert.Equal("echo retained", Assert.Single(console.History));
        string state = console.CaptureState();
        Run(console, "con_history_size 3;con_history_persist 0"); console.RestoreState(state);
        Assert.Equal(3, console.Variables["con_history_size"].Int); Assert.False(console.Variables["con_history_persist"].Bool);
        Assert.Equal("echo retained", Assert.Single(console.History));
    }
}
