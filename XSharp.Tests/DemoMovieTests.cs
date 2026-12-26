using System.IO.Compression;
using System.Text;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public class DemoMovieTests
{
    private const string LogKey = "LogKey:#Reset|Power|#P1 Up|P1 Down|P1 Left|P1 Right|P1 Select|P1 Start|P1 Y|P1 B|P1 X|P1 A|P1 L|P1 R|";

    private static MemoryStream Foreign(string input, string logKey = LogKey, string platform = "SNES")
    {
        var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
        {
            Write(archive, "Header.txt", "MovieVersion BizHawk v2.0.0\nPlatform " + platform + "\nCore BSNESv115+\nSHA1 ABC\n");
            Write(archive, "Input Log.txt", "[Input]\n" + logKey + "\n" + input + "\n[/Input]\n");
            Write(archive, "SyncSettings.json", "{\"o\":{\"LeftPort\":1,\"RightPort\":0}}");
            Write(archive, "Core", "original-core-state");
        }
        stream.Position = 0;
        return stream;
    }

    private static void Write(ZipArchive archive, string name, string value)
    {
        using var writer = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false));
        writer.Write(value);
    }

    internal static DemoMovie SavedMovie(byte stage, string input, byte[]? cx4Ram = null, byte[]? x1EventTable = null,
        OriginalGame cx4Game = OriginalGame.X3)
    {
        var (offset, levelAddress, revision) = (cx4Ram == null ? OriginalGame.X1 : cx4Game) switch
        {
            OriginalGame.X1 => (0x2F048, 0x1F7A, "C65216760BA99178100A10D98457CF11496C2097"),
            OriginalGame.X2 => (0x33048, 0x1FAD, "637079014421563283CDED6AEAA0604597B2E33C"),
            OriginalGame.X3 => (0x33048, 0x1FAE, "B226F7EC59283B05C1E276E2F433893F45027CAC"),
            _ => throw new ArgumentOutOfRangeException(nameof(cx4Game))
        };
        byte[] state = new byte[offset + (x1EventTable == null ? 8192 : 0x10000)];
        "ActivatedWaterboxHost_v1"u8.CopyTo(state);
        ReadOnlySpan<byte> timing = [6,1,0,0,84,5,0,0,225,0,0,0,0,0,0,0,6,1,0,0,84,5,0,0];
        timing.CopyTo(state.AsSpan(offset - timing.Length));
        cx4Ram?.CopyTo(state, offset);
        state[offset + levelAddress] = stage;
        if (x1EventTable != null)
        {
            Assert.Null(cx4Ram);
            Assert.Equal(2048, x1EventTable.Length);
            state[offset + 0xBA9] = 2;
            x1EventTable.CopyTo(state, offset + 0xF800);
        }
        using var stream = Foreign(input);
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            archive.GetEntry("Header.txt")!.Delete();
            archive.GetEntry("Core")!.Delete();
            Write(archive, "Header.txt", "MovieVersion BizHawk v2.0.0\nPlatform SNES\nCore BSNESv115+\n" +
                $"SHA1 {revision}\nStartsFromSavestate True\n");
            using var compressed = archive.CreateEntry("Core.bin.zst").Open();
            using var codec = new ZstdSharp.Compressor();
            compressed.Write(codec.Wrap(state));
        }
        stream.Position = 0;
        return Bk2MovieFile.Read(stream);
    }

    [Fact]
    public void ExplicitMoviePrefixKeepsItsOwnStartAndStopsAtTheRequestedInput()
    {
        var movie = SavedMovie(0, "|..|...R........|\n|..|..L.........|");
        var first = movie.TakeBizHawkInputs(1);
        Assert.Equal(DemoSource.BizHawk, first.Source);
        Assert.Equal(DemoStart.CoreState, first.Start);
        Assert.Same(movie.BizHawk, first.BizHawk);
        Assert.Equal(movie.StartEntry, first.StartEntry);
        Assert.Equal(movie.Headers, first.Headers);
        Assert.Equal(1, first.FrameCount);
        Assert.Same(movie, movie.TakeBizHawkInputs(2));
        Assert.Equal(Keys.LEFT, movie[1]);
        var session = new DemoSession();
        session.BeginPlayback(first, inputsOnly: true);
        Assert.True(session.TryResolveInput(Keys.NONE, out var key));
        Assert.Equal(Keys.RIGHT, key);
        Assert.Equal(DemoMode.Completed, session.Mode);
        Assert.Throws<InvalidDataException>(() => movie.TakeBizHawkInputs(0));
        Assert.Throws<InvalidDataException>(() => movie.TakeBizHawkInputs(3));
        Assert.Throws<InvalidDataException>(() => new DemoMovie([Keys.LEFT]).TakeBizHawkInputs(1));
        Assert.Throws<InvalidDataException>(() => new DemoMovie([Keys.LEFT], initialState: [1]).TakeBizHawkInputs(1));
    }

    [Fact]
    public void ConsecutiveMoviesKeepOnlyTheFirstStartAndConsumeOneInputPerTick()
    {
        var a = SavedMovie(0, "|..|...R........|\n|..|...R........|");
        var b = SavedMovie(0, "|..|..L.........|");
        var movie = DemoMovie.JoinBizHawkInputs([a, b]);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(DemoStart.CoreState, movie.Start);
        Assert.Same(a.BizHawk, movie.BizHawk);
        Assert.Equal(3, movie.FrameCount);
        var session = new DemoSession();
        session.BeginPlayback(movie, inputsOnly: true);
        foreach (var key in new[] { Keys.RIGHT, Keys.RIGHT, Keys.LEFT })
        {
            Assert.Equal(DemoMode.Playback, session.Mode);
            Assert.True(session.TryResolveInput(Keys.JUMP, out var actual));
            Assert.Equal(key, actual);
        }
        Assert.Equal(DemoMode.Completed, session.Mode);
        Assert.False(session.TryResolveInput(Keys.JUMP, out _));
        Assert.Equal(3, session.Position);
    }

    [Fact]
    public void RejectIncompatibleContinuationsBeforeAnyInputsCanPlay()
    {
        var first = SavedMovie(0, "|..|............|");
        var differentStage = SavedMovie(1, "|..|............|");
        var native = new DemoMovie([Keys.NONE], initialState: [1], engineBuild: Guid.NewGuid());
        using var unsupported = Foreign("|..|............|");
        Assert.Throws<InvalidDataException>(() => DemoMovie.JoinBizHawkInputs([first, first, differentStage]));
        Assert.Throws<InvalidDataException>(() => DemoMovie.JoinBizHawkInputs([first, native]));
        Assert.Throws<InvalidDataException>(() => DemoMovie.JoinBizHawkInputs([native, first]));
        Assert.Throws<InvalidDataException>(() => DemoMovie.JoinBizHawkInputs([first, Bk2MovieFile.Read(unsupported)]));
        Assert.Throws<InvalidDataException>(() => DemoMovie.JoinBizHawkInputs([]));
    }

    [Theory]
    [InlineData(0xAF7C, 2, 127)]
    [InlineData(0xAF9A, 10, 107)]
    [InlineData(0xAF9D, 8, 97)]
    [InlineData(0xAFBE, 1, 2)]
    [InlineData(0xAF7D, 2, 0)]
    [InlineData(0xAF7C, 3, 0)]
    [InlineData(0xAFC1, 8, 1)]
    public void X1ReadyClockResumesAtTheCurrentScriptEntry(int pointer, byte ticks, int remaining)
    {
        var ram = new byte[8192];
        ram[0xD3] = 2;
        ram[0x1CFE] = 0x19;
        ram[0x1CFB] = ticks;
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1CFC), (ushort)pointer);
        Assert.Equal(remaining, BizHawkStart.RemainingReadyFrames(ram));
        ram[0xD3] = 4;
        Assert.Equal(0, BizHawkStart.RemainingReadyFrames(ram));
    }

    [Theory]
    [InlineData("xsharp", "", null)]
    [InlineData("BSNESv115+", "StartsFromSavestate False", null)]
    [InlineData("BSNESv115+", "StartsFromSaveRam True", null)]
    [InlineData("BSNESv115+", "", "XSharp.Movie.json")]
    [InlineData("BSNESv115+", "", "XSharp.State")]
    [InlineData("BSNESv115+", "", "XSharp.Console.json")]
    public void ExportRejectsConflictingStartupBeforeWritingAnything(string core, string fields, string? extra)
    {
        using var template = Foreign("|..|............|");
        using (var archive = new ZipArchive(template, ZipArchiveMode.Update, true))
        {
            archive.GetEntry("Header.txt")!.Delete();
            Write(archive, "Header.txt", $"Platform SNES\nCore {core}\n{fields}\n");
            if (extra != null) Write(archive, extra, "unexpected");
        }
        template.Position = 0;
        using var output = new MemoryStream();
        Assert.Throws<InvalidDataException>(() =>
            Bk2MovieFile.ExportForBizHawk(output, new DemoMovie([Keys.JUMP]), template));
        Assert.Equal(0, output.Length);
    }

    private static DemoMovie ReadForeignStartup(string? entry, string flag)
    {
        using var stream = Foreign("|..|............|");
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            archive.GetEntry("Core")!.Delete();
            archive.GetEntry("Header.txt")!.Delete();
            Write(archive, "Header.txt", $"Platform SNES\nCore BSNESv115+\n{flag}\n");
            if (entry != null) Write(archive, entry, "state");
        }
        stream.Position = 0;
        return Bk2MovieFile.Read(stream);
    }

    [Theory]
    [InlineData("Core.bin.zst", "StartsFromSavestate True", DemoStart.CoreState)]
    [InlineData("SaveRam.bin", "StartsFromSaveRam True", DemoStart.SaveRam)]
    [InlineData("Core", "", DemoStart.CoreState)]
    [InlineData("SaveRam", "", DemoStart.SaveRam)]
    [InlineData("Core.bin", "StartsFromSavestate true\nStartsFromSaveRam False", DemoStart.CoreState)]
    [InlineData("SaveRam.bin", "StartsFromSavestate False\nStartsFromSaveRam TRUE", DemoStart.SaveRam)]
    [InlineData(null, "StartsFromSavestate False\nStartsFromSaveRam false", DemoStart.PowerOn)]
    [InlineData(null, "", DemoStart.PowerOn)]
    public void ForeignStartupIsDistinctFromAnEngineSnapshot(string? entry, string flag, DemoStart start)
    {
        var movie = ReadForeignStartup(entry, flag);
        Assert.Equal(DemoSource.BizHawk, movie.Source);
        Assert.Equal(start, movie.Start);
        Assert.Equal(entry, movie.StartEntry);
        Assert.False(movie.HasInitialState);
    }

    [Theory]
    [InlineData("Core", "StartsFromSavestate False")]
    [InlineData("Core.bin.zst", "StartsFromSavestate false")]
    [InlineData("SaveRam.bin", "StartsFromSaveRam FALSE")]
    [InlineData("SaveRam.bin.zst", "StartsFromSaveRam False")]
    [InlineData("Core.bin", "StartsFromSaveRam True")]
    [InlineData("SaveRam", "StartsFromSavestate True")]
    [InlineData("Core", "StartsFromSavestate True\nStartsFromSaveRam True")]
    [InlineData(null, "StartsFromSavestate True")]
    [InlineData(null, "StartsFromSaveRam True")]
    [InlineData(null, "StartsFromSavestate not-a-boolean")]
    [InlineData(null, "StartsFromSaveRam not-a-boolean")]
    [InlineData("Core", "StartsFromSavestate 1")]
    [InlineData("SaveRam.bin", "StartsFromSaveRam 0")]
    [InlineData(null, "StartsFromSavestate ")]
    [InlineData(null, "StartsFromSaveRam ")]
    public void ForeignStartupRejectsInvalidOrContradictoryFlags(string? entry, string flag)
    {
        Assert.Throws<InvalidDataException>(() => ReadForeignStartup(entry, flag));
    }

    [Fact]
    public void MixedSnapshotsCannotBeTreatedAsEngineDemos()
    {
        using var stream = new MemoryStream();
        Bk2MovieFile.Write(stream, new DemoMovie([Keys.NONE], initialState: [1], engineBuild: Guid.NewGuid()));
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
            Write(archive, "Core.bin.zst", "conflict");
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
    }

    [Fact]
    public void NativeArmorUsesRewardOrderAndOnlyX3HasChipBits()
    {
        foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
        {
            Assert.Equal(ArmorParts.None, BizHawkStart.DecodeArmor(game, 0xF0, 0xFF).Parts);
            foreach (var (mask, slot) in new[] { (1, ArmorParts.Helmet), (2, ArmorParts.Arms),
                (4, ArmorParts.Body), (8, ArmorParts.Legs) })
            {
                var armor = BizHawkStart.DecodeArmor(game, (byte)mask, (byte)(mask << 4));
                Assert.Equal(slot, armor.Parts);
                Assert.Equal(game, armor.Get(slot)!.Game);
                Assert.Equal(game == OriginalGame.X3, armor.Get(slot)!.Enhanced);
                Assert.False(BizHawkStart.DecodeArmor(game, (byte)(0xF0 | mask), 0x0F).Get(slot)!.Enhanced);
            }
        }
    }

    // Scope automatic discovery to the source revisions covered by the
    // reference fixtures. Never catch an import error or filter by its result.
    private static string[] CorpusFiles(string folder, bool discover)
    {
        var files = Directory.GetFiles(folder, "*.bk2");
        if (!discover) return files;
        return files.Where(path =>
        {
            var headers = Bk2MovieFile.InspectHeaders(path);
            if (string.Equals(headers.GetValueOrDefault("Core"), "XSharp", StringComparison.OrdinalIgnoreCase))
                return false;
            string sha1 = headers.GetValueOrDefault("SHA1");
            if (sha1?.ToUpperInvariant() is
                "449A00631208FBCC8D58209E66D0D488674B7FB1" or "C65216760BA99178100A10D98457CF11496C2097" or
                "637079014421563283CDED6AEAA0604597B2E33C" or "B226F7EC59283B05C1E276E2F433893F45027CAC")
                return true;
            // A missing or malformed identity on an SNES recording must not
            // mask a broken fixture as a foreign game.
            return headers["Platform"] == "SNES" && (sha1?.Length != 40 || !sha1.All(Uri.IsHexDigit));
        }).ToArray();
    }

    [Theory]
    [InlineData("449A00631208FBCC8D58209E66D0D488674B7FB1")]
    [InlineData("c65216760ba99178100a10d98457cf11496c2097")]
    [InlineData("637079014421563283CDED6AEAA0604597B2E33C")]
    [InlineData("B226F7EC59283B05C1E276E2F433893F45027CAC")]
    public void SharedMovieDiscoveryKeepsRenamedSupportedInputsAndTheirFailures(string sha1)
    {
        using var folder = new TemporaryMovieFolder();
        var foreign = folder.Add("other", "SNES", new string('F', 40), core: "BSNESv115+", state: true);
        var nes = folder.Add("platform", "NES", new string('A', 40));
        var native = folder.Add("local", "SNES", sha1, core: "XSharp");
        Assert.Empty(CorpusFiles(folder.Path, true));

        var valid = folder.Add("renamed", "SNES", sha1);
        Assert.Equal(valid, Assert.Single(CorpusFiles(folder.Path, true)));
        Assert.Equal(DemoStart.PowerOn, Bk2MovieFile.Read(valid).Start);
        var broken = folder.Add("bad-input", "SNES", sha1, input: "|..|...........|");
        Assert.Contains(broken, CorpusFiles(folder.Path, true));
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(broken));
        var saved = folder.Add("bad-state", "SNES", sha1, state: true);
        Assert.Contains(saved, CorpusFiles(folder.Path, true));
        Assert.Null(Bk2MovieFile.Read(saved).BizHawk);
        Assert.Equal(new[] { foreign, nes, native, valid, broken, saved }.Order(), CorpusFiles(folder.Path, false).Order());
    }

    private sealed class TemporaryMovieFolder : IDisposable
    {
        private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("xsharp-bk2-");
        public string Path => root.FullName;

        public string Add(string name, string platform, string sha1, string core = "BSNESv115+",
            string input = "|..|............|", bool state = false)
        {
            var path = System.IO.Path.Combine(Path, name + ".bk2");
            using var archive = ZipFile.Open(path, ZipArchiveMode.Create);
            Write(archive, "Header.txt", $"MovieVersion BizHawk v2.0.0\nPlatform {platform}\nCore {core}\nSHA1 {sha1}\n");
            Write(archive, "Input Log.txt", "[Input]\n" + LogKey + "\n" + input + "\n[/Input]\n");
            if (state) Write(archive, "Core", "unsupported");
            return path;
        }

        public void Dispose() => root.Delete(true);
    }

    [Fact]
    public void LocalBizHawkCorpusWhenConfigured()
    {
        string folder = Environment.GetEnvironmentVariable("XSHARP_TEST_BIZHAWK_MOVIES");
        bool discover = string.IsNullOrEmpty(folder);
        if (discover)
        {
            folder = Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES");
            if (!Directory.Exists(folder)) return;
        }
        var paths = CorpusFiles(folder, discover);
        if (!discover) Assert.NotEmpty(paths);
        foreach (string path in paths)
        {
            var movie = Bk2MovieFile.Read(path);
            Assert.Equal(DemoSource.BizHawk, movie.Source);
            Assert.False(movie.HasInitialState);
            Assert.NotEqual(DemoStart.InputsOnly, movie.Start);
            if (movie.Start == DemoStart.CoreState)
            {
                Assert.True(movie.BizHawk != null, path);
                Assert.InRange(movie.BizHawk.HealthCapacity, 16, 32);
                if (Path.GetFileName(path) == "Penguin Stage (ending).bk2")
                    Assert.Equal(ArmorParts.Legs, movie.BizHawk.Armor.Parts);
                if (Path.GetFileName(path) == "Moth Stage (capsule).bk2")
                    Assert.Equal(ArmorParts.Legs | ArmorParts.Helmet | ArmorParts.Arms, movie.BizHawk.Armor.Parts);
                if (Path.GetFileName(path) == "Catfish Stage (heart tank).bk2")
                {
                    Assert.Equal(20, movie.BizHawk.HealthCapacity);
                    Assert.Equal(0xDA, movie.BizHawk.LowRam.Span[0x1FD1]);
                    Assert.Equal(0x2D, movie.BizHawk.LowRam.Span[0x1FD6]);
                    Assert.Equal(0, movie.BizHawk.LowRam.Span[0x1FD7]);
                    Assert.False(movie.BizHawk.Armor.Legs!.Enhanced);
                    Assert.False(movie.BizHawk.Armor.Arms!.Enhanced);
                }
                if (Path.GetFileName(path) == "Penguin Stage (entering the cave).bk2")
                {
                    using var reference = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
                        "Fixtures", "X1", "penguin-cave.bin.gz")), CompressionMode.Decompress);
                    byte[] expected = new byte[8192];
                    reference.ReadExactly(expected);
                    Assert.Equal(expected, movie.BizHawk.LowRam.ToArray());
                }
            }
        }
    }

    [Fact]
    public void EveryControllerCombinationRoundTripsWithNativeState()
    {
        var build = Guid.NewGuid();
        var movie = new DemoMovie(Enumerable.Range(0, 4096).Select(value => (Keys) value), initialState: [2, 4, 6], engineBuild: build, initialFrame: 1234);
        using var stream = new MemoryStream();
        Bk2MovieFile.Write(stream, movie);
        stream.Position = 0;
        var restored = Bk2MovieFile.Read(stream);
        Assert.Equal(DemoSource.XSharp, restored.Source);
        Assert.Equal(DemoStart.XSharpSnapshot, restored.Start);
        Assert.Equal(build, restored.EngineBuild);
        Assert.Equal(1234, restored.InitialFrame);
        Assert.Equal(new byte[] { 2, 4, 6 }, restored.InitialState.ToArray());
        Assert.Equal(4096, restored.FrameCount);
        for (int frame = 0; frame < movie.FrameCount; frame++)
            Assert.Equal(movie[frame], restored[frame]);
        Assert.True(stream.CanRead);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    [InlineData(512)]
    [InlineData(1024)]
    [InlineData(2048)]
    public void ReplayIgnoresDifferentLiveButtons(int button)
    {
        var session = new DemoSession();
        session.BeginPlayback(new DemoMovie([(Keys) button, Keys.NONE]));
        Assert.True(session.TryResolveInput((Keys) 4095, out var input));
        Assert.Equal((Keys) button, input);
        Assert.True(session.TryResolveInput((Keys) 4095, out input));
        Assert.Equal(Keys.NONE, input);
        Assert.Equal(DemoMode.Completed, session.Mode);
        Assert.False(session.TryResolveInput((Keys) 4095, out _));
        Assert.Equal(2, session.Position);
    }

    [Fact]
    public void RecordingOnlyAdvancesWhenSimulationRequestsInput()
    {
        var session = new DemoSession();
        session.BeginRecording([1], Guid.NewGuid(), 10);
        Assert.Equal(0, session.FrameCount);
        Assert.True(session.TryResolveInput(Keys.LEFT | Keys.JUMP, out var input));
        Assert.Equal(Keys.LEFT | Keys.JUMP, input);
        var movie = session.GetRecording();
        Assert.Equal(1, movie.FrameCount);
        Assert.Equal(DemoMode.Recording, session.Mode);
        Assert.Equal(10, movie.InitialFrame);
        session.TryResolveInput(Keys.RIGHT, out _);
        Assert.Equal(1, movie.FrameCount); // Earlier snapshots remain stable.
        Assert.Equal(2, session.GetRecording().FrameCount);
    }

    [Fact]
    public void StateAndInputAreCopiedBeforeRecording()
    {
        byte[] state = [3];
        Keys[] keys = [Keys.DASH];
        var movie = new DemoMovie(keys, initialState: state, engineBuild: Guid.NewGuid());
        state[0] = 9;
        keys[0] = Keys.JUMP;
        Assert.Equal(3, movie.InitialState.Span[0]);
        Assert.Equal(Keys.DASH, movie[0]);
    }

    [Fact]
    public void SessionsRequireExplicitStopBeforeSwitching()
    {
        var session = new DemoSession();
        session.BeginRecording([1], Guid.NewGuid(), 0);
        Assert.Throws<InvalidOperationException>(() => session.BeginPlayback(new DemoMovie([])));
        session.Stop();
        session.BeginPlayback(new DemoMovie([]));
        Assert.Equal(DemoMode.Completed, session.Mode);
        Assert.False(session.TryResolveInput(Keys.SHOT, out _));
        session.Stop();
        Assert.True(session.TryResolveInput(Keys.SHOT, out var keys));
        Assert.Equal(Keys.SHOT, keys);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void PlaybackRejectsInvalidOffsets(int offset)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DemoSession().BeginPlayback(new DemoMovie([Keys.NONE]), offset));
    }

    [Fact]
    public void ForeignLogKeyOrderDefinesTheButtonMapping()
    {
        using var stream = Foreign("|..|B.L|", "LogKey:#Reset|Power|#P1 B|P1 A|P1 Left|");
        var movie = Bk2MovieFile.Read(stream);
        Assert.False(movie.HasInitialState);
        Assert.Equal(Keys.JUMP | Keys.LEFT, movie[0]);
    }

    [Theory]
    [InlineData("|R.|............|")]
    [InlineData("|.P|............|")]
    [InlineData("|..|...........|")]
    [InlineData("|..|.............|")]
    [InlineData("..|............|")]
    public void UnsupportedOrMalformedInputIsRejected(string row)
    {
        using var stream = Foreign(row);
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
    }

    [Fact]
    public void ActiveSecondPlayerIsRejectedExplicitly()
    {
        using var stream = Foreign("|..|............|A|", LogKey + "#P2 A|");
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
    }

    [Fact]
    public void NonSnesMoviesAreRejected()
    {
        using var stream = Foreign("|..|............|", platform: "NES");
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
    }

    [Fact]
    public void DuplicateEntriesAndCorruptStatesAreRejected()
    {
        using var stream = new MemoryStream();
        Bk2MovieFile.Write(stream, new DemoMovie([Keys.NONE], initialState: [1], engineBuild: Guid.NewGuid()));
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            archive.GetEntry("XSharp.State")!.Delete();
            using var writer = new BinaryWriter(archive.CreateEntry("XSharp.State").Open());
            writer.Write((byte) 2);
        }
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
            Write(archive, "Header.txt", "Platform SNES");
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.Read(stream));
    }

    [Fact]
    public void BizHawkExportPreservesTemplateCoreStateAndSettings()
    {
        using var template = Foreign("|..|............|");
        using var output = new MemoryStream();
        var movie = new DemoMovie([Keys.JUMP | Keys.SHOT, Keys.RIGHT | Keys.DASH], new Dictionary<string, string> { ["SHA1"] = "ABC" }, [1], Guid.NewGuid());
        Bk2MovieFile.ExportForBizHawk(output, movie, template);
        output.Position = 0;
        var restored = Bk2MovieFile.Read(output);
        Assert.Equal("BSNESv115+", restored.Headers["Core"]);
        Assert.Equal(movie[0], restored[0]);
        Assert.Equal(movie[1], restored[1]);
        Assert.False(restored.HasInitialState);
        using var archive = new ZipArchive(output, ZipArchiveMode.Read, true);
        using var reader = new StreamReader(archive.GetEntry("Core")!.Open());
        Assert.Equal("original-core-state", reader.ReadToEnd());
        Assert.NotNull(archive.GetEntry("SyncSettings.json"));
        Assert.Null(archive.GetEntry("XSharp.State"));
    }

    [Fact]
    public void ExportRejectsDifferentRomOrInsufficientControllerSchema()
    {
        using var template = Foreign("|..|............|");
        using var output = new MemoryStream();
        var movie = new DemoMovie([Keys.JUMP], new Dictionary<string, string> { ["SHA1"] = "DIFFERENT" });
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.ExportForBizHawk(output, movie, template));
        using var sparse = Foreign("|..|.|", "LogKey:#Reset|Power|#P1 A|");
        using var output2 = new MemoryStream();
        Assert.Throws<InvalidDataException>(() => Bk2MovieFile.ExportForBizHawk(output2, new DemoMovie([Keys.JUMP]), sparse));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4096)]
    public void UnknownInputBitsAreRejected(int keys)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DemoMovie([(Keys) keys]));
    }
}
