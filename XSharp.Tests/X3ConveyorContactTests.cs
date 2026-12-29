using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void SetNotorFloor(CollisionData material)
    {
        for (int x = 64; x < 160; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), material);
    }

    [Theory]
    [InlineData(CollisionData.LEFT_CONVEYOR, -128)]
    [InlineData(CollisionData.RIGHT_CONVEYOR, 128)]
    [InlineData(CollisionData.SOLID, 0)]
    public void X3ConveyorTransportsNotorWithoutEditingItsVelocity(CollisionData material, int push)
    {
        Prepare(typeof(NotorBanger));
        Floor();
        SetNotorFloor(material);
        Target();
        var body = (NotorBanger)Spawn(typeof(NotorBanger));
        body.Origin = (100.75, 175.25);
        var start = body.Origin;
        for (int i = 1; i <= 12; i++)
        {
            TickNotorBanger(body);
            Assert.Equal(start + (FixedSingle.FromSubpixels(i * push), 0), body.Origin);
            Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
            Assert.True(body.Landed);
        }
    }

    [Fact]
    public void X3ConveyorSkipsTheNotorFiringVisit()
    {
        var body = PrepareNotorBangerLaunch(80);
        SetNotorFloor(CollisionData.RIGHT_CONVEYOR);
        var start = body.Origin;
        TickNotorBanger(body);
        Assert.Equal(8, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(start, body.Origin);
        TickNotorBanger(body);
        Assert.Equal(start + (0.5, 0), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void X3ConveyorDoesNotMoveAStationaryGunnerWithNoTerrainPass()
    {
        Prepare(typeof(HeadGunner));
        Floor();
        SetNotorFloor(CollisionData.LEFT_CONVEYOR);
        Target();
        var gun = (HeadGunner)Spawn(typeof(HeadGunner));
        gun.Origin = (100.5, 168);
        for (int i = 0; i < 8; i++)
        {
            TickNotorBanger(gun);
            Assert.Equal(new Vector(100.5, 168), gun.Origin);
        }
    }

    [Fact]
    public void X3ConveyorMovesAHealthPickupOnEverySupportedVisit()
    {
        var item = PlaceX3Health(false, 186);
        for (int i = 0; i < 10; i++) TickRecoveryActor(item);
        var start = item.Origin;
        SetNotorFloor(CollisionData.LEFT_CONVEYOR);
        for (int i = 1; i <= 12; i++)
        {
            TickRecoveryActor(item);
            Assert.Equal(start - (FixedSingle.FromSubpixels(128 * i), 0), item.Origin);
        }
    }

    [Fact]
    public void X3ConveyorUsesTheFirstSuccessfulProbeAndOnlyOnFloorContact()
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        var box = new Box(-12, -8, 24, 16);
        var start = new Vector(104.5, 183.25);
        layout.AddMap((80, 192), CollisionData.LEFT_CONVEYOR);
        layout.AddMap((112, 192), CollisionData.RIGHT_CONVEYOR);
        X3ProjectileTerrain Probe(Vector position, Vector delta) =>
            X3ProjectileTerrain.ProbeBothAxes(layout, position, delta, box, 2);

        Assert.Equal(start, Probe(start, Vector.NULL_VECTOR).Position);
        layout.AddMap((96, 192), CollisionData.NONE);
        var left = Probe(start, Vector.NULL_VECTOR);
        Assert.Equal(start - (0.5, 0), left.Position);
        Assert.Equal(4, left.Flags);
        Assert.False(left.NeedsCollider);
        layout.AddMap((96, 192), CollisionData.RIGHT_CONVEYOR);
        var right = Probe(start, Vector.NULL_VECTOR);
        Assert.Equal(start + (0.5, 0), right.Position);
        Assert.Equal(4, right.Flags);
        var high = Probe(start - (0, 6), (0.25, 1));
        Assert.Equal(start + (0.25, -5), high.Position);
        Assert.Equal(0, high.Flags);
        var rising = Probe(start, (0, -0.25));
        Assert.Equal(start - (0, 0.25), rising.Position);
        Assert.Equal(0, rising.Flags);
        // The half pixel is added to the requested position even for a moving shot.
        var shot = X3ProjectileTerrain.Probe(layout, start, start + (2, 0.75), box, 2);
        Assert.Equal(new Vector(107, 183), shot.Position);
        Assert.Equal(4, shot.Flags);
    }

    [Theory]
    [InlineData(CollisionData.RIGHT_CONVEYOR, 103.75, 112, 103.25, 5)]
    [InlineData(CollisionData.LEFT_CONVEYOR, 104.25, 80, 104.75, 6)]
    public void X3ConveyorRepeatsTheSideCheckAfterCrossingAnInteger(CollisionData floor, double x, int wall, double corrected, int flags)
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((96, 192), floor);
        layout.AddMap((wall, 176), CollisionData.SOLID);
        var result = X3ProjectileTerrain.ProbeBothAxes(layout, (x, 183.75), Vector.NULL_VECTOR,
            new Box(-8, -8, 16, 16), 2);
        Assert.Equal(new Vector(corrected, 183.75), result.Position);
        Assert.Equal(flags, result.Flags);
    }

    [Theory]
    [InlineData(0x02, 4, 0)]
    [InlineData(0x42, 4, -288)]
    [InlineData(0x44, 4, 288)]
    [InlineData(0x46, 10, -256)]
    [InlineData(0x4A, 10, 256)]
    public void X3ConveyorSlopeUsesTheMaterialBitOnlyAtTheCenter(int material, int height, int displacement)
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((96, 192), (CollisionData)material);
        var start = new Vector(104.5, 183 + height);
        var result = X3ProjectileTerrain.ProbeBothAxes(layout, start, Vector.NULL_VECTOR,
            new Box(-4, -8, 8, 16), 1);
        Assert.Equal(start + (FixedSingle.FromSubpixels(displacement), 0), result.Position);
        Assert.Equal(4, result.Flags);
    }

    [Theory]
    [InlineData(0x39, 0x45, 96, 16, -256)]
    [InlineData(0x39, 0x45, 104, 14, -256)]
    [InlineData(0x3A, 0x49, 111, 16, 256)]
    [InlineData(0x3A, 0x49, 104, 14, 256)]
    [InlineData(0x39, 0x05, 104, 14, 0)]
    public void X3ConveyorCenterRedispatchesASlopeBaseToTheUpperSurface(
        int lower, int upper, int x, int height, int push)
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((96, 192), (CollisionData)lower);
        layout.AddMap((96, 176), (CollisionData)upper);
        var start = new Vector(x + 0.5, 183.25);
        var result = X3ProjectileTerrain.ProbeBothAxes(layout, start, Vector.NULL_VECTOR,
            new Box(-4, -8, 8, 16), 1);
        Assert.Equal(start + (FixedSingle.FromSubpixels(push), height - 16), result.Position);
        Assert.Equal(4, result.Flags);
        Assert.False(result.NeedsCollider);
    }

    [Theory]
    [InlineData(0x39, 0)]
    [InlineData(0x3A, 0)]
    [InlineData(0x79, -128)]
    [InlineData(0x7A, 128)]
    public void X3ConveyorCornerUsesTheLowerAttribute(int lower, int push)
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((96, 192), CollisionData.NONE);
        layout.AddMap((80, 192), (CollisionData)lower);
        layout.AddMap((80, 176), (CollisionData)0x45);
        var start = new Vector(104.5, 183.25);
        var result = X3ProjectileTerrain.ProbeBothAxes(layout, start, Vector.NULL_VECTOR,
            new Box(-12, -8, 24, 16), 1);
        Assert.Equal(start + (FixedSingle.FromSubpixels(push), 0), result.Position);
        Assert.Equal(4, result.Flags);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(CollisionData.LEFT_CONVEYOR, -128)]
    [InlineData(CollisionData.RIGHT_CONVEYOR, 128)]
    public void X3ConveyorPushesArmorOnceAndThenCopiesTheWordToThePilot(CollisionData material, int push)
    {
        var (pilot, armor, step) = PrepareRideArmorExit(RideArmorModels.Chimera);
        for (int x = 96; x <= 160; x += 16) engine.World.ForegroundLayout.AddMap((x, 192), material);
        var start = armor.Origin;
        var fraction = pilot.Origin.X - pilot.Origin.X.Floor();
        for (int i = 1; i <= 4; i++)
        {
            step(Keys.NONE, true);
            Assert.Equal(start.X + FixedSingle.FromSubpixels(push * i), armor.Origin.X);
            Assert.Equal(armor.Origin.X.Floor() + fraction, pilot.Origin.X);
            Assert.Equal((FixedSingle)0, armor.Velocity.X);
        }
    }
}
