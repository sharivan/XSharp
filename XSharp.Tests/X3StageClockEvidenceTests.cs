using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3StageClockEvidenceTests
{
    private static string Clock(string part) => Path.Combine(
        Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "", "Frost Shield", part + ".jsonl");
    private static string Movie => Path.Combine(
        Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES") ?? "", "Frost Shield", "recording.bk2");

    private sealed class EvidenceFactAttribute : FactAttribute
    {
        public EvidenceFactAttribute()
        {
            if (!File.Exists(Movie) || !File.Exists(Clock("continuous")) || !File.Exists(Clock("continuation")) ||
                !File.Exists(Clock("terminal")) || !File.Exists(Clock("visits")) || !File.Exists(Clock("pause")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_X3_CAPTURES, XSHARP_TEST_ROM_X3 and XSHARP_TEST_X3_CLOCK for the full CPU export.";
        }
    }

    // test_x3_frost_video.py derives these digests from OAM, VRAM and CGRAM.
    // Compare isolated submissions on a cleared viewport at SNES color depth.
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield")]
    public void QueuedHistoryShieldAndReleasedSparkMatchTheNativeObjectPixels(string title)
    {
        var movie = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!,
            title, "recording.bk2"));
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        var raster = new X2StageRaster(game);
        raster.Connect(pass);
        var calls = Mock.Get(game).Invocations;
        void Draw(Sprite sprite)
        {
            calls.Clear();
            sprite.Render(game);
            Assert.Single(calls, c => c.Method.Name == nameof(BaseEngine.RenderSprite));
        }
        byte[] ReadPlane()
        {
            var rgb = raster.Scanout();
            for (int i = 0; i < rgb.Length; i++) rgb[i] &= 0xF8;
            return SHA256.HashData(rgb);
        }
        game.Demo.StartPartialPlayback(movie);
        try
        {
            static string Expected(int row) => row switch
            {
                2760 => "020f3f0eb1746203ba43eaecb15697c796d0c3ccebc8d58f23cafe89410b9dd6",
                3137 => "ad113fdf2bc9adf739f7268cf7c48b913942727578f34a1c27dee5816dd34b50",
                3508 or 4573 => "e00b4f6c4f6bb3fa4ae5a2fabab1430f700a8fa3c099fdb8d93949da4bdb5dee",
                3819 => "4f27e5cf7cf143a5cd316219155ca589e087676d7373ac5af582b1ce7be7fdb4",
                5294 => "afb37f72ee4616088fc6b97071299c09622055eb6f56812563e6bd6b479f7463",
                _ => throw new InvalidDataException("Unreviewed submission.")
            };
            var draws = new int[3];
            using var history = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var queues = new Dictionary<Sprite, BaseEngine.MovieDraw>();
            for (int row = 1; row <= 5294; row++)
            {
                game.AdvanceMovieLogic();
                if (row is not (>= 1128 and <= 1177 or 2760 or 3137 or 3138 or 3508 or 3819 or 4573 or 5294))
                    continue;
                raster.StartActorPlane();
                if (row <= 1177)
                {
                    foreach (var actor in X3ActorSubmissions.FrontToBack(game, queues).Reverse())
                    {
                        if (actor.Sprite is not X3ArmOrbTrail trail) continue;
                        Assert.InRange(row, 1129, 1176);
                        Draw(trail);
                        draws[trail.CurrentAnimation.CurrentFrame]++;
                    }
                    if (row is >= 1129 and <= 1176)
                        history.AppendData(ReadPlane());
                }
                else if (row == 3137)
                {
                    var spark = Assert.Single(game.Entities.OfType<CrablasterShot>(),
                        s => s.SlotAddress == 0x1418 && s.Alive && s.MarkedToRemove);
                    Assert.True(spark.Visible);
                    var pool = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x1318);
                    Assert.False(pool.Pool.TryGetOwnedSlot(spark.Index, out _));
                    Draw(spark);
                    Draw(spark);
                    Assert.Equal(Expected(row), Convert.ToHexStringLower(ReadPlane()));
                }
                else if (row == 3138)
                    Assert.DoesNotContain(game.Entities.OfType<CrablasterShot>(), s => s.SlotAddress == 0x1418);
                else
                {
                    var shield = Assert.Single(X3ActorSubmissions.FrontToBack(game, queues), a => a.Slot == 0x10D8);
                    Draw(shield.Sprite);
                    Assert.Equal(Expected(row), Convert.ToHexStringLower(ReadPlane()));
                }
            }
            Assert.Equal(new[] { 92, 90, 94 }, draws);
            Assert.Equal("f870360dd8711fc80d338ebd84441ad2ff5f9b560541916019ac414074893338",
                Convert.ToHexStringLower(history.GetHashAndReset()));
        }
        finally { game.Demo.StopPlayback(); }
    }

    [EvidenceFact]
    public void ProjectedSweepsRespectTheIndependentCpuAndDeviceBudgets()
    {
        var measured = new Dictionary<int, X3StageTaskClock.Work>();
        var movie = Bk2MovieFile.Read(Movie);
        var queues = new Dictionary<Sprite, BaseEngine.MovieDraw>();
        var drawn = new ushort[movie.FrameCount + 1][];
        var readers = new (ushort Slot, byte Selector)[movie.FrameCount + 1][];
        var commands = new CommandDashControl.State[movie.FrameCount + 1];
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, game.Demo.CapturedHolds);
            var clock = Assert.IsType<X3StageTaskClock>(game.Demo.X3Clock);
            clock.TraceSprites = true;
            Assert.Null(clock.Finish());
            for (int row = 1; row <= movie.FrameCount; row++)
            {
                game.AdvanceMovieLogic();
                drawn[row] = X3ActorSubmissions.FrontToBack(game, queues)
                    .Where(actor => !actor.Sprite.MarkedToRemove && !actor.Sprite.InvisibleOnNextFrame)
                    .Select(actor => actor.Slot).ToArray();
                readers[row] = ReadTrails(game).ToArray();
                if (game.Player is { } player) commands[row] = player.CommandDashSnapshot.Parser;
                if (game.Demo.X3TaskWork is { } work) measured.Add(row - 1, work);
            }
            Assert.Equal(DemoMode.Completed, game.Demo.Mode);
            if (clock.Finish() is { } terminal) measured.Add(movie.FrameCount, terminal);
            Assert.Null(clock.Finish());
            Assert.Equal(movie.FrameCount, game.Demo.Position);
        }
        finally { game.Demo.StopPlayback(); }

        // Open the reference work and source only after recording the
        // entire unassisted pass. A blocked interrupt at $22E0 skips
        // transfers. The next normal interrupt consumes the same list.
        Assert.Equal(5515, movie.FrameCount);
        var discarded = new HashSet<int>();
        foreach (var line in File.ReadLines(Clock("visits")))
        {
            using var visit = JsonDocument.Parse(line);
            var row = visit.RootElement;
            if (row.GetProperty("Held").GetBoolean())
                Assert.True(discarded.Add(row.GetProperty("Sample").GetInt32()));
        }
        Assert.Equal(21, discarded.Count);

        // The final pause handler uploads only OAM, no pose descriptors.
        using var pause = JsonDocument.Parse(File.ReadLines(Clock("pause")).Last());
        Assert.Equal(13, pause.RootElement.GetProperty("Sample").GetInt32());
        var oam = Assert.Single(pause.RootElement.GetProperty("Transfers").EnumerateArray());
        Assert.Equal(544, oam.GetProperty("Bytes").GetInt32());
        var repeated = new List<int>();
        var retired = new List<int>();
        int trailCount = 0;
        int next = 13, previousBytes = 0, visits = 0, totalRecords = 0;
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var line in File.ReadLines(Clock("continuous")).Concat(File.ReadLines(Clock("continuation")))
            .Concat(File.ReadLines(Clock("terminal"))))
        {
            using var record = JsonDocument.Parse(line);
            var row = record.RootElement;
            int task = row.GetProperty("Sample").GetInt32();
            Assert.Equal(next, task);
            bool hold = discarded.Remove(task);
            if (hold)
            {
                Assert.Equal(drawn[task], drawn[task + 1]);
                Assert.Equal(readers[task], readers[task + 1]);
            }
            next += hold ? 2 : 1;
            // The parser is live on the current player visit. Work
            // becomes visible on the next post, including a held one.
            var ram = row.GetProperty("Memory").GetBytesFromBase64();
            int mask = ram[0xA2C] == 2 ? ram[0xA2B] : 0;
            Keys direction = ((mask & 1) != 0 ? Keys.RIGHT : Keys.NONE) |
                ((mask & 2) != 0 ? Keys.LEFT : Keys.NONE) | ((mask & 8) != 0 ? Keys.UP : Keys.NONE);
            var expected = new CommandDashControl.State(direction, ram[0xA29]);
            Assert.True(expected == commands[task], $"Command at {task} expected {expected}, got {commands[task]}.");
            ++visits;
            Assert.True(measured.Remove(task, out var work), $"No projection for task {task}.");
            Assert.True(work.PoseBytes == previousBytes,
                $"Task {task}, projected DMA {work.PoseBytes} bytes, expected {previousBytes}.");
            previousBytes = 0;
            for (int offset = 0; offset < ram[0xA4]; offset += 8)
                previousBytes += Word(ram, 0x503 + offset);
            int reference = row.GetProperty("Front").GetInt32();
            Assert.True(work.Front == reference, $"Task {task}, CPU {work.Front}, expected {reference}.");
            CheckLiveQueue(task, ram, drawn[task], readers[task], repeated, retired);
            trailCount += readers[task].Length;
            var records = Records(ram).ToArray();
            Assert.Equal(records.Length, work.Records);
            // The packer traverses priority lists, not the original sweep
            // order. Keep duplicate records, including both shield visits.
            var expectedSprites = TimingInputs(records);
            var actualSprites = TimingInputs(work.Sprites);
            Assert.True(expectedSprites.SequenceEqual(actualSprites),
                $"Task {task}, projected sprite inputs differ from the CX4 list.");
            totalRecords += records.Length;
            var device = Cx4SpriteWork.Measure(source, Word(ram, 0x1E60), 16, records);
            Assert.True(work.Device == device.DeviceCycles,
                $"Task {task}, CX4 {work.Device}, expected {device.DeviceCycles}.");
        }
        Assert.Equal(new[] { 2760, 3508, 3819, 4573, 5294 }, repeated);
        Assert.Equal(new[] { 3137 }, retired);
        Assert.Equal(276, trailCount);
        Assert.Empty(measured);
        Assert.Empty(discarded);
        Assert.Equal(movie.FrameCount + 1, next);
        Assert.Equal(5482, visits);
        Assert.Equal(45173, totalRecords);
    }

    // Live sprite identities differ from CX4 records. A single sprite
    // may be submitted twice, or be released after it was submitted.
    // Check both occurrences in TimingInputs, and the owner here.
    private static void CheckLiveQueue(int task, byte[] ram, ushort[] drawn, (ushort Slot, byte Selector)[] readers,
        List<int> repeated, List<int> retired)
    {
        var sprites = new List<ushort>();
        var trails = new List<(ushort, byte)>();
        foreach (ushort slot in X3FrostSubmissionOrderTests.Submissions(ram))
        {
            if (slot >= 0x1818 && ram[slot + 10] == 0x32)
            {
                // History readers share the live sprite queue and keep their own selector.
                sprites.Add(slot);
                trails.Add((slot, ram[slot + 18]));
            }
            else if (slot != 0x9D8 && ram[slot] == 0)
            {
                // Crablaster spark intercepted by the late shield scan.
                Assert.Equal((0x1418, 9, 0x20, 11), ((int)slot, (int)ram[slot + 10],
                    (int)ram[slot + 22], ram[slot + 23] & 127));
                retired.Add(task);
            }
            else if (sprites.Count != 0 && sprites[^1] == slot)
            {
                // $BB21 and $BBDB both submitted the same charged parent.
                Assert.Equal((0x10D8, 0x16, 0x10, 41), ((int)slot, (int)ram[slot + 10],
                    (int)ram[slot + 22], ram[slot + 23] & 127));
                repeated.Add(task);
            }
            else sprites.Add(slot);
        }
        Assert.Equal(trails, readers.OrderBy(r => r.Selector).ThenBy(r => r.Slot));
        Assert.True(sprites.SequenceEqual(drawn), $"Task {task}, live sprite queue differs from the native owners.");
    }

    private static IEnumerable<(ushort Slot, byte Selector)> ReadTrails(BaseEngine game)
    {
        foreach (var pool in game.Entities.OfType<SnesObjectPoolController>().Where(p => p.StartAddress == 0x1818))
        for (ushort slot = 0x1818; slot < 0x1D18; slot += 32)
            if (pool.Pool.TryGetOwner(slot, out int index) &&
                game.Entities[index] is X3ArmOrbTrail { Submitted: true } trail)
                yield return (slot, trail.Selector);
    }

    private static IEnumerable<Cx4SpriteRecord> TimingInputs(IEnumerable<Cx4SpriteRecord> records) =>
        records.Select(r => r with { Frame = (byte)(r.Frame & 127), Flags = (byte)(r.Flags & 192) })
            .OrderBy(r => (r.Group, r.Frame, r.Flags, r.Y));

    private static ushort Word(byte[] ram, int at) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(at));

    private static IEnumerable<Cx4SpriteRecord> Records(byte[] ram)
    {
        Cx4SpriteRecord Read(int page) =>
            new(ram[page + 22], ram[page + 23], ram[page + 17], Word(ram, page + 8));
        for (int group = 0; group < 6; group++)
        {
            if (group == 3)
            {
                foreach (int slot in new[] { 0xB08, 0xB28, 0xAE8 })
                    if (ram[slot] != 0 && ram[slot + 14] != 0) yield return Read(slot);
                if (ram[0x9E6] != 0) yield return Read(0x9D8);
            }
            for (int index = 0; index < ram[0xE8 + group]; index++)
                yield return Read(Word(ram, 0x700 + 64 * group + 2 * index));
        }
    }
}
