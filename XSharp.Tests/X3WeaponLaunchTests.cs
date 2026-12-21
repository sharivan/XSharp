using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(BaseEngine.TornadoFangWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.TornadoFangWeaponId, Direction.LEFT)]
    [InlineData(BaseEngine.FrostShieldWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.FrostShieldWeaponId, Direction.LEFT)]
    [InlineData(BaseEngine.GravityWellWeaponId, Direction.RIGHT)]
    [InlineData(BaseEngine.GravityWellWeaponId, Direction.LEFT)]
    public void X3LaunchUsesIntegratedCoordinatesAndRetainsSlotFractions(string id, Direction direction)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = id switch
        {
            BaseEngine.TornadoFangWeaponId => PrepareTornadoFang(),
            BaseEngine.FrostShieldWeaponId => PrepareFrostShield(),
            _ => PrepareGravityHost()
        };
        ImportX3WeaponSlots([[0, 0, 0, 0, 0, 0, 128, 64]]);
        // Extend the four-tick test sheet to include the second falling pose.
        player.SpriteSheet.GetFrameSequence("Falling").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4, false);
        player.Origin = (100.875, 100.75);
        player.SetFiringPose(PlayerState.FALL, direction, 0);
        player.Velocity = (0, 4);
        Assert.True(id == BaseEngine.GravityWellWeaponId
            ? engine.FireGravityWell(player, false)
            : engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<Weapon>().Where(w => w.Spawning));
        player.Tick(Keys.NONE);
        Assert.True(player.RequestedPhysicsOrigin.Y >= 104);
        // The input reserved a slot before the player reached the last
        // falling cell. $01:8BA0 reads the new image (36), not the old one.
        player.SetFiringPose(PlayerState.FALL, direction, 4);
        Assert.Equal(36, player.X3ArmGunPose);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector expected = player.RequestedPhysicsOrigin.RoundToFloor()
            + new Vector(direction == Direction.RIGHT ? 23 : -23, -7) + new Vector(0.5, 0.25);
        Assert.Equal(expected, shot.Origin);
        Assert.Equal(direction, shot.Direction);
    }
}
