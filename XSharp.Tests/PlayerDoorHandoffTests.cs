using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", true)]
    [InlineData("x1-strict", false)]
    [InlineData("x2", true)]
    [InlineData("x3", false)]
    public void GroundedDoorHandoffStandsAsClosingStartsAndNeverSlides(string profile, bool dash)
    {
        var player = SolidPlayer(profile);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.World.ForegroundLayout.AddMap((128, 144), CollisionData.SOLID);
        if (dash) player.Dash(Direction.RIGHT);
        else player.Walk(Direction.RIGHT);
        player.Origin = (136, 127);
        player.Velocity = (3, 0);
        Assert.True(player.HasFloorContact);
        var origin = player.Origin;
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        player.BeginDoorLanding();
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        player.StopBossDoorCrossing();
        player.RestoreDoorControllerSpeed((3, 0));
        player.InputLocked = false;
        for (int i = 0; i < 3; i++)
        {
            player.Tick(Keys.NONE);
            Assert.True(player.Standing);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }
    }

    [Fact]
    public void FinalDoorWithoutARegisteredEncounterReturnsControl()
    {
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity>());
        var door = new BossDoor { StartBossBattle = true };
        typeof(BossDoor).GetField("crossing", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(door, true);
        player.StartBossDoorCrossing();
        player.InputLocked = true;
        player.Invincible = true;
        player.BeginDoorLanding();

        door.OnEndClosing();

        Assert.False(engine.BossBattle);
        Assert.False(engine.BossIntroducing);
        Assert.False(player.CrossingBossDoor);
        Assert.False(player.InputLocked);
        Assert.False(player.Invincible);
        Assert.Same(player, engine.Camera.FocusOn);
    }

    [Theory]
    [InlineData("legacy", true)]
    [InlineData("x1-strict", false)]
    [InlineData("x2", false)]
    [InlineData("x3", true)]
    public void ClosingDoorDropsTheEntryPoseAndDoesNotCarryHorizontalMotion(string profile, bool dash)
    {
        var player = SolidPlayer(profile);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        if (dash) player.Dash(Direction.RIGHT);
        else player.Walk(Direction.RIGHT);
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        var door = new BossDoor();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BossDoor).GetField("crossing", flags)!.SetValue(door, true);
        typeof(BossDoor).GetField("entryVelocity", flags)!.SetValue(door, new Vector(3, -2));
        player.StartBossDoorCrossing();
        player.InputLocked = true;
        player.Velocity = (1, -2);
        player.BeginDoorLanding();
        player.Tick(Keys.NONE);
        Assert.False(player.Shooting);
        Assert.True(player.Falling);
        door.OnEndClosing();
        Assert.True(player.Falling);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(Vector.NULL_VECTOR, player.DoorMotion);
    }
}
