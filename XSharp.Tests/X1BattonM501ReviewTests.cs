using System.Reflection;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void AdvanceBattonM501Review(BattonM501 bat, int updates = 1)
    {
        for (int i = 0; i < updates; i++)
        {
            bat.PreThink();
            bat.DoFrame();
            bat.PostThink();
        }
    }

    [Theory]
    [InlineData(128, 0, false)]
    [InlineData(-128, 0, false)]
    [InlineData(128, 128, false)]
    [InlineData(-128, -128, false)]
    [InlineData(127, 128, true)]
    [InlineData(-127, -128, true)]
    public void BattonM501WakeUsesIntegerWordsBeforeTheOpeningScript(int dx, int fraction, bool wakes)
    {
        Prepare(typeof(BattonM501));
        var bat = (BattonM501) Spawn(typeof(BattonM501));
        bat.KillOnOffscreen = false;
        bat.Origin = new Vector(FixedSingle.FromSubpixels(144 * 256 + System.Math.Max(0, fraction)), 100);
        Target().Origin = new Vector(FixedSingle.FromSubpixels((144 + dx) * 256 - System.Math.Min(0, fraction)), 250);
        Vector start = bat.Origin;

        // Selector 1 holds image 0 for twenty advances after the wake update.
        AdvanceBattonM501Review(bat, 20);
        Assert.Equal(0, bat.CurrentAnimation.CurrentFrame);
        AdvanceBattonM501Review(bat);
        Assert.Equal(wakes ? 1 : 0, bat.CurrentAnimation.CurrentFrame);
        Assert.True(bat.Invincible);
        Assert.Equal(start, bat.Origin);
        Assert.Equal(Vector.NULL_VECTOR, bat.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BattonM501StoresReturnSpeedBeforeTheFirstVerticalStep(bool contact)
    {
        Prepare(typeof(BattonM501));
        var bat = (BattonM501) Spawn(typeof(BattonM501));
        bat.KillOnOffscreen = false;
        var target = Target();
        target.Invincible = true; // Exercise the callback without entering player hit recovery.
        Vector home = bat.Origin;
        target.Origin = home + (50, 0);

        AdvanceBattonM501Review(bat, 41);
        Assert.True(bat.Invincible);
        Assert.Equal(10, bat.CurrentAnimation.CurrentFrame);
        AdvanceBattonM501Review(bat);
        Assert.False(bat.Invincible);
        Assert.Equal(6, bat.CurrentAnimation.CurrentFrame);
        Assert.Equal(home, bat.Origin);
        Assert.Equal(Vector.NULL_VECTOR, bat.Velocity);

        AdvanceBattonM501Review(bat);
        Assert.Equal(home + (1, 0), bat.Origin);
        Assert.Equal(new Vector(1, 0), bat.Velocity);
        if (!contact)
            bat.Origin = home + (296, 0);
        Vector before = bat.Origin;
        if (contact)
            typeof(BattonControl).GetMethod("OnContactDamage", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(bat, [target]);
        else
            AdvanceBattonM501Review(bat);

        var up = FixedSingle.FromSubpixels(-0x280);
        Assert.Equal(before, bat.Origin);
        Assert.Equal(new Vector(contact ? 1 : 0, up), bat.Velocity);
        AdvanceBattonM501Review(bat);
        Assert.Equal(before + new Vector(0, up), bat.Origin);
        Assert.Equal(new Vector(contact ? 1 : 0, up), bat.Velocity);
    }
}
