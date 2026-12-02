using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-65, 0, true)] [InlineData(-64, 0, false)]
    [InlineData(319, 0, false)] [InlineData(320, 0, true)]
    [InlineData(0, -65, true)] [InlineData(0, -64, false)]
    [InlineData(0, 287, false)] [InlineData(0, 288, true)]
    public void LiftPlatformChecksNativeRetirementBoundsBeforeMoving(int x, int y, bool retire)
    {
        var platform = PrepareLiftPlatform(1);
        var helpers = PlatformThrusters(platform);
        var position = new Vector(engine.Camera.Left + x, engine.Camera.Top + y);
        platform.Origin = position;
        TickPlatformSprite(platform);
        Assert.Equal(position, platform.Origin); // First route update does not move.
        Assert.True(platform.KillOnOffscreen);
        Assert.Equal(retire, platform.MarkedToRemove);
        Assert.Equal(retire, platform.KilledOnOffscreen);
        Assert.All(helpers, helper => Assert.Equal(retire, helper.MarkedToRemove));
    }

    [Fact]
    public void LiftPlatformRetirementRearmsItsOriginalPlacementAndCreatesFreshThrustersOnColumnReentry()
    {
        var platform = PrepareLiftPlatform(1);
        var placement = platform.Origin;
        platform.Place();
        Assert.True(platform.SpawnOnCameraColumn);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        var oldHelpers = PlatformThrusters(platform);
        platform.Origin += new Vector(1000, 0);
        TickPlatformSprite(platform);
        Assert.True(platform.KilledOnOffscreen);
        foreach (var helper in oldHelpers) FinishRemoval(helper);
        FinishRemoval(platform);
        Assert.Contains(platform, engine.Entities);
        Assert.Equal(placement, platform.Origin);
        Assert.False(platform.Alive);

        // Move right past the event, then bring its original column back in
        // from the left. The live/death position is not its spawn position.
        engine.Camera.SetOrigin(448, 160, false); scanner.OnCameraUpdated();
        Assert.False(platform.Spawning);
        engine.Camera.SetOrigin(384, 160, false); scanner.OnCameraUpdated();
        Assert.True(platform.Spawning, $"camera={engine.Camera.Left},{engine.Camera.Top}, placement={platform.Origin}, near={platform.SpawnOnNear}, column={platform.SpawnOnCameraColumn}, gate={platform.CanSpawnFromProximity()}");
        FinishSpawn(platform);
        var newHelpers = PlatformThrusters(platform);
        Assert.Equal(3, newHelpers.Length);
        foreach (var helper in newHelpers) FinishSpawn(helper);
        Assert.All(newHelpers, helper => Assert.True(helper.Alive));
        Assert.Equal(placement, platform.Origin);
        Assert.False(platform.KilledOnOffscreen);
        TickPlatformSprite(platform); TickPlatformSprite(platform);
        Assert.Equal(placement + new Vector(1.5, 0), platform.Origin);
    }

    [Fact]
    public void AuthoredPersistentPlatformCanDisableDistanceRetirement()
    {
        var platform = PrepareLiftPlatform(1);
        platform.KillOnOffscreen = false;
        platform.Origin += new Vector(1000, 0);
        TickPlatformSprite(platform);
        Assert.False(platform.MarkedToRemove);
        Assert.All(PlatformThrusters(platform), helper => Assert.False(helper.MarkedToRemove));
    }
}
