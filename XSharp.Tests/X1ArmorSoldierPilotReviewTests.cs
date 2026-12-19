using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(99, Direction.LEFT, 81, -3)]
    [InlineData(100, Direction.RIGHT, 119, 3)]
    public void X1ArmorSoldierPilotLaunchesFromIntegerCoordinatesWithVelocityAlreadyStored(
        int playerX, Direction facing, int muzzleX, int speed)
    {
        PrepareArmorContent();
        var player = Target();
        var pilot = (ArmorSoldierPilot) Spawn(typeof(ArmorSoldierPilot));
        pilot.Origin = (100.75, 100.5);
        player.Origin = (playerX + 0.25, 150);

        // $83:CB05 faces right on equal integer X even if the player's fraction is smaller.
        TickFootGunner(pilot);
        Assert.Equal(0x14, pilot.NativeState);
        Assert.Equal(facing, pilot.Direction);
        Assert.Equal(56, pilot.CurrentAnimation.CurrentFrame);
        player.Origin = (speed > 0 ? 50 : 150, 150);
        for (int tick = 2; tick <= 8; tick++)
            TickFootGunner(pilot);
        Assert.Equal(57, pilot.CurrentAnimation.CurrentFrame);
        Assert.Empty(FootGunnerShots());

        TickFootGunner(pilot);
        var shot = Assert.Single(FootGunnerShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        var muzzle = new Vector(muzzleX, 93);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(facing, shot.Direction);
        Assert.Equal(new Vector(speed, 0), shot.Velocity);
        Assert.Equal((FixedSingle) 10, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 8, shot.Hitbox.Height);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal(55, shot.CurrentAnimation.CurrentFrame);
        TickFootGunner(shot);
        Assert.Equal(muzzle + (speed, 0), shot.Origin);
        Assert.Equal(new Vector(speed, 0), shot.Velocity);
    }

    [Fact]
    public void X1ArmorSoldierPilotSamplesFacingAgainOnlyAfterSixtyRecoveryUpdates()
    {
        PrepareArmorContent();
        var player = Target();
        var pilot = (ArmorSoldierPilot) Spawn(typeof(ArmorSoldierPilot));
        pilot.Origin = (100.75, 100.5);
        player.Origin = (50, 150);
        for (int tick = 1; tick <= 16; tick++)
            TickFootGunner(pilot);
        Assert.Single(FootGunnerShots());
        Assert.Equal(57, pilot.CurrentAnimation.CurrentFrame);

        player.Origin = (100.25, 150);
        for (int tick = 17; tick <= 76; tick++)
        {
            TickFootGunner(pilot);
            Assert.Equal(50, pilot.CurrentAnimation.CurrentFrame);
            Assert.Equal(Direction.LEFT, pilot.Direction);
        }
        TickFootGunner(pilot);
        Assert.Equal(Direction.RIGHT, pilot.Direction);
        Assert.Equal(56, pilot.CurrentAnimation.CurrentFrame);
        for (int tick = 78; tick <= 84; tick++)
            TickFootGunner(pilot);
        Assert.Single(FootGunnerShots());
        TickFootGunner(pilot);
        var shots = FootGunnerShots().ToArray();
        Assert.Equal(2, shots.Length);
        Assert.Contains(shots, shot => shot.Origin == new Vector(119, 93));
    }

    private IEnumerable<ContentEnemy> FootGunnerShots() =>
        engine.Entities.OfType<ContentEnemy>().Where(e => e.GetType().Name == "ArmorSoldierShot");

    private static void TickFootGunner(ContentEnemy actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }
}
