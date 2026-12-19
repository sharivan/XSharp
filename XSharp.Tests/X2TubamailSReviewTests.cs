using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Type PrepareTubamailChild()
    {
        Prepare(typeof(TubamailS));
        var type = typeof(TubamailS).Assembly.GetType("XSharp.Enemies.X2.Tubamail")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        return type;
    }

    private static void TickTubamail(ContentEnemy actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void TubamailGeneratorReleasesOneChildThatAlignsByWholePixelAndHoldsLaunchSpeed(int sign)
    {
        var childType = PrepareTubamailChild();
        var generator = Spawn(typeof(TubamailS));
        engine.Camera.SetOrigin(new Vector(100, 300), false);
        Target().Origin = (100 + 50 * sign, 280);
        generator.Origin = (100, 304);
        IEnumerable<ContentEnemy> Children() => engine.Entities.OfType<ContentEnemy>().Where(e => e.GetType() == childType);

        TickTubamail(generator, 30);
        Assert.Equal(0, generator.CurrentAnimation.CurrentFrame);
        TickTubamail(generator);
        Assert.Equal(1, generator.CurrentAnimation.CurrentFrame);
        TickTubamail(generator, 23);
        Assert.Empty(Children());
        TickTubamail(generator);
        var child = Assert.Single(Children());
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();
        TickTubamail(generator);
        Assert.Same(child, Assert.Single(Children()));
        Assert.Equal(new Vector(100, 300), child.Origin);
        Assert.Equal(4, child.CurrentAnimation.CurrentFrame);

        TickTubamail(child);
        var rising = new Vector(0, FixedSingle.FromSubpixels(-0x1C0));
        Assert.Equal(rising, child.Velocity);
        Assert.Equal(new Vector(100, 300), child.Origin);
        TickTubamail(child, 10);
        Assert.Equal(282.5, (double) child.Origin.Y);
        TickTubamail(child);
        // The integer Y words now match even though the child is still 0.75 px lower.
        Assert.Equal(280.75, (double) child.Origin.Y);
        Assert.Equal(rising, child.Velocity);
        var aligned = child.Origin;
        var launch = new Vector(FixedSingle.FromSubpixels(sign * 0x1C0), 0);
        // The initialization update loads velocity, then 16 countdown updates elapse.
        for (int i = 0; i <= 16; i++)
        {
            TickTubamail(child);
            Assert.Equal(aligned, child.Origin);
            Assert.Equal(launch, child.Velocity);
            Assert.Equal(4, child.CurrentAnimation.CurrentFrame);
        }

        var expected = aligned;
        for (int i = 1; i <= 12; i++)
        {
            TickTubamail(child);
            int speed = i < 11 ? 0x1C0 + i * 0x40 : 0x480;
            var velocity = new Vector(FixedSingle.FromSubpixels(sign * speed), 0);
            expected += velocity;
            Assert.Equal(velocity, child.Velocity);
            Assert.Equal(expected, child.Origin);
        }
    }

    [Theory]
    [InlineData(300, 302, 11)]
    [InlineData(300, 279, 12)]
    [InlineData(100, 40, 11)] // The unsigned home - 192 subtraction wraps.
    public void TubamailRiseWaitsTenUpdatesBeforeSamplingPlayerAndLimit(int homeY, int playerY, int steps)
    {
        var type = PrepareTubamailChild();
        engine.Camera.SetOrigin(new Vector(100, homeY), false);
        Target().Origin = (150, playerY);
        var child = (ContentEnemy) engine.Entities.Create(type, new { Origin = new Vector(100, homeY) }).Target;
        child.Spawn();
        child.CreateResources();
        child.NotifySpawn();
        child.PostSpawn();

        TickTubamail(child);
        for (int i = 1; i <= steps; i++)
        {
            TickTubamail(child);
            Assert.Equal(homeY - i * 1.75, (double) child.Origin.Y);
        }
        var aligned = child.Origin;
        TickTubamail(child);
        Assert.Equal(aligned, child.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x1C0), 0), child.Velocity);
    }
}
