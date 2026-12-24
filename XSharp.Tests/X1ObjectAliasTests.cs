using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("func_bk_elevator", 0x3D, true, typeof(BoomerKuwangerElevator))]
    [InlineData("vehicle_minecart", 0x2B, true, typeof(MineCart))]
    [InlineData("func_bk_elevator", 0x3D, false, typeof(XSharp.Engine.Entities.Objects.BKElevator))]
    [InlineData("vehicle_minecart", 0x2B, false, typeof(XSharp.Engine.Entities.Enemies.MineCart))]
    public void X1ObjectAliasUsesTheSameFactoryAsTheNumericPlacement(string alias, int id, bool installModule, Type expected)
    {
        PrepareEventSpawning();
        if (installModule)
        {
            engine.Content.RegisterModule(new X1ObjectsModule());
            if (id == 0x3D)
                PrepareFacingSprite<BoomerKuwangerElevator>(BoomerKuwangerElevator.Data.Key, "Original", 1);
            else
                PrepareFacingSprite<MineCart>(MineCart.Data.Key, "Original", MineCart.Data.Art.Frames.Length);
        }

        const ushort subtype = 3;
        var numeric = engine.AddObjectEvent((ushort)id, subtype, (640, 512));
        Assert.IsType(expected, numeric);

        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
        {
            ClassName = alias,
            Properties = new { origin = new { x = 800, y = 640 }, subid = subtype }
        }));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var action in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) action(engine);

        var named = Assert.Single(engine.Entities.OfType<Sprite>(), actor => actor.MapClassName == alias);
        Assert.IsType(expected, named);
        Assert.Equal(new Vector(800, 640), named.Origin);
        Assert.Equal(named.Origin, named.ProximitySpawnOrigin);
        Assert.True(named.SpawnOnNear);
        Assert.True(named.SpawnOnCameraColumn);
        Assert.False(named.Alive || named.Spawning);
        if (installModule)
            Assert.Equal(subtype, Assert.IsAssignableFrom<OriginalObjectSprite>(named).Subtype);
    }
}
