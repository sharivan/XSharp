using Moq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CompressorLiveCycleRequestsImpactOnceAndDrawsAtTheRestoredOrigin()
    {
        Prepare(typeof(XSharp.Enemies.X1.Compressor));
        Floor();
        var player = Target();
        player.NoClip = true;
        player.Origin = (100, 300);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var actor = (XSharp.Enemies.X1.Compressor) Spawn(typeof(XSharp.Enemies.X1.Compressor));
        actor.KillOnOffscreen = false;
        Assert.Equal(new Vector(100, 83), actor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, actor.CurrentAnimation.Offset);
        Assert.Equal(actor.Origin.Y + 64, actor.Hitbox.Bottom);
        for (int i = 0; i < 100 && cues.Count == 0; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        var cue = Assert.Single(cues);
        Assert.Equal(OriginalGame.X1, cue.Game);
        Assert.Equal(61, cue.Command);
        Assert.Equal(8, actor.Motion.Mode);
        Assert.Equal(44, actor.Motion.MoveClock);
        Vector impact = actor.Origin;
        for (int i = 0; i < 10; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Equal(impact, actor.Origin);
        Assert.Single(cues);
        Assert.Equal(Vector.NULL_VECTOR, actor.CurrentAnimation.Offset);
        Assert.Equal(actor.Origin.Y + 64, actor.Hitbox.Bottom);
        Assert.Equal(60, actor.Hitbox.Width.Floor());
        Assert.Equal(32, actor.Hitbox.Height.Floor());
    }
    [Fact]
    public void CompressorRetainsNativeStandardShotReflectionAndDoesNotLoseHealth()
    {
        Prepare(typeof(XSharp.Enemies.X1.Compressor));
        Target().NoClip = true;
        var actor = (XSharp.Enemies.X1.Compressor) Spawn(typeof(XSharp.Enemies.X1.Compressor));
        var shot = new Mock<Weapon>();
        shot.Object.Alive = true;
        shot.Object.Hurt(actor, 1);
        shot.Verify(w => w.Reflect(), Times.Once);
        Assert.Equal(1, actor.Health.Floor());
        Assert.Equal(OriginalGame.X1, shot.Object.ReflectionSoundGame);
    }
}
