using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

/// <summary>Optional logical replay in a fresh process. Never reads a reference, paces an
/// update or certifies a movie. Keep the complete diagnostic trace outside the checkout.</summary>
[Collection("Engine singleton")]
public sealed class PackagedMovieTraceTests
{
    private const string Input = "XSHARP_TRACE_MOVIE";
    private const string Output = "XSHARP_TRACE_OUTPUT";

    private sealed class LocalTraceAttribute : FactAttribute
    {
        public LocalTraceAttribute()
        {
            if (Environment.GetEnvironmentVariable(Input) == null && Environment.GetEnvironmentVariable(Output) == null)
                Skip = $"Supply {Input} and {Output} for one private, unassisted movie trace.";
        }
    }

    [LocalTrace]
    public void RecordUnassistedLogicFromInitialState()
    {
        string source = Environment.GetEnvironmentVariable(Input) ?? throw new InvalidOperationException(Input);
        string output = Environment.GetEnvironmentVariable(Output) ?? throw new InvalidOperationException(Output);
        if (!Path.IsPathFullyQualified(source) || !source.EndsWith(".bk2", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Use an absolute BK2 file path.");
        CheckDestination(output);
        var before = Hash(source);
        var movie = Bk2MovieFile.Read(source);
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(originalSlots: true, nativeCameraBounds: start.Game == OriginalGame.X2);
        stage.LoadMovie(start);
        var game = stage.Game;
        game.UseX1TransferTiming = start.Game == OriginalGame.X1;
        using var observer = start.Game == OriginalGame.X2
            ? PlayerWeaponController.ObserveMovieAnimation(game, start.LowRam.Span) : null;
        string temporary = output + ".partial";
        using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        using (var gzip = new GZipStream(file, CompressionLevel.Fastest))
            Assert.Equal(movie.FrameCount + 1, MovieSceneTrace.Replay(game, source, gzip, startupLimit: 1200));
        Assert.Equal(before, Hash(source));
        File.Move(temporary, output);
    }

    private static byte[] Hash(string path)
    {
        using var file = File.OpenRead(path);
        return SHA256.HashData(file);
    }

    private static void CheckDestination(string path)
    {
        if (!Path.IsPathFullyQualified(path) || !path.EndsWith(".jsonl.gz", StringComparison.OrdinalIgnoreCase) ||
            Path.Exists(path) || Path.Exists(path + ".partial"))
            throw new ArgumentException("Choose a new absolute .jsonl.gz path.");
        var parent = new FileInfo(path).Directory;
        if (parent?.Exists != true)
            throw new DirectoryNotFoundException("Create the private directory before recording.");
        for (var folder = parent; folder != null; folder = folder.Parent)
            if (Path.Exists(Path.Combine(folder.FullName, ".git")) || folder.LinkTarget != null)
                throw new ArgumentException("Use a private directory outside Git and symbolic links.");
    }

    [Fact]
    public void TraceRejectsPathsInTheCheckoutAndExistingFiles()
    {
        string root = NativeLevelAnimationTests.Root;
        Assert.Throws<ArgumentException>(() => CheckDestination(Path.Combine(root, "private.jsonl.gz")));
        Assert.Throws<ArgumentException>(() => CheckDestination("output.jsonl.gz"));
        var temporary = Directory.CreateTempSubdirectory("xsharp-destination-");
        var path = Path.Combine(temporary.FullName, "file.jsonl.gz");
        try
        {
            File.WriteAllBytes(path, [7]);
            Assert.Throws<ArgumentException>(() => CheckDestination(path));
            Assert.Equal(new byte[] { 7 }, File.ReadAllBytes(path));
        }
        finally
        {
            File.Delete(path);
            temporary.Delete();
        }
    }
}
