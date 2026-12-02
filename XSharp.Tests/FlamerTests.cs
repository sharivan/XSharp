using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class FlamerTests
{
    [Fact]
    public void ThreeInitialWaitsThenAttackFreezesFacingForEightyUpdatesAndReloadsSixty()
    {
        var body = new FlamerMotion((100, 100), Direction.LEFT);
        int shots = 0;
        bool Emit(byte part, byte distance, Direction facing)
        {
            Assert.Equal(1, part);
            Assert.Equal(15, distance);
            Assert.Equal(Direction.RIGHT, facing);
            shots++;
            return true;
        }
        for (int i = 0; i < 3; i++)
            body.Advance(body.Origin, (150, 100), Emit);
        Assert.Equal(0, shots);
        body.Advance(body.Origin, (150, 100), Emit);
        Assert.Equal(1, shots);
        Assert.Equal(4, body.Mode);
        Assert.Equal(80, body.Wait);
        for (int i = 0; i < 79; i++)
            body.Advance(body.Origin, (50, 100), Emit);
        Assert.Equal(Direction.RIGHT, body.Facing);
        Assert.Equal(4, body.Mode);
        body.Advance(body.Origin, (50, 100), Emit);
        Assert.Equal(2, body.Mode);
        Assert.Equal(60, body.Wait);
        for (int i = 0; i < 60; i++)
            body.Advance(body.Origin, (150, 100), Emit);
        Assert.Equal(1, shots);
        body.Advance(body.Origin, (150, 100), Emit);
        Assert.Equal(2, shots);
    }

    [Theory]
    [InlineData(195, 131, true)]
    [InlineData(196, 100, false)]
    [InlineData(150, 132, false)]
    [InlineData(4, 100, false)]
    [InlineData(5, 69, true)]
    public void AttackUsesStrictIntegerDistanceGates(int x, int y, bool expected)
    {
        var body = new FlamerMotion((100, 100), Direction.LEFT);
        int calls = 0;
        for (int i = 0; i < 4; i++)
            body.Advance(body.Origin, (x, y), (_, _, _) => { calls++; return true; });
        Assert.Equal(expected ? 1 : 0, calls);
    }

    [Fact]
    public void FailedAllocationRetriesWithoutConsumingTheAttackInterval()
    {
        var body = new FlamerMotion((100, 100), Direction.LEFT);
        int calls = 0;
        for (int i = 0; i < 6; i++)
            body.Advance(body.Origin, (100, 100), (_, _, _) => { calls++; return false; });
        Assert.Equal(3, calls);
        Assert.Equal(0, body.Wait);
        Assert.Equal(2, body.Mode);
        Assert.Equal(Direction.RIGHT, body.Facing);
    }

    [Fact]
    public void CarrierBindingRetainsFractionsAndEachOfTheFourHistorySlots()
    {
        var body = new FlamerMotion((100.25, 200.5), Direction.LEFT, 0x80);
        body.Advance(body.Origin, (1000, 1000), (_, _, _) => false, (200.75, 301.25));
        Assert.Equal(new Vector(200.25, 282.5), body.Origin);
        Assert.Equal(282, body.History(0));
        Assert.Equal(200, body.History(1));
        body.Advance(body.Origin, (1000, 1000), (_, _, _) => false, (201, 302));
        Assert.Equal(283, body.History(0));
        Assert.Equal(282, body.History(1));
        Assert.Equal(200, body.History(2));
        var third = new FlamerFlameMotion(3, 32, Direction.RIGHT);
        third.Advance(body, true, (_, _, _) => false);
        Assert.Equal(new Vector(242, 197), third.Origin);
    }

    [Theory]
    [InlineData(1, 15, 1, 16, 78)]
    [InlineData(2, 16, 16, 32, 62)]
    [InlineData(3, 32, 16, 48, 46)]
    [InlineData(4, 48, 16, 64, 30)]
    public void LinksExtendIndependentlyAllocateOnlyTheirSuccessorAndUseFlameFrames(byte part, byte initial, int ticks, int distance, int hold)
    {
        var body = new FlamerMotion((100, 100), Direction.RIGHT);
        var flame = new FlamerFlameMotion(part, initial, Direction.RIGHT);
        var children = new List<(byte, byte, Direction)>();
        for (int i = 0; i < ticks; i++)
        {
            flame.Advance(body, true, (p, d, f) => { children.Add((p, d, f)); return false; });
            Assert.InRange(flame.Animation.Frame, (byte) 4, (byte) 7);
        }
        Assert.Equal(distance, flame.Distance);
        Assert.Equal(hold, flame.Wait);
        Assert.Equal(8, flame.Mode);
        Assert.Equal(new Vector(108 + distance, 97), flame.Origin);
        if (part == 4)
            Assert.Empty(children);
        else
            Assert.Equal(((byte) (part + 1), (byte) distance, Direction.RIGHT), Assert.Single(children));
        for (int i = 0; i < hold; i++)
            flame.Advance(body, true, (_, _, _) => throw new InvalidOperationException());
        Assert.Equal(10, flame.Mode);
        Assert.True(flame.ContactActive);
        for (int i = 0; i < 20 && !flame.Finished; i++)
            flame.Advance(body, false, (_, _, _) => throw new InvalidOperationException());
        Assert.True(flame.Finished);
        Assert.False(flame.ContactActive);
    }

    [Fact]
    public void MissingOwnerFadesSilentlyInsteadOfProducingAnExplosionOrAnOrphanBeam()
    {
        var flame = new FlamerFlameMotion(1, 15, Direction.LEFT);
        flame.Advance(null, false, (_, _, _) => false);
        Assert.Equal(10, flame.Mode);
        for (int i = 0; i < 20 && !flame.Finished; i++)
            flame.Advance(null, false, (_, _, _) => throw new InvalidOperationException());
        Assert.True(flame.Finished);
    }

    [Fact]
    public void SnapshotPreservesBodyHistoryAndIndependentLinkFade()
    {
        var body = new FlamerMotion((100, 100), Direction.LEFT);
        var flame = new FlamerFlameMotion(2, 16, Direction.LEFT);
        for (int i = 0; i < 8; i++)
            flame.Advance(body, true, (_, _, _) => false);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(body);
        serializer.WriteObject(flame);
        string[] expected = Observe();
        stream.Position = 0;
        body = (FlamerMotion) serializer.ReadObject();
        flame = (FlamerFlameMotion) serializer.ReadObject();
        Assert.Equal(expected, Observe());
        string[] Observe()
        {
            var rows = new List<string>();
            for (int i = 0; i < 100; i++)
            {
                body.Advance((100, 100 + i), (500, 500), (_, _, _) => false);
                flame.Advance(body, i < 70, (_, _, _) => false);
                rows.Add($"{body.History(3)}:{flame.Origin}:{flame.Mode}:{flame.Wait}:{flame.Animation.Frame}:{flame.Finished}");
            }
            return rows.ToArray();
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void FlamerEmitsAnIndependentFlameWithItsOwnNativeArtAndNoGenericProjectile()
    {
        Prepare(typeof(Flamer));
        var player = Target();
        player.NoClip = true;
        player.Origin = (150, 100);
        var body = (Flamer) Spawn(typeof(Flamer));
        body.KillOnOffscreen = false;
        for (int i = 0; i < 4; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
            CompleteSpawns();
        }
        var flame = Assert.Single(engine.Entities.OfType<FlamerFlame>());
        Assert.Equal(6, body.Health.Floor());
        Assert.Equal(3, body.ContactDamage.Floor());
        Assert.Equal(4, flame.CurrentAnimation.CurrentFrame);
        Assert.True(flame.IgnoreShots);
        Assert.False(flame.Visible);
        flame.PreThink();
        flame.DoFrame();
        flame.PostThink();
        CompleteSpawns();
        Assert.True(flame.Visible);
        Assert.Equal(new Vector(124, 97), flame.Origin);
        Assert.Equal(2, engine.Entities.OfType<FlamerFlame>().Count());
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>());
    }
}
