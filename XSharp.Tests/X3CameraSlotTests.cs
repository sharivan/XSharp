using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3CameraEnemiesAndTerrainShareCapacityAndSkipFailedAllocations(bool bounded)
    {
        PrepareEventSpawning();
        foreach (var type in new[] { typeof(Breakable), typeof(CameraGroup) })
            Get<Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        engine.UseOriginalObjectSlots = bounded;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.Camera.SetOrigin(128, 128, false);
        var actors = Enumerable.Range(0, 16).Select(i =>
        {
            var actor = engine.Entities.Create<Breakable>(new { Origin = new Vector(50 + i, 128) }).Target;
            actor.Place();
            return actor;
        }).ToArray();
        Breakable Block(string name)
        {
            var block = engine.Entities.Create<Breakable>(new { Origin = new Vector(160, 128), SpawnWithGroup = true }).Target;
            block.TargetName = name;
            block.Place(false);
            return block;
        }
        var missed = Block("first");
        var next = Block("second");
        var entrance = engine.Entities.Create<CameraGroup>(new
        {
            Origin = new Vector(180, 128), Members = "first,second", MinimumScrollX = 0, MaximumScrollX = 320
        }).Target;
        entrance.Place();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.Equal(bounded ? 15 : 16, actors.Count(a => a.Spawning));
        Assert.Equal(bounded ? 0x0D18 : 0, actors[0].CameraEventSlotAddress);
        Assert.False(missed.Spawning || next.Spawning);
        Assert.True(entrance.Spawning);
        Assert.Equal(bounded ? 0x1D18 : 0, entrance.CameraEventSlotAddress);
        FinishSpawn(entrance);
        void Tick()
        {
            entrance.PreThink();
            entrance.DoFrame();
            entrance.PostThink();
        }
        Tick();
        Assert.Equal(!bounded, missed.Spawning);
        actors[0].Origin = (50.5, 128.75);
        actors[0].Kill();
        Tick();
        Assert.True(next.Spawning);
        Assert.Equal(bounded ? 0x0D18 : 0, next.CameraEventSlotAddress);
        FinishSpawn(next);
        Assert.Equal(bounded ? new Vector(160.5, 128.75) : new Vector(160, 128), next.Origin);
        Assert.Equal(!bounded, missed.Spawning);
        engine.Camera.SetOrigin(448, 128, false);
        Tick();
        Assert.False(next.MarkedToRemove);
        Tick();
        Assert.True(next.MarkedToRemove);
        Assert.Equal(0, next.CameraEventSlotAddress);
        Assert.True(entrance.MarkedToRemove);
        Assert.Equal(0, entrance.CameraEventSlotAddress);
    }
}
