using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class ConsoleMovieTests
{
    [Fact]
    public void ConsoleEventsRoundTripInBk2AndConsumeOnceAtTheUpcomingInputFrame()
    {
        var movie = new DemoMovie([Keys.NONE, Keys.JUMP, Keys.NONE], initialState: [1, 2, 3], engineBuild: Guid.NewGuid(),
            consoleCommands: [new(0, "sv_cheats 1"), new(1, "set counter 4"), new(1, "setpos 10 20")]);
        using var stream = new MemoryStream();
        Bk2MovieFile.Write(stream, movie);
        stream.Position = 0;
        var decoded = Bk2MovieFile.Read(stream);
        Assert.Equal(movie.ConsoleCommands, decoded.ConsoleCommands);
        var session = new DemoSession();
        session.BeginPlayback(decoded);
        Assert.Equal(new[] { "sv_cheats 1" }, session.TakeConsoleCommands());
        Assert.Empty(session.TakeConsoleCommands());
        session.TryResolveInput(Keys.NONE, out _);
        Assert.Equal(new[] { "set counter 4", "setpos 10 20" }, session.TakeConsoleCommands());
    }

    [Fact]
    public void ConsoleTimelineHashRejectsEditedArchiveCommands()
    {
        var movie = new DemoMovie([Keys.NONE], initialState: [1], engineBuild: Guid.NewGuid(), consoleCommands: [new(0, "set counter 1")]);
        using var stream = new MemoryStream();
        Bk2MovieFile.Write(stream, movie);
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            zip.GetEntry("XSharp.Console.json")!.Delete();
            using var writer = new StreamWriter(zip.CreateEntry("XSharp.Console.json").Open());
            writer.Write(JsonSerializer.Serialize(new[] { new DemoConsoleCommand(0, "set counter 9") }));
        }
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
    }

    [Theory]
    [InlineData(-1, "echo a")]
    [InlineData(2, "echo a")]
    [InlineData(0, "echo a;echo b")]
    public void InvalidTimelineFramesAndCompoundEventsAreRejected(int frame, string command)
    {
        Assert.Throws<ArgumentException>(() => new DemoMovie([Keys.NONE], initialState: [1], consoleCommands: [new(frame, command)]));
    }
}
