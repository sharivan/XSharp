using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private ContentObjectSlotPool PrepareForegroundEdits()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        foreach (var type in new[] { typeof(X1ForegroundEdit), typeof(MapPatch), typeof(ColumnPlacementProbe) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        return CameraEventSpawner.X1EventSlots(engine).Pool;
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(15, 2)]
    public void X1ForegroundEditUsesFirstFreeEventAndRetainsOnlyItsWrittenBytes(int occupied, int patch)
    {
        var pool = PrepareForegroundEdits();
        for (int i = 0; i < occupied; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        Assert.True(pool.TryAllocate(2000, out var prior));
        pool.WriteRetainedWord(2000, 0x0C, 0xFA91);
        pool.Release(2000, (3.25, 6.75));
        int calls = 0;
        X1ForegroundEdit.Request((byte)patch, (548.75, 401.5), () => ++calls);
        var edit = Assert.Single(engine.Entities.OfType<X1ForegroundEdit>());
        Assert.True(edit.Spawning);
        Assert.Equal(prior.Address, edit.CameraEventSlotAddress);
        Assert.Equal(15 - occupied, pool.FreeCount);
        Assert.Equal(new Vector(548, 401), edit.Origin);
        Assert.Equal(1, calls);

        engine.AdvanceEntityControllers(false);
        Assert.True(edit.Alive);
        engine.NotifyCameraUpdated();
        foreach (int _ in Enumerable.Range(0, 2))
        {
            var diagnostic = JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X1, edit));
            Assert.Equal(1, diagnostic.GetProperty("phase").GetInt32());
            Assert.Equal(0, diagnostic.GetProperty("mode").GetInt32());
            Assert.Equal(patch, diagnostic.GetProperty("patch").GetInt32());
            Assert.True(pool.TryGetOwnedSlot(edit.Index, out var slot));
            Assert.Equal(prior.Address, slot.Address);
        }

        engine.NotifyCameraUpdated();
        Assert.Equal(1, calls);
        Assert.Equal(16 - occupied, pool.FreeCount);
        Assert.DoesNotContain(edit, engine.Entities.OfType<X1ForegroundEdit>());
        var retained = pool.VacantRecord(occupied).ToArray();
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0x40, 0x24, 2, 0xC0, 0x91, 1, 0x1B, 0,
            (byte)patch, 0xFA, 0, 0 }, retained);
        Assert.True(pool.TryAllocate(2001, out var next));
        Assert.Equal(prior.Address, next.Address);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1ForegroundEditMakesRoomForAnEnteringColumnOnlyOnItsSecondVisit(bool finishing)
    {
        var region = PrepareIntroLocks()[0];
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.spawnedEntities.Remove(scanner);
        FinishSpawn(scanner);
        var type = typeof(X1ForegroundEdit);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var pool = CameraEventSpawner.X1EventSlots(engine).Pool;
        // The highway light owns the first slot. Leave just one for the edit.
        Assert.Equal(15, pool.FreeCount);
        for (int i = 0; i < 14; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));

        int left = region.ProximitySpawnOrigin.X.Floor() - 256;
        engine.Camera.SetOrigin(left - 1 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(region.Spawning);

        X1ForegroundEdit.Request(1, (left, 320), () => { });
        var edit = Assert.Single(engine.Entities.OfType<X1ForegroundEdit>());
        ushort address = edit.CameraEventSlotAddress;
        engine.spawnedEntities.Remove(edit);
        FinishSpawn(edit);
        if (finishing)
            engine.NotifyCameraUpdated();
        Assert.True(edit.Alive);
        Assert.Equal(0, pool.FreeCount);

        // $80:D39B runs before $80:9119, even if the scanner spawned first.
        engine.Camera.SetOrigin(left + 128, 256 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.Equal(finishing, region.Spawning);
        Assert.Equal(!finishing, edit.Alive);
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(address, finishing ? region.CameraEventSlotAddress : edit.CameraEventSlotAddress);
    }

    [Fact]
    public void X1ForegroundEditDoesNotQueueADeferredRetryWhenThePoolIsFull()
    {
        var pool = PrepareForegroundEdits();
        for (int i = 0; i < 16; i++)
            Assert.True(pool.TryAllocate(900 + i, out _));
        int calls = 0;
        X1ForegroundEdit.Request(1, (108, 202), () => ++calls);
        Assert.Empty(engine.Entities.OfType<X1ForegroundEdit>());
        Assert.Equal(0, calls);
        pool.Release(908, (2, 2));
        engine.NotifyCameraUpdated();
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(0, calls);
        X1ForegroundEdit.Request(2, (116, 44), () => ++calls);
        Assert.Equal(1, calls);
        Assert.Equal(0x1D88, Assert.Single(engine.Entities.OfType<X1ForegroundEdit>()).CameraEventSlotAddress);
    }

    [Fact]
    public void X1ForegroundEditKeepsUnboundedContentOnItsDirectPath()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = false;
        int calls = 0;
        X1ForegroundEdit.Request(2, (17, 18), () => ++calls);
        Assert.Equal(1, calls);
        Assert.Empty(engine.Entities.OfType<X1ForegroundEdit>());
        Assert.Empty(engine.Entities.OfType<SnesObjectPoolController>());
    }

    [Fact]
    public void X1ForegroundEditReappliesOnlyTheOriginalImmediateMapCommandAfterSourceRetires()
    {
        var pool = PrepareForegroundEdits();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var grid = engine.World.ForegroundLayout;
        var floor = grid.AddMap(CollisionData.SOLID);
        var air = grid.AddMap(CollisionData.NONE);
        Entity source = engine.Entities.Create<ColumnPlacementProbe>().Target;
        source.TargetName = "emitter";
        MapPatch CreateMap(string name, int x)
        {
            MapPatch map = engine.Entities.Create<MapPatch>().Target;
            map.TargetName = name;
            map.Origin = (x, 33);
            map.ReplacementTilemap = "";
            map.MapReplacements = $"0,0,{floor.ID}";
            map.Spawn();
            engine.spawnedEntities.Remove(map);
            FinishSpawn(map);
            return map;
        }
        var edit = CreateMap("scene", 32);
        CreateMap("other", 96);
        source.Spawn();
        engine.spawnedEntities.Remove(source);
        FinishSpawn(source);
        var io = engine.LevelOutputs;
        io.Configure([
            new(Guid.NewGuid(), "emitter", "OnUser1", "scene", "ApplyWithXOffset", "16"),
            new(Guid.NewGuid(), "emitter", "OnUser2", "other", "Apply")
        ]);
        io.Bind();
        X1ForegroundEdit.Request(2, (48, 32), () => source.FireUser1());
        source.FireUser2();
        source.Kill();
        engine.removedEntities.Remove(source);
        FinishRemoval(source);

        engine.AdvanceEntityControllers(false);
        engine.NotifyCameraUpdated();
        io.DrainAfterControllers();
        Assert.Same(floor, grid.GetMapFrom((48, 32)));
        Assert.Same(floor, grid.GetMapFrom((96, 32)));
        Assert.Equal(15, pool.FreeCount);
        edit.MapReplacements = $"0,0,{air.ID}";
        grid.SetMapLocal((48, 32), air);
        grid.SetMapLocal((96, 32), air);

        engine.NotifyCameraUpdated();
        Assert.Same(floor, grid.GetMapFrom((48, 32)));
        Assert.Same(air, grid.GetMapFrom((96, 32)));
        Assert.Equal(16, pool.FreeCount);
        grid.SetMapLocal((48, 32), air);
        engine.NotifyCameraUpdated();
        Assert.Same(air, grid.GetMapFrom((48, 32)));
    }
}
