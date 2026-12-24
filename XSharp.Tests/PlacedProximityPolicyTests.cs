using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2PlacedAclandaHonorsTheAuthoredCameraSideInBothSlotModes(bool nativeSlots, bool movingRight)
    {
        PrepareX2CameraPool(nativeSlots);
        PrepareFacingSprite<Aclanda>("Aclanda", "Original", AclandaSpriteFrames.Frames.Length);
        Target();
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        var layout = fixture["layouts/layouts.json"][0]!;
        layout["width"] = 3;
        layout["scenes"] = JsonNode.Parse("[[0,0,0]]");
        fixture["entities/entities.json"] = JsonNode.Parse("""
            [
              {"ClassName":"enemy_aclanda","Properties":{
                "origin":{"x":304,"y":96},"SpawnOnlyOnDirection":"LEFT, BOTH_VERTICAL"}},
              {"ClassName":"original_object","Properties":{
                "game":"X2","id":91,"subid":0,"origin":{"x":304,"y":176},
                "SpawnOnlyOnDirection":"RIGHT, BOTH_VERTICAL"}}
            ]
            """)!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var apply in LevelEntityLoader.Prepare(package))
            apply(engine);

        var bodies = engine.Entities.OfType<Aclanda>().ToArray();
        var left = Assert.Single(bodies, body => body.Origin.Y == 96);
        var right = Assert.Single(bodies, body => body.Origin.Y == 176);
        Assert.Equal(Direction.LEFT | Direction.BOTH_VERTICAL, left.SpawnOnlyOnDirection);
        Assert.Equal(Direction.RIGHT | Direction.BOTH_VERTICAL, right.SpawnOnlyOnDirection);

        // Bootstrap beyond column 288, then expose it from the chosen side.
        engine.Camera.SetOrigin(movingRight ? 128 : 480, 128, false);
        engine.CompleteGameplaySpawns();
        engine.NotifyCameraUpdated();
        engine.Camera.SetOrigin(movingRight ? 159 : 448, 128, false);
        engine.NotifyCameraUpdated();
        Assert.All(bodies, body => Assert.False(body.Alive || body.Spawning));
        engine.Camera.SetOrigin(movingRight ? 160 : 447, 128, false);
        var admitted = movingRight ? right : left;
        var blocked = movingRight ? left : right;
        Assert.True(admitted.CanSpawnFromProximity());
        Assert.False(blocked.CanSpawnFromProximity());
        engine.NotifyCameraUpdated();
        Assert.True(admitted.Spawning);
        Assert.False(blocked.Spawning);
        Assert.Equal(nativeSlots ? 0x0D18 : 0, admitted.NativeSlotAddress);
        Assert.Equal(0, blocked.NativeSlotAddress);

        engine.CompleteGameplaySpawns();
        Assert.True(admitted.Alive);
        Assert.False(blocked.Alive);
        var head = Assert.Single(engine.Entities.OfType<Aclanda>(), actor => actor.IsHead);
        Assert.Same(admitted, head.BodyOwner);
    }
}
