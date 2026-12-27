using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2TiranosCrossesTheLadderTopBeforeTurningAtTheSolidWall()
    {
        Prepare(typeof(Tiranos));
        Floor();
        // Gator Capsule at Y=735, translated by (992,560). The $13 cell
        // is the ladder top at (1072,752). The wall ends at X=1055.
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((80, 192), CollisionData.TOP_LADDER);
        layout.AddMap((48, 160), CollisionData.SOLID);
        layout.AddMap((48, 176), CollisionData.SOLID);
        var body = engine.Entities.Create<Tiranos>(new { Origin = new Vector(110, 176) }).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();

        VisitTiranos(body);
        Assert.Equal(new Vector(110, 175.125), body.Origin);
        for (int i = 1; i <= 22; i++)
        {
            VisitTiranos(body);
            Assert.Equal(new Vector(110 - 1.5 * i, 175.125), body.Origin);
        }

        // $08:CF7D clips the leading side after the next step and retains X's fraction.
        VisitTiranos(body);
        Assert.Equal(new Vector(77.5, 175.125), body.Origin);
        VisitTiranos(body);
        Assert.Equal(new Vector(77.5, 175.125), body.Origin);
    }
}
