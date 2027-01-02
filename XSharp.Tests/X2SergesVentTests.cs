using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SergesVentTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FortressShaftVentsBurnContinuouslyInOppositeDirections(bool slots)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        stage.LoadX2(10, 0);
        var game = stage.Game;
        var pipes = game.Entities.OfType<GasPipe>().ToArray();
        Assert.Equal(2, pipes.Length);
        Assert.Single(pipes, p => p.ProximitySpawnOrigin == (1867, 311));
        Assert.Single(pipes, p => p.ProximitySpawnOrigin == (1891, 471));
        game.Camera.NoConstraints = true;
        game.Camera.SetOrigin(1880, 391, false);
        Assert.Single(game.Entities.OfType<CameraEventSpawner>()).RestartScan(e => e is GasPipe);
        game.CompleteGameplaySpawns();
        foreach (var pipe in pipes)
        {
            Assert.True(pipe.Alive);
            Assert.True(pipe.ContinuousFire);
            Assert.Equal(pipe.Origin.Y == 311 ? Direction.RIGHT : Direction.LEFT, pipe.Direction);
            var frames = new HashSet<int>();
            for (int i = 0; i < 256; i++)
            {
                pipe.PreThink();
                pipe.DoFrame();
                pipe.PostThink();
                Assert.True(pipe.Visible);
                Assert.Equal(4, (int) pipe.ContactDamage);
                Assert.Equal(40, (int) pipe.Hitbox.Width);
                Assert.Equal(16, (int) pipe.Hitbox.Height);
                frames.Add(pipe.CurrentAnimation.CurrentFrame);
            }
            Assert.True(frames.Count > 1);
        }
    }
}
