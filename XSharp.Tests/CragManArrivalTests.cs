using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void CragManFallsOnlyInsideItsTriggerAndSoundsOnTheFirstLanding()
    {
        Prepare(typeof(CragMan));
        Floor();
        var player = Target();
        var crag = (CragMan)Spawn(typeof(CragMan));
        crag.KillOnOffscreen = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var start = crag.Origin;

        void Tick()
        {
            crag.PreThink();
            crag.DoFrame();
            crag.PostThink();
        }

        player.Origin = start + (80, 115);
        for (int i = 0; i < 15; i++) Tick();
        Assert.Equal(start, crag.Origin);
        Assert.Empty(requests);

        player.Origin = start + (79, 115);
        Tick();
        Assert.Equal(start, crag.Origin);
        Tick();
        Assert.True(crag.Origin.Y > start.Y);
        Assert.Empty(requests);
        for (int i = 0; i < 60 && requests.Count == 0; i++) Tick();

        var cue = Assert.Single(requests);
        Assert.Equal(OriginalGame.X1, cue.Game);
        Assert.Equal(0x20, cue.Command);
        Assert.Equal("Crag Man first landing", cue.Action);
        Assert.True(crag.Velocity.Y < 0);
        Assert.True(crag.Hitbox.Bottom <= (FixedSingle)192);

        var impact = crag.Origin;
        Tick();
        Assert.True(crag.Origin.Y < impact.Y);
        player.Origin = (400, 192);
        for (int i = 0; i < 40; i++) Tick();
        Assert.Single(requests);
        Assert.True(crag.Landed);
        Assert.Equal("Idle", crag.CurrentAnimationName);
    }
}
