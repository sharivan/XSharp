using XSharp.Enemies.X1;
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
    [InlineData(false, -9)]
    [InlineData(true, -5)]
    public void X1IwormReviewCombatBoxMirrorsOnce(bool right, int left)
    {
        Prepare(typeof(Iworm));
        var worm = (Iworm) Spawn(typeof(Iworm));
        worm.Direction = right ? Direction.RIGHT : Direction.LEFT;

        Assert.Equal(worm.Origin + new Box(left, -8, 14, 14), worm.Hitbox);
    }

    [Theory]
    [InlineData(99, -2)]
    [InlineData(100, 2)]
    public void X1IwormReviewEntryUpdatesStoreMotionBeforeMoving(int playerX, int speed)
    {
        Prepare(typeof(Planty));
        Prepare(typeof(Iworm));
        var player = Target();
        player.NoClip = true;
        player.Origin = (playerX, 100);
        var plant = (Planty) Spawn(typeof(Planty));
        var worm = (Iworm) Spawn(typeof(Iworm));
        worm.ParentPlant = engine.Entities.GetReferenceTo(plant);
        worm.KillOnOffscreen = false;

        void Step()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            worm.PreThink();
            worm.DoFrame();
            worm.PostThink();
        }

        var start = worm.Origin;
        Step();
        Assert.Equal(start, worm.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-0x20)), worm.Velocity);
        Assert.True(worm.Invincible);
        for (int i = 0; i < 32; i++)
            Step();
        Assert.True(worm.Invincible);
        Step();
        Assert.False(worm.Invincible);

        var launch = worm.Origin;
        Step();
        Assert.Equal(launch, worm.Origin);
        Assert.Equal(new Vector(speed, -3), worm.Velocity);
        Assert.Equal(6, worm.CurrentAnimation.CurrentFrame);
        Step();
        Assert.Equal(new Vector(speed, FixedSingle.FromSubpixels(-0x2C0)), worm.Velocity);

        // Update 12 reaches zero. The next movement starts descending, then
        // the fall entry clears the vertical speed without moving the worm.
        for (int i = 1; i < 12; i++)
            Step();
        Assert.Equal(new Vector(speed, 0), worm.Velocity);
        Step();
        Assert.Equal(new Vector(speed, FixedSingle.FromSubpixels(0x40)), worm.Velocity);
        var descent = worm.Origin;
        Step();
        Assert.Equal(descent, worm.Origin);
        Assert.Equal(new Vector(speed, 0), worm.Velocity);
        Step();
        Assert.Equal(new Vector(speed, FixedSingle.FromSubpixels(0x40)), worm.Velocity);
    }
}
