using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Rider = XSharp.Enemies.X2.RoadRider;

namespace XSharp.Tests;

public sealed class X2RoadRiderReviewTests
{
    private static CollisionData Flat(Vector p) => p.Y >= 192 ? CollisionData.SOLID : CollisionData.NONE;
    private static CollisionData Empty(Vector p) => CollisionData.NONE;

    [Fact]
    public void Event47UsesTheEightHitPointRammingBodyWithoutAGenericGun()
    {
        var rider = new RoadRider();
        Assert.False(rider.UsesGenericController);
        Assert.True(rider.ReflectCrystalHunter);
        Assert.Equal(0x47, rider.Definition.Art.EventId);
        Assert.Equal(8, rider.Definition.Profile.Health);
        Assert.Equal(2, rider.Definition.Profile.Damage);
        Assert.Equal(EnemyAttack.None, rider.Definition.Profile.Attack);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(2, 10)]
    [InlineData(7, null)]
    [InlineData(36, 7)]
    [InlineData(37, 127)]
    [InlineData(38, null)]
    public void DamageRowTwoKeepsTheReflectiveColumnOutOfScalarDamage(int column, int? damage)
    {
        Assert.Equal(damage, RoadRider.WeaponDamage(column));
    }

    [Theory]
    [InlineData(4462, 4207, 3, Direction.RIGHT)]
    [InlineData(4463, 4719, -3, Direction.LEFT)]
    [InlineData(4464, 4719, -3, Direction.LEFT)]
    public void StageSevenRearEntryMovesOneScreenToThePlayersSideBeforeAccelerating(
        int playerX, int entryX, int speed, Direction facing)
    {
        var body = new RoadRiderMotion();
        body.Reset((4463, 4950), playerX, true, Empty);
        Assert.Equal(new Vector(entryX, 4950), body.Origin);
        Assert.Equal(new Vector(speed, 0), body.Velocity);
        Assert.Equal(facing, body.Facing);
        body.Advance(playerX, Empty);
        Assert.Equal(RoadRiderPhase.Falling, body.Phase);
        Assert.Equal(new Vector(entryX, 4950), body.Origin);
        body.Advance(playerX, Empty);
        Assert.Equal(new Vector(entryX + speed, 4950 + FixedSingle.FromSubpixels(64)), body.Origin);
    }

