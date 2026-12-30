using System.Globalization;
using System.IO.Compression;
using System.Reflection;
using Moq;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public class DemoControllerTests
{
    private sealed class Host : IDemoStateHost
    {
        public Guid BuildId { get; } = Guid.NewGuid();
        public long FrameCounter { get; set; } = 40;
        public int X
        {
            get; set;
        }
        public int Restores
        {
            get; private set;
        }
        public bool FailOnce
        {
            get; set;
        }
        public bool FailAlways
        {
            get; set;
        }
        public IReadOnlyDictionary<string, string> DemoMetadata { get; set; } = new Dictionary<string, string> { ["SHA1"] = "ABCD", ["XSharpEngine"] = "Test" };
        public byte[] CaptureDemoState()
        {
            using var stream = new MemoryStream();
            using var writer = new BinaryWriter(stream);
            writer.Write(FrameCounter);
            writer.Write(X);
            return stream.ToArray();
        }
        public void RestoreDemoState(ReadOnlyMemory<byte> state)
        {
            Restores++;
            using var reader = new BinaryReader(new MemoryStream(state.ToArray()));
            FrameCounter = reader.ReadInt64();
            X = reader.ReadInt32();
            if (FailOnce || FailAlways)
            {
                FailOnce = false;
                throw new InvalidDataException("Broken state after partial restore.");
            }
        }
    }

    [Fact]
    public void RecordingRestoresItsExactStartingStateAndReplaysEachTick()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        string path = Path.Combine(directory, "test.bk2");
        try
        {
            var host = new Host { X = 123 };
            var demo = new DemoController(host);
            demo.StartRecording(path);
            var expected = new List<(long Frame, int X)>();
            for (int frame = 0; frame < 2000; frame++)
            {
                Keys input = (frame % 3 == 0 ? Keys.LEFT : Keys.RIGHT) | (frame % 5 == 0 ? Keys.JUMP : Keys.NONE);
                Assert.True(demo.TryResolveInput(input, out var recorded));
                Step(host, recorded);
                expected.Add((host.FrameCounter, host.X));
            }
            var movie = demo.StopRecording();
            Assert.Equal(DemoMode.Idle, demo.Mode);
            Assert.Equal(2000, movie.FrameCount);
            demo.StartPlayback(path);
            Assert.Equal(40, host.FrameCounter);
            Assert.Equal(123, host.X);
            foreach (var state in expected)
            {
                Assert.True(demo.TryResolveInput(Keys.SELECT | Keys.SHOT, out var input));
                Step(host, input);
                Assert.Equal(state, (host.FrameCounter, host.X));
            }
            Assert.Equal(DemoMode.Completed, demo.Mode);
            Assert.False(demo.TryResolveInput(Keys.RIGHT, out _));
            Assert.Equal(2040, host.FrameCounter);
            demo.StopPlayback();
            Assert.True(demo.TryResolveInput(Keys.RIGHT, out var live));
            Assert.Equal(Keys.RIGHT, live);
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    private static void Step(Host host, Keys input)
    {
        host.FrameCounter++;
        host.X += input.HasLeft() ? -2 : input.HasRight() ? 2 : 0;
        if (input.HasJump())
            host.X += 7;
    }

    private static DemoMovie Movie(Host host, Guid? build = null, long? frame = null, IReadOnlyDictionary<string, string>? metadata = null)
    {
        return new([Keys.LEFT], metadata ?? host.DemoMetadata, host.CaptureDemoState(), build ?? host.BuildId, frame ?? host.FrameCounter);
    }

    [Fact]
    public void IncompatibleBuildAndRomAreRejectedBeforeChangingState()
    {
        var host = new Host();
        var demo = new DemoController(host);
        Assert.Throws<InvalidDataException>(() => demo.StartPlayback(Movie(host, Guid.NewGuid())));
        Assert.Throws<InvalidDataException>(() => demo.StartPlayback(Movie(host, metadata: new Dictionary<string, string> { ["SHA1"] = "OTHER" })));
        Assert.Throws<InvalidDataException>(() => demo.StartPlayback(new DemoMovie([Keys.NONE])));
        Assert.Equal(0, host.Restores);
        Assert.False(demo.Active);
    }

    [Theory]
    [InlineData("0", "1")]
    [InlineData("1", "0")]
    public void OriginalObjectSlotPolicyMismatchIsRejectedBeforeRestoringState(string recorded, string current)
    {
        var host = new Host();
        var metadata = new Dictionary<string, string>(host.DemoMetadata) { ["XSharpOriginalObjectSlots"] = recorded };
        var movie = Movie(host, metadata: metadata);
        host.DemoMetadata = new Dictionary<string, string>(host.DemoMetadata) { ["XSharpOriginalObjectSlots"] = current };
        Assert.Throws<InvalidDataException>(() => new DemoController(host).StartPlayback(movie));
        Assert.Equal(0, host.Restores);
    }

    [Theory]
    [InlineData("0", "1")]
    [InlineData("1", "0")]
    public void IntroTransferTimingMismatchIsRejectedBeforeRestoringState(string recorded, string current)
    {
        var host = new Host();
        var metadata = new Dictionary<string, string>(host.DemoMetadata) { ["XSharpX1TransferTiming"] = recorded };
        var movie = Movie(host, metadata: metadata);
        host.DemoMetadata = new Dictionary<string, string>(host.DemoMetadata) { ["XSharpX1TransferTiming"] = current };
        Assert.Throws<InvalidDataException>(() => new DemoController(host).StartPlayback(movie));
        Assert.Equal(0, host.Restores);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BrokenOrMislabelledStateRollsBackBeforePlayback(bool corruptFrame)
    {
        var host = new Host { X = 12 };
        var movie = Movie(host, frame: corruptFrame ? 999 : host.FrameCounter);
        host.X = 55;
        host.FrameCounter = 800;
        host.FailOnce = !corruptFrame;
        var demo = new DemoController(host);
        Assert.Throws<InvalidDataException>(() => demo.StartPlayback(movie));
        Assert.Equal(2, host.Restores);
        Assert.Equal(800, host.FrameCounter);
        Assert.Equal(55, host.X);
        Assert.False(demo.RestoringState);
        Assert.False(demo.Active);
    }

    [Fact]
    public void RollbackFailurePreservesBothExceptions()
    {
        var host = new Host { FailAlways = true };
        var demo = new DemoController(host);
        var error = Assert.Throws<AggregateException>(() => demo.StartPlayback(Movie(host)));
        Assert.Equal(2, error.InnerExceptions.Count);
        Assert.False(demo.RestoringState);
        Assert.False(demo.Active);
    }

    [Theory]
    [InlineData("build", "playinputs")]
    [InlineData("foreign", "partial")]
    [InlineData("inputs", "playinputs")]
    [InlineData("missing-header", "header")]
    public void F10ReportsUnsupportedMoviesWithoutChangingTheHost(string kind, string diagnostic)
    {
        var directory = Directory.CreateTempSubdirectory("XSharp-F10-");
        string path = Path.Combine(directory.FullName, "shortcut.bk2");
        try
        {
            Bk2MovieFile.Save(path, kind == "build"
                ? Movie(new Host())
                : new DemoMovie([Keys.LEFT]));
            if (kind is not ("inputs" or "build"))
            {
                using var archive = ZipFile.Open(path, ZipArchiveMode.Update);
                archive.GetEntry("Header.txt")!.Delete();
                if (kind == "foreign")
                {
                    using var header = new StreamWriter(archive.CreateEntry("Header.txt").Open());
                    header.Write("Platform SNES\nCore BSNESv115+\n");
                }
            }

            var mock = new Mock<BaseEngine>();
            var host = mock.As<IDemoStateHost>();
            var engine = mock.Object;
            engine.ConsoleAutoConfig = false;
            engine.DemoPath = path;
            var log = new List<EngineLogEntry>();
            engine.Logged += log.Add;
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var shortcut = typeof(BaseEngine).GetMethod("HandleDemoShortcuts", flags)!
                .CreateDelegate<Action<bool, bool>>(engine);
            var drain = typeof(BaseEngine).GetMethod("DrainEngineLogs", flags)!.CreateDelegate<Action>(engine);
            long frame = engine.FrameCounter;

            shortcut(false, true);
            shortcut(false, true); // Holding F10 must not retry the bad file.
            drain();
            var error = Assert.Single(log, e => e.Severity is EngineLogSeverity.Error or EngineLogSeverity.Warning);
            Assert.Equal(kind == "build" ? EngineLogSeverity.Warning : EngineLogSeverity.Error, error.Severity);
            if (kind == "build") Assert.Contains("different engine build", error.Message);
            Assert.Contains(diagnostic, error.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(DemoMode.Idle, engine.Demo.Mode);
            Assert.False(engine.Demo.RestoringState);
            Assert.Equal(0, engine.Demo.Position);
            Assert.Equal(frame, engine.FrameCounter);
            host.Verify(h => h.CaptureDemoState(), Times.Never());
            host.Verify(h => h.RestoreDemoState(It.IsAny<ReadOnlyMemory<byte>>()), Times.Never());
            Assert.True(engine.Demo.TryResolveInput(Keys.JUMP, out var live));
            Assert.Equal(Keys.JUMP, live);
        }
        finally
        {
            File.Delete(path);
            directory.Delete();
        }
    }

    [Fact]
    public void InputOnlyPlaybackDoesNotRestoreForeignState()
    {
        var host = new Host { X = 77 };
        var demo = new DemoController(host);
        demo.StartInputPlayback(new DemoMovie([Keys.LEFT, Keys.JUMP], initialState: [1], engineBuild: Guid.NewGuid()), 1);
        Assert.True(demo.TryResolveInput(Keys.RIGHT, out var input));
        Assert.Equal(Keys.JUMP, input);
        Assert.Equal(0, host.Restores);
        Assert.Equal(77, host.X);
        Assert.Equal(DemoMode.Completed, demo.Mode);
    }

    [Fact]
    public void FailedAtomicSaveKeepsRecordingAndPreservesExistingFile()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "test.bk2");
        File.WriteAllText(path, "existing");
        try
        {
            var demo = new DemoController(new Host());
            demo.StartRecording(path);
            demo.TryResolveInput(Keys.JUMP, out _);
            using (var locked = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                var error = Record.Exception(() => demo.StopRecording());
                Assert.True(error is IOException or UnauthorizedAccessException, error?.ToString() ?? "The locked file was replaced.");
            }
            Assert.Equal("existing", File.ReadAllText(path));
            Assert.Equal(DemoMode.Recording, demo.Mode);
            Assert.Equal(1, demo.FrameCount);
            Assert.Single(Directory.GetFiles(directory));
            Assert.Equal(1, demo.StopRecording().FrameCount);
            Assert.False(demo.Active);
        }
        finally { Directory.Delete(directory, true); }
    }

    [Fact]
    public void ActiveSessionRejectsTransitionsThatWouldDiscardRecording()
    {
        var host = new Host();
        var demo = new DemoController(host);
        demo.StartRecording("unused-demo.bk2");
        Assert.Throws<InvalidOperationException>(() => demo.StopPlayback());
        Assert.Throws<InvalidOperationException>(() => demo.StartPlayback(Movie(host)));
        Assert.Throws<InvalidOperationException>(() => demo.StartInputPlayback(Movie(host)));
        Assert.Equal(DemoMode.Recording, demo.Mode);
    }

    [Fact]
    public void CsvKeepsRawFixedPointValuesAndNullPlayerFieldsInEveryCulture()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-BR");
            using var writer = new StringWriter();
            new DemoFrame(42, 1, Keys.JUMP, -98304, 65536, -32768, 131072, 5, 3383).WriteCsv(writer);
            new DemoFrame(43, 2, Keys.NONE, null, null, null, null, null, 1).WriteCsv(writer);
            Assert.Equal(new[] { "42,1,32,-98304,65536,-32768,131072,5,3383", "43,2,0,,,,,,1" }, writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }
}
