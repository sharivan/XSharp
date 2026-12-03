using Moq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePauseMenuClockTests
{
    private static NativePauseMenuTiming Timing(string game)
    {
        return game switch
        {
            "X1" => NativePauseMenuTiming.X1,
            "X2" => NativePauseMenuTiming.X2,
            "X3" => NativePauseMenuTiming.X3,
            _ => throw new InvalidDataException()
        };
    }

    private static Stream Resource(string name)
    {
        return typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream("Fixtures/" + name)!;
    }

    [Fact]
    public void AllSavedSceneIntensitiesMatchOriginalX3PauseInputAndBrightness()
    {
        using var encoded = typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream("Menus/X3/equipment.xmenu")!;
        int restoredAt = SnesMenuPackage.Load(encoded).Manifest.RestoreTimings.Single(row => row.Stage == 2 && row.ObjectTile == 0 && row.BackgroundTile == 0).RestoredAt;
        using var reader = new StreamReader(Resource("x3-scene-brightness.csv"));
        _ = reader.ReadLine();
        NativePauseMenuClock clock = null!;
        int held = 0, previous = 0, pressed = 0, count = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            int target = int.Parse(row[0]), relative = int.Parse(row[2]);
            if (relative == 0 && row[1] == "opening")
            {
                clock = new(NativePauseMenuTiming.X3.WithResourceRestore(restoredAt).WithSceneBrightness(target));
                clock.Open();
                held = previous = pressed = 0;
            }
            else if (relative == 0)
                clock.Close();
            else
                clock.Advance();
            if (clock.SamplesMappedInput)
            {
                previous = held;
                held = relative < 2 ? 4096 : 0;
                pressed = held & ~previous;
            }
            int original = int.Parse(row[3]);
            Assert.Equal(original == 128 ? 0 : original, clock.Brightness);
            Assert.Equal(int.Parse(row[5]), held);
            Assert.Equal(int.Parse(row[6]), previous);
            Assert.Equal(int.Parse(row[7]), pressed);
            Assert.Equal(target, int.Parse(row[8]));
            var copy = new NativePauseMenuClock(clock.Timing);
            copy.Restore(clock.Snapshot);
            Assert.Equal(clock.Brightness, copy.Brightness);
            count++;
        }
        Assert.Equal(3072, count);
    }
    [Fact]
    public void ExactEscapeWorkloadOverridesTheNormalRestoreEstimateWithoutChangingNormalReturn()
    {
        var estimate = NativePauseMenuTiming.X1.WithResourceRestore(43);
        var exact = NativePauseMenuTiming.X1.WithResourceRestore(43, 127, 189);
        Assert.Equal(126, estimate.ExitSceneWaitFirst);
        Assert.Equal(127, exact.ExitSceneWaitFirst);
        Assert.Equal(189, exact.ExitReadyAt);
        Assert.Equal(estimate.GameplayAt, exact.GameplayAt);
        Assert.Equal(127, exact.WithSceneBrightness(7).ExitSceneWaitFirst);
        Assert.Throws<ArgumentOutOfRangeException>(() => NativePauseMenuTiming.X1.WithResourceRestore(43, 127, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativePauseMenuTiming.X1.WithResourceRestore(43, 0, 189));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativePauseMenuTiming.X1.WithResourceRestore(43, 127, 126));
    }
    [Fact]
    public void SceneLightingValidatesItsRangeAndTimingComposition()
    {
        var engine = new Mock<BaseEngine>().Object;
        Assert.Equal(15, engine.SceneBrightness);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.SceneBrightness = -1);
        Assert.Throws<ArgumentOutOfRangeException>(() => engine.SceneBrightness = 16);
        var first = NativePauseMenuTiming.X3.WithResourceRestore(61).WithSceneBrightness(7);
        var second = NativePauseMenuTiming.X3.WithSceneBrightness(7).WithResourceRestore(61);
        Assert.Equal(first, second);
        Assert.Equal(67, first.GameplayAt);
        Assert.Equal(NativePauseMenuTiming.X3.WithResourceRestore(61), first.WithSceneBrightness(15));
    }
    [Theory]
    [InlineData(7, 49, 42)]
    [InlineData(8, 55, 50)]
    public void SavedTransitionKeepsItsOwnResourceClockAndOldEnvelopesKeepTheirBaseline(int version, int frame, int expectedFade)
    {
        var engine = new Mock<BaseEngine>().Object;
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BaseEngine).GetField("paused", hidden)!.SetValue(engine, true);
        string saved = JsonSerializer.Serialize(new
        {
            Version = version,
            Game = OriginalGame.X2,
            Name = "x2",
            Extensions = Array.Empty<object>(),
            Cursor = JsonSerializer.Serialize(new X2PauseMenuController.State(0, 0)),
            Bindings = new Dictionary<int, string>(),
            Clock = new NativePauseMenuClock.State(NativePauseMenuPhase.Closing, frame),
            Timing = version == 8 ? NativePauseMenuTiming.X2.WithNormalRestore(49) : null
        });
        typeof(BaseEngine).GetMethod("RestoreNativePauseMenuSnapshot", hidden)!.Invoke(engine, [saved]);
        typeof(BaseEngine).GetMethod("EnsureNativePauseClock", hidden)!.Invoke(engine, [OriginalGame.X2]);
        var clock = (NativePauseMenuClock) typeof(BaseEngine).GetField("nativePauseClock", hidden)!.GetValue(engine)!;
        Assert.Equal(expectedFade, clock.Timing.ClosingFadeInFirst);
        Assert.Equal(frame, clock.Snapshot.Frame);
    }
    private static NativePauseMenuTiming ContextTiming(string game, string context)
    {
        if (context is not ("stag" or "gator"))
            return Timing(game);
        using var stream = typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream("Menus/X2/equipment.xmenu")!;
        var timings = SnesMenuPackage.Load(stream).Manifest.RestoreTimings;
        var workload = timings.Single(row => row.Stage == (context == "stag" ? 4 : 8) &&
            row.ObjectTile == (context == "stag" ? 3 : 0) && row.BackgroundTile == 0);
        return NativePauseMenuTiming.X2.WithNormalRestore(workload.RestoredAt);
    }
    [Theory]
    [InlineData("X1")]
    [InlineData("X2")]
    [InlineData("X3")]
    public void ResourceDependentEscapeMatchesNativeBrightnessHandoffAndMappedInput(string game)
    {
        using var encoded = typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var workloads = SnesMenuPackage.Load(encoded).Manifest.RestoreTimings;
        using var reader = new StreamReader(Resource($"{game.ToLowerInvariant()}-exit-restore-frames.csv"));
        _ = reader.ReadLine();
        NativePauseMenuClock clock = null!;
        int held = 0, previous = 0, pressed = 0, cases = 0;
        while (reader.ReadLine() is { } line)
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            int relative = row[4];
            if (relative == 0)
            {
                var work = workloads.Single(value => value.Stage == row[0] && value.ObjectTile == row[1] && value.BackgroundTile == row[2]);
                Assert.True(work.ExitLoadInputAt > 0, "An eligible imported context lacks measured Escape timing.");
                clock = new(Timing(game).WithResourceRestore(work.RestoredAt, work.ExitLoadInputAt, work.ExitReadyAt));
                clock.Restore(new(NativePauseMenuPhase.Active, 1));
                clock.Close(exitStage: true);
                held = 4096;
                previous = 0;
                pressed = 4096;
                cases++;
            }
            else
                clock.Advance();
            if (relative != 0 && clock.SamplesMappedInput)
            {
                previous = held;
                held = 0;
                pressed = 0;
            }
            Assert.Equal(row[5] == 128 ? 0 : row[5], clock.Brightness);
            Assert.Equal(row[6] != 0, clock.Phase != NativePauseMenuPhase.ExitReady);
            Assert.Equal(row[7], held);
            Assert.Equal(row[8], previous);
            Assert.Equal(row[9], pressed);
        }
        int expected = game switch
        {
            "X1" => 172,
            "X2" => 148,
            _ => 164
        };
        Assert.Equal(expected, cases);
    }
    [Theory]
    [InlineData("X1", 5328), InlineData("X2", 7568), InlineData("X3", 9408)]
    public void OpeningMappedHistoryMatchesOriginalPulseAndHeldSweeps(string game, int expectedRows)
    {
        using var reader = new StreamReader(Resource($"{game.ToLowerInvariant()}-opening-input.csv"));
        _ = reader.ReadLine();
        var clock = new NativePauseMenuClock(Timing(game));
        int held = 0, previous = 0, pressed = 0, count = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            int offset = int.Parse(row[2]), relative = int.Parse(row[3]);
            if (relative == 0)
            {
                clock.Open();
                held = previous = pressed = 0;
            }
            else
                clock.Advance();
            int physical = relative == 0 ? 4096 : 0;
            if (relative >= offset && (row[1] == "held" || relative == offset))
                physical |= row[0] == "Start" ? 4096 : 1024;
            if (clock.SamplesMappedInput)
            {
                previous = held;
                held = physical;
                pressed = held & ~previous;
            }
            Assert.Equal(int.Parse(row[4]), held);
            Assert.Equal(int.Parse(row[5]), previous);
            Assert.Equal(int.Parse(row[6]), pressed);
            if (clock.AcceptsMenuInput && (pressed & 4096) != 0)
                clock.Close();
            var restored = new NativePauseMenuClock(Timing(game));
            restored.Restore(clock.Snapshot);
            Assert.Equal(clock.SamplesMappedInput, restored.SamplesMappedInput);
            count++;
        }
        Assert.Equal(expectedRows, count);
    }
    [Theory]
    [InlineData("X1", "base"), InlineData("X1", "full")]
    [InlineData("X2", "base"), InlineData("X2", "full")]
    [InlineData("X2", "parts")]
    [InlineData("X2", "stag"), InlineData("X2", "gator")]
    [InlineData("X3", "base"), InlineData("X3", "full")]
    public void BrightnessAndOpeningAdmissionMatchNativeNmiTrace(string game, string inventory)
    {
        using var reader = new StreamReader(Resource($"{game.ToLowerInvariant()}-{inventory}-menu-timing.csv"));
        _ = reader.ReadLine();
        var timing = ContextTiming(game, inventory);
        var clock = new NativePauseMenuClock(timing);
        clock.Open();
        string transition = "opening";
        int held = 0, previous = 0, pressed = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            int relative = int.Parse(row[1]);
            if (row[0] != transition)
            {
                clock.Close();
                transition = row[0];
                held = previous = pressed = 0;
            }
            if (relative != 0)
                clock.Advance();
            int originalBrightness = int.Parse(row[8]);
            Assert.Equal(originalBrightness == 128 ? 0 : originalBrightness, clock.Brightness);
            if (clock.SamplesMappedInput)
            {
                previous = held;
                held = int.Parse(row[11]) & 4096;
                pressed = held & ~previous;
            }
            Assert.Equal(int.Parse(row[13]), held);
            Assert.Equal(int.Parse(row[14]), previous);
            Assert.Equal(int.Parse(row[15]), pressed);
            if (transition == "opening")
                Assert.Equal(relative > timing.ActiveAt, clock.AcceptsMenuInput);
            var restored = new NativePauseMenuClock(timing);
            restored.Restore(clock.Snapshot);
            Assert.Equal(clock.Brightness, restored.Brightness);
            Assert.Equal(clock.SamplesMappedInput, restored.SamplesMappedInput);
        }
    }
    public sealed record UnpauseCase(string Game, string Action, string Style, int Offset, int? FirstActionFrame, int? FirstPositionChangeFrame);
    [Fact]
    public void GatorJumpAndRepauseMatchOriginalMappedHistoryOnBothSidesOfTheBlackScreenGate()
    {
        using var reader = new StreamReader(Resource("x2-gator-held-input.csv"));
        _ = reader.ReadLine();
        var clock = new NativePauseMenuClock(ContextTiming("X2", "gator"));
        int held = 0, previous = 0, pressed = 0, checkedRows = 0, cases = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            int offset = int.Parse(row[2]), relative = int.Parse(row[3]);
            if (relative == 0)
            {
                clock.Open();
                while (!clock.AcceptsMenuInput) clock.Advance();
                clock.Close();
                held = previous = pressed = 0;
                cases++;
            }
            // The remaining capture also proves re-opening; the production
            // host separately verifies execution of Jump and immediate pause.
            if (relative > clock.Timing.GameplayAt) continue;
            if (relative != 0) clock.Advance();
            int raw = relative < 2 ? 4096 : 0;
            if (relative >= offset && (row[1] == "held" || relative == offset))
                raw |= row[0] == "B" ? 32768 : 4096;
            if (clock.SamplesMappedInput)
            {
                previous = held;
                held = raw;
                pressed = held & ~previous;
            }
            Assert.Equal(int.Parse(row[15]), held);
            Assert.Equal(int.Parse(row[16]), previous);
            Assert.Equal(int.Parse(row[17]), pressed);
            if (clock.Phase == NativePauseMenuPhase.Gameplay && (pressed & 4096) != 0)
                clock.Open();
            int brightness = int.Parse(row[13]);
            Assert.Equal(brightness == 128 ? 0 : brightness, clock.Brightness);
            checkedRows++;
        }
        Assert.Equal(16, cases);
        Assert.Equal(688, checkedRows);
    }

    public static IEnumerable<object[]> UnpauseCases()
    {
        using var json = JsonDocument.Parse(Resource("native-menu-clocks.json"));
        foreach (var item in json.RootElement.GetProperty("Unpause").EnumerateArray())
            yield return [item.Deserialize<UnpauseCase>()!];
    }
    [Theory, MemberData(nameof(UnpauseCases))]
    public void MappedHistoryGateMatchesOriginalHeldAndPulsedActions(UnpauseCase source)
    {
        var clock = new NativePauseMenuClock(Timing(source.Game));
        clock.Restore(new(NativePauseMenuPhase.Active, 0));
        clock.Close();
        bool previous = false;
        int? first = null;
        for (int frame = 0; frame < 96; frame++)
        {
            if (frame != 0)
                clock.Advance();
            bool held = frame >= source.Offset && (source.Style == "held" || frame == source.Offset);
            if (clock.Phase == NativePauseMenuPhase.Gameplay && held && !previous)
                first ??= frame;
            if (clock.SamplesMappedInput)
                previous = held;
        }
        Assert.Equal(source.FirstActionFrame, first);
    }
    public sealed record BrightnessCase(string Game, string Capture, int Brightness, string ExpectedBgraSha256, string OriginalPngSha256);
    public static IEnumerable<object[]> BrightnessCases()
    {
        using var json = JsonDocument.Parse(Resource("native-menu-clocks.json"));
        foreach (var item in json.RootElement.GetProperty("Brightness").EnumerateArray())
            yield return [item.Deserialize<BrightnessCase>()!];
    }
    [Theory, MemberData(nameof(BrightnessCases))]
    public void MasterBrightnessMatchesOriginalFiveBitOutput(BrightnessCase source)
    {
        using var encoded = typeof(NativePauseMenuClockTests).Assembly.GetManifestResourceStream($"Menus/{source.Game}/equipment.xmenu")!;
        var package = SnesMenuPackage.Load(encoded);
        INativePauseMenuRaster raster = source.Game switch
        {
            "X1" => new X1PauseMenuRaster(package),
            "X2" => new X2PauseMenuRaster(package),
            _ => new X3PauseMenuRaster(package)
        };
        NativePauseMenuView view = source.Game switch
        {
            "X1" => new X1PauseMenuView(),
            "X2" => new X2PauseMenuView(),
            _ => new X3PauseMenuView()
        };
        uint[] pixels = new uint[256 * 224];
        raster.Render(pixels, view);
        SnesMasterBrightness.Apply(pixels, source.Brightness);
        Assert.Equal(source.ExpectedBgraSha256, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }
    [Fact]
    public void InvalidTransitionStatesAndBrightnessAreRejected()
    {
        var clock = new NativePauseMenuClock(NativePauseMenuTiming.X3);
        Assert.Throws<InvalidOperationException>(() => clock.Close());
        Assert.Throws<ArgumentException>(() => clock.Restore(new(NativePauseMenuPhase.Opening, 45)));
        Assert.Throws<ArgumentException>(() => clock.Restore(new((NativePauseMenuPhase) 100, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => SnesMasterBrightness.Apply(new uint[1], 16));
        Assert.Throws<ArgumentOutOfRangeException>(() => NativePauseMenuTiming.X2.WithNormalRestore(255));
        var workload = NativePauseMenuTiming.X2.WithNormalRestore(49);
        Assert.Equal(NativePauseMenuTiming.X2.ExitSceneWaitFirst, workload.ExitSceneWaitFirst);
        Assert.Equal(NativePauseMenuTiming.X2.ExitReadyAt, workload.ExitReadyAt);
    }
}
