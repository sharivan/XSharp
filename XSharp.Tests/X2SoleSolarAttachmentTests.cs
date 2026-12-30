using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void SoleSolarKeepsTheStemBehindTheBodyAndTheChargeInFront(bool limited, bool right)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = limited;
        Prepare(typeof(SoleSolar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        Target().Origin = (right ? 164 : 36, 36);
        var body = (SoleSolar) Spawn(typeof(SoleSolar));
        int stems = 0, charges = 0;
        Sprite? stem = null;
        for (int visit = 1; visit <= 304; visit++)
        {
            if (visit == 151) body.Light = SoleSolarLight.Dim;
            if (visit == 250) body.Light = SoleSolarLight.Bright;
            RunSolarVisit(body);
            var parts = engine.Entities.OfType<Sprite>().Where(item =>
                item != body && item.SpriteSheetName == body.SpriteSheetName && !item.MarkedToRemove).ToArray();
            bool attached = visit is >= 142 and <= 151;
            Assert.Equal(attached ? 2 : 1, parts.Length);
            var link = Assert.Single(parts, part => part.ReleasedQueue == 4);
            stem ??= link;
            Assert.Same(stem, link);
            Assert.False(link.CheckTouchingEntities);
            Assert.Equal(visit >= 2, link.Visible);
            Assert.Equal(body.Origin.RoundToFloor() + (0, 32), link.Origin);
            Assert.Equal(Direction.LEFT, link.Direction);
            Assert.Equal((byte?) 2, body.ReleasedQueue);
            Assert.Equal(35, link.CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Layer, link.Layer);
            if (link.Visible) stems++;

            if (!attached) continue;
            var spark = Assert.Single(parts, part => part.ReleasedQueue == 0);
            Assert.False(spark.CheckTouchingEntities);
            Assert.Equal(body.Origin.RoundToFloor(), spark.Origin);
            Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, spark.Direction);
            Assert.Equal(body.Layer, spark.Layer);
            Assert.Equal(visit >= 143, spark.Visible);
            if (!spark.Visible) continue;
            Assert.Equal(visit <= 145 ? 36 : visit <= 149 ? 37 : 38, spark.CurrentAnimation.CurrentFrame);
            charges++;
        }
        Assert.Equal((303, 9), (stems, charges));
    }
}