    [Theory]
    [InlineData(99, -1)]
    [InlineData(100, 1)]
    public void GroundDriveAcceleratesInEighthsAndMovesBeforeTheFlatSpeedClamp(int playerX, int sign)
    {
        var body = new RoadRiderMotion();
        body.Reset((100, 179), playerX, false, Flat);
        for (int step = 1; step <= 32; step++)
        {
            body.Advance(100 + sign * 200, Flat);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * step * 32), 0), body.Velocity);
            Assert.Equal(RoadRiderPhase.Driving, body.Phase);
            Assert.Equal(0, body.Frame);
        }
        Assert.Equal(new Vector(100 + sign * 66, 179), body.Origin);
        body.Advance(100 + sign * 200, Flat);
        Assert.Equal(new Vector(100 + sign * 66 + FixedSingle.FromSubpixels(sign * 1056), 179), body.Origin);
        Assert.Equal(new Vector(sign * 4, 0), body.Velocity);
        // AA45's unsigned interval includes -4 and excludes +4.
        body.Advance(100, Flat);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign > 0 ? 960 : -1024), 0), body.Velocity);
    }

    [Fact]
    public void FallingClampsStoredSpeedAfterMovementAndLandsOnTheFollowingDispatch()
    {
        var body = new RoadRiderMotion();
        body.Reset((100, 100), 150, false, Empty);
        body.Advance(150, Empty);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        for (int i = 0; i < 22; i++)
            body.Advance(150, Empty);
        var terminal = FixedSingle.FromSubpixels(0x580);
        Assert.Equal(terminal, body.Velocity.Y);
        var previous = body.Origin;
        body.Advance(150, Empty);
        Assert.Equal(previous.Y + FixedSingle.FromSubpixels(0x5C0), body.Origin.Y);
        Assert.Equal(terminal, body.Velocity.Y);
        body.Advance(150, Flat);
        body.Advance(150, Flat);
        Assert.Equal(RoadRiderPhase.Falling, body.Phase);
        Assert.Equal(179, body.Origin.Y.Floor());
        Assert.Equal(terminal, body.Velocity.Y);
        body.Advance(150, Flat);
        Assert.Equal(RoadRiderPhase.Driving, body.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-32), 0), body.Velocity);
        body.Advance(150, Flat);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }

    [Fact]
    public void UphillTransitionChangesPoseAndCrestLaunchesBeforeTheRisingDispatch()
    {
        static CollisionData Uphill(Vector p) => p.Y >= 176 ? CollisionData.SLOPE_8_0 : CollisionData.NONE;
        static CollisionData UpperFlat(Vector p) => p.Y >= 176 ? CollisionData.SOLID : CollisionData.NONE;
        var body = new RoadRiderMotion();
        body.Reset((79, 179), 150, false, Flat);
        body.Advance(150, Uphill);
        Assert.Equal(0, body.Frame);
        body.Advance(150, UpperFlat);
        Assert.Equal(2, body.Frame);
        Assert.Equal(RoadRiderPhase.Driving, body.Phase);
        body.Advance(150, UpperFlat);
        Assert.Equal(RoadRiderPhase.Rising, body.Phase);
        Assert.Equal(0, body.Frame);
        Assert.True(body.Velocity.Y < 0);
        body.Advance(150, UpperFlat);
        Assert.Equal(2, body.Frame);
    }

    [Fact]
    public void WallContactBreaksOnTheNextDispatchOnly()
    {
        static CollisionData Wall(Vector p) => p.X >= 128 ? CollisionData.SOLID : Flat(p);
        var body = new RoadRiderMotion();
        body.Reset((115, 179), 150, false, Wall);
        for (int step = 1; step <= 4; step++)
        {
            body.Advance(150, Wall);
            Assert.False(body.Crashed);
        }
        Assert.Equal(115, body.Origin.X.Floor());
        body.Advance(150, Wall);
        Assert.True(body.Crashed);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(127, false)]
    [InlineData(128, true)]
    [InlineData(255, true)]
    public void X2RoadRiderTranslatesTheRearEntryBitAtPlacement(int source, bool rear)
    {
        var data = Prepare(typeof(Rider));
        var values = data.PlacementParameters((ushort) source, (4463, 4950));
        Assert.Null(values.GetType().GetProperty("Subtype"));
        Rider actor = engine.Entities.Create<Rider>(values);
        Assert.Equal(rear, actor.EnterFromBehind);
        Assert.Equal(new Vector(4463, 4950), actor.Origin);
    }

    [Fact]
    public void X2RoadRiderWallCrashUsesTheBreakPathWithoutShooting()
    {
        Prepare(typeof(Rider));
        PrepareEnemyExplosion();
        Floor();
        engine.World.ForegroundLayout.AddMap((128, 176), CollisionData.SOLID);
        Target();
        Rider actor = engine.Entities.Create<Rider>(new { Origin = new Vector(115, 179) });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        for (int tick = 1; tick <= 5; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.Equal(tick == 5, actor.MarkedToRemove);
        }
        Assert.Equal(0, actor.Health.Floor());
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Fact]
    public void X2RoadRiderAllowsOnlyOneLiveBodyAndFallsOncePerUpdate()
    {
        Prepare(typeof(Rider));
        Floor();
        Target();
        var first = (Rider) Spawn(typeof(Rider));
        var second = (Rider) Spawn(typeof(Rider));
        Assert.True(second.MarkedToRemove);
        Assert.False(first.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        for (int i = 0; i < 2; i++)
        {
            first.PreThink();
            first.DoFrame();
            first.PostThink();
        }
        Assert.Equal(new Vector(100, 100 + FixedSingle.FromSubpixels(64)), first.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), first.Velocity);
        Assert.Equal("Original", first.CurrentAnimationName);
        Assert.Equal(0, first.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
