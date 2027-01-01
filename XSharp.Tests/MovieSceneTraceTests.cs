using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MovieSceneTraceTests : IDisposable
{
    public sealed class Logic : Entity, ILogicClockSource
    {
        public byte LogicCounter => 177;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    public sealed class Pulse : Entity, ICameraShakeSource
    {
        public Vector Offset { get; set; }
        public Vector CameraShakeOffset => Offset;
        public bool ShakeBackground => false;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    public sealed class Hidden : Sprite
    {
        public byte? Selector { get; set; }
        protected override byte? OriginalObjectQueue => Selector;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    private sealed class TestSheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }

    private readonly Mock<BaseEngine> host = new();
    private BaseEngine Engine => host.Object;
    private readonly Player player;
    private readonly DemoMovie movie = new([Keys.RIGHT, Keys.NONE, Keys.JUMP | Keys.SHOT]);
    private readonly MemoryStream output = new();
    private readonly string movieHash = new('a', 64);

    public MovieSceneTraceTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, Engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(Engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(Engine, new RNG(123));
        SetField("partition", new Partition<Entity>(new Box(0, 0, 768, 768), 3, 3));
        SetField("spriteSheetsByName", new Dictionary<string, int>());
        SetField("spawnedEntities", new EntitySet<Entity>());
        SetField("aliveEntities", new EntitySet<Entity>());
        SetField("precacheActions", new[] { typeof(Camera), typeof(Player), typeof(Logic), typeof(Hidden), typeof(Pulse) }
            .ToDictionary(t => t.AssemblyQualifiedName!, t => new PrecacheAction(t) { Called = true }));

        Camera camera = Engine.Entities.Create<Camera>(new
        {
            Width = (FixedSingle)256, Height = (FixedSingle)224, CheckTouchingEntities = false
        });
        SetField("camera", Engine.Entities.GetReferenceTo(camera));
        ((Entity)camera).Origin = (138, 148);
        Engine.CameraConstraintsBox = new Box(1, 2, 500, 320);
        player = Engine.Entities.Create<Player>(new { CheckTouchingEntities = false });
        SetField("player", Engine.Entities.GetReferenceTo(player));
        player.Alive = true;
        player.Origin = new Vector(FixedSingle.FromSubpixels(514), FixedSingle.FromSubpixels(1027));
        player.Velocity = new Vector(FixedSingle.FromSubpixels(-3), FixedSingle.FromSubpixels(5));
        player.Health = 16;
        player.SpriteSheet = new TestSheet();
        player.SpriteSheet.AddFrameSquence("Diagnostic").AddFrame(0, 0, 8, 8, count: 4);
        player.CurrentAnimation = player.Animations.Create("Diagnostic", Vector.NULL_VECTOR, 1, 1);
    }

    private void SetField(string name, object value) =>
        typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(Engine, value);

    // Model accepted NMI inputs without advancing the gameplay clock. Use the
    // real controller cursor, end-of-update notification and serialization.
    private bool HoldTask(Keys? replacement = null)
    {
        Assert.True(Engine.Demo.TryResolveInput(Keys.DOWN, out var input));
        SetField("lastDemoInput", replacement ?? input);
        SetField("demoFramePending", true);
        return false;
    }

    private int Write() => MovieSceneTrace.WriteFrames(Engine, movie, movieHash, output);

    private JsonElement[] Rows() => Encoding.UTF8.GetString(output.ToArray())
        .Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(s => JsonSerializer.Deserialize<JsonElement>(s)).ToArray();

    [Theory]
    [InlineData(OriginalGame.X1, 0xBA8)]
    [InlineData(OriginalGame.X2, 0x9D8)]
    [InlineData(OriginalGame.X3, 0x9D8)]
    public void DesktopComparisonSeparatesPriorityFromOrderAndChecksTheInitialSample(OriginalGame game, int x)
    {
        Hidden sprite = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        sprite.Alive = sprite.Visible = player.Visible = true;
        SetField("sprites", new List<Sprite>[] { [sprite, player], [] });
        sprite.priority = 0;
        player.priority = 1;
        var memory = new byte[8192];
        memory[x + 1] = 2;
        memory[x + 17] = 0x76;
        int address = game == OriginalGame.X1 ? 0xE68 : 0xD18;
        var slot = memory.AsSpan(address, 64);
        slot[0] = 1;
        slot[1] = 6;
        slot[14] = 0x81;
        slot[17] = 0x29;

        var audit = new MovieLayerAudit();
        audit.ObserveFrame(0, game, memory, Engine);
        audit.ObserveMatched(address, slot, sprite);
        player.Layer = 1;
        slot[17] = 0x39;
        audit.ObserveFrame(1, game, memory, Engine);
        audit.ObserveMatched(address, slot, sprite);
        slot[14] = 0;
        audit.ObserveFrame(2, game, [], Engine);
        audit.ObserveMatched(address, slot, sprite);

        Assert.Equal(new MovieLayerAudit.Difference(0, x, 3, 2), audit.Player.FirstDifference);
        Assert.Equal(new MovieLayerAudit.Difference(1, address, 3, 2), audit.MatchedObjects.FirstDifference);
        foreach (var counts in new[] { audit.Player, audit.MatchedObjects })
            Assert.Equal((1, 1, 1, 2), (counts.Equal, counts.Different, counts.Unavailable, counts.FirstUnavailable!.Value));
        Assert.Throws<ArgumentOutOfRangeException>(() => audit.ObserveFrame(4, game, memory, Engine));
        Assert.Throws<ArgumentException>(() => audit.ObserveFrame(3, game, new byte[8191], Engine));
    }

    [Theory]
    [InlineData(OriginalGame.X1, 0xE68, 0xE7, 0x920)]
    [InlineData(OriginalGame.X2, 0xD18, 0xE8, 0x700)]
    [InlineData(OriginalGame.X3, 0xD18, 0xE8, 0x700)]
    public void SameLayerQueueOrderUsesSubmittedPairsAndRejectsStaleTailWords(
        OriginalGame game, int address, int counts, int firstQueue)
    {
        Hidden first = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        Hidden second = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        first.Alive = first.Visible = second.Alive = second.Visible = true;
        SetField("sprites", new List<Sprite>[] { [second, first], [] });
        var memory = new byte[8192];
        var audit = new MovieLayerAudit();
        foreach (int a in new[] { address, address + 64 })
        {
            memory[a] = 1;
            memory[a + 1] = 2;
            memory[a + 14] = 0x81;
            memory[a + 17] = 0x29;
            memory[a + 18] = 8;
        }
        // The native list is front-to-back and the engine paints back-to-front.
        int start = firstQueue + 5 * 64;
        memory[start] = (byte)address;
        memory[start + 1] = (byte)(address >> 8);
        memory[start + 2] = (byte)(address + 64);
        memory[start + 3] = (byte)((address + 64) >> 8);
        void Read(int frame)
        {
            audit.ObserveFrame(frame, game, memory, Engine);
            audit.ObserveMatched(address + 64, memory.AsSpan(address + 64, 64), second);
            audit.ObserveMatched(address, memory.AsSpan(address, 64), first);
        }
        memory[counts + 5] = 2;
        Read(0);
        SetField("sprites", new List<Sprite>[] { [first, second], [] });
        Read(1);
        memory[counts + 5] = 0;
        Read(2); // The two pointer words survive the counter clear.
        memory[address + 64 + 18] = 6;
        Read(3); // The groups themselves establish this order.
        memory[address + 64 + 17] = 0x39;
        Read(4); // Distinct native planes contribute no same-plane pair.
        memory[address + 64 + 17] = 0x29;
        memory[address + 64 + 14] = 0;
        Read(5); // Neither a hidden part nor a previous frame supplies a pair.
        if (game == OriginalGame.X3)
        {
            memory[address + 64 + 14] = 0x81;
            memory[address + 64 + 18] = 12;
            Read(6); // Treads keep $81 but skip the packer.
        }
        var order = audit.SameLayerOrder;
        Assert.Equal((2, 1, 1), (order.Equal, order.Different, order.Unavailable));
        Assert.Equal(1, order.FirstDifference.Frame);
        Assert.Equal(2, order.FirstUnavailable);
        Assert.Equal(address, order.FirstDifference.Address);
        Assert.Equal(address + 64, audit.FirstOrderPeerAddress);
    }

    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void DrawSelectorIsReadFromTheLiveX2SpriteIndependentlyOfItsLayer(OriginalGame game)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)game);
        SetField("mmx", runtime.Object);
        Hidden image = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        image.Alive = image.Visible = player.Visible = true;
        image.Selector = 0;
        SetField("sprites", new List<Sprite>[] { [image, player], [] });
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            image.Selector = Engine.Demo.Position == 2 ? null : (byte)6;
            image.Visible = Engine.Demo.Position != 3;
            return result;
        });
        Assert.Equal(4, Write());
        var rows = Rows();
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            Assert.False(row.GetProperty("player").GetProperty("draw").TryGetProperty("x2Queue", out _));
            var draw = row.GetProperty("entities").GetProperty($"entity:{image.Index}:1").GetProperty("draw");
            Assert.Equal(0, draw.GetProperty("order").GetInt32());
            Assert.Equal(0, draw.GetProperty("layer").GetInt32());
            Assert.Equal(game == OriginalGame.X2 && i != 3, draw.TryGetProperty("x2Queue", out var queue));
            if (game != OriginalGame.X2 || i == 3) continue;
            if (i == 2) Assert.Equal(JsonValueKind.Null, queue.ValueKind);
            else Assert.Equal(i == 0 ? 0 : 6, queue.GetInt32());
        }
    }

    [Fact]
    public void RenderQueueIsObservedAtImportAndEveryInputIndependentlyOfAnimationLayers()
    {
        Hidden hidden = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        hidden.Alive = true;
        hidden.Visible = false;
        Hidden dormant = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        Logic logic = Engine.Entities.Create<Logic>(new { CheckTouchingEntities = false });
        SetField("sprites", new List<Sprite>[] { [hidden, player], [] });
        player.priority = 1;
        hidden.priority = 0;
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            if (Engine.Demo.Position == 1) player.Layer = 1;
            if (Engine.Demo.Position == 2) hidden.Layer = 1;
            if (Engine.Demo.Position == 3) hidden.Priority = 0;
            return result;
        });
        Assert.Equal(4, Write());
        var rows = Rows();
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            var x = row.GetProperty("player").GetProperty("draw");
            Assert.Equal("actors", x.GetProperty("group").GetString());
            Assert.Equal(i == 0 ? 0 : 1, x.GetProperty("layer").GetInt32());
            Assert.Equal(i is 0 or 3 ? 1 : 0, x.GetProperty("order").GetInt32());
            var actors = row.GetProperty("entities");
            var draw = actors.GetProperty($"entity:{hidden.Index}:1").GetProperty("draw");
            Assert.Equal(i < 2 ? 0 : 1, draw.GetProperty("layer").GetInt32());
            Assert.Equal(i == 2 ? 1 : 0, draw.GetProperty("order").GetInt32());
            Assert.Equal(JsonValueKind.Null, actors.GetProperty($"entity:{logic.Index}:1").GetProperty("draw").ValueKind);
            Assert.Equal(JsonValueKind.Null, actors.GetProperty($"entity:{dormant.Index}:1").GetProperty("draw").ValueKind);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExportIncludesInitialStateAndEachConsumedInputEvenOnRepeatedGameplayTicks(bool transfers)
    {
        Engine.UseX1TransferTiming = transfers;
        Logic control = Engine.Entities.Create<Logic>(new { CheckTouchingEntities = false });
        control.Spawn();
        Hidden hidden = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
        hidden.Visible = false;
        hidden.Alive = true;
        hidden.CameraEventSlotAddress = 0x1200;
        int index = hidden.Index;
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            int frame = Engine.Demo.Position;
            player.CurrentAnimation.CurrentFrame = frame;
            if (frame == 2)
            {
                Engine.Entities.Remove(hidden);
                Hidden replacement = Engine.Entities.Create<Hidden>(new { CheckTouchingEntities = false });
                Assert.Equal(index, replacement.Index);
            }
            return result;
        });

        Assert.Equal(4, Write());
        Assert.Equal(DemoMode.Completed, Engine.Demo.Mode);
        Assert.True(output.CanWrite);
        var rows = Rows();
        Assert.Equal(4, rows.Length);
        for (int frame = 0; frame < rows.Length; frame++)
        {
            var row = rows[frame];
            Assert.Equal(frame, row.GetProperty("frame").GetInt32());
            Assert.False(row.GetProperty("complete").GetBoolean());
            Assert.False(row.GetProperty("assisted").GetBoolean());
            Assert.NotEmpty(row.GetProperty("unmapped").EnumerateArray());
            Assert.Equal(movieHash, row.GetProperty("movieSha256").GetString());
            Assert.Equal(movie.FrameCount, row.GetProperty("inputs").GetInt32());
            if (frame == 0)
                Assert.Equal(JsonValueKind.Null, row.GetProperty("input").ValueKind);
            else
                Assert.Equal((int)movie[frame - 1], row.GetProperty("input").GetInt32());
            var x = row.GetProperty("player");
            Assert.Equal(514 * 256, x.GetProperty("position")[0].GetInt32());
            Assert.Equal(1027 * 256, x.GetProperty("position")[1].GetInt32());
            Assert.Equal(-3 * 256, x.GetProperty("velocity")[0].GetInt32());
            Assert.Equal(-3 * 256, x.GetProperty("state").GetProperty("player").GetProperty("controllerVelocity")[0].GetInt32());
            Assert.Equal(5 * 256, x.GetProperty("velocity")[1].GetInt32());
            Assert.Equal("Diagnostic", x.GetProperty("animation").GetProperty("sequence").GetString());
            Assert.Equal(frame, x.GetProperty("animation").GetProperty("frame").GetInt32());
            Assert.Equal(4 - frame, x.GetProperty("animation").GetProperty("timer").GetInt32());
            var actors = row.GetProperty("entities");
            Assert.Equal(2, actors.EnumerateObject().Count());
            Assert.True(actors.GetProperty($"entity:{control.Index}:1").GetProperty("state").GetProperty("spawning").GetBoolean());
            var sprite = actors.GetProperty($"entity:{index}:{(frame < 2 ? 1 : 2)}");
            if (frame < 2)
            {
                Assert.False(sprite.GetProperty("visible").GetBoolean());
                Assert.Equal(0x1200, sprite.GetProperty("slot").GetInt32());
            }
            var view = row.GetProperty("camera");
            Assert.Equal(10 << 16, view.GetProperty("position")[0].GetInt32());
            Assert.Equal(20 << 16, view.GetProperty("position")[1].GetInt32());
            Assert.Equal(10 << 16, view.GetProperty("foreground")[0].GetInt32());
            Assert.Equal(20 << 16, view.GetProperty("foreground")[1].GetInt32());
            Assert.Equal(501 << 16, view.GetProperty("bounds")[2].GetInt32());
            var other = row.GetProperty("other");
            Assert.Equal(123, other.GetProperty("rng").GetInt32());
            Assert.Equal(transfers, other.GetProperty("level").GetProperty("x1TransferTiming").GetBoolean());
            Assert.False(other.GetProperty("timing").GetProperty("x1MainTaskPending").GetBoolean());
            Assert.Equal(0, other.GetProperty("timing").GetProperty("engineFrame").GetInt64());
        }
        host.Protected().Verify<bool>("OnFrame", Times.Exactly(movie.FrameCount));
    }

    [Fact]
    public void HeadlessForegroundTracksLivePulsesWithoutChangingTheRenderOrEffectCache()
    {
        Pulse source = Engine.Entities.Create<Pulse>(new { CheckTouchingEntities = false });
        source.Alive = true;
        SetField("aliveEntities", new EntitySet<Entity> { source });
        // Deliberately leave a stale render sample. No graphics or post-camera
        // effect pass runs between these end-of-input observations.
        SetField("entityCameraShakeOffset", new Vector(5, 7));
        SetField("effectScrollPending", true);
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            source.Offset = Engine.Demo.Position == 2 ? new Vector(2, 0) : Vector.NULL_VECTOR;
            return result;
        });
        Assert.Equal(4, Write());
        var views = Rows().Select(row => row.GetProperty("camera")).ToArray();
        Assert.All(views, view => Assert.Equal(10 << 16, view.GetProperty("position")[0].GetInt32()));
        Assert.Equal(new[] { 10 << 16, 10 << 16, 12 << 16, 10 << 16 },
            views.Select(view => view.GetProperty("foreground")[0].GetInt32()));
        Assert.All(views, view => Assert.Equal(20 << 16, view.GetProperty("foreground")[1].GetInt32()));
        Assert.Equal(new Vector(5, 7), Engine.WorldShakeOffset);
        Assert.Equal(Engine.Camera.LeftTop, Engine.EffectCameraLeftTop);
    }

    [Theory]
    [InlineData("offset")]
    [InlineData("stalled")]
    [InlineData("wrong-input")]
    [InlineData("double-input")]
    [InlineData("lost-notification")]
    public void TraceRejectsAChangedOrIncompleteInputTimeline(string failure)
    {
        Engine.Demo.StartInputPlayback(movie, failure == "offset" ? 1 : 0);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            if (failure == "stalled") return false;
            if (failure == "double-input") HoldTask();
            HoldTask(failure == "wrong-input" ? Keys.UP : null);
            if (failure == "lost-notification") SetField("demoFramePending", false);
            return false;
        });
        Assert.Throws<InvalidDataException>(() => Write());
        Assert.Equal(failure == "offset" ? 0 : 1, Rows().Length);
        Engine.Demo.StopPlayback();
        // A failed export must detach its observer from the shared engine.
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() => HoldTask());
        output.SetLength(0);
        Assert.Equal(movie.FrameCount + 1, Write());
        Assert.Equal(movie.FrameCount + 1, Rows().Length);
    }

    [Theory]
    [InlineData(OriginalGame.X1, 7, 0x1F81, 1, 1)]
    [InlineData(OriginalGame.X1, 8, 0x1F81, 2, 2)]
    [InlineData(OriginalGame.X1, 0, 0x1F81, 2, 2)]
    [InlineData(OriginalGame.X2, 4, 0x1FB4, 1, 1)]
    [InlineData(OriginalGame.X3, 5, 0x1FB5, 2, 2)]
    public void StartupPreservesTheSavedCheckpointIndex(
        OriginalGame game, int stage, int address, int checkpoint, int expected)
    {
        byte[] ram = new byte[8192];
        ram[game == OriginalGame.X1 ? 0xBA9 : 0x9D9] = 2;
        ram[address] = (byte)checkpoint;
        var recorded = DemoMovieTests.SavedMovie((byte)stage, "|..|............|", ram, cx4Game: game);
        var start = MovieSceneTrace.RequireStartup(recorded);
        Assert.Same(recorded.BizHawk, start);
        Assert.Equal(expected, MovieSceneTrace.StartupCheckpoint(start));
        Assert.Equal(checkpoint, start.LowRam.Span[address]);
    }

    [Theory]
    [InlineData(null, "", DemoStart.PowerOn, "power-on")]
    [InlineData(null, "StartsFromSavestate False\nStartsFromSaveRam False", DemoStart.PowerOn, "power-on")]
    [InlineData("SaveRam.bin", "StartsFromSaveRam True", DemoStart.SaveRam, "save RAM")]
    [InlineData("Core", "", DemoStart.CoreState, "decode")]
    public void UnsupportedStartsFailBeforeHostTicksOrInputConsumption(
        string? entry, string flags, DemoStart expected, string diagnostic)
    {
        string path = Path.GetTempFileName();
        try
        {
            using (var stream = File.Create(path))
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
            {
                void Add(string name, string text)
                {
                    using var writer = new StreamWriter(archive.CreateEntry(name).Open());
                    writer.Write(text);
                }

                Add("Header.txt", $"Platform SNES\nCore BSNESv115+\n{flags}\n");
                Add("Input Log.txt", "[Input]\n|..|............|\n|..|.....S......|\n[/Input]\n");
                if (entry != null)
                    Add(entry, "unsupported");
            }

            var recorded = Bk2MovieFile.Read(path);
            Assert.Equal(expected, recorded.Start);
            Assert.Equal(2, recorded.FrameCount);
            var error = Assert.Throws<InvalidDataException>(() => MovieSceneTrace.Replay(Engine, path, output, 1));
            Assert.Contains(diagnostic, error.Message);
            Assert.Equal(0, output.Length);
            Assert.Equal(DemoMode.Idle, Engine.Demo.Mode);
            host.Protected().Verify<bool>("OnFrame", Times.Never());
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void AStalledCheckpointReportsStartupStateWithoutConsumingAnyInput()
    {
        player.Alive = false;
        host.Protected().Setup<bool>("OnFrame").Returns(false);
        var error = Assert.Throws<InvalidDataException>(() => MovieSceneTrace.WaitForStand(Engine, 11));
        Assert.Contains("11 startup ticks", error.Message);
        Assert.Contains("tick=0 ", error.Message);
        Assert.Contains("tick=11 ", error.Message);
        Assert.Contains("alive=False", error.Message);
        Assert.Contains("camera=", error.Message);
        Assert.Equal(DemoMode.Idle, Engine.Demo.Mode);
        Assert.Equal(0, Engine.Demo.Position);
        host.Protected().Verify<bool>("OnFrame", Times.Exactly(11));
    }

    [Fact]
    public void InputOnlyArchiveCannotBeReportedAsAnImportedMovie()
    {
        string path = Path.GetTempFileName();
        try
        {
            using (var file = File.Create(path))
                Bk2MovieFile.Write(file, movie);
            var error = Assert.Throws<InvalidDataException>(() => MovieSceneTrace.Replay(Engine, path, output));
            Assert.Contains("inputs only", error.Message);
            Assert.Equal(0, output.Length);
            Assert.Equal(DemoMode.Idle, Engine.Demo.Mode);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void GlobalsObserveLiveCountersAndInventoryWithoutInitializingAMenu()
    {
        var manager = new LevelTestGameManager(new LevelDefinition("diagnostic", () => Stream.Null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(Engine, manager);
        var session = manager.Context;
        Assert.Equal(OriginalGame.X1, Engine.CurrentGame);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        using var package = LevelPackageTests.Archive(fixture);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(Engine, LevelPackage.Read(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(Engine, new LevelResourceState(6, 1, 2));
        Engine.HealthCapacity = 21;
        Engine.SceneBrightness = 13;
        Engine.LimitFrameBrightness(7);
        session.ArmorEquipment = new() { Arms = new(OriginalGame.X1) };
        session.Lives = 3;
        session.HeartTanks.Add("collector");
        session.SubTanks.UnionWith(["empty", "full"]);
        session.SubTankOrder.AddRange(["empty", "full"]);
        session.SubTankEnergy.Add("full", 14);
        Engine.RegisterSpecialWeapon(new("shotgun_ice", "Ice", 28, 1) { SourceGame = OriginalGame.X1 }, _ => false);
        session.WeaponEnergy.Add("shotgun_ice", 1);
        session.SelectedWeaponId = "shotgun_ice";
        player.AlignX1LogicClock(250);
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            if (Engine.Demo.Position == 2)
            {
                session.Lives--;
                session.SelectedWeaponId = null;
                session.WeaponEnergy.Clear();
                session.SubTankEnergy["empty"] = 3;
                Engine.HealthCapacity++;
                player.AlignX1LogicClock(0);
            }
            return result;
        });

        Assert.Equal(4, Write());
        var rows = Rows();
        for (int i = 0; i < rows.Length; i++)
        {
            var globals = rows[i].GetProperty("other").GetProperty("globals");
            Assert.Equal(i < 2 ? 250 : 0, globals.GetProperty("logicCounter").GetInt32());
            Assert.Equal(JsonValueKind.Null, globals.GetProperty("taskCounter").ValueKind);
            Assert.Equal((i < 2 ? 21 : 22) << 16, globals.GetProperty("healthCapacity").GetInt32());
            Assert.Equal(7, globals.GetProperty("brightness").GetInt32());
            Assert.Equal(new[] { 6, 1, 2 }, globals.GetProperty("resourceKey").EnumerateArray().Select(n => n.GetInt32()));
            var inventory = globals.GetProperty("inventory");
            Assert.Equal(i < 2 ? 3 : 2, inventory.GetProperty("lives").GetInt32());
            Assert.Equal(1, inventory.GetProperty("heartTankCount").GetInt32());
            Assert.Equal(2, inventory.GetProperty("armorMask").GetInt32());
            Assert.Equal(i < 2 ? 128 : 0, inventory.GetProperty("weaponMask").GetInt32());
            Assert.Equal(i < 2 ? 16 : 0, inventory.GetProperty("selectedWeaponOffset").GetInt32());
            Assert.Equal(new[] { i < 2 ? 0 : 3, 14, -1, -1 },
                inventory.GetProperty("subTanks").EnumerateArray().Select(x => x.GetInt32()));
            Assert.Equal(JsonValueKind.Null, inventory.GetProperty("chipMask").ValueKind);
        }
        Assert.Null(session.NativeX1Reserves);
        Assert.Equal(new[] { "empty", "full" }, session.SubTankOrder);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TraceObservesTheAirDashAxisAndRecoveryWithoutAdvancingEither(bool upward)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)OriginalGame.X3);
        SetField("mmx", runtime.Object);
        var manager = new LevelTestGameManager(new LevelDefinition("diagnostic", () => Stream.Null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(Engine, manager);
        var dash = new ArmorAirDashControl.State(ArmorAirDashPhase.Dash, true, true, 1, 0,
            default, default, OriginalGame.X3, upward);
        var recovery = dash with { Phase = ArmorAirDashPhase.Recovery, Initialized = false };
        var states = new[]
        {
            dash, recovery, recovery with { Initialized = true, RecoveryRemaining = 7 },
            recovery with { Phase = ArmorAirDashPhase.Inactive }
        };
        player.RestoreArmorAirDash(states[0]);
        Engine.FreezeForUpdates(6);
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            int frame = Engine.Demo.Position;
            Assert.Equal(states[frame - 1], player.ArmorAirDashState);
            player.RestoreArmorAirDash(states[frame]);
            return result;
        });

        Assert.Equal(states.Length, Write());
        Assert.Equal(states[^1], player.ArmorAirDashState);
        var rows = Rows();
        for (int i = 0; i < states.Length; i++)
        {
            var dispatch = rows[i].GetProperty("player").GetProperty("state")
                .GetProperty("player").GetProperty("x3Dispatch");
            Assert.Equal(states[i].Phase.ToString(), dispatch.GetProperty("dashPhase").GetString());
            Assert.Equal(upward, dispatch.GetProperty("upward").GetBoolean());
            Assert.Equal("X3", dispatch.GetProperty("dashGame").GetString());
            Assert.False(dispatch.GetProperty("heartHold").GetBoolean());
            Assert.False(dispatch.GetProperty("healthHold").GetBoolean());
        }
    }

    [Theory]
    [InlineData(8, 2, 0)]  // Contact after the player update.
    [InlineData(8, 2, 7)]  // Next visit spends the last point.
    [InlineData(15, 8, 3)] // Next visit reaches capacity.
    public void X3TraceDistinguishesHealthContactFinalAwardAndQueuedRelease(int initial, int amount, int elapsed)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)OriginalGame.X3);
        SetField("mmx", runtime.Object);
        var manager = new LevelTestGameManager(new LevelDefinition("diagnostic", () => Stream.Null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(Engine, manager);
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(Engine) == null) fading.SetValue(Engine, Activator.CreateInstance(fading.PropertyType));
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.NonPublic | BindingFlags.Instance)!;
        void Tick()
        {
            Engine.BeginEntityUpdateFrame();
            screen.Invoke(Engine, null);
        }

        Engine.PlayerProfile = PlayerProfile.X3;
        Engine.HealthCapacity = 16;
        player.Health = initial;
        player.Heal(amount);
        for (int visit = 0; visit < elapsed; visit++) Tick();
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            Tick();
            return result;
        });

        Assert.Equal(4, Write());
        var rows = Rows();
        for (int i = 0; i < rows.Length; i++)
        {
            var timing = rows[i].GetProperty("other").GetProperty("timing");
            var actor = rows[i].GetProperty("player");
            var dispatch = actor.GetProperty("state").GetProperty("player").GetProperty("x3Dispatch");
            Assert.Equal(elapsed == 0 ? i != 0 : i < 3, dispatch.GetProperty("healthHold").GetBoolean());
            Assert.False(dispatch.GetProperty("heartHold").GetBoolean());
            Assert.Equal(elapsed == 0 || i < 2, timing.GetProperty("freeze").GetBoolean());
            Assert.Equal(elapsed == 0 ? i + 1 : i == 0 ? 4 : 1, timing.GetProperty("freezeClock").GetInt32());
            Assert.Equal(elapsed == 0 || i == 0 ? 4 : 1, timing.GetProperty("freezeFrames").GetInt32());
            Assert.Equal((initial + (elapsed + i) / 4) << 16, actor.GetProperty("health").GetInt32());
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, "crystal_hunter")]
    [InlineData(OriginalGame.X3, "acid_burst")]
    public void GlobalsRequireUniqueX2ClockAndKeepTheX3TaskClockIndependent(OriginalGame game, string id)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)game);
        SetField("mmx", runtime.Object);
        var manager = new LevelTestGameManager(new LevelDefinition("diagnostic", () => Stream.Null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(Engine, manager);
        Engine.RegisterSpecialWeapon(new(id, id, 7168, 256) { SourceGame = game, EnergyUnitsPerPoint = 256 }, _ => false);
        manager.Context.WeaponEnergy.Add(id, 257);
        manager.Context.SelectedWeaponId = id;
        manager.Context.RideArmors = RideArmorModels.Hawk | RideArmorModels.Frog;
        manager.Context.ArmorEquipment = new() { Body = new(game, game == OriginalGame.X3) };
        player.AlignX3LogicClock(93);
        player.AlignX3TaskClock(125);
        Logic first = Engine.Entities.Create<Logic>(new { CheckTouchingEntities = false });
        Logic second = Engine.Entities.Create<Logic>(new { CheckTouchingEntities = false });
        first.Alive = second.Alive = false;
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            first.Alive = true;
            second.Alive = Engine.Demo.Position == 2;
            return result;
        });

        Assert.Equal(4, Write());
        var rows = Rows();
        for (int i = 0; i < rows.Length; i++)
        {
            var globals = rows[i].GetProperty("other").GetProperty("globals");
            var inventory = globals.GetProperty("inventory");
            Assert.Equal(1, inventory.GetProperty("weaponMask").GetInt32());
            Assert.Equal(2, inventory.GetProperty("selectedWeaponOffset").GetInt32());
            Assert.Equal(new[] { 257, 256 },
                inventory.GetProperty("weaponEnergy")[0].EnumerateArray().Select(n => n.GetInt32()));
            Assert.Equal(4, inventory.GetProperty("armorMask").GetInt32());
            Assert.False(globals.GetProperty("chargeMapped").GetBoolean());
            if (game == OriginalGame.X3)
            {
                Assert.Equal(93, globals.GetProperty("logicCounter").GetInt32());
                Assert.Equal(125, globals.GetProperty("taskCounter").GetInt32());
                Assert.Equal(4, inventory.GetProperty("chipMask").GetInt32());
                Assert.Equal(12, inventory.GetProperty("rideArmorMask").GetInt32());
            }
            else
            {
                if (i is 0 or 2)
                    Assert.Equal(JsonValueKind.Null, globals.GetProperty("logicCounter").ValueKind);
                else
                    Assert.Equal(177, globals.GetProperty("logicCounter").GetInt32());
                Assert.Equal(JsonValueKind.Null, globals.GetProperty("taskCounter").ValueKind);
                Assert.Equal(JsonValueKind.Null, inventory.GetProperty("rideArmorMask").ValueKind);
            }
        }
    }

    [Theory]
    [InlineData(true, 7, 2)]
    [InlineData(false, 67, 4)]
    public void GlobalsObserveOnlyTheActiveUnarmoredX2ChargeController(bool nativeTiming, byte counter, byte phase)
    {
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(x => x.Type).Returns((byte)OriginalGame.X2);
        SetField("mmx", runtime.Object);
        var manager = new LevelTestGameManager(new LevelDefinition("diagnostic", () => Stream.Null));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(Engine, manager);
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        var x2 = XSharp.Engine.Players.BusterProfile.X2;
        Engine.PlayerBuster = nativeTiming ? x2 : x2 with { MinimumChargeFrames = 4, FullChargeFrames = 60 };
        var slot = new byte[0x90];
        slot[0x57] = counter;
        slot[0x58] = phase;
        player.RestoreMovieCharge(OriginalGame.X2, slot);
        Engine.Demo.StartInputPlayback(movie);
        host.Protected().Setup<bool>("OnFrame").Returns(() =>
        {
            bool result = HoldTask();
            if (Engine.Demo.Position == 1)
                player.CancelBusterCharge();
            if (Engine.Demo.Position == 2)
                Engine.PlayerBuster = XSharp.Engine.Players.BusterProfile.Custom;
            return result;
        });

        Assert.Equal(4, Write());
        var trace = Rows();
        var rows = trace.Select(row => row.GetProperty("other").GetProperty("globals")).ToArray();
        Assert.Equal(new[] { nativeTiming, nativeTiming, false, false },
            rows.Select(row => row.GetProperty("chargeMapped").GetBoolean()));
        if (nativeTiming)
        {
            Assert.All(rows, globals => Assert.Equal(JsonValueKind.Null, globals.GetProperty("x2BaseCharge").ValueKind));
            static JsonElement Charge(JsonElement row) => row.GetProperty("player").GetProperty("state")
                .GetProperty("player").GetProperty("charge");
            Assert.Equal(counter, Charge(trace[0]).GetProperty("counter").GetByte());
            Assert.Equal(phase, Charge(trace[0]).GetProperty("phase").GetByte());
            Assert.Equal(0, Charge(trace[1]).GetProperty("phase").GetByte());
        }
        else
        {
            Assert.True(rows[0].GetProperty("x2BaseCharge").GetProperty("active").GetBoolean());
            Assert.Equal(counter, rows[0].GetProperty("x2BaseCharge").GetProperty("elapsed").GetInt32());
            Assert.False(rows[1].GetProperty("x2BaseCharge").GetProperty("active").GetBoolean());
            Assert.Equal(0, rows[1].GetProperty("x2BaseCharge").GetProperty("elapsed").GetInt32());
        }
        Assert.Equal(JsonValueKind.Null, rows[2].GetProperty("x2BaseCharge").ValueKind);
    }

    public void Dispose()
    {
        output.Dispose();
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }
}
