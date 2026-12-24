using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Exporter;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private ScrollingOverlay PrepareBuffaloSnow(bool limited)
    {
        PrepareCameraLocks(rows: [], limited: limited);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(ScrollingOverlay).AssemblyQualifiedName!] =
            new(typeof(ScrollingOverlay)) { Called = true };
        var snow = engine.Entities.Create<ScrollingOverlay>(new
        {
            Origin = new Vector(3968, 800), TargetName = "buffalo_snow",
            Snowfall = true, SpawnOnCameraColumn = true, StartDelay = 1,
            ActivationBounds = new Box(3841, 513, 1247, 256),
            SustainBounds = new Box(3825, 497, 1279, 288),
            PresenceBounds = new Box(3521, 193, 1631, 640)
        }).Target;
        snow.Place();
        return snow;
    }

    private void ScanBuffaloColumn(int left)
    {
        engine.Camera.SetOrigin(left + 128, 700 + 128, false);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3SnowfallTakesTheLastControllerBeforeBothBuffaloLocks(bool limited)
    {
        // X3/02 rows 62..64 share an entering column. The two lock rectangles
        // have different origins but the same camera marker at (3968,896).
        var snow = PrepareBuffaloSnow(limited);
        var first = engine.AddCameraLockTrigger(new Box(3840, 952, 240, 72), [], new Vector(128, -56)).Target;
        var second = engine.AddCameraLockTrigger(new Box(3840, 768, 240, 183), [], new Vector(128, 128)).Target;
        for (int i = 0; i < 15; i++)
            engine.AddCameraLockTrigger(new Box(3808 + i, 800, 16, 16), [], Vector.NULL_VECTOR);
        ScanBuffaloColumn(3711);
        Assert.False(snow.Spawning || first.Spawning || second.Spawning);
        ScanBuffaloColumn(3712);
        Assert.True(snow.Spawning);
        Assert.Equal(limited ? 0x1E08 : 0, snow.CameraEventSlotAddress);
        Assert.Equal(!limited, first.Spawning);
        Assert.Equal(!limited, second.Spawning);
        Assert.Equal(0, first.CameraEventSlotAddress);
        Assert.Equal(0, second.CameraEventSlotAddress);
        if (!limited) Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    [Fact]
    public void X3SnowfallRetriesOnlyOnReentryAndReleasesItsControllerOutsidePresence()
    {
        var snow = PrepareBuffaloSnow(true);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3).Pool;
        for (int i = 0; i < 16; i++) Assert.True(slots.TryAllocate(5000 + i, out _));
        ScanBuffaloColumn(3711);
        ScanBuffaloColumn(3712);
        Assert.False(snow.Spawning);
        Assert.Equal(0, snow.CameraEventSlotAddress);
        slots.Release(5000, Vector.NULL_VECTOR);
        ScanBuffaloColumn(3712);
        Assert.False(snow.Spawning);
        ScanBuffaloColumn(3711);
        ScanBuffaloColumn(3712);
        Assert.True(snow.Spawning);
        Assert.Equal(0x1D18, snow.CameraEventSlotAddress);
        Assert.False(slots.HasFree);
        engine.CompleteGameplaySpawns();
        Assert.True(snow.Alive);
        // Waiting tests presence before activation at $03:C224.
        snow.Advance(3521, 700);
        Assert.False(slots.HasFree);
        snow.Advance(3520, 700);
        Assert.True(snow.MarkedToRemove);
        Assert.Equal(0, snow.CameraEventSlotAddress);
        Assert.Equal(1, slots.FreeCount);
    }

    private static string BuffaloSnowRom => Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3") ??
        Path.Combine(NativeLevelAnimationTests.Root, "XSharp/Assets/ROMs/ZeroIsJegue.mmx");

    private sealed class BuffaloSnowRomFactAttribute : FactAttribute
    {
        public BuffaloSnowRomFactAttribute()
        {
            if (!File.Exists(BuffaloSnowRom)) Skip = "Provide the supported X3 image to check the exported column.";
        }
    }

    [BuffaloSnowRomFact]
    public void X3SnowfallExportPreservesBuffaloColumnAdmissionOrder()
    {
        var writer = new LevelWriter();
        writer.Load(BuffaloSnowRom, 2);
        using var stream = new MemoryStream();
        writer.Save(stream, false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream);
        using var events = JsonDocument.Parse(archive.GetEntry("events/native.json")!.Open());
        using var rows = JsonDocument.Parse(archive.GetEntry("entities/entities.json")!.Open());
        var source = events.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("type").GetInt32() == 2 && e.GetProperty("x").GetInt32() == 3968 &&
                e.GetProperty("y").GetInt32() is 800 or 896)
            .Select(e => (Id: e.GetProperty("id").GetInt32(), Y: e.GetProperty("y").GetInt32())).ToArray();
        Assert.Equal(new[] { (3, 800), (0, 896), (0, 896) }, source);
        var exported = new List<(int Id, int Y)>();
        foreach (var row in rows.RootElement.EnumerateArray())
        {
            string? name = row.GetProperty("ClassName").GetString();
            if (name is not ("env_scrolling_overlay" or "trigger_camera_lock")) continue;
            var props = row.GetProperty("Properties");
            bool snow = name == "env_scrolling_overlay";
            var marker = snow ? JsonLevelLoader.Position(props.GetProperty("origin"))
                : JsonLevelLoader.Bounds(props.TryGetProperty("boundingBox", out var box) ? box : props.GetProperty("boudingBox")).Origin
                    + JsonLevelLoader.Position(props.GetProperty("CameraEntryOffset"));
            if (marker.X != 3968 || marker.Y.Floor() is not (800 or 896)) continue;
            if (snow)
            {
                Assert.True(props.GetProperty("Snowfall").GetBoolean());
                Assert.True(props.GetProperty("SpawnOnCameraColumn").GetBoolean());
            }
            exported.Add((snow ? 3 : 0, marker.Y.Floor()));
        }
        Assert.Equal(source, exported);
    }
}
