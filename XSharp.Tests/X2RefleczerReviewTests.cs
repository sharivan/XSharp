using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, -5, -10, -542, 541)]
    [InlineData(1, 6, -10, 541, 541)]
    [InlineData(2, -5, 9, -542, -542)]
    [InlineData(3, 6, 9, 541, -542)]
    [InlineData(4, -8, 6, -542, -542)]
    [InlineData(5, 8, 6, 541, -542)]
    [InlineData(6, -8, -7, -542, 541)]
    [InlineData(7, 8, -7, 541, 541)]
    public void RefleczerUsesBodyContactBoundsAndLaunchesAtIntegerMuzzle(
        int variant, int dx, int dy, int vx, int vy)
    {
        Prepare(typeof(Refleczer));
        var type = typeof(RefleczerBeam);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        Vector origin = (100 + FixedSingle.FromSubpixels(193), 100 + FixedSingle.FromSubpixels(65));
        var placement = Refleczer.Data.PlacementParameters((ushort) variant, origin);
        Refleczer actor = engine.Entities.Create<Refleczer>(placement);
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();

        Assert.Equal(actor.Origin + (0, 1), actor.Hitbox.Center);
        Assert.Equal((FixedSingle) 18, actor.Hitbox.Width);
        Assert.Equal((FixedSingle) 18, actor.Hitbox.Height);
        Assert.Equal(actor.Origin + ((variant & 1) == 0 ? 1 : -1, 0), actor.CollisionBox.Center);
        Assert.Equal((FixedSingle) 18, actor.CollisionBox.Width);
        Assert.Equal((FixedSingle) 18, actor.CollisionBox.Height);

        // $2F:F653 initializes without decrementing +$34. The next
        // visit opens the emitter, then 48 script ticks reach release.
        AdvanceRefleczer(actor, 49);
        Assert.Empty(engine.Entities.OfType<RefleczerBeam>());
        AdvanceRefleczer(actor, 1);
        var beam = Assert.Single(engine.Entities.OfType<RefleczerBeam>());
        Assert.Equal(new Vector(100 + dx, 100 + dy), beam.Origin);
        Assert.Equal((short) vx, beam.NativeVelocityX);
        Assert.Equal((short) vy, beam.NativeVelocityY);
        Assert.Equal(actor.Direction, beam.Facing);
        Assert.Equal(actor.UpsideDown, beam.Flipped);

        beam.NotifySpawn();
        beam.PostSpawn();
        AdvanceRefleczer(beam, 11);
        Assert.Equal((FixedSingle) 0, beam.ContactDamage);
        AdvanceRefleczer(beam, 1);
        Assert.Equal((FixedSingle) 1, beam.ContactDamage);
        Assert.Equal(16, beam.CurrentAnimation.CurrentFrame);
        Assert.Equal(beam.Origin, beam.Hitbox.Center);
        Assert.Equal((FixedSingle) 4, beam.Hitbox.Width);
        Assert.Equal((FixedSingle) 4, beam.Hitbox.Height);
        Assert.Equal(beam.Origin, beam.CollisionBox.Center);
        Assert.Equal((FixedSingle) 8, beam.CollisionBox.Width);
        Assert.Equal((FixedSingle) 8, beam.CollisionBox.Height);

        Vector launch = beam.Origin;
        AdvanceRefleczer(beam, 1);
        Assert.Equal(launch + (FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy)), beam.Origin);
    }

    private static void AdvanceRefleczer(XSharp.Enemies.Common.ContentEnemy actor, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }
}
