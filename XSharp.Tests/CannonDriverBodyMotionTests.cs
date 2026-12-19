using XSharp.Enemies.X2;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverBodyMotionTests
{
    [Theory]
    [InlineData(CannonDriverDeployment.Stationary)]
    [InlineData(CannonDriverDeployment.AlternateStationary)]
    public void ActiveDeploymentsScheduleIndependentLightAndHeavyWeaponsFromAnimationFlags(CannonDriverDeployment deployment)
    {
        var model = new CannonDriverBodyMotion((100.5, 200.25), Direction.LEFT, deployment) { LightSelector = 4 };
        var shots = new List<(int Tick, CannonDriverLaunch Shot)>();
        var cues = new List<byte>();
        for (int tick = 1; tick <= 250; tick++)
            model.Advance(shot => { shots.Add((tick, shot)); return true; }, cues.Add);
        Assert.Equal(new[] { 1, 11, 21 }, shots.Where(s => s.Shot.Id == 2).Select(s => s.Tick));
        var heavy = shots.Where(s => s.Shot.Id == 1).ToArray();
        Assert.Equal(6, heavy.Length);
        Assert.Equal(38, heavy[0].Tick);
        Assert.All(heavy, s => { Assert.Equal(70, s.Shot.Origin.X.Floor()); Assert.Equal(-640, s.Shot.Horizontal); });
        Assert.Equal(new[] { 179, 191, 179, 191, 179, 191 }, heavy.Select(s => s.Shot.Origin.Y.Floor()));
        Assert.Equal(6, cues.Count(c => c == 0x24));
        Assert.Equal(3, cues.Count(c => c == 1));
        Assert.Equal(6, model.HeavyCount);
        Assert.Equal(3, model.LightCount);
    }

    [Fact]
    public void AllocationFailureEmitsNoCueAndLightTimerWrapsInsteadOfRetryingEveryTick()
    {
        var model = new CannonDriverBodyMotion((100, 200), Direction.LEFT, CannonDriverDeployment.Stationary) { LightSelector = 4 };
        int lightAttempts = 0, heavyAttempts = 0;
        for (int i = 0; i < 255; i++)
            model.Advance(shot => { if (shot.Id == 2) lightAttempts++; else heavyAttempts++; return false; }, _ => Assert.Fail("Failed allocation emitted a sound."));
        Assert.Equal(1, lightAttempts);
        Assert.True(heavyAttempts > 0);
        Assert.Equal(0, model.HeavyCount);
        Assert.Equal(0, model.LightCount);
        model.Advance(_ => false, _ => Assert.Fail("Failed allocation emitted a sound."));
        Assert.Equal(1, lightAttempts);
        model.Advance(shot => { if (shot.Id == 2) lightAttempts++; return false; }, _ => Assert.Fail("Failed allocation emitted a sound."));
        Assert.Equal(2, lightAttempts);
    }

    [Fact]
    public void CleanupReopensTheNativeLiveProjectileLimits()
    {
        var model = new CannonDriverBodyMotion((100, 200), Direction.LEFT, CannonDriverDeployment.Stationary) { LightSelector = 4 };
        for (int i = 0; i < 250; i++)
            model.Advance(_ => true, _ => { });
        model.ReleaseProjectile(1);
        model.ReleaseProjectile(2);
        int heavy = 0, light = 0;
        for (int i = 0; i < 150; i++)
            model.Advance(shot => { if (shot.Id == 1) heavy++; else light++; return true; }, _ => { });
        Assert.Equal(1, heavy);
        Assert.Equal(1, light);
        Assert.Equal(6, model.HeavyCount);
        Assert.Equal(3, model.LightCount);
    }

    [Theory]
    [InlineData(CannonDriverDeployment.Introductory)]
    [InlineData(CannonDriverDeployment.Unsupported)]
    public void IdleDeploymentsCannotUseTheActiveController(CannonDriverDeployment deployment)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CannonDriverBodyMotion((0, 0), Direction.LEFT, deployment));
    }

    [Theory]
    [InlineData(CannonDriverDeployment.Stationary, 0)]
    [InlineData(CannonDriverDeployment.AlternateStationary, 2)]
    public void StationaryDeploymentsDoNotInventALightWeapon(CannonDriverDeployment deployment, byte selector)
    {
        var model = new CannonDriverBodyMotion((100, 200), Direction.LEFT, deployment);
        Assert.Equal(selector, model.LightSelector);
        for (int i = 0; i < 250; i++)
            model.Advance(shot => { Assert.Equal(1, shot.Id); return true; }, _ => { });
        Assert.Equal(0, model.LightCount);
        Assert.Equal(1, model.LightTimer);
    }
}
