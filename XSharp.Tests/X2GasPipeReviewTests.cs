using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2GasPipeChangesContactBoxOnlyWhenBurnStartsAndRestoresItAtClosure()
    {
        Prepare(typeof(GasPipe));
        var pipe = (GasPipe) Spawn(typeof(GasPipe));

        void Tick(int count)
        {
            for (int i = 0; i < count; i++)
            {
                pipe.PreThink();
                pipe.DoFrame();
                pipe.PostThink();
            }
        }

        void CheckContact(int width, int height, int damage)
        {
            Assert.True(pipe.IgnoreShots);
            Assert.True(pipe.OwnsWeaponCollisionPass);
            Assert.Equal((FixedSingle) width, pipe.Hitbox.Width);
            Assert.Equal((FixedSingle) height, pipe.Hitbox.Height);
            Assert.Equal(damage, (int) pipe.ContactDamage);
            Assert.Equal(new Vector(100, 100), pipe.Origin);
            Assert.Equal(Vector.NULL_VECTOR, pipe.Velocity);
        }

        Tick(31); // 30 delay ticks and one gas update.
        CheckContact(38, 24, 0);
        pipe.Ignite();
        CheckContact(38, 24, 0); // $02:CBA1 queues ignition without writing the hitbox pointer.
        Tick(1);
        CheckContact(40, 16, 2);
        Assert.Equal(6, pipe.CurrentAnimation.CurrentFrame);

        Tick(89);
        CheckContact(40, 16, 2);
        Assert.Equal(10, pipe.CurrentAnimation.CurrentFrame);
        Tick(1);
        Assert.Equal(9, pipe.CurrentAnimation.CurrentFrame); // Closing script.
        Tick(14);
        Assert.Equal(16, pipe.CurrentAnimation.CurrentFrame);
        CheckContact(40, 16, 2);
        Tick(1); // Frame 16 repeats with the end marker set.
        CheckContact(38, 24, 0);
        Assert.False(pipe.Visible);
    }
}
