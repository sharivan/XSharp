using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PathPlatformGroupReentersAfterRemovalAndIgnoresRepeatedStart()
    {
        PrepareEventSpawning();
        Target();
        foreach (var type in new[] { typeof(PathPlatformPoint), typeof(PathPlatform) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var point = engine.Entities.Create<PathPlatformPoint>(new
        {
            Origin = new Vector(560, 1504),
            Route = "0,-1,512;1,0,64;0,1,512;-1,0,64",
            InitialFrames = 128
        }).Target;
        point.Spawn();
        FinishSpawn(point);
        point.StartPath();
        point.StartPath();
        var platform = Assert.Single(engine.Entities.OfType<PathPlatform>());
        FinishSpawn(platform);
        Assert.False(platform.KillOnOffscreen);
        void Step(int frames, int x, int y)
        {
            for (int i = 0; i < frames; i++)
            {
                platform.PreThink();
                platform.DoFrame();
                platform.PostThink();
            }
            Assert.Equal(new Vector(x, y), platform.Origin);
        }
        Step(128, 560, 1376);
        Step(64, 624, 1376);
        Step(512, 624, 1888);
        Step(64, 560, 1888);
        Step(384, 560, 1504);
        point.StopPath();
        Assert.True(platform.MarkedToRemove);
        FinishRemoval(platform);
        point.StartPath();
        Assert.True(Assert.Single(engine.Entities.OfType<PathPlatform>()).Spawning);
    }
}
