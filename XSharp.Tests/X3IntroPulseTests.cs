using System.IO.Compression;
using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Exporter;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private const string IntroSignal = "logic_x3_intro_signal";
    private const string IntroPulse = "env_x3_intro_pulse";

    private static JsonElement IntroMarker(string name, int x, int y) => JsonSerializer.SerializeToElement(new
    {
        ClassName = name,
        Properties = new { origin = new { x, y }, SpawnOnNear = true, SpawnOnCameraColumn = true }
    });

    [BuffaloSnowRomFact]
    public void X3IntroPulseExportKeepsTheSignalAndPulseInTheirOwnCameraColumns()
    {
        var writer = new LevelWriter();
        writer.Load(BuffaloSnowRom, 0);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var rows = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
        var selected = new List<(string Name, int X, int Y)>();
        var column = new List<JsonElement>();
        foreach (var row in rows.RootElement.EnumerateArray())
        {
            string name = row.GetProperty("ClassName").GetString()!;
            if (name is not (IntroSignal or IntroPulse or "boss_door" or "trigger_background_scroll")) continue;
            var props = row.GetProperty("Properties");
            var origin = JsonLevelLoader.Position(props.GetProperty("origin"));
            if (origin.X == 6136 || origin.X == 6272)
                selected.Add((name, origin.X.Floor(), origin.Y.Floor()));
            if (origin.X == 6272) column.Add(row);
            if (name is IntroSignal or IntroPulse)
            {
                Assert.True(props.GetProperty("SpawnOnNear").GetBoolean());
                Assert.True(props.GetProperty("SpawnOnCameraColumn").GetBoolean());
            }
        }
        Assert.Equal(new[]
        {
            (IntroSignal, 6136, 679), ("boss_door", 6136, 679),
            (IntroPulse, 6272, 640), ("trigger_background_scroll", 6272, 672)
        }, selected);

        // Load the actual exported properties with one small controller left for this column.
        PrepareIntroAssets();
        PrepareCameraLocks(column);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3).Pool;
        for (int i = 0; i < 15; i++) Assert.True(slots.TryAllocate(5000 + i, out _));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(6015 + 128, 512 + 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(6016 + 128, 512 + 128, false);
        scanner.OnCameraUpdated();
        Assert.Equal(0x1E08, Assert.Single(engine.Entities.OfType<X3IntroPulse>()).CameraEventSlotAddress);
        Assert.False(Assert.Single(engine.Entities.OfType<BackgroundScrollTrigger>()).Spawning);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3IntroPulseReservesSeparateObjectAndControllerSlotsInAdmissionOrder(bool limited)
    {
        var (signal, pulse) = PrepareIntroPulse(limited);
        engine.Camera.SetOrigin(6015 + 128, 512 + 128, false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(signal.Spawning);
        Assert.False(pulse.Spawning);
        Assert.Equal(limited ? 0x1518 : 0, signal.CameraEventSlotAddress);
        engine.Camera.SetOrigin(6016 + 128, 512 + 128, false);
        scanner.OnCameraUpdated();
        Assert.True(pulse.Spawning);
        Assert.Equal(limited ? 0x1D18 : 0, pulse.CameraEventSlotAddress);
        if (!limited) Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    private void PrepareIntroAssets()
    {
        foreach (var type in new[] { typeof(X3IntroSignal), typeof(X3IntroPulse) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
    }

    private (X3IntroSignal, X3IntroPulse) PrepareIntroPulse(bool limited = true, int signalX = 6136)
    {
        PrepareIntroAssets();
        PrepareCameraLocks([
            IntroMarker(IntroSignal, signalX, 679),
            IntroMarker(IntroPulse, 6272, 640)
        ], limited: limited);
        return (Assert.Single(engine.Entities.OfType<X3IntroSignal>()), Assert.Single(engine.Entities.OfType<X3IntroPulse>()));
    }

    [Fact]
    public void X3IntroPulseAcceptsTheCameraSignalBeforeAdmissionAndReleasesBlueOneTickLast()
    {
        var (signal, pulse) = PrepareIntroPulse();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(5856 + 128, 512 + 128, false);
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        StepScenery(signal);
        Assert.False(signal.MarkedToRemove || pulse.SignalReceived || pulse.Alive);
        StepScenery(signal);
        Assert.True(pulse.SignalReceived);
        Assert.True(signal.MarkedToRemove);
        Assert.False(signal.KilledOnOffscreen);
        Assert.Equal(0, signal.CameraEventSlotAddress);

        engine.Camera.SetOrigin(6016 + 128, 512 + 128, false);
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        // No further camera check applies to $0D after admission.
        engine.Camera.SetOrigin(128, 128, false);
        for (int tick = 0; tick <= 184; tick++)
        {
            StepScenery(pulse);
            int level = tick < 96 ? tick / 8 : 11 - (tick - 96) / 8;
            Assert.Equal((level / 2, level, tick == 184 ? 1 : level), pulse.Subtraction);
            Assert.Equal(0x1D18, pulse.CameraEventSlotAddress);
            Assert.False(pulse.MarkedToRemove);
        }
        StepScenery(pulse);
        Assert.Equal((0, 0, 0), pulse.Subtraction);
        Assert.True(pulse.MarkedToRemove && pulse.KilledOnOffscreen);
        Assert.Equal(0, pulse.CameraEventSlotAddress);
    }

    [Fact]
    public void X3IntroPulseBouncesAtFourUntilSignalComparesTheIntegerCameraLeft()
    {
        var (signal, pulse) = PrepareIntroPulse(signalX: 5270);
        engine.Camera.SetOrigin(5119 + 128, 512 + 128, false);
        signal.Spawn();
        pulse.Spawn();
        engine.CompleteGameplaySpawns();
        StepScenery(signal);
        StepScenery(signal);
        Assert.False(signal.MarkedToRemove || pulse.SignalReceived);
        for (int tick = 0; tick <= 152; tick++) StepScenery(pulse);
        Assert.Equal((2, 4, 4), pulse.Subtraction);
        for (int tick = 0; tick < 8; tick++) StepScenery(pulse);
        Assert.Equal((2, 5, 5), pulse.Subtraction);
        engine.Camera.SetOrigin(5120 + 128, 512 + 128, false);
        StepScenery(signal);
        Assert.True(pulse.SignalReceived);
        for (int tick = 0; tick < 8; tick++) StepScenery(pulse);
        Assert.Equal((3, 6, 6), pulse.Subtraction);
    }

    [Theory]
    [InlineData(5816, 512, true)]
    [InlineData(5817, 512, false)]
    [InlineData(6200, 512, false)]
    [InlineData(6201, 512, true)]
    [InlineData(6000, 391, true)]
    [InlineData(6000, 392, false)]
    [InlineData(6000, 743, false)]
    [InlineData(6000, 744, true)]
    public void X3IntroPulseSignalAppliesPresenceAfterFirstDispatch(int left, int top, bool retired)
    {
        var (signal, pulse) = PrepareIntroPulse();
        engine.Camera.SetOrigin(left + 128, top + 128, false);
        signal.Spawn();
        engine.CompleteGameplaySpawns();
        StepScenery(signal);
        Assert.False(pulse.SignalReceived);
        Assert.Equal(retired, signal.MarkedToRemove);
        Assert.Equal(retired, signal.KilledOnOffscreen);
        Assert.Equal(retired ? 0 : 0x1518, signal.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3IntroPulseBlockedAdmissionWaitsForReentryOfItsOwnColumn(bool blockSignal)
    {
        var (signal, pulse) = PrepareIntroPulse();
        var slots = (blockSignal ? SnesObjectPoolController.X3StageObjects(engine)
            : SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3)).Pool;
        for (int i = 0; i < 16; i++) Assert.True(slots.TryAllocate(5000 + i, out _));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        void Scan(int left)
        {
            engine.Camera.SetOrigin(left + 128, 512 + 128, false);
            scanner.OnCameraUpdated();
        }

        // X = 6136 belongs to the 32-pixel band starting at 6112.
        Scan(5855);
        Scan(5856);
        Scan(6015);
        Scan(6016);
        Assert.Equal(!blockSignal, signal.Spawning);
        Assert.Equal(blockSignal, pulse.Spawning);
        slots.Release(5000, Vector.NULL_VECTOR);
        Scan(6016);
        Assert.Equal(1, slots.FreeCount);
        int entry = blockSignal ? 5856 : 6016;
        Scan(entry - 1);
        Scan(entry);
        Assert.True(signal.Spawning && pulse.Spawning);
        Assert.Equal(blockSignal ? 0x1518 : 0x1D18,
            blockSignal ? signal.CameraEventSlotAddress : pulse.CameraEventSlotAddress);
        Assert.False(slots.HasFree);
    }

    [Fact]
    public void X3IntroPulseRetiresDuplicateAfterAdmission()
    {
        var (_, pulse) = PrepareIntroPulse();
        var duplicate = engine.Entities.Create<X3IntroPulse>(new { Origin = new Vector(6400, 640) }).Target;
        pulse.Spawn();
        engine.CompleteGameplaySpawns();
        StepScenery(pulse);
        duplicate.Spawn();
        engine.CompleteGameplaySpawns();
        Assert.Equal(0x1D28, duplicate.CameraEventSlotAddress);
        StepScenery(duplicate);
        Assert.True(duplicate.MarkedToRemove && duplicate.KilledOnOffscreen);
        Assert.Equal(0, duplicate.CameraEventSlotAddress);
        Assert.Equal(0x1D18, pulse.CameraEventSlotAddress);
        for (int i = 0; i < 8; i++) StepScenery(pulse);
        Assert.Equal((0, 1, 1), pulse.Subtraction);
    }

    [Fact]
    public void X3IntroPulseSubtractsIndependentChannelsOnlyInPrivateTilePalettes()
    {
        var (_, pulse) = PrepareIntroPulse();
        using var front = new AnimationPalette("front");
        using var back = new AnimationPalette("back");
        engine.ForegroundPalette = front;
        engine.BackgroundPalette = back;
        front.Pixels[3] = new Color(255, 255, 255, 127);
        back.Pixels[3] = new Color(8, 80, 255, 255);
        back.Pixels[4] = new Color(160, 160, 160, 0);
        Mock.Get(engine).Protected().Setup<Palette>("CreatePalette", ItExpr.IsAny<ITexture>(), -1,
            ItExpr.IsAny<string>(), 256).Returns((ITexture _, int _, string key, int _) => new AnimationPalette(key));
        void Lighting(string name) => typeof(BaseEngine).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, null);
        Lighting("PrepareHighwayLighting");
        try
        {
            pulse.Spawn();
            engine.CompleteGameplaySpawns();
            pulse.SignalReceived = true;
            for (int i = 0; i <= 88; i++) StepScenery(pulse);
            Lighting("BeginHighwayLighting");
            Assert.Equal(new Color(214, 165, 165, 127), engine.RenderForegroundPalette.GetColor(3));
            Assert.Equal(new Color(0, 0, 165, 255), engine.RenderBackgroundPalette.GetColor(3));
            Assert.Equal(back.Pixels[4], engine.RenderBackgroundPalette.GetColor(4));
            for (int i = 89; i <= 184; i++) StepScenery(pulse);
            Lighting("BeginHighwayLighting");
            Assert.Equal(new Color(255, 255, 247, 127), engine.RenderForegroundPalette.GetColor(3));
            Assert.Equal(new Color(255, 255, 255, 127), front.Pixels[3]);
            Assert.Equal(new Color(8, 80, 255, 255), back.Pixels[3]);
        }
        finally
        {
            Lighting("DisposeHighwayLighting");
        }
    }
}
