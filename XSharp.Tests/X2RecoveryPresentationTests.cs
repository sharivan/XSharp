using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 16, 4)]
    [InlineData(false, 18, 4)]
    [InlineData(true, 16, 4)]
    [InlineData(true, 32, 8)]
    public void OrdinaryHealthRestoresTheSavedX2StepButRestartsX3Idle(bool x3, int maximum, int hp)
    {
        using var sheet = X2LadderSheet();
        var physics = x3 ? PlayerPhysicsProfile.MegaManX3 : PlayerPhysicsProfile.MegaManX2;
        engine.PlayerPhysics = physics;
        engine.PlayerProfile = x3 ? PlayerProfile.X3 : PlayerProfile.X2;
        engine.HealthCapacity = maximum;
        var player = StandingPlayer(physics, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Set("aliveEntities", new EntitySet<Entity> { player });
        player.Health = hp;
        player.SetStandState();
        Assert.Equal("Tired", player.CurrentAnimationName);
        for (int i = 0; i < 3; i++)
            player.Tick(Keys.NONE, animate: true);
        int original = player.CurrentAnimation.CurrentFrame;
        Assert.Equal(3, original);

        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        player.Heal(2);
        for (int visit = 1; visit <= 9; visit++)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            Assert.Equal(hp + visit / 4, player.Health.Floor());
            Assert.Equal("Tired", player.CurrentAnimationName);
            Assert.Equal(original, player.CurrentAnimation.CurrentFrame);
        }
        engine.BeginEntityUpdateFrame();
        screen.Invoke(engine, null);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Standing);
        Assert.False(player.Tired);
        if (x3)
        {
            Assert.Equal("Stand", player.CurrentAnimationName);
            Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
            return;
        }

        // $08:962B restores the saved step, even after $BFAD cleared
        // the selector. The next cell of this script is neutral.
        Assert.Equal("Tired", player.CurrentAnimationName);
        Assert.Equal(4, player.CurrentAnimation.CurrentFrame);
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.Equal(10, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Stand", 0);
        for (int i = 0; i < 30; i++)
            player.Tick(Keys.NONE, animate: true);
        CheckX2StandingCell(player, sheet, "Tired", 20);
        player.Tick(Keys.RIGHT, animate: true);
        player.Tick(Keys.RIGHT, animate: true);
        player.Tick(Keys.NONE, animate: true);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal("Stand", player.CurrentAnimationName);
    }
}
