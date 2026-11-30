using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverLightMotionTests
{
    [Fact]
    public void RecycledVelocityIsPreservedOnlyUntilTheFirstSteeringUpdate()
    {
        var shot = new CannonDriverLightMotion((100.5, 200.25), 2016, -800);
        Assert.Equal(new Vector(7.875, 3.125), shot.Velocity);
        shot.Advance((100, 250));
        Assert.Equal(new Vector(0, 2), shot.Velocity);
        Assert.Equal(new Vector(100.5, 202.25), shot.Origin);
    }

    [Fact]
    public void LightProjectileStartsDownwardAndTurnsByOneQuarterHeadingPerUpdate()
    {
        var shot = new CannonDriverLightMotion((100.5, 200.25));
        shot.Advance((100, 250));
        Assert.Equal(0x1040, shot.Heading);
        Assert.Equal(new Vector(100.5, 202.25), shot.Origin);
        Assert.Equal(new Vector(0, 2), shot.Velocity);
        Assert.Equal(127, shot.Lifetime);
        for (int i = 0; i < 3; i++)
            shot.Advance((100, 250));
        Assert.Equal(0x1100, shot.Heading);
        // Original $06:F2A4 heading 17: horizontal -124, upward -496 subpixels.
        Assert.Equal(new Vector(100.015625, 208.1875), shot.Origin);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void AcceptedTerrainOrPlayerCollisionStartsTheDeferredTwentyUpdateEffect(bool blocked, bool player)
    {
        var shot = new CannonDriverLightMotion((100, 200));
        shot.Advance((100, 250), blocked: blocked, hitPlayer: player);
        Assert.Equal(4, shot.Routine);
        Assert.Equal(0, shot.Step);
        Assert.Equal(128, shot.Lifetime);
        Assert.False(shot.RequestsEffect);
        Vector origin = shot.Origin;
        shot.Advance((0, 0));
        Assert.True(shot.RequestsEffect);
        Assert.Equal(20, shot.EffectTimer);
        for (int i = 0; i < 19; i++)
        {
            shot.Advance((0, 0));
            Assert.False(shot.Finished);
        }
        shot.Advance((0, 0));
        Assert.True(shot.Finished);
        Assert.Equal(origin, shot.Origin);
    }

    [Fact]
    public void OffscreenCleanupSkipsTheImpactEffectAndLifetimeRemainsFinite()
    {
        var shot = new CannonDriverLightMotion((100, 200));
        shot.Advance((100, 250), outside: true);
        Assert.Equal(new Vector(100, 200), shot.Origin);
        Assert.Equal(4, shot.Step);
        shot.Advance((0, 0));
        Assert.True(shot.Finished);
        Assert.False(shot.RequestsEffect);
        shot = new((100, 200));
        for (int i = 0; i < 128; i++)
            shot.Advance((100, 250));
        Assert.Equal(0, shot.Lifetime);
        Assert.Equal(4, shot.Routine);
        Assert.Equal(0, shot.Step);
    }

    [Fact]
    public void SavedSteeringStateReplaysWithoutADeviceOrAudioBackend()
    {
        var shot = new CannonDriverLightMotion((100.5, 200.25));
        for (int i = 0; i < 31; i++)
            shot.Advance((40, 240));
        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(shot);
        buffer.Position = 0;
        var restored = (CannonDriverLightMotion) serializer.ReadObject();
        for (int i = 0; i < 110; i++)
        {
            shot.Advance((160, 100));
            restored.Advance((160, 100));
            Assert.Equal(shot.Origin, restored.Origin);
            Assert.Equal(shot.Velocity, restored.Velocity);
            Assert.Equal(shot.Heading, restored.Heading);
            Assert.Equal(shot.Lifetime, restored.Lifetime);
            Assert.Equal(shot.Routine, restored.Routine);
            Assert.Equal(shot.Step, restored.Step);
            Assert.Equal(shot.Finished, restored.Finished);
        }
    }

    [Fact]
    public void EarlyCullSkipsAimTerrainContactAndDraw()
    {
        var shot = new CannonDriverLightMotion((100, 200));
        shot.Advance(() => throw new InvalidOperationException("Aim after early cull."), () => true,
            _ => throw new InvalidOperationException(), () => throw new InvalidOperationException());
        Assert.Equal(4, shot.Step);
        Assert.False(shot.RequestsDraw);
        Assert.Equal(128, shot.Counter);
    }

    [Fact]
    public void TerrainQueriesMovedOriginAndSkipsPlayerAndCountdownOnImpact()
    {
        var shot = new CannonDriverLightMotion((100.5, 200.25));
        var calls = new List<string>();
        shot.Advance(() => { calls.Add("aim"); return new(100, 250); }, () => { calls.Add("cull"); return false; }, p =>
        {
            calls.Add("terrain");
            Assert.Equal(new Vector(100.5, 202.25), p);
            return 1;
        }, () => throw new InvalidOperationException("Player receiver after terrain impact."));
        Assert.Equal(new[] { "cull", "aim", "terrain" }, calls);
        Assert.False(shot.RequestsDraw);
        Assert.Equal(128, shot.Counter);
        shot.Advance(() => throw new InvalidOperationException(), () => throw new InvalidOperationException(),
            _ => throw new InvalidOperationException(), () => throw new InvalidOperationException(), p =>
            {
                Assert.Equal(20, shot.Counter);
                Assert.True(shot.RequestsEffect);
                Assert.Equal(new Vector(100.5, 202.25), p);
            });
        Assert.Equal(20, shot.Counter);
        Assert.False(shot.RequestsDraw);
    }
}
