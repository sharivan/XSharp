using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(35, true, 0x1928)]
    [InlineData(38, true, 0x1628)]
    [InlineData(35, false, 0)]
    [InlineData(38, false, 0)]
    public void OceanPlacementWaitsForItsColumnAndUsesTheRightPool(int index, bool nativeSlots, int address)
    {
        PrepareOceanLevel(nativeSlots);
        engine.Content.RegisterModule(new X1ObjectsModule());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1SinkingShipController), typeof(X1WhirlpoolController) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var record = ocean.Value.Entries["events/native.json"][index];
        var position = new Vector(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32());
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 1;
        fixture["level.json"]["nativeControllers"] = true;
        fixture["events/native.json"] = new JsonArray(JsonNode.Parse(record.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var actor = Assert.Single(engine.Entities.Where(e => e is X1WhirlpoolController or X1SinkingShipController));
        Assert.Equal(position, actor.ProximitySpawnOrigin);
        int left = (position.X.Floor() & ~31) - 256;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(left + 127, position.Y.Floor(), false);
        scanner.OnCameraUpdated();
        Assert.False(actor.Alive || actor.Spawning);
        engine.Camera.SetOrigin(left + 128, position.Y.Floor(), false);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        if (actor is X1WhirlpoolController whirlpool)
        {
            Assert.Equal(0, whirlpool.NativeSlot);
            if (nativeSlots)
                Assert.Equal(1, engine.FindFreeX1SmallEffectSlot(31));
        }
        else Assert.Equal(address, actor.CameraEventSlotAddress);
        var pools = engine.Entities.OfType<SnesObjectPoolController>();
        if (nativeSlots)
            Assert.Contains(pools, pool => pool.StartAddress == address);
        else
            Assert.DoesNotContain(pools, pool => pool.StartAddress is 0x1628 or 0x1928 or 0x0E68);
    }
}
