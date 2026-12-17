using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class OverlapLock : CameraLockTrigger
    {
        public Player Actor { get; set; }
        protected override void OnFrame()
        {
            if (Hitbox.Contains(Actor.Origin)) OnStartTrigger(Actor);
        }
    }

    [Theory]
    [InlineData(0x1D18, 0x1D28, 1792)]
    [InlineData(0x1D28, 0x1D18, 2304)]
    [InlineData(0, 0, 1792)]
    public void X3CameraOverlapUsesSlotOrderAfterReuse(ushort wideSlot, ushort narrowSlot, int right)
    {
        PrepareX3Locks();
        engine.Camera.SetOrigin(1664, 560, false);
        engine.CameraConstraintsBox = new Box(0, 0, 4096, 2048);
        Player player = engine.Entities.Create<Player>(new { Origin = new Vector(1600, 576) });
        player.Alive = true;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(OverlapLock).AssemblyQualifiedName!] =
            new(typeof(OverlapLock)) { Called = true };
        Set("cameraConstraints", new List<Vector>());
        int entries = 0;
        CameraLockTrigger AddLock(Box bounds, int maximum, ushort slot)
        {
            var trigger = engine.Entities.Create<OverlapLock>(new { bounds.Origin, Hitbox = bounds }).Target;
            trigger.Actor = player;
            trigger.Spawn();
            trigger.StartTriggerEvent += (_, actor) => { if (actor == player) entries++; };
            trigger.MinimumY = 256;
            trigger.MaximumY = 736;
            trigger.MaximumX = maximum;
            trigger.CameraEventSlotAddress = slot;
            engine.spawnedEntities.Remove(trigger);
            FinishSpawn(trigger);
            trigger.PreThink();
            return trigger;
        }
        // X3/01. Only the wide region writes the left edge.
        var wide = AddLock(new Box(1568, 432, 128, 272), 2304, wideSlot);
        wide.MinimumX = 1280;
        AddLock(new Box(1568, 512, 96, 192), 1792, narrowSlot);
        engine.AdvanceEntityControllers(false);
        Assert.Equal(2, entries);
        Assert.Equal(1280, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(right, engine.CameraConstraintsBox.Right.Floor());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    public void X3DiagonalScanReservesHorizontalColumnBeforeVerticalStrip(int occupied)
    {
        PrepareX3Locks();
        CameraLockTrigger Place(int x, int y) =>
            engine.AddCameraLockTrigger(new Box(x, y, 32, 32), [], Vector.NULL_VECTOR).Target;
        var vertical = Place(64, 260);
        var horizontal = Place(288, 245);
        var sameColumn = Place(289, 200);
        for (int i = 0; i < occupied; i++) Place(100 + i, 128);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.False(vertical.Spawning || horizontal.Spawning || sameColumn.Spawning);
        engine.Camera.SetOrigin(160, 129, false);
        scanner.OnCameraUpdated();
        Assert.Equal(0x1D18 + occupied * 16, horizontal.CameraEventSlotAddress);
        Assert.Equal(occupied == 0 ? 0x1D28 : 0, sameColumn.CameraEventSlotAddress);
        Assert.Equal(occupied == 0 ? 0x1D38 : 0, vertical.CameraEventSlotAddress);
    }

    [Fact]
    public void X3CameraTerrainEntranceFollowsFourLocksInTheSameColumn()
    {
        static string DirectoryOfTest([System.Runtime.CompilerServices.CallerFilePath] string source = "") =>
            Path.GetDirectoryName(source)!;
        using var file = File.OpenRead(Path.Combine(DirectoryOfTest(), "../XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel"));
        using var zip = new System.IO.Compression.ZipArchive(file);
        using var stream = zip.GetEntry("entities/entities.json")!.Open();
        using var entries = JsonDocument.Parse(stream);
        PrepareX3Locks(entries.RootElement.EnumerateArray().Where(row =>
            row.GetProperty("ClassName").GetString() is "trigger_camera_lock" or "logic_camera_group"));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(1151 + 128, 660 + 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(1152 + 128, 660 + 128, false);
        scanner.OnCameraUpdated();
        var column = engine.Entities.Where(e => e.Spawning && e.Origin.X == 1408)
            .OrderBy(e => e.CameraEventSlotAddress).ToArray();
        Assert.Equal(5, column.Length);
        Assert.Equal(new[] { 736, 992 }, column.Take(2).Select(e => Assert.IsType<CameraLockTrigger>(e).MaximumY!.Value.Floor()));
        Assert.Equal(new[] { 512, 768 }, column.Skip(2).Take(2).Select(e => Assert.IsType<CameraLockTrigger>(e).MinimumY!.Value.Floor()));
        Assert.IsType<CameraGroup>(column[4]);
        Assert.Equal(0x1D58, column[4].CameraEventSlotAddress);
    }

    private void PrepareX3Locks(IEnumerable<JsonElement>? rows = null)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        foreach (var type in new[] { typeof(CameraLockTrigger), typeof(CameraGroup), typeof(ChangeDynamicPropertyTrigger) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = "trigger_camera_lock",
            Properties = new
            {
                boundingBox = new { origin = new { x = 200, y = 96 }, mins = new { x = 0, y = 0 }, maxs = new { x = 120, y = 64 } },
                extensions = Array.Empty<object>(), MinimumY = 32, CameraEntryOffset = new { x = 120, y = 32 }
            }
        }));
        if (rows != null)
        {
            var entities = fixture["entities/entities.json"].AsArray();
            entities.Clear();
            foreach (var row in rows) entities.Add(JsonSerializer.SerializeToNode(row));
        }
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var action in LevelEntityLoader.Prepare(package)) action(engine);
    }

    [Theory]
    [InlineData(-119, 0, false)]
    [InlineData(-120, 0, true)]
    [InlineData(64, -223, false)]
    [InlineData(64, -224, true)]
    [InlineData(384, 0, false)]
    [InlineData(385, 0, true)]
    [InlineData(64, 224, false)]
    [InlineData(64, 225, true)]
    public void X3CameraLockUsesEntryPointForAdmissionAndWholeRegionForRetirement(int left, int top, bool retire)
    {
        PrepareX3Locks();
        var region = Assert.Single(engine.Entities.OfType<CameraLockTrigger>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.False(region.Spawning);
        engine.Camera.SetOrigin(192, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(region.Spawning);
        FinishSpawn(region);
        Assert.Equal(new Vector(320, 128), region.Origin);
        Assert.Equal(new Vector(260, 128), region.Hitbox.Center);
        Assert.Equal(0x1D18, region.CameraEventSlotAddress);
        engine.Camera.SetOrigin(left + 128, top + 128, false);
        region.PreThink();
        region.DoFrame();
        Assert.Equal(retire, region.MarkedToRemove);
        Assert.Equal(retire ? 0 : 0x1D18, region.CameraEventSlotAddress);
        if (!retire) return;
        FinishRemoval(region);
        engine.Camera.SetOrigin(128, 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(192, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(region.Spawning);
        FinishSpawn(region);
        Assert.Equal(new Vector(260, 128), region.Hitbox.Center);
    }

    [Fact]
    public void X3CameraSplittersAndTerrainCompeteWithLocksOnlyInTheSmallEventPool()
    {
        PrepareX3Locks();
        var region = Assert.Single(engine.Entities.OfType<CameraLockTrigger>());
        var resident = engine.AddCameraLockTrigger(new Box(0, 0, 120, 64), []).Target;
        Assert.True(resident.Spawning);
        var splitters = Enumerable.Range(0, 15).Select(i => engine.AddChangeDynamicPropertyTrigger(
            (60 + i, 128), DynamicProperty.PALETTE, 1, 0, SplitterTriggerOrientation.VERTICAL, true).Target).ToArray();
        var group = engine.Entities.Create<CameraGroup>(new { Origin = new Vector(96, 128), Members = "wall" }).Target;
        group.Place();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(group.Spawning);
        Assert.All(splitters, s => Assert.True(s.Spawning));
        Assert.Equal(0, resident.CameraEventSlotAddress);
        engine.Camera.SetOrigin(192, 128, false);
        scanner.OnCameraUpdated();
        Assert.False(region.Spawning);
        group.Kill();
        engine.Camera.SetOrigin(128, 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(192, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(region.Spawning);
    }
}
