using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void BallDeVouxLiveBridgeUsesOneNativePhysicsStepAndItsOwnAnimation()
    {
        Prepare(typeof(XSharp.Enemies.X1.BallDeVoux));
        Floor();
        Target().NoClip = true;
        var actor = (XSharp.Enemies.X1.BallDeVoux) Spawn(typeof(XSharp.Enemies.X1.BallDeVoux));
        actor.KillOnOffscreen = false;
        Vector before = actor.Origin;
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal(before + (0, 0.1875), actor.Origin);
        Assert.Equal(actor.Motion.Origin, actor.Origin);
        Assert.False(actor.UsesGenericController);
        Assert.Equal("Original", actor.CurrentAnimationName);
        Assert.Equal(4, actor.Health.Floor());
        Assert.Equal(1, actor.ContactDamage.Floor());
    }
    [Fact]
    public void BallDeVouxLiveBridgeReachesUnfoldingAndBallWithoutGenericShotsOrActionSounds()
    {
        Prepare(typeof(XSharp.Enemies.X1.BallDeVoux));
        Floor();
        Target().NoClip = true;
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var actor = (XSharp.Enemies.X1.BallDeVoux) Spawn(typeof(XSharp.Enemies.X1.BallDeVoux));
        actor.KillOnOffscreen = false;
        var modes = new HashSet<byte>();
        for (int i = 0; i < 450 && !modes.Contains(6); i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            modes.Add(actor.Motion.Mode);
        }
        Assert.Contains((byte) 4, modes);
        Assert.Contains((byte) 6, modes);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Empty(requests);
        Assert.Equal(1, actor.Motion.DamageSelector);
    }
}
