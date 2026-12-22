using XSharp.Enemies.X3;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(18, 25, true)]
    [InlineData(-18, -25, true)]
    [InlineData(19, 0, false)]
    [InlineData(-19, 0, false)]
    [InlineData(0, 26, false)]
    [InlineData(0, -26, false)]
    public void WallShockChecksInclusiveContactAtIntegerOrigins(int dx, int dy, bool hit)
    {
        Prepare(typeof(WallShock));
        var player = CreateX3ContactTarget();
        var actor = (WallShock)Spawn(typeof(WallShock));
        player.Origin = actor.Origin + (dx, dy) + new Vector(FixedSingle.FromSubpixels(255), FixedSingle.FromSubpixels(255));
        TickWallShock(actor);
        if (hit) Assert.Equal(2, Assert.Single(player.Contacts));
        else Assert.Empty(player.Contacts);
        Assert.Equal(new Box(actor.Origin + (0, -1), (-12, -11), (12, 11)), actor.Hitbox);
        Assert.True(actor.IgnoreShots);
        Assert.True(actor.OwnsWeaponCollisionPass);
    }

    [Fact]
    public void WallShockAppliesContactOnceAfterMotionAndHonorsContactSwitches()
    {
        Prepare(typeof(WallShock));
        var player = CreateX3ContactTarget();
        var actor = (WallShock)Spawn(typeof(WallShock));
        player.Origin = actor.Origin + (0, 26);
        TickWallShock(actor);
        Assert.Empty(player.Contacts);
        TickWallShock(actor);
        Assert.Equal(2, Assert.Single(player.Contacts));
        TickWallShock(actor);
        Assert.Equal(2, player.Contacts.Count);
        player.CheckTouchingEntities = false;
        TickWallShock(actor);
        player.CheckTouchingEntities = true;
        actor.CheckTouchingEntities = false;
        TickWallShock(actor);
        Assert.Equal(2, player.Contacts.Count);
    }

    [Fact]
    public void WallShockSamplesVisibilityBeforeMotionAndKeepsPatrollingOutsideTheDrawWindow()
    {
        Prepare(typeof(WallShock));
        var player = CreateX3ContactTarget();
        var actor = SpawnWallShockAt((100, 255));
        engine.Camera.SetOrigin((128, 128), false);
        Assert.Equal(Vector.NULL_VECTOR, engine.WorldCameraLeftTop);
        player.Origin = (100, 260);
        TickWallShock(actor);
        TickWallShock(actor);
        Assert.Equal(256, actor.Origin.Y.Floor());
        Assert.True(actor.Visible);
        Assert.Equal(2, player.Contacts.Count);
        TickWallShock(actor);
        Assert.False(actor.Visible);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(257, actor.Origin.Y.Floor());
        Assert.Equal(2, player.Contacts.Count);
        engine.Camera.SetOrigin((128, 130), false);
        TickWallShock(actor);
        Assert.True(actor.Visible);
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, player.Contacts.Count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void WallShockReversesAtThePatrolLimitWithoutRestartingItsPoseLoop(int sign)
    {
        Prepare(typeof(WallShock));
        var player = Target();
        var actor = (WallShock)Spawn(typeof(WallShock));
        player.Origin = actor.Origin + (0, 20 * sign);
        var origin = actor.Origin;
        int[] frames = [0, 4, 1, 4, 2, 4, 3]; // $3F:A0EA, two ticks each.
        for (int update = 1; update <= 38; update++)
        {
            TickWallShock(actor);
            int steps = update <= 37 ? update - 1 : 35;
            Assert.Equal(origin + (0, FixedSingle.FromSubpixels(steps * sign * 288)), actor.Origin);
            Assert.Equal(FixedSingle.FromSubpixels((update <= 37 ? sign : -sign) * 288), actor.Velocity.Y);
            Assert.Equal(frames[update / 2 % frames.Length], actor.CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void WallShockHitsOnlyTheMountedChimeraDuringItsOwnSubmittedPass()
    {
        PrepareEventSpawning();
        Prepare(typeof(WallShock));
        PrepareRideArmor();
        var player = CreateX3ContactTarget();
        var actor = SpawnWallShockAt((100, 100));
        var vehicle = engine.Entities.Create<ChimeraRideArmor>().Target;
        vehicle.Spawn();
        FinishSpawn(vehicle);
        Assert.True(vehicle.DeployAtStation(player, RideArmorModels.Chimera, (127, 100)));
        vehicle.StationHeld = false;

        // The vehicle's earlier sweep must not hit at the shared edge.
        vehicle.PostThink();
        Assert.Equal(32, vehicle.Health.Floor());
        engine.Camera.SetOrigin((261, 128), false);
        TickWallShock(actor);
        Assert.False(actor.Visible);
        Assert.Equal(32, vehicle.Health.Floor());
        engine.Camera.SetOrigin((260, 128), false);
        TickWallShock(actor);
        Assert.True(actor.Visible);
        Assert.Equal(30, vehicle.Health.Floor());
        Assert.Equal(0x79, vehicle.DamageCooldown);
        TickWallShock(actor);
        Assert.Equal(30, vehicle.Health.Floor());
        Assert.Empty(player.Contacts);
    }

    private WallShock SpawnWallShockAt(Vector start)
    {
        WallShock actor = engine.Entities.Create<WallShock>(new { Origin = start });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    [Fact]
    public void WallShockPlacementSpendsOneDispatchInitializingBeforeAimAndContact()
    {
        Prepare(typeof(WallShock));
        var player = CreateX3ContactTarget();
        var actor = (WallShock)Spawn(typeof(WallShock));
        actor.SpawnOnCameraColumn = true;
        player.Origin = actor.Origin + (8, 0);
        TickWallShock(actor);
        Assert.False(actor.Visible);
        Assert.Empty(player.Contacts);
        Assert.Equal(Vector.NULL_VECTOR, actor.Velocity);
        TickWallShock(actor);
        Assert.True(actor.Visible);
        Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(FixedSingle.FromSubpixels(288), actor.Velocity.Y);
    }

    private static void TickWallShock(WallShock actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(16, -3, -288)] // Sector 7.
    [InlineData(16, -2, 288)]  // Sector 8 includes the exact 1/8 slope.
    [InlineData(-16, 2, -288)] // Sector 24.
    [InlineData(-16, 3, 288)]  // Sector 23.
    [InlineData(0, 0, -288)]
    [InlineData(0, 1, 288)]
    public void WallShockLatchesIntegerAimOneUpdateBeforeMotion(int dx, int dy, int speed)
    {
        Prepare(typeof(WallShock));
        var player = Target();
        var actor = (WallShock) Spawn(typeof(WallShock));
        Vector start = actor.Origin;
        player.Origin = start + (dx, dy);
        Vector step = new(0, FixedSingle.FromSubpixels(speed));
        TickWallShock(actor);
        Assert.Equal(start, actor.Origin);
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);

        player.Origin = start + (0, speed > 0 ? -24 : 24);
        TickWallShock(actor);
        Assert.Equal(start + step, actor.Origin);
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(4, actor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(335, 336, false)]
    [InlineData(336, 335, false)]
    [InlineData(336, 336, true)]
    [InlineData(-336, 336, true)]
    [InlineData(336, -336, false)] // Negative Y uses the original 12-bit XOR.
    public void WallShockChecksBothPlayerDistancesAndDefersRemoval(int dx, int dy, bool leaving)
    {
        Prepare(typeof(WallShock));
        var player = Target();
        Vector start = new(500, 500);
        player.Origin = start + (32, 0);
        var actor = SpawnWallShockAt(start);
        TickWallShock(actor);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(start, actor.Origin);

        player.Origin = start - new Vector(dx, dy);
        TickWallShock(actor);
        Assert.False(actor.MarkedToRemove);
        Vector step = new(0, FixedSingle.FromSubpixels(288));
        Assert.Equal(step, actor.Velocity);
        Assert.Equal(leaving ? start : start + step, actor.Origin);
        Assert.Equal(leaving ? 0 : 4, actor.CurrentAnimation.CurrentFrame);

        player.Origin = start + (32, 0);
        TickWallShock(actor);
        Assert.Equal(leaving, actor.MarkedToRemove);
        Assert.Equal(leaving, actor.KilledOnOffscreen);
    }
}
