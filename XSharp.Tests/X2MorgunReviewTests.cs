using System.Reflection;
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
    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void X2MorgunWalkAddsNativeVerticalAccelerationBeforeMotion(Direction facing, int sign)
    {
        Prepare(typeof(Morgun));
        var actor = Spawn(typeof(Morgun));
        actor.Direction = facing;
        Vector start = actor.Origin;

        // Stag Final Climb 222..224. On the first enemy visit the main
        // controller has already drawn 1996. $02:B952..B976 returns
        // without a second draw, even though the actor now owns a slot.
        engine.RNG.UpdateSeed(1996);
        StepMorgun(actor);
        Assert.Equal(1, actor.ControllerAge);
        Assert.Equal((ushort)1996, engine.RNG.Value);
        Assert.Equal(start, actor.Origin);

        // The next main update draws 6115, then Morgun alone advances
        // the seed to 18218 at $02:BC0F. Walking starts one visit later.
        Assert.Equal((ushort)6115, engine.RNG.NextValue());
        StepMorgun(actor);
        Assert.Equal(2, actor.ControllerAge);
        Assert.Equal((ushort)18218, engine.RNG.Value);
        Assert.Equal(start, actor.Origin);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);

        Vector expected = start;
        for (int tick = 1; tick <= 3; tick++)
        {
            StepMorgun(actor);
            Vector velocity = (FixedSingle.FromSubpixels(sign * (128 + 16 * tick)), FixedSingle.FromSubpixels(512 - 8 * tick));
            expected += velocity;
            Assert.Equal(velocity, actor.Velocity);
            Assert.Equal(expected, actor.Origin);
            Assert.Equal(tick == 3 ? 1 : 0, actor.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(Direction.LEFT, 80, -50, 501, -99)]   // 5/8 still selects sector 6, remapped to 7.
    [InlineData(Direction.LEFT, 80, -51, 284, -425)]  // Sector 5 maps to 3.
    [InlineData(Direction.RIGHT, -80, -50, -501, -99)]
    [InlineData(Direction.RIGHT, -80, -51, -284, -425)]
    [InlineData(Direction.RIGHT, 8, -64, -195, -472)]  // 1/8 keeps the special vertical code 30.
    [InlineData(Direction.RIGHT, 9, -64, -284, -425)]
    [InlineData(Direction.RIGHT, 8, 64, -472, 195)]    // Down selects code 22.
    [InlineData(Direction.RIGHT, 9, 64, -425, 284)]
    public void X2MorgunLocksIntegerAimAndFiresFromTheFlameSide(Direction facing, int dx, int dy, int vx, int vy)
    {
        Prepare(typeof(Morgun));
        var shotType = typeof(Morgun).Assembly.GetType("XSharp.Enemies.X2.MorgunFlame")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shotType.AssemblyQualifiedName!] = new(shotType) { Called = true };
        var player = Target();
        var actor = Spawn(typeof(Morgun));
        actor.Direction = facing;
        player.Origin = actor.Origin + (dx, dy);

        // Enter the last wind-up update. Script 3 and both releases run through the actual controller.
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(Morgun).GetField("mode", flags)!.SetValue(actor, (byte) 6);
        typeof(Morgun).GetField("timer", flags)!.SetValue(actor, (byte) 1);
        StepMorgun(actor);
        Assert.Equal(24, actor.CurrentAnimation.CurrentFrame);
        Assert.Single(engine.Entities.OfType<ContentEnemy>());
        player.Origin = actor.Origin + (0, 80);
        StepMorgun(actor);
        int sign = facing == Direction.LEFT ? 1 : -1;
        var first = Assert.Single(engine.Entities.OfType<ContentEnemy>(), entity => entity != actor);
        Vector muzzle = actor.Origin + (sign * 11, -25);
        Assert.Equal(muzzle, first.Origin);
        first.NotifySpawn();
        first.PostSpawn();
        Assert.Equal(facing.Oposite(), first.Direction);
        Assert.Equal(28, first.CurrentAnimation.CurrentFrame);
        StepMorgun(first);
        Vector velocity = (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy));
        Assert.Equal(velocity, first.Velocity);
        Assert.Equal(muzzle + velocity, first.Origin);

        for (int tick = 0; tick < 2; tick++)
        {
            StepMorgun(actor);
            Assert.Equal(8, actor.CurrentAnimation.CurrentFrame);
            Assert.Single(engine.Entities.OfType<ContentEnemy>(), entity => entity != actor);
        }
        StepMorgun(actor);
        Assert.Equal(10, actor.CurrentAnimation.CurrentFrame);
        var second = Assert.Single(engine.Entities.OfType<ContentEnemy>(), entity => entity != actor && entity != first);
        Assert.Equal(actor.Origin + (sign * 15, 1), second.Origin);
    }

    private static void StepMorgun(ContentEnemy actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }
}
